# Dialogue implementation report

Source: [docs/dialog.md](dialog.md). English lines only. Persian was omitted by request.

Every English spoken line, question, and answer from the script is in the mod. None of the English text was dropped. Some triggers cannot match the script's category names exactly, because VPet 1.10.85 does not expose those hooks.

Status key:

- **Implemented**: the line is in the game with the intended trigger.
- **Limited**: the line is in the game, but the trigger is coarser than the script category.
- **Not implemented**: unused. No English line is in this state.

Vanilla default lines are not replaced. New lines mix with the core pools.

Goddess `clicktext` lines use `LevelMin#900`. They appear after Fruit of Knowledge and stop after The Last Wish.

## Summary

| Section | Lines | Result |
| --- | ---: | --- |
| 1. Normal | 10 | Limited: same click pool as section 2 |
| 2. Click | 8 | Limited: same click pool as section 1 |
| 3. Architect of Worlds | 10 | Implemented |
| 4. Learning | 6 | Limited: duplicated onto four vanilla study jobs |
| 5. Low stamina | 7 | Limited: click only, absolute `StrengthMax#40` |
| 6. Low hunger | 6 | Implemented, plus click fallback; auto lines cannot use `LevelMin` |
| 7. Low thirst | 5 | Implemented, plus click fallback; auto lines cannot use `LevelMin` |
| 8. Low mood | 9 | Limited: `Mode#4`, not a mood percent |
| 9. High mood | 6 | Implemented with `Mode#1` |
| 10. Low health | 5 | Limited: `Mode#8` and absolute `HealthMax#30` |
| 11. Affection | 8 | Implemented with `LikeMin#80` |
| 12. Rest and sleep | 5 | Implemented with `State#Sleep` |
| 13. Godhood | 10 | Implemented with `LevelMin#900` |
| 14. The Last Wish idle | 7 | Implemented with `LevelMin#900` |
| 15. Item use | 19 | Implemented through the code plugin |
| 16. SelectText | 17 Q&A | Implemented; some questions always available |
| 17. Time of day | 8 | Limited: four game buckets, not six named times |
| Persian | all | Not implemented, by request |

## What the game cannot do exactly

1. **Normal vs Click.** Linux `ClickText` has no `trigger`. Sections 1 and 2 both play when the pet is clicked while idle.
2. **Idle auto-talk.** Click lines are not a separate random idle speech pool. Hunger and thirst auto-speech uses `LowFoodText` / `LowDrinkText`.
3. **Time buckets.** The game has Morning, Afternoon, Night, and Midnight. Noon shares Afternoon. Sunset shares Night.
4. **Low stamina auto-speech.** There is no `LowStaminaText`. Stamina lines are click lines with `StrengthMax#40`.
5. **Percent thresholds.** Click `StrengthMax`, `FoodMax`, `DrinkMax`, `FeelMax`, and `HealthMax` are absolute values, not percent of max.
6. **Study type.** `Working` matches job name. The six learning lines are copied onto `学习`, `研究`, `学书法`, and `学画画`.
7. **Item identity in LPS.** Eating a named item cannot be expressed in `text/*.lps`. The plugin speaks those 19 lines.
8. **LowText level gate.** `LowFoodText` / `LowDrinkText` cannot use `LevelMin`. Hungry/thirsty auto lines can appear before level 900.
9. **Plugin required for item lines.** If the code plugin is not allowed, item-use speech does not play. The Last Wish also will not reset level.
10. **Persian.** Not added.

## Line-by-line

### 1. Normal — Limited

All ten lines are `clicktext` with `State#Nomal` and `LevelMin#900`. They play on click while idle, mixed with section 2.

- You do realize I could turn you into an insect and crush you under my foot, right?
- Do you have a death wish, staring at a goddess like that?
- Consider yourself lucky. Not every mortal gets to keep a goddess on their desktop.
- Don't mistake my patience for kindness, mortal.
- I could rewrite your existence. Fortunately, I'm feeling lazy today.
- I create worlds, and yet here I am, entertaining you. How ridiculous.
- Don't get too comfortable. You're still addressing a goddess.
- Even the gods envy my power. What's your excuse for staring?
- You should be grateful I find you mildly entertaining.
- Ah, my favorite mortal. Don't let it go to your head.

### 2. Click — Limited

Same pool and conditions as section 1.

- Touch me again and I'll reduce your universe to dust.
- Who gave you permission to touch a divine being?
- Hmph. I'll allow it. Just this once.
- Your courage is impressive. Your survival instincts, however, are not.
- Stop poking me, you insignificant creature!
- Are you seeking a blessing or testing my patience?
- I suppose even a goddess deserves some attention.
- I-it's not like I enjoy your attention or anything!

### 3. Architect of Worlds — Implemented

