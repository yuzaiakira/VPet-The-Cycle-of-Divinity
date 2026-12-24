using System;
using System.Collections.Generic;
using System.Globalization;
using VPet.Plugin.GoldenBoost.Domain;
using VPet.Plugin.GoldenBoost.Repositories;
using VPet.Plugin.GoldenBoost.Services;
using VPet.Plugin.GoldenBoost.Tasks;
using VPet_Simulator.Unified.Interface;

namespace VPet.Plugin.GoldenBoost;

/// <summary>
/// Entry point loaded by both the Windows and the cross-platform VPet hosts.
/// The host only loads public classes that inherit <see cref="UnifiedPlugin"/> directly.
/// </summary>
public class GoldenBoostPlugin : UnifiedPlugin
{
    private readonly IClock clock = new SystemClock();
    private readonly ClaimGate gate = new();
    private SettingsRepository? settingsRepository;
    private ClaimLedgerRepository? ledgerRepository;
    private ClaimRewardTask? claimTask;
    private UpdateSettingsTask? settingsTask;
    private bool confirmationOpen;

    /// <remarks>Runs on a background thread before the save is loaded, so it only stores the host.</remarks>
    public GoldenBoostPlugin(IPetHost host) : base(host)
    {
    }

    public override string PluginName => RewardLimits.ModName;

    public override void LoadPlugin()
    {
        settingsRepository = new SettingsRepository(new LineKeyValueStore(
            () => Host.Setting(RewardLimits.SettingLineName),
            () => Host.Setting(RewardLimits.SettingLineName)));
        ledgerRepository = new ClaimLedgerRepository(new LineKeyValueStore(
            () => Host.SaveData.FindLine(RewardLimits.LedgerLineName),
            () => Host.SaveData.FindorAddLine(RewardLimits.LedgerLineName)));
        claimTask = new ClaimRewardTask(new UnifiedPetGateway(Host), settingsRepository, ledgerRepository, clock, gate);
        settingsTask = new UpdateSettingsTask(settingsRepository);

        string group = T(UiText.MenuGroup);
        Host.AddMenuButton(PetMenuType.Interact, group, T(UiText.MenuClaim), () => Claim(confirmed: false));
        Host.AddMenuButton(PetMenuType.Interact, group, T(UiText.MenuSettings), OpenSettings);
    }

    /// <summary>Shown as the "Settings" button for this mod in the game's MOD manager.</summary>
    public override void Setting() => OpenSettings();

    private void Claim(bool confirmed)
    {
        if (claimTask is null)
            return;
        TaskResult<ClaimOutcome> result = claimTask.Execute(new ClaimRequest(confirmed));
        if (result.Success && result.Data is not null)
            ShowClaimSuccess(result.Data);
        else if (result.Code == ErrorCode.ConfirmationRequired)
            AskForConfirmation();
        else
            ShowClaimFailure(result);
    }

    private void AskForConfirmation()
    {
        if (confirmationOpen)
            return;
        confirmationOpen = true;
        Host.ShowInputBox(T(UiText.ConfirmTitle), T(UiText.ConfirmPrompt), "", answer =>
        {
            confirmationOpen = false;
            if (string.Equals(answer?.Trim(), RewardLimits.ConfirmationWord, StringComparison.OrdinalIgnoreCase))
                Claim(confirmed: true);
            else
                Host.ShowMessage(T(UiText.ConfirmCancelled), T(UiText.Title));
        });
    }

