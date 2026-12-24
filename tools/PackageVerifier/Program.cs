using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using LinePutScript.Dictionary;
using VPet_Simulator.Unified.Interface;
using VPet_Simulator.Unified.Services;

// Checks a packaged mod folder the same way the VPet host loads it.
// Usage: PackageVerifier <mod-folder> [--game-dir <VPet install dir>] [--game-version <int>]

if (args.Length < 1)
{
    Console.Error.WriteLine("usage: PackageVerifier <mod-folder> [--game-dir <dir>] [--game-version <int>]");
    return 2;
}

var modDir = new DirectoryInfo(args[0]);
string? gameDir = Option("--game-dir");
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
Check(!string.IsNullOrEmpty(metadata.Name), $"vupmod name is set ({metadata.Name})");
Check(metadata.GameVer > 0, $"gamever is set ({metadata.GameVer})");
if (gameVersion is int installed)
    Check(metadata.GameVer / 1000 == installed / 1000 && metadata.GameVer <= installed, $"gamever {metadata.GameVer} matches installed game {installed}");
Check(metadata.ContentTags.SetEquals(["plugin", "lang"]), "content folders are exactly plugin/ and lang/ (" + string.Join(",", metadata.ContentTags) + ")");

var icon = new FileInfo(Path.Combine(modDir.FullName, "icon.png"));
Check(icon.Exists && icon.Length <= 512 * 1024, $"icon.png exists and is at most 500 KB ({(icon.Exists ? icon.Length : 0)} bytes)");

foreach (FileInfo lang in new DirectoryInfo(Path.Combine(modDir.FullName, "lang")).EnumerateFiles("*.lps"))
{
    var lps = new LPS_D(File.ReadAllText(lang.FullName));
    Check(lps.Count > 0 && lps.All(line => !string.IsNullOrEmpty(line.Name) && !string.IsNullOrEmpty(line.Info)), $"lang/{lang.Name} parses ({lps.Count} entries)");
}

var pluginDir = new DirectoryInfo(Path.Combine(modDir.FullName, "plugin"));
FileInfo[] dlls = pluginDir.Exists ? pluginDir.GetFiles("*.dll") : [];
Check(dlls.Length == 1, $"plugin/ contains exactly one DLL ({string.Join(", ", dlls.Select(d => d.Name))})");
Check(pluginDir.Exists && pluginDir.GetFiles().All(f => f.Extension == ".dll"), "plugin/ contains no stray files");

string[] hostProvided = ["LinePutScript.dll", "LinePutScript.Localization.dll", "VPet-Simulator.Unified.dll", "VPet-Simulator.Core.Base.dll"];
foreach (FileInfo dll in dlls)
{
    Check(!hostProvided.Contains(dll.Name, StringComparer.OrdinalIgnoreCase), $"{dll.Name} is not a host-provided assembly");
    Check(!PluginClassifier.ShouldSkip(dll.Name, null), $"{dll.Name} is not skipped by architecture rules");
    Check(PluginClassifier.Classify(dll.FullName) == PluginKind.Unified, $"{dll.Name} is classified as a Unified plugin (not LegacyWindows)");

    using (var pe = new PEReader(File.OpenRead(dll.FullName)))
    {
        MetadataReader md = pe.GetMetadataReader();
        Check((pe.PEHeaders.CorHeader!.Flags & CorFlags.ILOnly) != 0 && pe.PEHeaders.CoffHeader.Machine == Machine.I386 && (pe.PEHeaders.CorHeader.Flags & CorFlags.Requires32Bit) == 0,
            $"{dll.Name} is AnyCPU IL-only");
        foreach (AssemblyReferenceHandle handle in md.AssemblyReferences)
        {
            AssemblyReference reference = md.GetAssemblyReference(handle);
            string name = md.GetString(reference.Name);
            Console.WriteLine($"      references {name} {reference.Version}");
            if (gameDir is null)
                continue;
            string candidate = Path.Combine(gameDir, name + ".dll");
            if (File.Exists(candidate))
            {
                Version installedVersion = AssemblyName.GetAssemblyName(candidate).Version!;
                Check(installedVersion >= reference.Version, $"game provides {name} {installedVersion} (needs {reference.Version})");
            }
            else
            {
                Check(false, $"game directory provides {name}.dll");
            }
        }
    }

    Assembly assembly = Assembly.LoadFrom(dll.FullName);
    Type[] entries = assembly.GetExportedTypes().Where(t => t.BaseType == typeof(UnifiedPlugin)).ToArray();
    Check(entries.Length == 1, $"{dll.Name} exports exactly one direct UnifiedPlugin subclass ({string.Join(", ", entries.Select(t => t.FullName))})");
    foreach (Type entry in entries)
    {
        var plugin = (UnifiedPlugin)Activator.CreateInstance(entry, [null])!;
        Check(plugin.PluginName == metadata.Name, $"PluginName \"{plugin.PluginName}\" equals the mod name");
        Check(entry.GetMethod(nameof(UnifiedPlugin.Setting))!.DeclaringType != typeof(UnifiedPlugin), "plugin overrides Setting() so the MOD manager shows a Settings button");
        string fullName = entry.FullName ?? "";
        Check(!fullName.Contains("modmaker", StringComparison.OrdinalIgnoreCase) && !fullName.Contains("dlc", StringComparison.OrdinalIgnoreCase), "entry type name avoids host-reserved words");
    }
}

Console.WriteLine(failures.Count == 0 ? "Package verification passed." : $"Package verification failed ({failures.Count} problem(s)).");
return failures.Count == 0 ? 0 : 1;