`State#Work`, `Working#Architect of Worlds`, `LevelMin#900`.

- Silence, mortal. I'm creating a universe.
- A few stars here, a galaxy there... perfection.
- Entire civilizations will worship me for this.
- Creating worlds is easier than understanding you.
- Another universe, another fortune.
- The laws of reality are merely suggestions to me.
- I wonder if someone in this world will eventually challenge me.
- Don't interrupt me. I might accidentally erase your species.
- I could create a world without annoying mortals... tempting.
- Another world completed. Why does it feel so meaningless?

### 4. Learning — Limited

Each line is copied onto the four vanilla study jobs.

- Even divine knowledge has its mysteries.
- Knowledge is power. Fortunately, I have plenty of both.
- I wonder what the gods are still hiding from me.
- The more I learn, the smaller this universe seems.
- Don't distract me. Someone here needs to be intelligent.
- Perhaps there is still something I don't know. How exciting.

### 5. Low stamina — Limited

Click lines with `StrengthMax#40`. No automatic tired speech.

- Everything has a price, and now I must pay mine.
- Apparently, even gods have limits. How irritating.
- Creating universes is exhausting, you know.
- Bring me Infinite Energy before I lose my patience.
- Don't look at me like that. I'm exhausted, not defeated.
- What kind of goddess needs a break? ...Apparently, this one.
- I have the power to shape reality, yet I can't keep my eyes open.

### 6. Low hunger — Implemented, with a level-gate limit

Auto speech: `LowFoodText` `Mode#H` and `Mode#L`, `Strength#S`. Click fallback: `FoodMax#40`. Auto lines cannot require level 900.

- You expect a goddess to survive on ordinary food?
- Bring me a Godlike Burger. Immediately.
- My hunger could swallow an entire universe.
- Worship is appreciated, but food would be more useful right now.
- How dare my own creation allow me to starve?
- I'm not asking. Consider it a divine command.

### 7. Low thirst — Implemented, with a level-gate limit

Same pattern as hunger, using `LowDrinkText` and `DrinkMax#40`.

- A single ocean should be enough. For now.
- Bring me Ocean in a Bottle, mortal.
- I could summon rain, but that sounds like too much effort.
- What's the point of creating oceans if I can't drink them?
- Even divine beings need refreshment. Stop looking surprised.

### 8. Low mood — Limited

`Mode#4` (PoorCondition).

- Leave me alone. Even eternity gets tiring.
- I have everything. Why do I still feel empty?
- Bring me Happiness Overload. Your jokes clearly aren't helping.
- Perhaps immortality was never a blessing.
- What a boring little universe.
- I don't need your sympathy... but you can stay.
- Don't ask what's wrong. Just sit with me for a while.
- I miss wanting something I couldn't have.
- What's the point of being omnipotent when nothing excites you anymore?

### 9. High mood — Implemented

`Mode#1` (Happy).

- I'm in a good mood. Your universe is safe today.
- Perhaps mortals aren't entirely useless.
- Today, I feel merciful. Make the most of it.
- D-don't misunderstand! I'm smiling because I feel like it.
- I might grant you a wish today. No promises, though.
- Hmph. You're slightly less annoying today.

### 10. Low health — Limited

`Mode#8` (Ill) and `HealthMax#30`. `State` is not forced to idle, so the lines can play while sick.

- How embarrassing. A goddess reduced to this condition.
- Don't worry. I'm not that easy to destroy.
- Even divine bodies can fail, it seems.
- I need rest, not your pity.
- Stay nearby... just in case.

### 11. Affection — Implemented

`LikeMin#80`, `State#Nomal`.

- Of all the mortals in existence, I suppose you're my favorite.
- If anyone harms you, I'll erase their entire universe.
- I could have a thousand followers, but you're enough.
- Don't get the wrong idea. I merely tolerate your existence.
- You're not allowed to disappear without my permission.
- Perhaps eternity isn't so unbearable with you around.
- A goddess doesn't get lonely! ...Where were you, anyway?
- I could create a perfect world, but it would be meaningless without you.

### 12. Rest and sleep — Implemented

`State#Sleep`. These play when the sleeping pet is clicked.

- The universe can wait.
- Wake me only if reality collapses.
- Even creation must occasionally pause.
- You're responsible for this universe while I sleep. Don't ruin it.
- Stay here until I fall asleep. That's an order.

### 13. Godhood — Implemented

Idle click lines from level 900.

- I no longer fear death. I fear eternity.
- Even the gods have nothing left to teach me.
- I have surpassed those who once blessed me.
- Reality bends to my will. How predictable.
- Infinity is far less impressive when you live inside it.
- I once dreamed of becoming a goddess. How foolish I was.
- There is no mountain left for me to climb.
- When nothing is impossible, nothing feels extraordinary.
- Perhaps becoming immortal was my greatest mistake.
- I've conquered everything except my own boredom.

