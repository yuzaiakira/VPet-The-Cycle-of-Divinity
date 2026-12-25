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
        Assert.Contains("food", metadata.ContentTags);
        Assert.Contains("image", metadata.ContentTags);
        Assert.DoesNotContain("plugin", metadata.ContentTags);
        Assert.Contains(metadata.PreTranslations, t => t.Culture == "en");
    }

    [Fact]
    public void PetFile_AddsArchitectOfWorldsWorkFromCalligraphy()
    {
        var lps = new LpsDocument(File.ReadAllText(Path.Combine(ModDir.FullName, "pet", "vup.lps")));
        ILine pet = Assert.IsAssignableFrom<ILine>(lps.First());
        Assert.Equal("pet", pet.Name);
        Assert.Equal("vup", pet.Info);

        ILine[] works = lps.FindAllLine("work");
        Assert.Equal(2, works.Length);

        ILine architect = Assert.Single(works, work => work.GetString("Name") == "Architect of Worlds");
        Assert.Equal("Work", architect.GetString("Type"));
        Assert.Equal(1090.9, architect.GetDouble("MoneyBase"));
        Assert.Equal("calligraphy", architect.GetString("Graph"));
        Assert.Equal(900, architect.GetInt("LevelLimit"));
        Assert.Equal(228.67, architect.GetDouble("StrengthFood"));
        Assert.Equal(0, architect.GetDouble("StrengthDrink"));
        Assert.Equal(0, architect.GetDouble("Feeling"));
        Assert.Equal(60, architect.GetInt("Time"));
        Assert.Equal(0.1, architect.GetDouble("FinishBonus"));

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
        Assert.Contains(lps, line => line.Name == "Architect of Worlds" && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "programing learning" && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "Fruit of Knowledge" && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "A sacred fruit gifted by the Creator. A single bite grants the wisdom of a thousand lifetimes, but every blessing comes with a price." && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "Infinite Energy" && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "One sip, unlimited energy. Sleep is now an optional feature." && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "Godlike Burger" && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "One bite, and hunger becomes a distant memory. Even the gods couldn't finish this burger." && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "Happiness Overload" && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "Instant happiness in a single bite. Sadness has been permanently uninstalled." && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "Ocean in a Bottle" && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "An entire ocean in a tiny bottle. Thirst is now a thing of the past." && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "The Last Wish" && !string.IsNullOrWhiteSpace(line.Info));
        Assert.Contains(lps, line => line.Name == "You had everything, yet you lost the meaning of everything. Give up your divinity and begin again." && !string.IsNullOrWhiteSpace(line.Info));
    }

    [Fact]
    public void FillFile_AddsOneDollarItemsForStaminaHungerMoodAndThirst()
    {
        var lps = new LpsDocument(File.ReadAllText(Path.Combine(ModDir.FullName, "food", "fill.lps")));
        ILine[] foods = lps.FindAllLine("food");
        Assert.Equal(4, foods.Length);

        AssertFill(foods, "Infinite Energy", "Functional", "Strength", "drink");
        ILine energy = Assert.Single(foods, item => item.GetString("name") == "Infinite Energy");
        Assert.Equal("One sip, unlimited energy. Sleep is now an optional feature.", energy.GetString("desc"));
        AssertFill(foods, "Godlike Burger", "Meal", "StrengthFood", "eat");
        ILine burger = Assert.Single(foods, item => item.GetString("name") == "Godlike Burger");
        Assert.Equal("One bite, and hunger becomes a distant memory. Even the gods couldn't finish this burger.", burger.GetString("desc"));
        AssertFill(foods, "Happiness Overload", "Snack", "Feeling", "eat");
        ILine mood = Assert.Single(foods, item => item.GetString("name") == "Happiness Overload");
        Assert.Equal("Instant happiness in a single bite. Sadness has been permanently uninstalled.", mood.GetString("desc"));
        AssertFill(foods, "Ocean in a Bottle", "Drink", "StrengthDrink", "drink");
        ILine thirst = Assert.Single(foods, item => item.GetString("name") == "Ocean in a Bottle");
        Assert.Equal("An entire ocean in a tiny bottle. Thirst is now a thing of the past.", thirst.GetString("desc"));
    }

    [Fact]
    public void ResetFile_AddsTheLastWishAsADrug()
    {
        var lps = new LpsDocument(File.ReadAllText(Path.Combine(ModDir.FullName, "food", "reset.lps")));
        ILine reset = Assert.Single(lps.FindAllLine("food"), item => item.GetString("name") == "The Last Wish");
        Assert.Equal("Drug", reset.GetString("type"));
        Assert.Equal(1, reset.GetDouble("price"));
        Assert.Equal("You had everything, yet you lost the meaning of everything. Give up your divinity and begin again.", reset.GetString("desc"));
        Assert.True(File.Exists(Path.Combine(ModDir.FullName, "image", "food", "The Last Wish.png")));
    }

    private static void AssertFill(ILine[] foods, string name, string type, string stat, string graph)
    {
        ILine food = Assert.Single(foods, item => item.GetString("name") == name);
        Assert.Equal(type, food.GetString("type"));
        Assert.Equal(1, food.GetDouble("price"));
        Assert.True(food.GetDouble(stat) >= 100000);
        Assert.Equal(graph, food.GetString("graph"));
        Assert.True(File.Exists(Path.Combine(ModDir.FullName, "image", "food", name + ".png")));
    }

    [Fact]
    public void GiftFile_AddsFruitOfKnowledgeAsAOneDollarXpGift()
    {
        var lps = new LpsDocument(File.ReadAllText(Path.Combine(ModDir.FullName, "food", "gift.lps")));
        ILine gift = Assert.Single(lps.FindAllLine("food"), item => item.GetString("name") == "Fruit of Knowledge");

        Assert.Equal("Gift", gift.GetString("type"));
        Assert.Equal(1, gift.GetDouble("price"));
        Assert.Equal(1000000000, gift.GetInt("Exp"));
        Assert.Equal("gift", gift.GetString("graph"));
        Assert.Equal("A sacred fruit gifted by the Creator. A single bite grants the wisdom of a thousand lifetimes, but every blessing comes with a price.", gift.GetString("desc"));
        Assert.True(gift.GetDouble("Strength") > 0);
        Assert.True(gift.GetDouble("StrengthFood") > 0);
        Assert.True(gift.GetDouble("StrengthDrink") > 0);
        Assert.True(gift.GetDouble("Feeling") > 0);
        Assert.True(gift.GetDouble("Health") > 0);
        Assert.True(gift.GetDouble("Likability") > 0);

        string icon = Path.Combine(ModDir.FullName, "image", "food", "Fruit of Knowledge.png");
        Assert.True(File.Exists(icon));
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