    private void ShowClaimSuccess(ClaimOutcome outcome)
    {
        string exp = Amount(outcome.Plan.ExpGrant);
        string money = Amount(outcome.Plan.MoneyGrant);
        var lines = new List<string> { T(UiText.ClaimedAmounts, exp, money) };
        if (outcome.Applied.LevelAfter != outcome.Applied.LevelBefore)
            lines.Add(T(UiText.ClaimedLevel, outcome.Applied.LevelBefore, outcome.Applied.LevelAfter));
        if (outcome.Plan.ExpClamped)
            lines.Add(T(UiText.ExpClamped));
        if (outcome.Plan.MoneyClamped)
            lines.Add(T(UiText.MoneyClamped));
        if (!outcome.Saved && LoadSettingsOrDefault().SaveAfterClaim)
            lines.Add(T(UiText.SaveDeferred));

        Host.Pet.LabelDisplayShow(T(UiText.PetLabel, exp, money), 4000);
        Host.ShowMessage(string.Join("\n", lines), T(UiText.ClaimedTitle));
    }

    private void ShowClaimFailure<TData>(TaskResult<TData> result)
    {
        string message = result.Code switch
        {
            ErrorCode.CooldownActive => T(UiText.CooldownActive, Detail(result, "remaining_seconds")),
            ErrorCode.DailyLimitReached => T(UiText.DailyLimitReached, Detail(result, "daily_limit")),
            ErrorCode.ValidationFailed => T(UiText.SettingsInvalid, result.Message),
            ErrorCode.RewardLimitReached => T(UiText.RewardLimitReached),
            ErrorCode.InvalidPetState => T(UiText.InvalidPetState),
            ErrorCode.ClaimInProgress => T(UiText.ClaimInProgress),
            _ => T(UiText.Unexpected),
        };
        if (result.Code == ErrorCode.UnexpectedError)
            Host.Log(Detail(result, "exception"));
        Host.ShowMessage(message, T(UiText.Title));
    }

    private void OpenSettings()
    {
        if (settingsTask is null || ledgerRepository is null)
            return;

        bool readable = TryLoadSettings(out RewardSettings current);
        string currentText = SettingsCodec.Format(current);
        ClaimLedger ledger = ledgerRepository.Load(clock.Today);
        long claimsToday = ledger.Day == clock.Today ? ledger.DayClaims : 0;

        var prompt = new List<string>();
        if (!readable)
            prompt.Add(T(UiText.SettingsUnreadable));
        prompt.Add(T(UiText.SettingsIntro));
        prompt.Add(T(UiText.SettingsAmounts, Amount(RewardLimits.MaxExpPerClaim)));
        prompt.Add(T(UiText.SettingsLimits, Amount(RewardLimits.MaxCooldownSeconds)));
        prompt.Add(T(UiText.SettingsStatus, Amount(claimsToday), Amount(ledger.TotalClaims), Amount(ledger.TotalExp), Amount(ledger.TotalMoney)));

        Host.ShowInputBox(T(UiText.MenuSettings), string.Join("\n", prompt), currentText, edited =>
        {
            if (readable && string.Equals(edited?.Trim(), currentText.Trim(), StringComparison.Ordinal))
                return;
            TaskResult<RewardSettings> result = settingsTask.Execute(edited);
            Host.ShowMessage(result.Success ? T(UiText.SettingsSaved) : T(UiText.SettingsInvalid, result.Message), T(UiText.Title));
        }, allowMultiLine: true);
    }

    private bool TryLoadSettings(out RewardSettings settings)
    {
        try
        {
            settings = settingsRepository!.Load();
            return true;
        }
        catch (FormatException)
        {
            settings = RewardSettings.Default;
            return false;
        }
    }

    private RewardSettings LoadSettingsOrDefault() => TryLoadSettings(out RewardSettings settings) ? settings : RewardSettings.Default;

    private string T(string text) => Host.Translate(text);

    private string T(string text, params object[] args) => Host.Translate(text, args);

    private static string Amount(long value) => value.ToString("N0", CultureInfo.InvariantCulture);

    private static string Detail<TData>(TaskResult<TData> result, string key) =>
        result.ErrorDetails is not null && result.ErrorDetails.TryGetValue(key, out object? value) ? Convert.ToString(value, CultureInfo.InvariantCulture) ?? "" : "";
}
