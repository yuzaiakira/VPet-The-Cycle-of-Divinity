# The Cycle of Divinity

A mod for [VPet-Simulator](https://store.steampowered.com/app/1920960/) that adds the **Architect of Worlds** job, the gift **Fruit of Knowledge**, $1 refill items, character dialogue, and **The Last Wish**, which returns the pet to level 1.

## The Cycle of Divinity

One day, the gods decided to bestow a gift upon their favorite creation—a gift no mortal had ever been deemed worthy of receiving. It was known as the **Fruit of Knowledge**, a sacred fruit containing the wisdom, knowledge, and experience of a thousand lifetimes.

Upon consuming the fruit, he underwent an extraordinary transformation. His experience grew beyond imagination, while his body and spirit were revitalized. His stamina, health, happiness, and affection flourished, and both hunger and thirst faded away. For the first time, he felt capable of unlocking his true potential.

As time passed, his abilities continued to grow. Tasks that once seemed impossible became effortless. He surpassed one limitation after another until he finally earned a title reserved for the most powerful beings in existence: **Architect of Worlds**.

His responsibilities were no longer those of an ordinary mortal. He created new worlds, breathed life into barren lands, and shaped the very laws that governed their existence. With every world he created, his wealth and power grew, bringing him ever closer to divinity.

But such extraordinary power came at a price.

As his abilities grew, so did his needs. His body no longer functioned like that of an ordinary mortal, and the simple things that once sustained him were no longer enough.

To restore his stamina, he relied on **Infinite Energy**, a legendary source of power that allowed him to continue creating worlds without the need for lengthy periods of rest.

To satisfy his endless hunger, he consumed the **Godlike Burger**, a meal worthy of the gods themselves, capable of satisfying even the insatiable appetite of an Architect of Worlds.

His thirst could only be quenched by **Ocean in a Bottle**, a magical drink containing the refreshing essence of an entire ocean within a single bottle.

And whenever the weight of his responsibilities and the loneliness of his growing power became overwhelming, he turned to **Happiness Overload**, a legendary treat that washed away his sorrow and restored joy to his life.

These extraordinary items became essential to his survival, and much of his wealth was spent acquiring them. Nevertheless, he continued his work, creating countless worlds and growing more powerful with each passing day.

Eventually, after years of dedication, he transcended every mortal limitation and ascended to godhood.

At first, his new existence was magnificent. No dream was beyond his reach, no task was too difficult, and no obstacle could stand in his way. Everything he had ever wished for was finally his.

But as time passed, excitement slowly gave way to boredom.

Creating new worlds no longer brought him joy. Endless wealth had lost its meaning, and the power he had once dreamed of no longer fascinated him. Even Happiness Overload could only temporarily fill the emptiness within him.

The being who had once dreamed of possessing everything now longed for the days when even the smallest achievements required effort. He missed the exhaustion after a hard day's work, the excitement of reaching a goal, and even the failures that had once inspired him to try again.

At last, he realized that the true value of life was not found in having everything, but in the journey of pursuing the things he had yet to achieve.

He no longer wished to be a god.

He simply wished to be mortal again.

Among the forgotten legends of the gods, there was mention of an extraordinarily rare potion known as **The Last Wish**. Unlike every other divine gift, this potion granted neither power nor wisdom. Instead, it stripped away the experience and abilities of those who consumed it, returning them to the very beginning—Level 1.

However, obtaining this potion was an almost impossible task, even for a god. Despite his immeasurable wealth and extraordinary power, he would have to work harder than ever before to acquire it.

For the first time in countless years, he had a purpose again—a goal that could not be achieved effortlessly.

He returned to his duties as the Architect of Worlds. He created countless new worlds, accumulated vast fortunes, and endured challenges that tested him even at the height of his divine power.

Finally, after countless struggles, he obtained The Last Wish.

Holding the potion in his hands, he reflected on everything he had experienced: the sacred fruit bestowed upon him by the gods, the worlds he had created, and the extraordinary power that had once been his greatest ambition.

He smiled, closed his eyes, and whispered:

*"Once, I dreamed of having the power of the gods. Now, my only wish is to be mortal again."*

Without hesitation or regret, he drank the potion.

His divine power vanished. His knowledge and experience faded away, and his place among the gods was lost. Once again, he opened his eyes to the world as an ordinary being at Level 1.

But this time, he was happy.

An entire world of possibilities lay before him once more. He could explore, pursue his dreams, make mistakes, learn from his failures, and celebrate even the smallest achievements.

He was no longer in a hurry to become a god.

**For after experiencing absolute power, he had finally understood that the greatest gift of the gods was not the ability to possess everything, but the opportunity to begin again.**

*And so, the cycle began anew\...*

## ⚠️ Important Notice

![A quiet sunset among floating ruins](docs/important-notice.png)

The Cycle of Divinity is not designed to preserve the original balance of VPet Simulator. Its powerful items and accelerated progression may make the game feel less challenging and eventually lead to boredom — just as described in the story.

This is an intentional part of the experience.

To fully enjoy this mod, I encourage you to follow its narrative, experience the journey from mortality to godhood, discover the emptiness of having everything, and ultimately embrace the opportunity to begin again.

This mod is intended for players who want to experience a different side of VPet Simulator, explore the limits of power, and discover the meaning of progression through an endless cycle of ascension and rebirth.

**Don't rush toward godhood. Enjoy the journey.**

## Contents

**Architect of Worlds**
- Unlocks at **level 900**.
- Uses the **Learn Calligraphy** animation (`Graph#calligraphy`).
- Duration, finish bonus, and panel layout still match **Copywriting**.
- `MoneyBase` is **1090.9**, the highest base pay the game allows for a level-900 Work with finish bonus 0.1.
- Hunger cost is **228.67**, the lowest cost that still lets automatic balancing keep `MoneyBase` at 1090.9. Thirst and mood costs are 0.
- As the pet levels up, the game's work multiplier rises: `level / 910`. At level 1820 the job can run at x2, at level 2730 at x3, and so on.
- Keep **Automatically calculate reasonable price** off. If it is on, the game lowers this job's level requirement to 200.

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

**Character dialogue**
- English click, work, study, sleep, mood, affection, hunger, thirst, time-of-day, and chat lines from the Cycle of Divinity script.
- Goddess lines appear from level 900 and stop after The Last Wish returns the pet to level 1.
- Using Fruit of Knowledge, the refill items, or The Last Wish makes the pet speak a matching line. The code plugin must be allowed for those item lines.
- Dialogue does not change stats.

## Compatibility

| | |
|---|---|
| Built and verified against | VPet-Simulator **1.10.85** (`gamever#11085`) |
| Mod type | Data plus a Unified code plugin for the level reset and item dialogue |
| Hosts | Linux multi-platform build and the Windows host both load pet work lines from `pet/*.lps`, gifts from `food/*.lps`, and dialogue from `text/*.lps` |

## Building

```bash
./build.sh                 # tests, package, verification
./build.sh --install       # same, then copy into <game>/mod/The Cycle of Divinity
./build.sh --uninstall     # remove the installed mod folder
./build.sh --skip-tests
```

Override the game path with `VPET_GAME_DIR=/path/to/VPet`. Close VPet before installing or uninstalling.

Outputs:
- `dist/The Cycle of Divinity/`
- `dist/VPet-Golden-Boost.zip` and its `.sha256` checksum

## Installing

1. Close VPet.
2. Run `./build.sh --install`, or copy `dist/The Cycle of Divinity` into `<VPet install>/mod/`.
3. Start VPet and enable **The Cycle of Divinity** in **System → Settings → MOD Management**.
4. Restart VPet if asked.

The Last Wish needs the code plugin. When VPet asks, enable the code plugin for **The Cycle of Divinity**.

## Using

Open the work menu and choose **Architect of Worlds**. It needs level 900 and plays the Learn Calligraphy animation.

Buy **Fruit of Knowledge** from the Gift tab. It costs $1. Turn off automatic price calculation first, otherwise the shop price is rewritten.

Buy **The Last Wish** from the Drug tab and use it. It costs **$10,000,000**. Description: *You had everything, yet you lost the meaning of everything. Give up your divinity and begin again.* The pet returns to level 1, level prestige is cleared, and XP returns to 0. This works from any level. The item is a Drug so automatic buying will not use it. The game must be allowed to load the code plugin, otherwise the item is consumed and the level stays unchanged.

Work pay is settled by the game: each logic tick adds `TimePass × MoneyBase × efficiency`, then a finish bonus is added when the job completes.

## Game balance

The official cap for a level-900 Work with finish bonus 0.1 is:

`(1.1 × 900 + 10) × 1.2 / 1.1 = 1090.909...`

Architect of Worlds uses `MoneyBase#1090.9` and a hunger cost high enough that `FixOverLoad()` keeps that cap. The reward-to-cost ratio must also stay at or below 1.4.

With automatic price calculation enabled, a $1 gift is rewritten when its recommended price is too high. `Fruit of Knowledge` is intentionally above that limit. Disable automatic calculation so the $1 price and the full XP stay in place.

## Uninstalling

1. Close VPet.
2. Run `./build.sh --uninstall`, or delete `<VPet install>/mod/The Cycle of Divinity`.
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
  text/click.lps
  text/low.lps
  text/select.lps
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
docs/important-notice.png
docs/dialog.md
docs/dialogue-implementation.md
LICENSE
NOTICE
```

## Looking for Collaborators

I'd love to continue expanding **The Cycle of Divinity** with new features, activities, items, and deeper storytelling.

To make this possible, I'm looking for someone who can create custom character animations for VPet Simulator.

If you have experience with character animation and are interested in contributing to this project, please feel free to contact me.

Together, we can bring this story to life and make the mod an even more enjoyable and immersive experience for everyone.

**Let's build something extraordinary together!**

## License

Copyright 2026 Akira

Licensed under the Apache License, Version 2.0. See [LICENSE](LICENSE) for the full text.

This is an unofficial mod for [VPet-Simulator](https://github.com/LorisYounger/VPet), which is also licensed under Apache 2.0.
