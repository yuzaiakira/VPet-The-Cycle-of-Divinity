using VPet.Plugin.GoldenBoost.Repositories;
using VPet.Plugin.GoldenBoost.Services;
using VPet.Plugin.GoldenBoost.Tasks;
using Xunit;

namespace VPet.Plugin.GoldenBoost.Tests;

public class ClaimRewardTaskTests
{
    private readonly FakePet pet = new();
    private readonly DictionaryStore settingsStore = new();
    private readonly DictionaryStore ledgerStore = new();
    private readonly FakeClock clock = new();
    private readonly ClaimGate gate = new();

    private ClaimRewardTask CreateTask() => new(
        pet, new SettingsRepository(settingsStore), new ClaimLedgerRepository(ledgerStore), clock, gate);

    private TaskResult<ClaimOutcome> ClaimConfirmed() => CreateTask().Execute(new ClaimRequest(Confirmed: true));

    [Fact]
    public void FirstClaim_RequiresConfirmation_AndChangesNothing()
    {
        var result = CreateTask().Execute(new ClaimRequest(Confirmed: false));

        Assert.Equal(ErrorCode.ConfirmationRequired, result.Code);
        Assert.True(pet.HashCheck);
        Assert.Equal(0, pet.Money);
        Assert.Equal(1, pet.Level);
        Assert.Empty(ledgerStore.Values);
    }

    [Fact]
    public void ConfirmedClaim_GrantsDefaults_ThroughNativeLevelUp()
    {
        var result = ClaimConfirmed();

        Assert.True(result.Success);
        Assert.Equal(1, pet.HashCheckOffCalls);
        Assert.Equal(RewardLimits.DefaultMoneyPerClaim, pet.Money);
        Assert.True(pet.Level > 1);
        Assert.Equal(1, pet.Save.LevelUpEvents);
        Assert.Equal(1, pet.SaveCalls);
        Assert.Equal("1", ledgerStore.Values[LedgerKey.TotalClaims]);
        Assert.Equal(RewardLimits.DefaultExpPerClaim.ToString(), ledgerStore.Values[LedgerKey.TotalExp]);
        Assert.Equal(pet.Level, result.Data!.Applied.LevelAfter);
    }

    [Fact]
    public void ClaimAfterVerificationAlreadyOff_DoesNotAskAgain()
    {
        pet.HashCheck = false;

        var result = CreateTask().Execute(new ClaimRequest(Confirmed: false));

        Assert.True(result.Success);
        Assert.Equal(0, pet.HashCheckOffCalls);
    }

    [Fact]
    public void SecondClaimWithinCooldown_IsRejected_ThenAllowedLater()
    {
        Assert.True(ClaimConfirmed().Success);
        double moneyAfterFirst = pet.Money;

        var blocked = ClaimConfirmed();
        Assert.Equal(ErrorCode.CooldownActive, blocked.Code);
        Assert.Equal(moneyAfterFirst, pet.Money);
        Assert.Equal(RewardLimits.DefaultCooldownSeconds, blocked.ErrorDetails!["remaining_seconds"]);

        clock.UtcNow = clock.UtcNow.AddSeconds(RewardLimits.DefaultCooldownSeconds);
        Assert.True(ClaimConfirmed().Success);
        Assert.Equal(2 * RewardLimits.DefaultMoneyPerClaim, pet.Money);
    }

    [Fact]
    public void ClockMovingBackwards_DoesNotLockPlayerOut()
    {
        Assert.True(ClaimConfirmed().Success);
        clock.UtcNow = clock.UtcNow.AddHours(-5);
        Assert.True(ClaimConfirmed().Success);
    }

    [Fact]
    public void DailyLimit_BlocksUntilNextDay()
    {
        settingsStore.Values[SettingKey.DailyLimit] = "1";
        settingsStore.Values[SettingKey.CooldownSeconds] = "0";

        Assert.True(ClaimConfirmed().Success);
        Assert.Equal(ErrorCode.DailyLimitReached, ClaimConfirmed().Code);

        clock.Today = "2026-12-26";
        Assert.True(ClaimConfirmed().Success);
        Assert.Equal("1", ledgerStore.Values[LedgerKey.DayClaims]);
        Assert.Equal("2", ledgerStore.Values[LedgerKey.TotalClaims]);
    }

    [Fact]
    public void MoneyIsClampedAtBalanceCeiling()
    {
        pet.Save.Money = RewardLimits.MoneyBalanceCeiling - 10;

        var result = ClaimConfirmed();

        Assert.True(result.Success);
        Assert.Equal(10, result.Data!.Plan.MoneyGrant);
        Assert.True(result.Data.Plan.MoneyClamped);
        Assert.Equal(RewardLimits.MoneyBalanceCeiling, pet.Money);
    }

