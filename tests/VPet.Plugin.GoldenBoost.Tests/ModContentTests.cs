using LinePutScript;
using LinePutScript.Dictionary;
using VPet_Simulator.Unified.Services;
using Xunit;

namespace VPet.Plugin.GoldenBoost.Tests;

public class ModContentTests
{
    private static readonly DirectoryInfo ModDir = FindModDir();

    public static TheoryData<string> Cultures => new() { "en", "zh-Hans", "zh-Hant" };

    [Fact]
    public void InfoLps_IsReadByTheOfficialModReader()
    {
        ModMetadata? metadata = ModInfoReader.Parse(ModDir);

        Assert.NotNull(metadata);
        Assert.Empty(metadata.Warnings);
        Assert.Equal("GoldenBoost", metadata.Name);
        Assert.Equal(11085, metadata.GameVer);
        Assert.Contains("pet", metadata.ContentTags);
        Assert.Contains("lang", metadata.ContentTags);
        Assert.DoesNotContain("plugin", metadata.ContentTags);
        Assert.Contains(metadata.PreTranslations, t => t.Culture == "en");
    }

    [Fact]
    public void PetFile_AddsTraderWorkFromCopywritingAndLivestreaming()
    {
        var lps = new LpsDocument(File.ReadAllText(Path.Combine(ModDir.FullName, "pet", "vup.lps")));
        ILine pet = Assert.IsAssignableFrom<ILine>(lps.First());
        Assert.Equal("pet", pet.Name);
        Assert.Equal("vup", pet.Info);

        ILine work = Assert.Single(lps.FindAllLine("work"));
        Assert.Equal("Work", work.GetString("Type"));
        Assert.Equal("Trader", work.GetString("Name"));
        Assert.Equal(10000, work.GetDouble("MoneyBase"));
        Assert.Equal("worktwo", work.GetString("Graph"));
        Assert.Equal(10, work.GetInt("LevelLimit"));
        Assert.Equal(3.5, work.GetDouble("StrengthFood"));
        Assert.Equal(2.5, work.GetDouble("StrengthDrink"));
        Assert.Equal(1, work.GetDouble("Feeling"));
        Assert.Equal(60, work.GetInt("Time"));
        Assert.Equal(0.1, work.GetDouble("FinishBonus"));
        Assert.Equal("000000", work.GetString("BorderBrush"));
        Assert.Equal("413d39", work.GetString("Background"));
        Assert.Equal("322e2b", work.GetString("ButtonBackground"));
        Assert.Equal("FFFFFF", work.GetString("ButtonForeground"));
        Assert.Equal("ccbdad", work.GetString("Foreground"));
        Assert.Equal(113, work.GetDouble("Left"));
        Assert.Equal(315, work.GetDouble("Top"));
        Assert.Equal(280, work.GetDouble("Width"));
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void LangFile_TranslatesTrader(string culture)
    {
        var lps = new LPS_D(File.ReadAllText(Path.Combine(ModDir.FullName, "lang", culture + ".lps")));
        Assert.Contains(lps, line => line.Name == "Trader" && !string.IsNullOrWhiteSpace(line.Info));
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
