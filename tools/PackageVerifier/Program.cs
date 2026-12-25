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
}

var petFile = new FileInfo(Path.Combine(modDir.FullName, "pet", "vup.lps"));
Check(petFile.Exists, "pet/vup.lps exists");
if (petFile.Exists)
{
    var pet = new LpsDocument(File.ReadAllText(petFile.FullName));
    ILine? header = pet.First();
    Check(header is not null && header.Name.Equals("pet", StringComparison.OrdinalIgnoreCase) && header.Info == "vup", "pet file targets the default vup pet");
    ILine[] works = pet.FindAllLine("work");
    Check(works.Length == 1, $"pet file adds exactly one work ({works.Length})");
    if (works.Length == 1)
    {
        ILine work = works[0];
        Check(work.GetString("Type") == "Work", "Trader is a Work");
        Check(work.GetString("Name") == "Trader", "work name is Trader");
        Check(work.GetInt("LevelLimit") >= 10, $"LevelLimit is at least 10 ({work.GetInt("LevelLimit")})");
        Check(string.Equals(work.GetString("Graph"), "worktwo", StringComparison.OrdinalIgnoreCase), "animation graph is worktwo (Livestreaming)");
        Check(work.GetDouble("MoneyBase") == 22.9, $"MoneyBase is the level-10 cap 22.9 ({work.GetDouble("MoneyBase")})");
        Check(work.GetDouble("StrengthFood") == 10.46 && work.GetDouble("StrengthDrink") == 0 && work.GetDouble("Feeling") == 0 && work.GetInt("Time") == 60 && work.GetDouble("FinishBonus") == 0.1,
            "costs keep the level-10 MoneyBase at the legal cap");
    }
}

Console.WriteLine(failures.Count == 0 ? "Package verification passed." : $"Package verification failed ({failures.Count} problem(s)).");
return failures.Count == 0 ? 0 : 1;
