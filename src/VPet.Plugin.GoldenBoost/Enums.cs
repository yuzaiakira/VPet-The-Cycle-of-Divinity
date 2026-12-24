namespace VPet.Plugin.GoldenBoost;

/// <summary>Machine-readable outcome codes shared by all Golden Boost tasks.</summary>
public enum ErrorCode
{
    ValidationFailed,
    ClaimInProgress,
    CooldownActive,
    DailyLimitReached,
    ConfirmationRequired,
    InvalidPetState,
    RewardLimitReached,
    UnexpectedError,
}

/// <summary>Keys of the <c>goldenboost</c> line stored in the game's Setting.lps.</summary>
public static class SettingKey
{
    public const string Exp = "xp";
    public const string Money = "money";
    public const string CooldownSeconds = "cooldown_seconds";
    public const string DailyLimit = "daily_limit";
    public const string SaveAfterClaim = "save_after_claim";
}

/// <summary>Keys of the <c>goldenboost</c> line stored inside the save's custom data.</summary>
public static class LedgerKey
{
    public const string TotalClaims = "claims";
    public const string LastClaimUtcTicks = "last_utc";
    public const string Day = "day";
    public const string DayClaims = "day_claims";
    public const string TotalExp = "xp_total";
    public const string TotalMoney = "money_total";
}
