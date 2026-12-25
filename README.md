# VPet Golden Boost

A data mod for [VPet-Simulator](https://store.steampowered.com/app/1920960/) that adds the **Trader** job.

- Unlocks at **level 10**.
- Uses the **Livestreaming** animation (`Graph#worktwo`).
- Duration, finish bonus, and panel layout still match **Copywriting**.
- `MoneyBase` is **22.9**, the highest base pay the game allows for a level-10 Work with finish bonus 0.1.
- Hunger cost is **10.46**, the lowest cost that still lets automatic balancing keep `MoneyBase` at 22.9. Thirst and mood costs are 0.
- As the pet levels up, the game's work multiplier rises: `level / 20`. At level 40 the job can run at x2, at level 60 at x3, and so on.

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

The official cap for a level-10 Work with finish bonus 0.1 is:

`(1.1 × 10 + 10) × 1.2 / 1.1 = 22.909...`

Trader uses `MoneyBase#22.9` and a hunger cost high enough that `FixOverLoad()` keeps that cap. The job stays inside the game's overload check.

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
