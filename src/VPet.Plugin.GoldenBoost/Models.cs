using System;
using System.Collections.Generic;

namespace VPet.Plugin.GoldenBoost;

public sealed record TaskResult<T>(
    bool Success,
    string Message,
    T? Data = default,
    ErrorCode? Code = null,
    IReadOnlyDictionary<string, object?>? ErrorDetails = null)
{
    public static TaskResult<T> Ok(string message, T data) => new(true, message, data);

    public static TaskResult<T> Fail(ResponseException e) => new(false, e.Message, default, e.Code, e.Response);

    public static TaskResult<T> Unexpected(Exception e) => new(
        false,
        "Unexpected error",
        default,
        ErrorCode.UnexpectedError,
        new Dictionary<string, object?> { ["exception"] = e.ToString() });
}

public sealed record RewardSettings(
    long ExpPerClaim,
    long MoneyPerClaim,
    int CooldownSeconds,
    int DailyLimit,
    bool SaveAfterClaim)
{
    public static RewardSettings Default { get; } = new(
        RewardLimits.DefaultExpPerClaim,
        RewardLimits.DefaultMoneyPerClaim,
        RewardLimits.DefaultCooldownSeconds,
        RewardLimits.DefaultDailyLimit,
        RewardLimits.DefaultSaveAfterClaim);
}

public sealed record ClaimLedger(
    long TotalClaims,
    DateTime? LastClaimUtc,
    string Day,
    int DayClaims,
    long TotalExp,
    long TotalMoney)
{
    public static ClaimLedger Empty(string day) => new(0, null, day, 0, 0, 0);
}

public sealed record ClaimRequest(bool Confirmed);

public sealed record PetSnapshot(int Level, double Exp, double Money, bool HashCheck);

public sealed record RewardPlan(long ExpGrant, long MoneyGrant, bool ExpClamped, bool MoneyClamped);

public sealed record ApplyOutcome(int LevelBefore, int LevelAfter, double MoneyAfter, bool LevelUpNotifyFailed);

public sealed record ClaimOutcome(
    RewardPlan Plan,
    ApplyOutcome Applied,
    ClaimLedger Ledger,
    bool Saved);
