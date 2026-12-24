using System.Collections.Generic;

namespace VPet.Plugin.GoldenBoost.Domain;

public static class SettingsValidator
{
    /// <summary>Returns the settings unchanged, or throws listing every out-of-range value.</summary>
    public static RewardSettings Validate(RewardSettings settings)
    {
        var problems = new List<string>();
        CheckRange(problems, SettingKey.Exp, settings.ExpPerClaim, 0, RewardLimits.MaxExpPerClaim);
        CheckRange(problems, SettingKey.Money, settings.MoneyPerClaim, 0, RewardLimits.MaxMoneyPerClaim);
        CheckRange(problems, SettingKey.CooldownSeconds, settings.CooldownSeconds, 0, RewardLimits.MaxCooldownSeconds);
        CheckRange(problems, SettingKey.DailyLimit, settings.DailyLimit, 0, RewardLimits.MaxDailyLimit);
        if (settings.ExpPerClaim == 0 && settings.MoneyPerClaim == 0)
            problems.Add($"{SettingKey.Exp} and {SettingKey.Money} cannot both be 0");

        if (problems.Count > 0)
        {
            throw new SettingsValidationException(
                string.Join("; ", problems),
                new Dictionary<string, object?> { ["problems"] = problems, ["settings"] = settings });
        }
        return settings;
    }

    private static void CheckRange(List<string> problems, string key, long value, long min, long max)
    {
        if (value < min || value > max)
            problems.Add($"{key} must be between {min:N0} and {max:N0}");
    }
}
