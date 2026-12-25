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
Check(metadata.Name == "GoldenBoost", $"vupmod name is GoldenBoost ({metadata.Name})");
Check(metadata.GameVer > 0, $"gamever is set ({metadata.GameVer})");
if (gameVersion is int installed)
    Check(metadata.GameVer / 1000 == installed / 1000 && metadata.GameVer <= installed, $"gamever {metadata.GameVer} matches installed game {installed}");
Check(metadata.ContentTags.SetEquals(["pet", "lang"]), "content folders are exactly pet/ and lang/ (" + string.Join(",", metadata.ContentTags) + ")");
Check(!Directory.Exists(Path.Combine(modDir.FullName, "plugin")), "mod ships no code plugin");

var icon = new FileInfo(Path.Combine(modDir.FullName, "icon.png"));
Check(icon.Exists && icon.Length <= 512 * 1024, $"icon.png exists and is at most 500 KB ({(icon.Exists ? icon.Length : 0)} bytes)");

foreach (FileInfo lang in new DirectoryInfo(Path.Combine(modDir.FullName, "lang")).EnumerateFiles("*.lps"))
{
    var lps = new LPS_D(File.ReadAllText(lang.FullName));
    Check(lps.Any(line => line.Name == "Trader" && !string.IsNullOrWhiteSpace(line.Info)), $"lang/{lang.Name} translates Trader");
    Check(lps.Any(line => line.Name == "programing learning" && !string.IsNullOrWhiteSpace(line.Info)), $"lang/{lang.Name} translates programing learning");
}

var petFile = new FileInfo(Path.Combine(modDir.FullName, "pet", "vup.lps"));
Check(petFile.Exists, "pet/vup.lps exists");
if (petFile.Exists)
{
    var pet = new LpsDocument(File.ReadAllText(petFile.FullName));
    ILine? header = pet.First();
    Check(header is not null && header.Name.Equals("pet", StringComparison.OrdinalIgnoreCase) && header.Info == "vup", "pet file targets the default vup pet");
    ILine[] works = pet.FindAllLine("work");
    Check(works.Length == 2, $"pet file adds Trader and programing learning ({works.Length})");
    ILine? trader = works.FirstOrDefault(work => work.GetString("Name") == "Trader");
    ILine? learning = works.FirstOrDefault(work => work.GetString("Name") == "programing learning");
    Check(trader is not null, "Trader work exists");
    Check(learning is not null, "programing learning study exists");
    if (trader is not null)
    {
        Check(trader.GetString("Type") == "Work", "Trader is a Work");
        Check(trader.GetInt("LevelLimit") >= 10, $"Trader LevelLimit is at least 10 ({trader.GetInt("LevelLimit")})");
        Check(string.Equals(trader.GetString("Graph"), "worktwo", StringComparison.OrdinalIgnoreCase), "Trader animation graph is worktwo (Livestreaming)");
        Check(trader.GetDouble("MoneyBase") == 22.9, $"Trader MoneyBase is the level-10 cap 22.9 ({trader.GetDouble("MoneyBase")})");
        Check(trader.GetDouble("StrengthFood") == 10.46 && trader.GetDouble("StrengthDrink") == 0 && trader.GetDouble("Feeling") == 0 && trader.GetInt("Time") == 60 && trader.GetDouble("FinishBonus") == 0.1,
            "Trader costs keep the level-10 MoneyBase at the legal cap");
    }
    if (learning is not null)
    {
        Check(learning.GetString("Type") == "Study", "programing learning is a Study");
        Check(learning.GetInt("LevelLimit") >= 10, $"programing learning LevelLimit is at least 10 ({learning.GetInt("LevelLimit")})");
        Check(string.Equals(learning.GetString("Graph"), "removeobject", StringComparison.OrdinalIgnoreCase), "programing learning uses the Bug fixing animation");
        Check(learning.GetDouble("MoneyBase") == 252, $"programing learning MoneyBase is the level-10 Study cap 252 ({learning.GetDouble("MoneyBase")})");
        Check(learning.GetDouble("StrengthFood") == 10.9 && learning.GetDouble("StrengthDrink") == 0 && learning.GetDouble("Feeling") == 0 && learning.GetInt("Time") == 60 && learning.GetDouble("FinishBonus") == 0,
            "programing learning costs keep the level-10 Study XP at the legal cap");
    }
}

Console.WriteLine(failures.Count == 0 ? "Package verification passed." : $"Package verification failed ({failures.Count} problem(s)).");
return failures.Count == 0 ? 0 : 1;
