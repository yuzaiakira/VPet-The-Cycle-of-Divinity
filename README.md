# VPet Golden Boost

A mod for [VPet-Simulator](https://store.steampowered.com/app/1920960/) that adds the **Architect of Worlds** job, the **programing learning** study, the gift **Fruit of Knowledge**, $1 refill items, and **The Last Wish**, which returns the pet to level 1.

**Architect of Worlds**
- Unlocks at **level 900**.
- Uses the **Learn Calligraphy** animation (`Graph#calligraphy`).
- Duration, finish bonus, and panel layout still match **Copywriting**.
- `MoneyBase` is **1090.9**, the highest base pay the game allows for a level-900 Work with finish bonus 0.1.
- Hunger cost is **228.67**, the lowest cost that still lets automatic balancing keep `MoneyBase` at 1090.9. Thirst and mood costs are 0.
- As the pet levels up, the game's work multiplier rises: `level / 910`. At level 1820 the job can run at x2, at level 2730 at x3, and so on.
- Keep **Automatically calculate reasonable price** off. If it is on, the game lowers this job's level requirement to 200.

**programing learning**
- Study activity, unlocks at **level 10**.
- Uses the **Bug fixing** animation (`Graph#removeobject`) and the same work-panel look.
- `MoneyBase` is **252**, the highest Study XP rate the game allows at level 10 with finish bonus 0.
- Hunger cost is **10.9**, the lowest cost that keeps that XP cap. Thirst and mood costs are 0.

**Fruit of Knowledge**
- Gift in the shop's Gift category, price **$1**.
- `Exp` is **1000000000**.
- Also restores strength, hunger, thirst, mood, health, and likability.
- Description: *A sacred fruit gifted by the Creator. A single bite grants the wisdom of a thousand lifetimes, but every blessing comes with a price.*
- Turn **off** Settings → **Automatically calculate reasonable price**, then restart. Leave it on and the game raises this gift's price.
- The first overpowered purchase asks for confirmation. Accepting it turns off save verification for that save. A $0 gift cannot grant XP while verification is on, so $1 is the cheapest price that still gives XP.

**Refill items**
- **Infinite Energy** is a Functional item and fills stamina. Description: *One sip, unlimited energy. Sleep is now an optional feature.*
- **Godlike Burger** is a Meal and fills hunger. Description: *One bite, and hunger becomes a distant memory. Even the gods couldn't finish this burger.*
- **Happiness Overload** is a Snack and fills mood. Description: *Instant happiness in a single bite. Sadness has been permanently uninstalled.*
- **Ocean in a Bottle** is a Drink and fills thirst. Description: *An entire ocean in a tiny bottle. Thirst is now a thing of the past.*
- Each costs **$1**. The restored amount is high enough to fill the bar, and the game clamps the stat to its maximum.

This mod no longer grants XP or money from a menu. The previous claim plugin was removed. Jobs and gifts are loaded through the game's normal LPS formats.

## Compatibility

| | |
|---|---|
| Built and verified against | VPet-Simulator **1.10.85** (`gamever#11085`) |
| Mod type | Data plus a Unified code plugin for the level reset |
| Hosts | Linux multi-platform build and the Windows host both load pet work lines from `pet/*.lps` and gifts from `food/*.lps` |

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

The Last Wish needs the code plugin. When VPet asks, enable the code plugin for **VPet Golden Boost**.

## Using

Open the work menu and choose **Architect of Worlds**, or the study menu and choose **programing learning**. Architect of Worlds needs level 900 and plays the Learn Calligraphy animation. programing learning needs level 10 and plays the Bug fixing animation.

Buy **Fruit of Knowledge** from the Gift tab. It costs $1. Turn off automatic price calculation first, otherwise the shop price is rewritten.

Buy **The Last Wish** from the Drug tab and use it. Description: *You had everything, yet you lost the meaning of everything. Give up your divinity and begin again.* The pet returns to level 1, level prestige is cleared, and XP returns to 0. This works from any level. The item is a Drug so automatic buying will not use it. The game must be allowed to load the Golden Boost code plugin, otherwise the item is consumed and the level stays unchanged.

Work pay is settled by the game: each logic tick adds `TimePass × MoneyBase × efficiency`, then a finish bonus is added when the job completes.

## Game balance

The official cap for a level-900 Work with finish bonus 0.1 is:

`(1.1 × 900 + 10) × 1.2 / 1.1 = 1090.909...`

Architect of Worlds uses `MoneyBase#1090.9` and a hunger cost high enough that `FixOverLoad()` keeps that cap. The reward-to-cost ratio must also stay at or below 1.4.

For Study, the same formula is multiplied by 10. At level 10 with finish bonus 0, the Study cap is **252**. programing learning uses that value. Both activities stay inside the game's overload check.

With automatic price calculation enabled, a $1 gift is rewritten when its recommended price is too high. `Fruit of Knowledge` is intentionally above that limit. Disable automatic calculation so the $1 price and the full XP stay in place.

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
  food/gift.lps
  food/fill.lps
  food/reset.lps
  image/food/Fruit of Knowledge.png
  image/food/The Last Wish.png
  image/food/Infinite Energy.png
  image/food/Godlike Burger.png
  image/food/Happiness Overload.png
  image/food/Ocean in a Bottle.png
  lang/en.lps, zh-Hans.lps, zh-Hant.lps
  plugin/VPet.Plugin.GoldenBoost.dll
src/VPet.Plugin.GoldenBoost/
tests/VPet.Plugin.GoldenBoost.Tests/
tools/PackageVerifier/
tools/make_icon.py
```
