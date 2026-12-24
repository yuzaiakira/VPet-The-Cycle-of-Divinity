using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace VPet.Plugin.GoldenBoost.Domain;

/// <summary>Converts settings between the editable <c>key = value</c> text and typed values.</summary>
public static class SettingsCodec
{
    public static readonly IReadOnlyList<string> Keys =
    [
        SettingKey.Exp,
        SettingKey.Money,
        SettingKey.CooldownSeconds,
        SettingKey.DailyLimit,
        SettingKey.SaveAfterClaim,
    ];

    public static string Format(RewardSettings settings)
    {
        var text = new StringBuilder();
        text.Append(SettingKey.Exp).Append(" = ").Append(settings.ExpPerClaim.ToString(CultureInfo.InvariantCulture)).Append('\n');
        text.Append(SettingKey.Money).Append(" = ").Append(settings.MoneyPerClaim.ToString(CultureInfo.InvariantCulture)).Append('\n');
        text.Append(SettingKey.CooldownSeconds).Append(" = ").Append(settings.CooldownSeconds.ToString(CultureInfo.InvariantCulture)).Append('\n');
        text.Append(SettingKey.DailyLimit).Append(" = ").Append(settings.DailyLimit.ToString(CultureInfo.InvariantCulture)).Append('\n');
        text.Append(SettingKey.SaveAfterClaim).Append(" = ").Append(settings.SaveAfterClaim ? "true" : "false");
        return text.ToString();
    }

    /// <summary>Parses <c>key = value</c> lines. Blank lines and lines starting with <c>#</c> or <c>//</c> are ignored.</summary>
    public static IReadOnlyDictionary<string, string> ParseText(string text)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var lines = text.Replace("\r", "").Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0 && !line.StartsWith('#') && !line.StartsWith("//", StringComparison.Ordinal));

        foreach (string line in lines)
        {
            int separator = line.IndexOfAny(['=', ':']);
            if (separator <= 0)
                throw new FormatException($"Line \"{line}\" is not in the form key = value.");

            string key = line[..separator].Trim().ToLowerInvariant().Replace('-', '_').Replace(' ', '_');
            string value = line[(separator + 1)..].Trim();
            if (!Keys.Contains(key))
                throw new FormatException($"Unknown setting \"{key}\".");
            if (!values.TryAdd(key, value))
                throw new FormatException($"Setting \"{key}\" appears more than once.");
        }

        return values;
    }

    /// <summary>Builds settings from parsed values, keeping <paramref name="fallback"/> for keys that are absent.</summary>
    public static RewardSettings Build(IReadOnlyDictionary<string, string> values, RewardSettings fallback)
    {
        return new RewardSettings(
            Read(values, SettingKey.Exp, fallback.ExpPerClaim, ParseAmount),
            Read(values, SettingKey.Money, fallback.MoneyPerClaim, ParseAmount),
            Read(values, SettingKey.CooldownSeconds, fallback.CooldownSeconds, v => checked((int)ParseAmount(v))),
            Read(values, SettingKey.DailyLimit, fallback.DailyLimit, v => checked((int)ParseAmount(v))),
            Read(values, SettingKey.SaveAfterClaim, fallback.SaveAfterClaim, ParseBool));
    }

    /// <summary>
    /// Parses a whole, non-negative number. Accepts digit separators (<c>_</c>, <c>,</c>, spaces)
    /// and the suffixes k, m, b and t, for example <c>1_000_000</c>, <c>2.5m</c> or <c>1t</c>.
    /// </summary>
    public static long ParseAmount(string raw)
    {
        string text = new string(raw.Where(c => c is not ('_' or ',' or ' ')).ToArray()).ToLowerInvariant();
        decimal multiplier = text.Length == 0 ? 1m : text[^1] switch
        {
            'k' => 1_000m,
            'm' => 1_000_000m,
            'b' => 1_000_000_000m,
            't' => 1_000_000_000_000m,
            _ => 1m,
        };
        string digits = multiplier == 1m ? text : text[..^1];

        if (!decimal.TryParse(digits, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal number))
            throw new FormatException($"\"{raw}\" is not a valid whole number.");

        decimal value = number * multiplier;
        if (value != decimal.Truncate(value))
            throw new FormatException($"\"{raw}\" must be a whole number.");
        if (value > long.MaxValue)
            throw new OverflowException($"\"{raw}\" is too large.");
        return (long)value;
    }

    public static bool ParseBool(string raw) => raw.Trim().ToLowerInvariant() switch
    {
        "true" or "yes" or "on" or "1" => true,
        "false" or "no" or "off" or "0" => false,
        _ => throw new FormatException($"\"{raw}\" is not true or false."),
    };

    private static T Read<T>(IReadOnlyDictionary<string, string> values, string key, T fallback, Func<string, T> parse)
    {
        if (!values.TryGetValue(key, out string? raw))
            return fallback;
        try
        {
            return parse(raw);
        }
        catch (Exception e) when (e is FormatException or OverflowException)
        {
            throw new FormatException($"{key}: {e.Message}", e);
        }
    }
}