    [Fact]
    public void ExperienceIsClampedAtLevelCeiling()
    {
        settingsStore.Values[SettingKey.Exp] = RewardLimits.MaxExpPerClaim.ToString();
        settingsStore.Values[SettingKey.CooldownSeconds] = "0";
        pet.Save.Level = RewardLimits.LevelCeiling - 2;
        pet.Save.LevelMax = int.MaxValue / 200;

        var result = ClaimConfirmed();

        Assert.True(result.Success);
        Assert.True(result.Data!.Plan.ExpClamped);
        Assert.InRange(pet.Level, 1, RewardLimits.LevelCeiling);
        Assert.True(pet.Save.LevelUpNeed() > 0);
    }

    [Fact]
    public void RepeatedMaximumClaims_NeverOverflowNativeMath()
    {
        settingsStore.Values[SettingKey.Exp] = RewardLimits.MaxExpPerClaim.ToString();
        settingsStore.Values[SettingKey.Money] = RewardLimits.MaxMoneyPerClaim.ToString();
        settingsStore.Values[SettingKey.CooldownSeconds] = "0";
        pet.HashCheck = false;

        TaskResult<ClaimOutcome> last;
        int claims = 0;
        do
        {
            last = ClaimConfirmed();
            claims++;
        }
        while (last.Success && claims < 5_000);

        Assert.Equal(ErrorCode.RewardLimitReached, last.Code);
        Assert.InRange(pet.Level, 1, RewardLimits.LevelCeiling);
        Assert.True(pet.Money <= RewardLimits.MoneyBalanceCeiling);
        Assert.True(double.IsFinite(pet.Exp));
    }

    [Theory]
    [InlineData(double.NaN, 0.0)]
    [InlineData(0.0, double.PositiveInfinity)]
    public void InvalidPetValues_AreRejectedWithoutChanges(double money, double exp)
    {
        var corrupted = new CorruptPet(pet, money, exp);

        var result = new ClaimRewardTask(corrupted, new SettingsRepository(settingsStore), new ClaimLedgerRepository(ledgerStore), clock, gate)
            .Execute(new ClaimRequest(true));

        Assert.Equal(ErrorCode.InvalidPetState, result.Code);
        Assert.Equal(0, pet.HashCheckOffCalls);
        Assert.Empty(ledgerStore.Values);
    }

    [Fact]
    public void ConcurrentClaim_IsRejectedWhileGateHeld()
    {
        using IDisposable? lease = gate.TryEnter();

        var result = ClaimConfirmed();

        Assert.Equal(ErrorCode.ClaimInProgress, result.Code);
        Assert.Equal(0, pet.Money);
    }

    [Fact]
    public void GateIsReleasedAfterFailure()
    {
        settingsStore.Values[SettingKey.Exp] = "garbage";
        Assert.Equal(ErrorCode.ValidationFailed, ClaimConfirmed().Code);

        settingsStore.Values.Remove(SettingKey.Exp);
        Assert.True(ClaimConfirmed().Success);
    }

    [Fact]
    public void FailingLevelUpHandler_StillRecordsTheClaim()
    {
        pet.Save.OnLevelUp = () => throw new InvalidOperationException("animation missing");

        var result = ClaimConfirmed();

        Assert.True(result.Success);
        Assert.True(result.Data!.Applied.LevelUpNotifyFailed);
        Assert.Equal("1", ledgerStore.Values[LedgerKey.TotalClaims]);
    }

    [Fact]
    public void SaveFailure_IsNonFatal()
    {
        pet.FailSave = true;

        var result = ClaimConfirmed();

        Assert.True(result.Success);
        Assert.False(result.Data!.Saved);
    }

    [Fact]
    public void SaveAfterClaimDisabled_SkipsImmediateSave()
    {
        settingsStore.Values[SettingKey.SaveAfterClaim] = "false";

        Assert.True(ClaimConfirmed().Success);
        Assert.Equal(0, pet.SaveCalls);
    }

    [Fact]
    public void MoneyOnlyConfiguration_LeavesExperienceUntouched()
    {
        settingsStore.Values[SettingKey.Exp] = "0";

        Assert.True(ClaimConfirmed().Success);
        Assert.Equal(1, pet.Level);
        Assert.Equal(0, pet.Exp);
    }

    private sealed class CorruptPet(FakePet inner, double money, double exp) : IPetGateway
    {
        public int Level => inner.Level;
        public double Exp => exp;
        public double Money => money;
        public bool HashCheck => inner.HashCheck;
        public void DisableHashCheck() => inner.DisableHashCheck();
        public void AddExp(long amount) => inner.AddExp(amount);
        public void AddMoney(long amount) => inner.AddMoney(amount);
        public void SaveGame() => inner.SaveGame();
        public void Log(string message) => inner.Log(message);
    }
}
