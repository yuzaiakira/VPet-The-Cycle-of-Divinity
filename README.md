# VPet Golden Boost

A data mod for [VPet-Simulator](https://store.steampowered.com/app/1920960/) that adds the **Trader** job.

- Unlocks at **level 10**.
- Uses the **Livestreaming** animation (`Graph#worktwo`).
- Other parameters match **Copywriting**: hunger 3.5, thirst 2.5, mood 1, 60 minutes, finish bonus 0.1, and the same work-panel colors and layout.
- `MoneyBase` is **10000**.

This mod no longer grants XP or money from a menu. The previous claim plugin was removed. Jobs are loaded through the game's normal pet/work LPS format.

## Compatibility

| | |
|---|---|
| Built and verified against | VPet-Simulator **1.10.85** (`gamever#11085`) |
| Mod type | Data only: `pet/` + `lang/`. No DLL |
| Hosts | Linux multi-platform build and the Windows host both load pet work lines from `pet/*.lps` |

## Building

```bash
./build.sh                 # tests, package, verification
./build.sh --install       # same, then copy into <game>/mod/1200_GoldenBoost
./build.sh --uninstall     # remove the installed mod folder
./build.sh --skip-tests
```

Override the game path with `VPET_GAME_DIR=/path/to/VPet`. Close VPet before installing or uninstalling.

Outputs:
- `dist/1200_GoldenBoost/`
- `dist/VPet-Golden-Boost.zip` and its `.sha256` checksum

## Installing

1. Close VPet.
2. Run `./build.sh --install`, or copy `dist/1200_GoldenBoost` into `<VPet install>/mod/`.
3. Start VPet and enable **VPet Golden Boost** in **System → Settings → MOD Management**.
4. Restart VPet if asked.

No code-plugin permission is required.

## Using

Open the work menu and choose **Trader**. The pet must be at least level 10. While working, the pet plays the Livestreaming animation.

Work pay is settled by the game: each logic tick adds `TimePass × MoneyBase × efficiency`, then a finish bonus is added when the job completes.

## Game balance

The official mod balance rules cap work rewards. For a Work at level 10 with finish bonus 0.1, the `MoneyBase` cap is about 23. `MoneyBase#10000` is far above that cap.

On this Linux build, unless `gameconfig.noAutoCal` is set, startup calls `FixOverLoad()` on every work. That rewrites overloaded `MoneyBase` values. If save verification is still on, starting an overloaded job is cancelled.

To keep the requested `MoneyBase` of 10000, the player would have to turn off automatic calculation and save verification. That is a game setting, not something this mod changes.

## Uninstalling

1. Close VPet.
2. Run `./build.sh --uninstall`, or delete `<VPet install>/mod/1200_GoldenBoost`.
3. Restart VPet.

## Project layout

```
build.sh
mod/
  info.lps
  icon.png
  pet/vup.lps
  lang/en.lps, zh-Hans.lps, zh-Hant.lps
tests/VPet.Plugin.GoldenBoost.Tests/
tools/PackageVerifier/
tools/make_icon.py
```
