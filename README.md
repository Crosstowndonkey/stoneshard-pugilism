# Pugilism, a Stoneshard mod

Fight with your bare hands. Pugilism adds a full skill tree for unarmed fighters to [Stoneshard](https://store.steampowered.com/app/625960/Stoneshard/): twelve skills, a trainer, two books, four fist weapons, and eight drinks that each do something different for a drunken boxer.

**[Download the latest version](https://github.com/Crosstowndonkey/stoneshard-pugilism/releases/latest)** · [Install with ModShardLauncher](#install-with-modshardlauncher-msl) · [Install with StoneForge](#install-with-stoneforge) · [How to start in the game](#how-to-start-in-the-game) · [Wiki](https://github.com/Crosstowndonkey/stoneshard-pugilism/wiki) · [Discord](https://discord.gg/AabyFdsP5p) · [Website](https://donkeyworkgames.com) · [Commissions](#want-a-mod-of-your-own)

<p>
<img src="docs/skill-tree.png" width="448" alt="The Pugilism skill tree in the abilities window">
</p>

The [wiki](https://github.com/Crosstowndonkey/stoneshard-pugilism/wiki) has every number: costs, cooldowns, formulas, prices and where to find things.

## What it adds

- **A real unarmed build.** In the normal game, Weapon Damage does nothing for bare hands. Once you know a Pugilism skill it counts, and every further skill makes your fists hit harder.
- **Rhythm.** Each unarmed strike that lands adds a stack, up to five, for more Accuracy and Crit Chance. It fades when you stop hitting. Haymaker spends it all on one big blow.
- **A trainer.** Ram, the drunkard in Osbrook, teaches the first four skills for 250 crowns. Characters you already have can go to him too.
- **Two books** for the other skills. The printer in Brynn sells the first. The second is rare.
- **Fist weapons** you wear as gloves, so both hands stay empty.
- **Magic fists.** Seal of Power works on punches and kicks.

<img src="docs/ram.png" width="1070" alt="Ram, the Osbrook drunkard, telling how he learned to fight">

It works best with both hands empty. With a shield, torch or lantern you punch 25% weaker, and the skills marked * can't be used. With any other weapon in hand, the tree does nothing.

| Tier | Skill | What it does |
|---|---|---|
| 1 | One-Two * | Two quick strikes. If both do damage, it's ready again sooner. |
| 1 | Gut Punch | A body blow that drains Energy and makes the target fumble. |
| 1 | Slip and Counter * | More Dodge. Attacks you dodge or that are fumbled raise your Counter Chance, and your counters hit harder. |
| 1 | Hard Knuckles | Armor Penetration and Armor Damage: better gloves give more. Also protects your arms, more with every second Pugilism skill. |
| 2 | Hip Throw * | Throws the target to the tile behind you, then hits it. Giants and things fixed in place can't be thrown. |
| 2 | Fighter's Guard | A stance with Dodge, Counter Chance and Control Resistance. It grows as you use the tree's skills. |
| 2 | Body Work | Hitting the same body part again and again injures it faster. |
| 2 | Drunken Boxing | Drink stops hurting your Accuracy and Dodge, and helps your Rhythm. Not when you're too drunk (Drunkenness IV). |
| 3 | Donkey Kick * | For two turns after Hip Throw: a hard kick at one enemy on the side the thrown one came from, three tiles wide and up to 2 tiles away. Knocks back 2 tiles and builds extra Rhythm. |
| 3 | Haymaker | One huge blow that grows with every stack of Rhythm. |
| 3 | Next Round * | Kills at full Rhythm give back Energy and shorten cooldowns. |
| 3 | Iron Body | Less damage taken and more Pain Resistance. |

<img src="docs/haymaker.png" width="578" alt="The Haymaker skill's description">

<details>
<summary><b>Fist weapons</b></summary>

<img src="docs/fist-weapon.png" width="475" alt="Knuckledusters with their unarmed damage">

Anyone can use them, trained or not. The bonus is for punches, not kicks, and comes on top of what gloves give for their Protection.

| Weapon | Tier | Bonus to punches |
|---|---|---|
| Studded Hand Wraps | 1 | +1 Damage |
| Cestus | 2 | +3 Damage |
| Knuckledusters | 3 | +5 Damage, +5% Stun Chance |
| Spiked Gauntlets | 4 | +6 Damage, +15% Bleed Chance |

Tailors can have the first two and smiths the other two. General merchants can have any of them. The better ones only turn up once the town likes you enough. You can also find them as loot.

The number in the tooltip counts the bonus and the Protection together. Worn-out gloves give less.

Ordinary gloves show what they add to your punches too, once you know a Pugilism skill.
</details>

<details>
<summary><b>Drinks, with Drunken Boxing</b></summary>

These work while you're drunk and fighting unarmed, up to Drunkenness III. Spirit works at IV too. The last drink you had sets the effect, but Spirit stays whatever you drink after it.

| Drink | Effect | Experience |
|---|---|---|
| Dark Ale | Abilities cost 15% less Energy | +5% |
| Mead | +25% Move and Control Resistance | +5% |
| Mannshire Fortified | +10% Counter Chance, and counters that land give extra Rhythm | +10% |
| Brynn Vermouth | +10% Crit Chance, and unarmed crits can daze | +10% |
| Elven Ice Wine | +8% Dodge, and no fumbling from drink | +15% |
| Brandy | Unarmed hits that land heal 1% of your Max Health | +15% |
| Mule Punch | Kicks get +40% Weapon Damage, knock enemies back 1 tile further, and come back 2 turns sooner. Knocking an enemy into something gives extra Rhythm | +15% |
| Spirit | +50% Weapon Damage and a lot of Rhythm, then a heavy price | +5% |

Mule Punch is the mod's own drink. You can't buy it, but anyone who knows Drunken Boxing can make it with a crafting kit or at a workbench: one Mannshire Fortified, Brynn Vermouth or Brandy, two fruits, and one bunch of berries or grapes.

When Spirit wears off you lose all your Energy and get a long hangover with no Rhythm and -25% Weapon Damage. Sleep helps, and so does the first Antitoxin.
</details>

## How to start in the game

1. Go to **Ram**, the drunkard in Osbrook, with 250 crowns. No character starts with Pugilism, so he's the only way in.
2. Choose **"Can you teach me something?"**, listen to his story, and pick the beginner lesson in Pugilism. He teaches Shields as well, so check which one you're paying for.
3. Open your abilities window and choose **Pugilism** under Weaponry. Spend ability points there, as in any other tree.
4. Put your weapon away and hit something.

The higher tiers open as you grow, as in the game's other weapon trees, or sooner with the books.

## Before you install

- You need **Stoneshard 0.9.4.25 on Steam for Windows, on the modbranch**. In Steam, right-click Stoneshard > Properties > Betas and choose `modbranch`. The game then shows a version ending in `-vm`.
- **Copy your saves.** Press Windows key + R, type `%LOCALAPPDATA%\StoneShard`, press Enter, and copy the folder `characters_v1` somewhere safe.
- **Playing with a ready-made `data.win`** that somebody gave you, with mods already in it? Installing Pugilism replaces that file, and its mods go with it. To keep them, you need their own `.sml` files, so you can add them all together.
- **Download one file** from the [latest release](https://github.com/Crosstowndonkey/stoneshard-pugilism/releases/latest). Ignore the two "Source code" files that GitHub adds. The same file works in both mod loaders:
  - `Pugilism.sml` is the normal version.
  - `Pugilism-DONG-Kick.sml` is the same mod, but Mighty Kick is called Mighty DONG Kick, a community joke, and Mule Punch is called Donkey Punch. Use one or the other, never both.

Then follow the steps for **one** of the two loaders. If you already use one, stay with it. If you're new to modding, StoneForge has fewer steps, but Pugilism has been played much more with ModShardLauncher.

Mods for both loaders run program code on your PC while they're being added, so only use mods you trust. All of this one's code is here to read.

**Linux and Steam Deck:** the game with Pugilism in it runs through Proton, but both loaders are made for Windows, so I can't promise the steps below work there.

## Install with ModShardLauncher (MSL)

**If you already use it:** put the `.sml` file in its `Mods` folder, load your `vanilla.win`, tick Pugilism together with your other mods, and save as you always do.

**If it's new to you** (about 10 minutes, once):

1. Download `msl.zip` from [ModShardLauncher's releases](https://github.com/ModShardTeam/ModShardLauncher/releases) and extract it.
2. Start `ModShardLauncher.exe` once and close it. It makes a folder called `Mods` next to itself. Put the `.sml` file in there. If Windows shows a blue "Windows protected your PC" box and you downloaded the program from the link above, click More info > Run anyway. If the program closes straight away by itself, install Microsoft's [.NET Desktop Runtime 6.0 (x64)](https://dotnet.microsoft.com/download/dotnet/6.0) and try again.
3. Close Stoneshard. In Steam, right-click Stoneshard > Manage > Browse local files. Rename `data.win` to `vanilla.win`. This is your normal game, so keep it. If Windows shows the file as just `data`, rename it to `vanilla`.
4. Start `ModShardLauncher.exe`. Click the anvil on the left, then the folder button at the top left, and choose `vanilla.win`. It can look frozen for a while.
5. Tick the box next to Pugilism.
6. Click the save button and save in the Stoneshard folder as `data.win`. Type the full name, with `.win`.
7. Close ModShardLauncher and start the game from Steam.

**To update:** replace the file in `Mods`, then do steps 4 to 7 again. Always load `vanilla.win`, never the `data.win` that already has mods in it. After a Stoneshard update your old `vanilla.win` is out of date, so start again from step 3 with the new `data.win`.

**To remove it:** delete `data.win` and rename `vanilla.win` back to `data.win`. Read [the note about saves](#removing-the-mod-and-your-saves) first.

## Install with StoneForge

1. Install [StoneForge](https://github.com/StoneForgeTeam/StoneForge#install) by following its own steps. It needs the .NET 10 Windows Desktop Runtime (x64), and you don't need ModShardLauncher as well. If your `data.win` was already modded with ModShardLauncher, put the normal one back first.
2. In Steam, right-click Stoneshard > Manage > Browse local files, and open the `mods` folder.
3. Put the `.sml` file straight into `mods`, not in a folder of its own.
4. Start the game from Steam. The first start takes longer, because StoneForge is adding the mod.
5. Check that Pugilism is on in the **Mods** window on the main menu.

If it doesn't show up, the reason is in `dotnet\msl-patch.log` in the Stoneshard folder. The usual one is that the game isn't on the modbranch.

**To update:** replace the file in `mods` and restart the game.

**To remove it:** switch it off in the **Mods** window, or delete the file, and restart. Read the note below first.

## Removing the mod, and your saves

Don't save a Pugilism character in a game without the mod. Saving there removes the Pugilism skills, the points spent on them, the books and the fist weapons for good. To get a character back as it was, put your copy of `characters_v1` back.

A Stoneshard update can switch your mods off. Wait for a version of Pugilism made for the new game version before you go on with a Pugilism character.

## Works with other mods

Tested with UI+ 2.3.1, loaded before or after it. Other mods that change unarmed combat or the same tooltips may clash. The mod's text is in Russian when the game is set to Russian, and in English in every other language.

## Questions and bugs

Come and chat on the [Donkeywork Games Discord](https://discord.gg/AabyFdsP5p), or [open an issue](https://github.com/Crosstowndonkey/stoneshard-pugilism/issues/new/choose) here. Say which mod loader you use and which other mods you have.

## Want a mod of your own?

**Donkeywork Games takes commissions:**

- **Game mods**, for Stoneshard, Factorio and other games that can be modded
- **Pixel art**: sprites, icons and stream art
- **Software**: tools, scripts and Discord bots
- **Websites**, built and put online

Email your idea to **[admin@donkeyworkgames.com](mailto:admin@donkeyworkgames.com)** or ask on [Discord](https://discord.gg/AabyFdsP5p). See more of my work at **[donkeyworkgames.com](https://donkeyworkgames.com)**, including my own game, [Coin & Contract: Brackenmarch](https://crosstowndonkey.itch.io/brackenmarch).

## Credits

- Russian translation: xenofite

## Building it yourself

`python3 tools/build.py MSL_FOLDER` makes `dist/Pugilism.sml`. The start of [tools/build.py](tools/build.py) says what you need. The mod is one C# file, [Pugilism.cs](mod/Pugilism/Pugilism.cs), with its scripts, pictures and sounds beside it.

## License

[MIT](LICENSE) for the mod's code, pictures and sounds. This is an unofficial fan mod. Stoneshard belongs to Ink Stains Games, and so does the game's art in the screenshots. None of the game's files are included here.
