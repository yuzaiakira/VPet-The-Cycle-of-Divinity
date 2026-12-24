using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using VPet.Plugin.GoldenBoost.Domain;

namespace VPet.Plugin.GoldenBoost.Repositories;

/// <summary>Persists <see cref="RewardSettings"/> in the game's Setting.lps through the plugin host.</summary>
public sealed class SettingsRepository(IKeyValueStore store)
{
    /// <summary>Loads stored settings. Missing keys use defaults. Unreadable values throw <see cref="System.FormatException"/>.</summary>
    public RewardSettings Load()
    {
        var stored = SettingsCodec.Keys
            .Select(key => (key, value: store.Get(key)))
            .Where(pair => !string.IsNullOrWhiteSpace(pair.value))
            .ToDictionary(pair => pair.key, pair => pair.value!);
        return SettingsCodec.Build(stored, RewardSettings.Default);
    }

    public void Save(RewardSettings settings)
    {
        var values = new Dictionary<string, string>
        {
            [SettingKey.Exp] = settings.ExpPerClaim.ToString(CultureInfo.InvariantCulture),
            [SettingKey.Money] = settings.MoneyPerClaim.ToString(CultureInfo.InvariantCulture),
            [SettingKey.CooldownSeconds] = settings.CooldownSeconds.ToString(CultureInfo.InvariantCulture),
            [SettingKey.DailyLimit] = settings.DailyLimit.ToString(CultureInfo.InvariantCulture),
            [SettingKey.SaveAfterClaim] = settings.SaveAfterClaim ? "true" : "false",
        };
        foreach (var (key, value) in values)
            store.Set(key, value);
    }
}
