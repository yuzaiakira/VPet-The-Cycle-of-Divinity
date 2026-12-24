using LinePutScript;
using VPet_Simulator.Unified.Interface;
using Xunit;

namespace VPet.Plugin.GoldenBoost.Tests;

/// <summary>Drives the real plugin entry point through a scripted host, the way the game's UI would.</summary>
public class PluginHostTests
{
    private readonly ScriptedHost host = new();
    private readonly GoldenBoostPlugin plugin;

    public PluginHostTests()
    {
        plugin = new GoldenBoostPlugin(host);
        plugin.LoadPlugin();
    }

    [Fact]
    public void LoadPlugin_AddsClaimAndSettingsToInteractMenu()
    {
        Assert.Equal(
            [(PetMenuType.Interact, UiText.MenuGroup, UiText.MenuClaim), (PetMenuType.Interact, UiText.MenuGroup, UiText.MenuSettings)],
            host.Menu.Select(m => (m.Menu, m.Group, m.Name)));
    }

    [Fact]
    public void Claim_AsksForConfirmation_AndCancelChangesNothing()
    {
        host.NextInput = "";
        host.Click(UiText.MenuClaim);

        Assert.Equal(UiText.ConfirmTitle, host.InputBoxes.Single().Title);
        Assert.True(host.HashCheck);
        Assert.Equal(0, host.PetSave.Money);
        Assert.Equal(UiText.ConfirmCancelled, host.Messages.Last());
        Assert.Null(host.SaveData.FindLine(RewardLimits.LedgerLineName));
    }

    [Fact]
    public void Claim_WithConfirm_GrantsRewardAndPersistsLedgerInSave()
    {
        host.NextInput = "confirm";
        host.Click(UiText.MenuClaim);

        Assert.False(host.HashCheck);
        Assert.Equal(RewardLimits.DefaultMoneyPerClaim, host.PetSave.Money);
        Assert.True(host.PetSave.Level > 1);
        Assert.Equal(1, host.SaveGameCalls);
        Assert.StartsWith("Received 1,000,000 XP and 1,000,000 money.", host.Messages.Last());
        Assert.Equal("1", host.SaveData.FindLine(RewardLimits.LedgerLineName)!.GetString(LedgerKey.TotalClaims));
        Assert.NotEmpty(host.Labels);
    }

    [Fact]
    public void RapidSecondClaim_IsBlockedByCooldown_WithoutSecondDialog()
    {
        host.NextInput = "CONFIRM";
        host.Click(UiText.MenuClaim);
        host.Click(UiText.MenuClaim);

        Assert.Single(host.InputBoxes);
        Assert.Equal(RewardLimits.DefaultMoneyPerClaim, host.PetSave.Money);
        Assert.Contains("cooling down", host.Messages.Last());
    }

    [Fact]
    public void SettingsDialog_SavesValidValues_ToSettingLine()
    {
        host.NextInput = "xp = 5k\nmoney = 2m\ncooldown_seconds = 0\ndaily_limit = 2\nsave_after_claim = false";
        plugin.Setting();

        ILine line = host.Settings.FindLine(RewardLimits.SettingLineName)!;
        Assert.Equal("5000", line.GetString(SettingKey.Exp));
        Assert.Equal("2000000", line.GetString(SettingKey.Money));
        Assert.Equal(UiText.SettingsSaved, host.Messages.Last());

        host.HashCheck = false;
        host.Click(UiText.MenuClaim);
        Assert.Equal(2_000_000, host.PetSave.Money);
        Assert.Equal(0, host.SaveGameCalls);
    }

    [Fact]
    public void SettingsDialog_RejectsInvalidValues_AndKeepsPreviousOnes()
    {
        host.NextInput = "xp = 99t";
        host.Click(UiText.MenuSettings);

        Assert.StartsWith("Golden Boost settings are invalid.", host.Messages.Last());
        Assert.Null(host.Settings.FindLine(RewardLimits.SettingLineName)?.GetString(SettingKey.Exp));
    }

    [Fact]
    public void SettingsDialog_ClosedWithoutEdits_WritesNothing()
    {
        host.NextInput = null;
        host.Click(UiText.MenuSettings);

        Assert.Empty(host.Messages);
        Assert.True(host.Settings.FindLine(RewardLimits.SettingLineName) is null or { Count: 0 });
    }

    private sealed class ScriptedSave : IPetSave
    {
        public NativeSave Native { get; } = new();
        public string Name { get; set; } = "Pet";
        public string HostName { get; set; } = "Owner";
        public double Money { get => Native.Money; set => Native.Money = value; }
        public double Exp { get => Native.Exp; set => Native.Exp = value; }
        public double ExpBonus => 1;
        public int Level => Native.Level;
        public double Strength { get; set; }
        public double StrengthMax => 100;
        public double StoreStrength { get; set; }
        public double ChangeStrength { get; set; }
        public double StrengthFood { get; set; }
        public double StoreStrengthFood { get; set; }
        public double ChangeStrengthFood { get; set; }
        public double StrengthDrink { get; set; }
        public double StoreStrengthDrink { get; set; }
        public double ChangeStrengthDrink { get; set; }
        public double Feeling { get; set; }
        public double FeelingMax => 100;
        public double ChangeFeeling { get; set; }
        public double Health { get; set; }
        public double Likability { get; set; }
        public double LikabilityMax => Native.LikabilityMax;
        public PetModeType Mode { get; set; }
        public int LevelUpNeed() => Native.LevelUpNeed();
        public void StrengthChange(double value) { }
        public void StrengthChangeFood(double value) { }
        public void StrengthChangeDrink(double value) { }
        public void FeelingChange(double value) { }
        public void CleanChange() { }
        public void StoreTake() { }
        public PetModeType CalMode() => Mode;
    }

