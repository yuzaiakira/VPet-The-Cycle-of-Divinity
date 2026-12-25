using LinePutScript;
using LinePutScript.Dictionary;
using VPet_Simulator.Unified.Services;

// Checks a packaged data mod the same way the VPet host loads it.
// Usage: PackageVerifier <mod-folder> [--game-version <int>]

if (args.Length < 1)
{
    Console.Error.WriteLine("usage: PackageVerifier <mod-folder> [--game-version <int>]");
    return 2;
}

var modDir = new DirectoryInfo(args[0]);
int? gameVersion = int.TryParse(Option("--game-version"), out int v) ? v : null;
var failures = new List<string>();

void Check(bool ok, string description)
{
    Console.WriteLine($"  [{(ok ? "ok" : "FAIL")}] {description}");
    if (!ok)
        failures.Add(description);
}

string? Option(string name)
{
    int index = Array.IndexOf(args, name);
    return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
}

Console.WriteLine($"Verifying {modDir.FullName}");

ModMetadata? metadata = ModInfoReader.Parse(modDir);
Check(metadata is not null, "info.lps exists and is readable by ModInfoReader");
if (metadata is null)
    return 1;
Check(metadata.Warnings.Count == 0, "info.lps parses without warnings " + string.Join("; ", metadata.Warnings));
Check(metadata.Name == "The Cycle of Divinity", $"vupmod name is The Cycle of Divinity ({metadata.Name})");
Check(File.ReadAllText(Path.Combine(modDir.FullName, "info.lps")).Contains("vupmod#The Cycle of Divinity"), "displayed mod name is The Cycle of Divinity");
Check(metadata.GameVer > 0, $"gamever is set ({metadata.GameVer})");
if (gameVersion is int installed)
    Check(metadata.GameVer / 1000 == installed / 1000 && metadata.GameVer <= installed, $"gamever {metadata.GameVer} matches installed game {installed}");
Check(metadata.ContentTags.SetEquals(["food", "image", "lang", "pet", "plugin", "text"]), "content folders are food/, image/, lang/, pet/, plugin/, and text/ (" + string.Join(",", metadata.ContentTags) + ")");
var pluginDll = Path.Combine(modDir.FullName, "plugin", "VPet.Plugin.GoldenBoost.dll");
Check(File.Exists(pluginDll), "plugin/VPet.Plugin.GoldenBoost.dll exists");
if (File.Exists(pluginDll))
    Check(PluginClassifier.Classify(pluginDll) == PluginKind.Unified, "plugin is a cross-platform Unified DLL");

var icon = new FileInfo(Path.Combine(modDir.FullName, "icon.png"));
Check(icon.Exists && icon.Length <= 512 * 1024, $"icon.png exists and is at most 500 KB ({(icon.Exists ? icon.Length : 0)} bytes)");

foreach (FileInfo lang in new DirectoryInfo(Path.Combine(modDir.FullName, "lang")).EnumerateFiles("*.lps"))
{
    var lps = new LPS_D(File.ReadAllText(lang.FullName));
    Check(lps.Any(line => line.Name == "Architect of Worlds" && !string.IsNullOrWhiteSpace(line.Info)), $"lang/{lang.Name} translates Architect of Worlds");
    Check(lps.Any(line => line.Name == "Fruit of Knowledge" && !string.IsNullOrWhiteSpace(line.Info)), $"lang/{lang.Name} translates Fruit of Knowledge");
    Check(lps.Any(line => line.Name == "A sacred fruit gifted by the Creator. A single bite grants the wisdom of a thousand lifetimes, but every blessing comes with a price." && !string.IsNullOrWhiteSpace(line.Info)), $"lang/{lang.Name} translates the gift description");
    foreach (string key in new[] { "Infinite Energy", "Godlike Burger", "Happiness Overload", "Ocean in a Bottle", "The Last Wish", "One sip, unlimited energy. Sleep is now an optional feature.", "One bite, and hunger becomes a distant memory. Even the gods couldn't finish this burger.", "Instant happiness in a single bite. Sadness has been permanently uninstalled.", "An entire ocean in a tiny bottle. Thirst is now a thing of the past.", "You had everything, yet you lost the meaning of everything. Give up your divinity and begin again." })
        Check(lps.Any(line => line.Name == key && !string.IsNullOrWhiteSpace(line.Info)), $"lang/{lang.Name} translates {key}");
}

