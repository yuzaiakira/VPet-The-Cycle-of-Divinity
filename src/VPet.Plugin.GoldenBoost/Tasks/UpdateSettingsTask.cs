using System;
using System.Collections.Generic;
using VPet.Plugin.GoldenBoost.Domain;
using VPet.Plugin.GoldenBoost.Repositories;

namespace VPet.Plugin.GoldenBoost.Tasks;

/// <summary>
/// Applies settings edited in the in-game text box.
///
/// Pipeline:
/// 1. Normalize the submitted text
/// 2. Parse <c>key = value</c> lines
/// 3. Merge with the current settings
/// 4. Validate ranges
/// 5. Save to Setting.lps
/// 6. Build the success result
/// </summary>
public sealed class UpdateSettingsTask(SettingsRepository settingsRepository)
{
    public TaskResult<RewardSettings> Execute(string? submittedText)
    {
        try
        {
            string text = NormalizeInput(submittedText);
            IReadOnlyDictionary<string, string> values = ParseText(text);
            RewardSettings merged = MergeWithCurrent(values);
            RewardSettings validated = SettingsValidator.Validate(merged);
            RewardSettings saved = SaveSettings(validated);
            return BuildSuccess(saved);
        }
        catch (ResponseException e)
        {
            return TaskResult<RewardSettings>.Fail(e);
        }
        catch (Exception e)
        {
            return TaskResult<RewardSettings>.Unexpected(e);
        }
    }

    // Pipeline steps

    internal static string NormalizeInput(string? text) =>
        string.IsNullOrWhiteSpace(text) ? throw new SettingsValidationException("No settings were entered.") : text.Trim();

    internal static IReadOnlyDictionary<string, string> ParseText(string text)
    {
        try
        {
            return SettingsCodec.ParseText(text);
        }
        catch (FormatException e)
        {
            throw new SettingsValidationException(e.Message, new Dictionary<string, object?> { ["text"] = text });
        }
    }

    internal RewardSettings MergeWithCurrent(IReadOnlyDictionary<string, string> values)
    {
        try
        {
            return SettingsCodec.Build(values, CurrentOrDefault());
        }
        catch (FormatException e)
        {
            throw new SettingsValidationException(e.Message);
        }
    }

    internal RewardSettings SaveSettings(RewardSettings settings)
    {
        settingsRepository.Save(settings);
        return settings;
    }

    internal static TaskResult<RewardSettings> BuildSuccess(RewardSettings settings) =>
        TaskResult<RewardSettings>.Ok("Settings saved.", settings);

    // Helpers

    private RewardSettings CurrentOrDefault()
    {
        try
        {
            return settingsRepository.Load();
        }
        catch (FormatException)
        {
            return RewardSettings.Default;
        }
    }
}
