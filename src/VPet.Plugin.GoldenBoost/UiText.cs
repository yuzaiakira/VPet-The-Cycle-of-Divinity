namespace VPet.Plugin.GoldenBoost;

/// <summary>
/// English source strings, used as translation keys in <c>lang/*.lps</c>. Keys must not contain
/// LinePutScript separators (<c>| / # , :</c>) or line breaks.
/// </summary>
public static class UiText
{
    public const string MenuGroup = "Golden Boost";
    public const string MenuClaim = "Claim Golden Boost";
    public const string MenuSettings = "Golden Boost Settings";

    public const string Title = "Golden Boost";
    public const string ClaimedTitle = "Golden Boost reward claimed";
    public const string ClaimedAmounts = "Received {0} XP and {1} money.";
    public const string ClaimedLevel = "Level {0} to {1}.";
    public const string PetLabel = "+{0} XP  +{1} money";
    public const string ExpClamped = "The XP reward was reduced to stay under the safe level limit.";
    public const string MoneyClamped = "The money reward was reduced to stay under the safe money limit.";
    public const string SaveDeferred = "The game could not save right away. The next auto-save will include this reward.";

    public const string ConfirmTitle = "Confirm Golden Boost";
    public const string ConfirmPrompt =
        "Golden Boost changes money and XP directly. The game will permanently mark this save as modified and turn off its save verification. Type CONFIRM below to continue or close this window to cancel.";
    public const string ConfirmCancelled = "Claim cancelled. Nothing was changed.";

    public const string CooldownActive = "Golden Boost is cooling down. Try again in {0} seconds.";
    public const string DailyLimitReached = "Today's Golden Boost limit of {0} claims has been reached.";
    public const string SettingsInvalid = "Golden Boost settings are invalid. {0}";
    public const string RewardLimitReached = "Your pet is already at the safe level and money limits. No reward was given.";
    public const string InvalidPetState = "The pet's values are not valid numbers. No reward was given.";
    public const string ClaimInProgress = "A claim is already in progress.";
    public const string Unexpected = "Golden Boost failed unexpectedly. Details were written to the game log.";

    public const string SettingsIntro = "Edit the values below and close this window to save.";
    public const string SettingsAmounts = "xp and money are granted per claim. Range 0 to {0}. Suffixes k m b t are allowed.";
    public const string SettingsLimits = "cooldown_seconds is 0 to {0}. daily_limit 0 means unlimited.";
    public const string SettingsStatus = "Claims today {0}. Total claims {1}. Total granted {2} XP and {3} money.";
    public const string SettingsSaved = "Golden Boost settings saved.";
    public const string SettingsUnreadable = "Stored Golden Boost settings could not be read. Defaults are shown.";
}