var foodFile = new FileInfo(Path.Combine(modDir.FullName, "food", "gift.lps"));
Check(foodFile.Exists, "food/gift.lps exists");
if (foodFile.Exists)
{
    var foods = new LpsDocument(File.ReadAllText(foodFile.FullName));
    ILine? gift = foods.FindAllLine("food").FirstOrDefault(item => item.GetString("name") == "Fruit of Knowledge");
    Check(gift is not null, "gift Fruit of Knowledge exists");
    if (gift is not null)
    {
        Check(string.Equals(gift.GetString("type"), "Gift", StringComparison.OrdinalIgnoreCase), "Fruit of Knowledge is a Gift");
        Check(gift.GetDouble("price") == 1, $"Fruit of Knowledge price is 1 ({gift.GetDouble("price")})");
        Check(gift.GetInt("Exp") == 1000000000, $"Fruit of Knowledge Exp is 1000000000 ({gift.GetInt("Exp")})");
        Check(gift.GetString("desc") == "A sacred fruit gifted by the Creator. A single bite grants the wisdom of a thousand lifetimes, but every blessing comes with a price.", "gift description matches the requested text");
        Check(string.Equals(gift.GetString("graph"), "gift", StringComparison.OrdinalIgnoreCase), "gift animation graph is gift");
        Check(gift.GetDouble("Strength") > 0 && gift.GetDouble("StrengthFood") > 0 && gift.GetDouble("StrengthDrink") > 0 && gift.GetDouble("Feeling") > 0 && gift.GetDouble("Health") > 0 && gift.GetDouble("Likability") > 0,
            "gift adds positive strength, hunger, thirst, mood, health, and likability");
    }
}

var giftIcon = new FileInfo(Path.Combine(modDir.FullName, "image", "food", "Fruit of Knowledge.png"));
Check(giftIcon.Exists, "gift icon image/food/Fruit of Knowledge.png exists");
if (giftIcon.Exists)
{
    Check(giftIcon.Length > 0 && giftIcon.Length <= 512 * 1024, $"gift icon is present and at most 500 KB ({giftIcon.Length} bytes)");
}

var fillFile = new FileInfo(Path.Combine(modDir.FullName, "food", "fill.lps"));
Check(fillFile.Exists, "food/fill.lps exists");
if (fillFile.Exists)
{
    var fills = new LpsDocument(File.ReadAllText(fillFile.FullName)).FindAllLine("food");
    Check(fills.Length == 4, $"fill file adds 4 refill items ({fills.Length})");
    (string Name, string Type, string Stat, string Graph)[] expected =
    [
        ("Infinite Energy", "Functional", "Strength", "drink"),
        ("Godlike Burger", "Meal", "StrengthFood", "eat"),
        ("Happiness Overload", "Snack", "Feeling", "eat"),
        ("Ocean in a Bottle", "Drink", "StrengthDrink", "drink"),
    ];
    foreach (var item in expected)
    {
        ILine? food = fills.FirstOrDefault(line => line.GetString("name") == item.Name);
        Check(food is not null, $"{item.Name} exists");
        if (food is null)
            continue;
        Check(string.Equals(food.GetString("type"), item.Type, StringComparison.OrdinalIgnoreCase), $"{item.Name} type is {item.Type}");
        Check(food.GetDouble("price") == 1, $"{item.Name} price is 1 ({food.GetDouble("price")})");
        Check(food.GetDouble(item.Stat) >= 100000, $"{item.Name} {item.Stat} fills the bar ({food.GetDouble(item.Stat)})");
        Check(string.Equals(food.GetString("graph"), item.Graph, StringComparison.OrdinalIgnoreCase), $"{item.Name} graph is {item.Graph}");
        var fillIcon = new FileInfo(Path.Combine(modDir.FullName, "image", "food", item.Name + ".png"));
        Check(fillIcon.Exists && fillIcon.Length > 0 && fillIcon.Length <= 512 * 1024, $"{item.Name} icon exists and is at most 500 KB");
    }
}

