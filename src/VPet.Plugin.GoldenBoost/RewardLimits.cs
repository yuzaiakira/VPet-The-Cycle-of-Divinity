namespace VPet.Plugin.GoldenBoost;

/// <summary>Hard bounds that keep every grant inside what the native save logic can represent.</summary>
public static class RewardLimits
{
    public const string ModName = "GoldenBoost";
    public const string SettingLineName = "goldenboost";
    public const string LedgerLineName = "goldenboost";

    public const long DefaultExpPerClaim = 1_000_000;
    public const long DefaultMoneyPerClaim = 1_000_000;
    public const int DefaultCooldownSeconds = 3;
    public const int DefaultDailyLimit = 0;
    public const bool DefaultSaveAfterClaim = true;

    public const long MaxExpPerClaim = 1_000_000_000_000;
    public const long MaxMoneyPerClaim = 1_000_000_000_000;
    public const int MaxCooldownSeconds = 86_400;
    public const int MaxDailyLimit = 10_000;

    /// <summary>
    /// Money is stored as a double. Balances above 2^53 lose integer precision, so the
    /// mod never pushes the balance past 10^15.
    /// </summary>
    public const long MoneyBalanceCeiling = 1_000_000_000_000_000;

    /// <summary>
    /// The native save computes <c>200 * Level - 100</c> and <c>Rnd.Next(Level * 50)</c> in 32-bit ints,
    /// which overflow near level 10.7 million and 42.9 million respectively.
    /// </summary>
    public const int LevelCeiling = 1_000_000;

    public const string ConfirmationWord = "CONFIRM";
}
