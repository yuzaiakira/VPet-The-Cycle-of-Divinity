# VPet Golden Boost

A code mod for [VPet-Simulator](https://store.steampowered.com/app/1920960/) that gives your pet large, configurable amounts of **XP** and **money** with a single menu click.

- **One-click claim:** right-click the pet, then choose **Interact → Golden Boost → Claim Golden Boost**.
- **Configurable:** set XP, money, cooldown and daily limit in an in-game settings box, either from the same menu or from the **Settings** button in the MOD manager.
- **Native progression:** XP goes through the game's own `Exp` setter, so the normal level-up loop, level-up animation, likability growth and level breakthroughs (x1, x2 … tiers) all happen exactly as they would in play.
- **Safe by construction:** there are hard caps that keep the game's 32-bit level math from overflowing, rejection of NaN and Infinity values, a re-entrancy guard against double execution, and a claim ledger stored inside the save itself.
- **Cross-platform:** built on the official `UnifiedPlugin` API, so the same DLL targets both the Linux/macOS (Avalonia) host and Windows hosts with Unified support.
- **Languages:** English, Simplified Chinese and Traditional Chinese.

> **Save verification:** VPet's [mod balance rules](#steam-workshop-publication) require cheat plugins to call `HashCheckOff()` before they take effect. On the first claim, Golden Boost asks you to type `CONFIRM`. Confirming permanently marks **that save** as modified, and the game will no longer count it as verified. Other saves are unaffected until you claim with them.

---

## Compatibility

| | |
|---|---|
| Built and verified against | VPet-Simulator **1.10.85** (version code `11085`), multi-platform Avalonia build on Linux running .NET 10.0.16 |
| Plugin API | `VPet-Simulator.Unified` 1.0.1 (`net8.0`); public interface identical to the copy installed with the game |
| Target framework | `net8.0`, AnyCPU, IL-only, so the same DLL needs no cross-compilation for Linux or Windows |
| Windows host | Should work on Windows builds that load `UnifiedPlugin` mods. **Not tested.** |

Legacy WPF plugins (`MainPlugin`, like the official `VPet.Plugin.Demo` examples) are rejected by the Linux host. This mod deliberately uses the Unified API instead.

## Building

Requirements:
- .NET SDK 8.0 or newer (tested with 10.0.116)
- Internet access on the first build, to restore NuGet packages
- `zip`
- Optional: Python 3 with Pillow, only to regenerate the icon

```bash
./build.sh                 # unit tests, Release build, package, verification
./build.sh --install       # same, then copy into <game>/mod/1200_GoldenBoost
./build.sh --uninstall     # remove the installed mod folder
./build.sh --skip-tests    # skip unit tests
./build.sh --against-game  # compile against the installed game's DLLs instead of NuGet
```

The script finds the game in common Steam library paths (including `/mnt/Game/SteamLibrary/steamapps/common/VPet`). Override it with `VPET_GAME_DIR=/path/to/VPet ./build.sh --install`.

Outputs:
- `dist/1200_GoldenBoost/`: the mod folder, ready to copy or upload
- `dist/VPet-Golden-Boost-<version>.zip` and its `.sha256` checksum

`build.sh` finishes by running `tools/PackageVerifier`, which checks the packaged folder using the game's own loader logic:
- `ModInfoReader` must parse `info.lps` without warnings
- `PluginClassifier` must classify the DLL as `Unified`, not `LegacyWindows`
- exactly one public class must inherit `UnifiedPlugin` directly, and its `PluginName` must equal the mod name
- `Setting()` must be overridden
- `icon.png` must be 500 KB or smaller
- every referenced assembly version must be provided by the installed game

Manual equivalent:

```bash
dotnet test tests/VPet.Plugin.GoldenBoost.Tests
dotnet build src/VPet.Plugin.GoldenBoost -c Release
# copy mod/info.lps, mod/icon.png, mod/lang/*.lps and bin/Release/net8.0/VPet.Plugin.GoldenBoost.dll
# into <modfolder>/, <modfolder>/lang/ and <modfolder>/plugin/
```

## Installing

1. Close VPet.
2. Run `./build.sh --install`, or copy `dist/1200_GoldenBoost` into `<VPet install>/mod/`.
3. Start VPet and open **System → Settings → MOD Management**.
4. Select **VPet Golden Boost**, then click **Enable Module**.
5. Click **Enable code plugin** and accept the prompt. VPet asks this for every unsigned code mod.
6. Restart VPet when asked.

## Using

- **Interact → Golden Boost → Claim Golden Boost** grants one reward. The pet shows a floating `+XP +money` label, and a notice summarizes the grant and any level change. If the pet levels up, the game's normal level-up animation plays.
- The first claim on a save that still has save verification turns on asks you to type `CONFIRM`. Closing the box or typing anything else cancels the claim without changing anything.
- **Interact → Golden Boost → Golden Boost Settings**, or the **Settings** button in MOD Management, opens the configuration box. It also shows claims today, total claims and totals granted.

## Configuration

The settings box contains `key = value` lines. Close the window to save, or close it unchanged to keep the current values. Lines starting with `#` are ignored, and keys you remove keep their current value.

| Key | Default | Range | Meaning |
|---|---|---|---|
| `xp` | `1000000` | 0 – 1,000,000,000,000 | XP granted per claim |
| `money` | `1000000` | 0 – 1,000,000,000,000 | Money granted per claim |
| `cooldown_seconds` | `3` | 0 – 86,400 | Minimum time between claims |
| `daily_limit` | `0` | 0 – 10,000 | Claims allowed per local calendar day (`0` = unlimited) |
| `save_after_claim` | `true` | `true` / `false` | Save the game right after a successful claim |

`xp` and `money` cannot both be 0. Numbers may use separators and suffixes, for example `1_000_000`, `1,000,000`, `2.5m` or `1t`; the suffixes are k, m, b and t. Invalid input is rejected with an explanation, and the previous settings stay in place.

Settings are stored through the plugin API as the `goldenboost` line of the game's `Setting.lps`, so they apply to every save. The claim ledger (cooldown, daily count and totals) is stored as a `goldenboost` line inside each save's custom data, so it is always written in the same save file as the reward it describes.

### Safety limits

| Limit | Value | Why |
|---|---|---|
| Per-claim XP and money | 10¹² | Keeps a single claim bounded |
| Money balance | 10¹⁵ | Money is a `double`; whole numbers stay exact well below 2⁵³ |
| Pet level | 1,000,000 | The game computes `200 × Level − 100` and `Random.Next(Level × 50)` with 32-bit ints. These overflow near level 10.7 million and 42.9 million. |

The XP limit is enforced before the grant, using an upper bound derived from the game's level-up formula. Breakthroughs only ever lower the level, so the bound is safe. When a limit cuts a claim short, the notice says so. Once both limits are reached, claims are refused. The anti-cheat flag is only turned off when you confirm a claim that will actually be applied.

## Uninstalling

1. Close VPet.
2. Run `./build.sh --uninstall`, or delete `<VPet install>/mod/1200_GoldenBoost`. Alternatively, disable the mod in MOD Management.
3. Optional: the leftover `goldenboost` lines in `Setting.lps` and in saves are inert without the plugin and can stay.

Money and XP already granted remain in your saves. A save that was marked as modified stays modified. The game provides no way to restore its verification, and the mod rules forbid trying.

## Steam Workshop publication

Nothing has been published. When you are ready:

1. Install the mod into the game's own `mod/` folder. The uploader refuses Workshop folders.
2. Sign in to Steam. In **MOD Management**, select **VPet Golden Boost**, then click **Upload to Steam**.
3. The game validates `icon.png` (500 KB or smaller; this one is about 135 KB) and registers the DLL hashes with the VPet verification service (`wsv.vpet.online`). It then uploads the folder and writes the new `itemid`, `authorid` and `gamever` back into the installed `info.lps`. **Copy those values back into `mod/info.lps`** in this repository, so future builds update the same Workshop item.
4. `icon.png` doubles as the Workshop preview image. Tags are filled in from the content folders (`plugin` and `lang`).

Policy notes for the description page:
- The official *Mod Balance Rules* (`mod/0000_core/Mod Balance Rules.md` in the game folder) classify direct money and XP changes as cheats. They allow such plugins only if they call `HashCheckOff()` before taking effect, which this mod does, behind an explicit confirmation.
- Say clearly on the Workshop page that claiming marks the save as modified.

## Project layout

```
build.sh                         build / test / package / install script
mod/                             mod assets packaged as-is
  info.lps                       metadata (name, version, game version, translations)
  icon.png                       original 512×512 icon / Workshop preview
  lang/zh-Hans.lps, zh-Hant.lps  UI translations (English source strings are the keys)
src/VPet.Plugin.GoldenBoost/
  GoldenBoostPlugin.cs           UnifiedPlugin entry point: menu, dialogs, messages
  Tasks/ClaimRewardTask.cs       claim pipeline (gate, settings, cooldown, limits, apply, record, save)
  Tasks/UpdateSettingsTask.cs    settings pipeline (parse, merge, validate, save)
  Domain/                        level math, settings codec and validator (pure)
  Repositories/                  settings (Setting.lps) and ledger (save data) storage
  Services/                      game gateway, clock, claim gate
  Enums.cs, Exceptions.cs, Models.cs, RewardLimits.cs, UiText.cs
tests/VPet.Plugin.GoldenBoost.Tests/   xUnit tests, including a port of the game's level-up loop
tools/PackageVerifier/           checks a packaged mod with the game's own loader classes
tools/make_icon.py               regenerates mod/icon.png
```

Versioning: bump `<Version>` in the `.csproj` and `ver` in `mod/info.lps` together (`ver#10000` displays as 1.0.00). Raise `gamever` when you re-verify against a newer game build.

## What was verified, and what was not

Verified locally:
- Compilation, both against NuGet and against the installed game's DLLs.
- 67 unit and integration tests. They include the claim pipeline running on an exact port of the game's `GameSave_VPet.Exp` level-up loop, and the real plugin class driven through a scripted `IPetHost`.
- Package compatibility, using the game's own `ModInfoReader` and `PluginClassifier`.
- Installation into the local game folder.

Not verified locally:
- Running inside the game, which needs the GUI plus manual enabling in MOD Management.
- Behavior on Windows hosts.
- The Workshop verification service's verdict on this plugin.
- Workshop upload and moderation.