    private sealed class ScriptedView(List<string> labels) : IPetView
    {
        public PetWorkingState State { get; set; }
        public IWorkInfo? NowWork => null;
        public DateTime LastInteractionTime { get; set; }
        public double VoiceVolume { get; set; }
        public bool PlayingVoice => false;
        public event Action? TouchHead { add { } remove { } }
        public event Action? TouchBody { add { } remove { } }
        public event Action<string>? OnSay { add { } remove { } }
        public event Action<IWorkInfo>? WorkStart { add { } remove { } }
        public event Action<IWorkInfo, double, double>? WorkEnd { add { } remove { } }
        public event Action? Tick { add { } remove { } }
        public void Display(string name, PetAnimatType animat, Action? endAction = null) { }
        public void Display(PetGraphType type, PetAnimatType animat, Action? endAction = null) { }
        public void DisplayToNomal() { }
        public void DisplayFoodAnimation(string graphName, string imagePath) { }
        public void Say(string text, string? graphName = null, bool force = false, string? desc = null) { }
        public void SayRnd(string text, bool force = false, string? desc = null) { }
        public void LabelDisplayShow(string text, int time = 2000) => labels.Add(text);
        public void PlayVoice(string path) { }
    }

    private sealed class ScriptedHost : IPetHost
    {
        public ScriptedHost() => Pet = new ScriptedView(Labels);

        public ScriptedSave PetSave { get; } = new();
        public LPS SaveData { get; } = new();
        public LPS Settings { get; } = new();
        public List<(PetMenuType Menu, string Group, string Name, Action Click)> Menu { get; } = [];
        public List<(string Title, string Text, string Default)> InputBoxes { get; } = [];
        public List<string> Messages { get; } = [];
        public List<string> Labels { get; } = [];
        public string? NextInput { get; set; }
        public int SaveGameCalls { get; private set; }
        public bool HashCheck { get; set; } = true;

        public void Click(string name) => Menu.Single(m => m.Name == name).Click();

        public string HostName => "Test";
        public int HostVersion => 11085;
        public bool IsSteamUser => false;
        public bool IsUIThread => true;
        public IPluginInfo Info => throw new NotSupportedException();
        public IEnumerable<IPluginInfo> Mods => [];
        public IEnumerable<IPluginInfo> OnMods => [];
        public IReadOnlyList<string> ModPaths => [];
        public string DataDirectory => Path.GetTempPath();
        public string PrefixSave => "";
        ILPS IPetHost.SaveData => SaveData;
        public IPetSave Save => PetSave;
        public IPetStatistics Statistics => throw new NotSupportedException();
        public IDictionary<string, object> DynamicResources { get; } = new Dictionary<string, object>();
        public IReadOnlyList<IFoodInfo> Foods => [];
        public IReadOnlyList<IPhotoInfo> Photos => [];
        public IItemRegistry Items => throw new NotSupportedException();
        public IPetView Pet { get; }
        public event Action<IMPHost>? MutiPlayerHandle { add { } remove { } }
        public event Action? NewDay { add { } remove { } }
        public void RunOnUI(Action action) => action();
        public T RunOnUI<T>(Func<T> func) => func();
        public string Translate(string text) => text;
        public string Translate(string text, params object[] args) => string.Format(text, args);
        public void Log(string message) { }
        public void ShowMessage(string text, string title = "") => Messages.Add(text);

        public void ShowInputBox(string title, string text, string defaultText, Action<string> end, bool allowMultiLine = false)
        {
            InputBoxes.Add((title, text, defaultText));
            end(NextInput ?? defaultText);
        }

        public T? GetService<T>() where T : class => null;
        public string GetModStorage(string modName) => Path.GetTempPath();
        public ILine Setting(string lineName) => Settings.FindorAddLine(lineName);
        public void HashCheckOff() => HashCheck = false;
        public void SaveGame() => SaveGameCalls++;
        public IReadOnlyList<ITextInfo> Texts(PetTextKind kind) => [];
        public void AddText(PetTextKind kind, ILine line) { }
        public ITextInfo? GetClickText() => null;
        public string? FindImagePath(string name, string? superior = null) => null;
        public string? FindFilePath(string name) => null;
        public void AddMenuButton(PetMenuType menu, string displayName, Action click) => Menu.Add((menu, "", displayName, click));
        public void AddMenuButton(PetMenuType menu, string groupName, string displayName, Action click) => Menu.Add((menu, groupName, displayName, click));
        public void RegisterClosable(IDisposable closable) { }
        public void RegisterVoicePlayer(IVoicePlayer player) { }
        public void SetZoomLevel(double level) { }
        public void Close() { }
        public void Restart() { }
    }
}
