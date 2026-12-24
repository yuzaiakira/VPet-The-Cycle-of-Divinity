using System;
using System.Collections.Generic;
using VPet.Plugin.GoldenBoost.Domain;
using VPet.Plugin.GoldenBoost.Repositories;
using VPet.Plugin.GoldenBoost.Services;

namespace VPet.Plugin.GoldenBoost.Tasks;

/// <summary>
/// Grants one Golden Boost reward.
///
/// Pipeline:
/// 1. Enter the claim gate (one claim at a time)
/// 2. Load and validate settings
/// 3. Load the claim ledger, rolling over the daily counter
/// 4. Check the cooldown
/// 5. Check the daily limit
/// 6. Read and validate the pet's current state
/// 7. Plan the grant, clamped to safe limits
/// 8. Require confirmation while save verification is still active
/// 9. Disable save verification (required by the official mod rules)
/// 10. Apply money and experience through the native setters
/// 11. Record the claim in the save's ledger
/// 12. Save the game (optional, non-fatal)
/// 13. Build the success result
/// </summary>
public sealed class ClaimRewardTask(
    IPetGateway pet,
    SettingsRepository settingsRepository,
    ClaimLedgerRepository ledgerRepository,
    IClock clock,
    ClaimGate gate)
{
    public TaskResult<ClaimOutcome> Execute(ClaimRequest request)
    {
        try
        {
            using IDisposable lease = EnterClaimGate();
            RewardSettings settings = LoadSettings();
            ClaimLedger ledger = LoadLedger();
            ClaimLedger cooledLedger = EnsureCooldownElapsed(ledger, settings);
            ClaimLedger allowedLedger = EnsureDailyLimitNotReached(cooledLedger, settings);
            PetSnapshot snapshot = ReadPetState();
            RewardPlan plan = PlanGrant(settings, snapshot);
            PetSnapshot confirmed = EnsureVerificationAcknowledged(snapshot, request);
            DisableSaveVerification(confirmed);
            ApplyOutcome applied = ApplyRewards(plan, confirmed);
            ClaimLedger recorded = RecordClaim(allowedLedger, plan);
            bool saved = PersistGame(settings);
            return BuildSuccess(plan, applied, recorded, saved);
        }
        catch (ResponseException e)
        {
            return TaskResult<ClaimOutcome>.Fail(e);
        }
        catch (Exception e)
        {
            pet.Log("Claim failed unexpectedly: " + e);
            return TaskResult<ClaimOutcome>.Unexpected(e);
        }
    }

    // Pipeline steps

    internal IDisposable EnterClaimGate() =>
        gate.TryEnter() ?? throw new ClaimInProgressException("A claim is already being processed.");

    internal RewardSettings LoadSettings()
    {
        try
        {
            return SettingsValidator.Validate(settingsRepository.Load());
        }
        catch (FormatException e)
        {
            throw new SettingsValidationException(e.Message);
        }
    }

    internal ClaimLedger LoadLedger()
    {
        string today = clock.Today;
        ClaimLedger stored = ledgerRepository.Load(today);
        return stored.Day == today ? stored : stored with { Day = today, DayClaims = 0 };
    }

    internal ClaimLedger EnsureCooldownElapsed(ClaimLedger ledger, RewardSettings settings)
    {
        TimeSpan elapsed = clock.UtcNow - (ledger.LastClaimUtc ?? DateTime.MinValue);
        TimeSpan remaining = TimeSpan.FromSeconds(settings.CooldownSeconds) - elapsed;
        bool clockWentBack = elapsed < TimeSpan.Zero;
        if (remaining > TimeSpan.Zero && !clockWentBack)
        {
            throw new CooldownActiveException(
                "The reward is cooling down.",
                new Dictionary<string, object?> { ["remaining_seconds"] = (int)Math.Ceiling(remaining.TotalSeconds) });
        }
        return ledger;
    }

    internal ClaimLedger EnsureDailyLimitNotReached(ClaimLedger ledger, RewardSettings settings)
    {
        if (settings.DailyLimit > 0 && ledger.DayClaims >= settings.DailyLimit)
        {
            throw new DailyLimitReachedException(
                "Today's claim limit has been reached.",
                new Dictionary<string, object?> { ["daily_limit"] = settings.DailyLimit });
        }
        return ledger;
    }

    internal PetSnapshot ReadPetState()
    {
        var snapshot = new PetSnapshot(pet.Level, pet.Exp, pet.Money, pet.HashCheck);
        if (!double.IsFinite(snapshot.Exp) || !double.IsFinite(snapshot.Money) || snapshot.Level < 1)
        {
            throw new InvalidPetStateException(
                "The pet's current values are not valid numbers; no reward was given.",
                new Dictionary<string, object?> { ["level"] = snapshot.Level, ["exp"] = snapshot.Exp, ["money"] = snapshot.Money });
        }
        return snapshot;
    }

    internal RewardPlan PlanGrant(RewardSettings settings, PetSnapshot snapshot)
    {
        long expHeadroom = LevelMath.MaxSafeExpGrant(snapshot.Level, snapshot.Exp, RewardLimits.LevelCeiling);
        long moneyHeadroom = LevelMath.MaxSafeMoneyGrant(snapshot.Money, RewardLimits.MoneyBalanceCeiling);
        long expGrant = Math.Min(settings.ExpPerClaim, expHeadroom);
        long moneyGrant = Math.Min(settings.MoneyPerClaim, moneyHeadroom);

        if (expGrant == 0 && moneyGrant == 0)
        {
            throw new RewardLimitReachedException(
                "The pet is already at the safe level and money limits.",
                new Dictionary<string, object?> { ["level"] = snapshot.Level, ["money"] = snapshot.Money });
        }
        return new RewardPlan(expGrant, moneyGrant, expGrant < settings.ExpPerClaim, moneyGrant < settings.MoneyPerClaim);
    }

    internal PetSnapshot EnsureVerificationAcknowledged(PetSnapshot snapshot, ClaimRequest request)
    {
        if (snapshot.HashCheck && !request.Confirmed)
            throw new ConfirmationRequiredException("Claiming permanently disables save verification for this save.");
        return snapshot;
    }

    internal void DisableSaveVerification(PetSnapshot snapshot)
    {
        if (snapshot.HashCheck)
            pet.DisableHashCheck();
    }

    internal ApplyOutcome ApplyRewards(RewardPlan plan, PetSnapshot before)
    {
        if (plan.MoneyGrant > 0)
            pet.AddMoney(plan.MoneyGrant);

        bool notifyFailed = false;
        try
        {
            if (plan.ExpGrant > 0)
                pet.AddExp(plan.ExpGrant);
        }
        catch (Exception e)
        {
            // The native setter stores the new value before raising its level-up event,
            // so a failing event handler must not turn a granted reward into a retry.
            notifyFailed = true;
            pet.Log("Level-up notification failed after experience was applied: " + e.Message);
        }
        return new ApplyOutcome(before.Level, pet.Level, pet.Money, notifyFailed);
    }

    internal ClaimLedger RecordClaim(ClaimLedger ledger, RewardPlan plan)
    {
        ClaimLedger updated = ledger with
        {
            TotalClaims = LevelMath.SaturatingAdd(ledger.TotalClaims, 1),
            LastClaimUtc = clock.UtcNow,
            DayClaims = ledger.DayClaims == int.MaxValue ? int.MaxValue : ledger.DayClaims + 1,
            TotalExp = LevelMath.SaturatingAdd(ledger.TotalExp, plan.ExpGrant),
            TotalMoney = LevelMath.SaturatingAdd(ledger.TotalMoney, plan.MoneyGrant),
        };
        ledgerRepository.Save(updated);
        return updated;
    }

    internal bool PersistGame(RewardSettings settings)
    {
        if (!settings.SaveAfterClaim)
            return false;
        try
        {
            pet.SaveGame();
            return true;
        }
        catch (Exception e)
        {
            pet.Log("Immediate save failed; the next auto-save will include this claim: " + e.Message);
            return false;
        }
    }

    internal static TaskResult<ClaimOutcome> BuildSuccess(RewardPlan plan, ApplyOutcome applied, ClaimLedger ledger, bool saved) =>
        TaskResult<ClaimOutcome>.Ok("Reward claimed.", new ClaimOutcome(plan, applied, ledger, saved));
}