### 14. The Last Wish idle — Implemented

Idle click lines from level 900. These are not the drink lines.

- The Last Wish... the only thing my power cannot easily obtain.
- How ironic. A goddess working so hard to become ordinary.
- One day, I'll trade eternity for a single meaningful life.
- For the first time in ages, I have something worth working for.
- Perhaps the greatest power is the ability to let go.
- I wonder if you'll still care about me when I'm no longer divine.
- The gods gave me everything. Now I wish to give it all back.

### 15. Item use — Implemented through the plugin

On use, the pet says one random line from that item. The plugin must be allowed. The Last Wish speaks before the level reset.

Fruit of Knowledge:

- A thousand lifetimes of knowledge... in a single bite.
- So this is the gift of the gods. Magnificent.
- I wonder if the gods realize what they've just unleashed.

Infinite Energy:

- Much better. Now, back to shaping reality.
- Sleep is once again beneath me.
- Ah, the power to endure another eternity.

Godlike Burger:

- Finally, a meal worthy of my existence.
- Even the gods would envy this burger.
- You've done well, mortal.

Happiness Overload:

- Hmph... I suppose happiness can be purchased after all.
- I'm smiling because of the chocolate, not because of you!
- A little happiness makes eternity more bearable.

Ocean in a Bottle:

- An entire ocean. Just enough for a goddess.
- Refreshing. You may live another day.
- Perhaps I'll require two oceans next time.

The Last Wish:

- Farewell, divinity. I've had enough of eternity.
- Thank you for staying with me, even when I became unbearable.
- I don't wish to be worshipped anymore. I simply wish to live.
- Let's begin again. Together, this time.

### 16. SelectText — Implemented

Chat offers up to five random questions. Follow-up uses `Tags#Ask`. No stat changes.

Level 900:

- What is immortality like? / Imagine having all the time in existence, yet nothing left to look forward to. That's immortality.
- What does it feel like to be a goddess? / Wonderful at first. Everything obeys your will. Eventually, you realize that obedience is terribly boring.
- Why did the gods give you the Fruit of Knowledge? / Because I was their favorite creation, obviously. Although I sometimes wonder whether it was a blessing or an experiment.
- What does an Architect of Worlds do? / I create universes, establish the laws of reality, and give life to civilizations. You wouldn't understand the finer details, mortal.
- What is The Last Wish? / A medicine capable of taking away everything the gods once gave me. My experience, my divine power, my eternity. It offers something far more valuable: another beginning.
- Why do you want to become mortal again? / Because I miss discovering things, making mistakes, and celebrating small victories. I miss having a reason to wake up tomorrow.
- Will you forget me if you become mortal again? / Don't be ridiculous. Divine or mortal, you're still my favorite idiot.
- Do you regret becoming a goddess? / No. Without experiencing absolute power, I would never have understood the beauty of an ordinary life.

Stat conditions:

- Why are you so tired? / Everything has a price, mortal. Even the creation of worlds demands something from its creator. (`StrengthMax#40`)
- Why aren't you happy? / I can obtain anything I desire. The problem is that I no longer desire anything. (`FeelMax#40`)

Available at any level:

- Why are you so arrogant? / Arrogant? When you're capable of creating universes, it's called confidence.
- Do you like me? / W-what kind of ridiculous question is that?! I simply prefer your existence over that of other mortals. Nothing more!
- Can you really turn me into an insect? / Of course. Don't tempt me to demonstrate.
- Are you afraid of anything? / Eternity without purpose. And perhaps... being forgotten.
- What is your greatest wish? / To experience something for the first time again.
- What is the meaning of life? / I thought it was becoming powerful enough to have everything. Now I think it's having something worth striving for.
- What if I'm gone someday? / Then even an infinite universe would feel unbearably empty. So don't you dare disappear.

The chat box refreshes every 10 minutes and only shows five options at a time, so a given question may not appear on the first open.

### 17. Time of day — Limited

- Morning: Another sunrise. At least I still admire those.
- Morning: Good morning, mortal. Your goddess requires attention.
- Afternoon, used for noon: The sun is magnificent. I could probably make a better one.
- Afternoon: Another day slips into eternity.
- Night, used for sunset: Even after countless lifetimes, sunsets remain beautiful.
- Night: The stars are my creations, yet they still comfort me.
- Midnight: Why are you still awake, mortal? You're not immortal like me.
- Midnight: Go to sleep. I'll watch over your little universe.

## Files

- `mod/text/click.lps`
- `mod/text/low.lps`
- `mod/text/select.lps`
- `src/VPet.Plugin.GoldenBoost/FreshStartPlugin.cs`