var resetFile = new FileInfo(Path.Combine(modDir.FullName, "food", "reset.lps"));
Check(resetFile.Exists, "food/reset.lps exists");
if (resetFile.Exists)
{
    ILine? reset = new LpsDocument(File.ReadAllText(resetFile.FullName)).FindAllLine("food").FirstOrDefault(item => item.GetString("name") == "The Last Wish");
    Check(reset is not null, "The Last Wish exists");
    if (reset is not null)
    {
        Check(string.Equals(reset.GetString("type"), "Drug", StringComparison.OrdinalIgnoreCase), "The Last Wish is a Drug so auto-buy will not use it");
        Check(reset.GetDouble("price") == 10000000, $"The Last Wish price is 10000000 ({reset.GetDouble("price")})");
        Check(reset.GetString("desc") == "You had everything, yet you lost the meaning of everything. Give up your divinity and begin again.", "The Last Wish description is set");
    }
}
var resetIcon = new FileInfo(Path.Combine(modDir.FullName, "image", "food", "The Last Wish.png"));
Check(resetIcon.Exists && resetIcon.Length > 0, "The Last Wish icon exists");

var textDir = new DirectoryInfo(Path.Combine(modDir.FullName, "text"));
Check(textDir.Exists, "text/ dialogue folder exists");
if (textDir.Exists)
{
    string clickPath = Path.Combine(textDir.FullName, "click.lps");
    string lowPath = Path.Combine(textDir.FullName, "low.lps");
    string selectPath = Path.Combine(textDir.FullName, "select.lps");
    Check(File.Exists(clickPath) && File.Exists(lowPath) && File.Exists(selectPath), "text/click.lps, low.lps, and select.lps exist");
    if (File.Exists(clickPath))
    {
        var click = new LpsDocument(File.ReadAllText(clickPath));
        Check(click.FindAllLine("clicktext").Length > 0, "click.lps contains clicktext lines");
        Check(click.FindAllLine("clicktext").All(line => (line.GetString("tag") ?? "").Contains("vup")), "clicktext lines target the default pet");
        Check(click.FindAllLine("clicktext").All(line => line.Find("Exp") is null && line.Find("Money") is null && line.Find("Likability") is null), "clicktext lines have no numeric effects");
    }
    if (File.Exists(selectPath))
    {
        var select = new LpsDocument(File.ReadAllText(selectPath));
        Check(select.FindAllLine("SelectText").Length == 17, $"select.lps contains 17 questions ({select.FindAllLine("SelectText").Length})");
    }
}

var petFile = new FileInfo(Path.Combine(modDir.FullName, "pet", "vup.lps"));
Check(petFile.Exists, "pet/vup.lps exists");
if (petFile.Exists)
{
    var pet = new LpsDocument(File.ReadAllText(petFile.FullName));
    ILine? header = pet.First();
    Check(header is not null && header.Name.Equals("pet", StringComparison.OrdinalIgnoreCase) && header.Info == "vup", "pet file targets the default vup pet");
    ILine[] works = pet.FindAllLine("work");
    Check(works.Length == 1, $"pet file adds Architect of Worlds ({works.Length})");
    ILine? architect = works.FirstOrDefault(work => work.GetString("Name") == "Architect of Worlds");
    Check(architect is not null, "Architect of Worlds work exists");
    Check(works.All(work => work.GetString("Name") != "programing learning"), "programing learning is not added");
    if (architect is not null)
    {
        Check(architect.GetString("Type") == "Work", "Architect of Worlds is a Work");
        Check(architect.GetInt("LevelLimit") == 900, $"Architect of Worlds LevelLimit is 900 ({architect.GetInt("LevelLimit")})");
        Check(string.Equals(architect.GetString("Graph"), "calligraphy", StringComparison.OrdinalIgnoreCase), "Architect of Worlds animation graph is calligraphy (Learn Calligraphy)");
        Check(architect.GetDouble("MoneyBase") == 1090.9, $"Architect of Worlds MoneyBase is the level-900 cap 1090.9 ({architect.GetDouble("MoneyBase")})");
        Check(architect.GetDouble("StrengthFood") == 228.67 && architect.GetDouble("StrengthDrink") == 0 && architect.GetDouble("Feeling") == 0 && architect.GetInt("Time") == 60 && architect.GetDouble("FinishBonus") == 0.1,
            "Architect of Worlds costs keep the level-900 MoneyBase at the legal cap");
    }
}

Console.WriteLine(failures.Count == 0 ? "Package verification passed." : $"Package verification failed ({failures.Count} problem(s)).");
return failures.Count == 0 ? 0 : 1;
