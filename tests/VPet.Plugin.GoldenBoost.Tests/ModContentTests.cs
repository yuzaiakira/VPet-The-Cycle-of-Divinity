using System.Reflection;
using LinePutScript.Dictionary;
using VPet_Simulator.Unified.Services;
using Xunit;

namespace VPet.Plugin.GoldenBoost.Tests;

public class ModContentTests
{
    private static readonly DirectoryInfo ModDir = FindModDir();

    public static TheoryData<string> Cultures => new() { "zh-Hans", "zh-Hant" };

    private static IEnumerable<string> UiStrings() =>
        typeof(UiText).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral)
            .Select(f => (string)f.GetRawConstantValue()!);

    [Fact]
    public void UiStrings_AreSafeLinePutScriptKeys()
    {
        foreach (string text in UiStrings())
            Assert.True(text.IndexOfAny(['|', '/', '#', ',', ':', '\n', '\r', '\t']) < 0, $"Unsafe translation key: {text}");
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void LangFile_TranslatesEveryUiString(string culture)
    {
        var lps = new LPS_D(File.ReadAllText(Path.Combine(ModDir.FullName, "lang", culture + ".lps")));
        var keys = lps.Select(line => line.Name).ToHashSet();

        foreach (string text in UiStrings())
            Assert.Contains(text, keys);
        Assert.All(lps, line => Assert.False(string.IsNullOrWhiteSpace(line.Info), line.Name));
    }

    [Fact]
    public void InfoLps_IsReadByTheOfficialModReader()
    {
        ModMetadata? metadata = ModInfoReader.Parse(ModDir);

        Assert.NotNull(metadata);
        Assert.Empty(metadata.Warnings);
        Assert.Equal(RewardLimits.ModName, metadata.Name);
        Assert.Equal(new GoldenBoostPlugin(null!).PluginName, metadata.Name);
        Assert.Equal(11085, metadata.GameVer);
        Assert.Contains(metadata.PreTranslations, t => t.Culture == "en");
    }

    private static DirectoryInfo FindModDir()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            string candidate = Path.Combine(dir.FullName, "mod", "info.lps");
            if (File.Exists(candidate))
                return new DirectoryInfo(Path.Combine(dir.FullName, "mod"));
        }
        throw new DirectoryNotFoundException("mod/info.lps not found above the test output directory.");
    }
}
