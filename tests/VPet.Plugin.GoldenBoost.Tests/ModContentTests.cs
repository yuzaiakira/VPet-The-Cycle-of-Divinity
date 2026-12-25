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

        ILine[] works = lps.FindAllLine("work");
        Assert.Equal(2, works.Length);

        ILine trader = Assert.Single(works, work => work.GetString("Name") == "Trader");
        Assert.Equal("Work", trader.GetString("Type"));
        Assert.Equal(22.9, trader.GetDouble("MoneyBase"));
        Assert.Equal("worktwo", trader.GetString("Graph"));
        Assert.Equal(10, trader.GetInt("LevelLimit"));
        Assert.Equal(10.46, trader.GetDouble("StrengthFood"));
        Assert.Equal(0, trader.GetDouble("StrengthDrink"));
        Assert.Equal(0, trader.GetDouble("Feeling"));
        Assert.Equal(60, trader.GetInt("Time"));
        Assert.Equal(0.1, trader.GetDouble("FinishBonus"));

        ILine learning = Assert.Single(works, work => work.GetString("Name") == "programing learning");
        Assert.Equal("Study", learning.GetString("Type"));
        Assert.Equal(252, learning.GetDouble("MoneyBase"));
        Assert.Equal("removeobject", learning.GetString("Graph"));
        Assert.Equal(10, learning.GetInt("LevelLimit"));
        Assert.Equal(10.9, learning.GetDouble("StrengthFood"));
        Assert.Equal(0, learning.GetDouble("StrengthDrink"));
        Assert.Equal(0, learning.GetDouble("Feeling"));
        Assert.Equal(60, learning.GetInt("Time"));
        Assert.Equal(0, learning.GetDouble("FinishBonus"));
        Assert.Equal("000000", learning.GetString("BorderBrush"));
        Assert.Equal("413d39", learning.GetString("Background"));
        Assert.Equal("322e2b", learning.GetString("ButtonBackground"));
        Assert.Equal("FFFFFF", learning.GetString("ButtonForeground"));
        Assert.Equal("ccbdad", learning.GetString("Foreground"));
        Assert.Equal(113, learning.GetDouble("Left"));
        Assert.Equal(315, learning.GetDouble("Top"));
        Assert.Equal(280, learning.GetDouble("Width"));
    }

    [Theory]
    [MemberData(nameof(Cultures))]
    public void LangFile_TranslatesAddedJobs(string culture)
    {
        var lps = new LPS_D(File.ReadAllText(Path.Combine(ModDir.FullName, "lang", culture + ".lps")));
        Assert.Contains(lps, line => line.Name == "Trader" && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "programing learning" && !string.IsNullOrWhiteSpace(line.Info));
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
