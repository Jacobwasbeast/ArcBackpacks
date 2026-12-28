# ArcBackpacks

ArcBackpacks adds wearable, placeable backpacks with upgrades to Consoles Forever.

## Backpacks

Craft the leather pack with string in the top corners, a chest in the center and leather in the remaining six squares. To make the next pack, put your current one in the center of a crafting table and surround it with eight of the material below. A diamond pack becomes a netherite pack at a smithing table. The contents, upgrades and color stay with the pack.

| Pack | Made with | Slots | Upgrades |
| --- | --- | ---: | ---: |
| Leather | 6 leather, 2 string, chest | 27 | 1 |
| Iron | 8 iron ingots | 54 | 2 |
| Gold | 8 gold ingots | 81 | 3 |
| Diamond | 8 diamonds | 108 | 5 |
| Netherite | 1 netherite ingot, smithing table | 120 | 7 |

Craft a pack with one or more dyes to color its cloth. Dyes mix the way they do on leather armor. Legacy crafting has a backpack section in its dye tab.

To wear a pack, press the ring on your picture in the inventory and put it in the back slot. There are five ways to open one:

- Press B for the pack you're wearing, or the first one in your inventory. The key and a controller button can be set in the controls menu.
- Press the backpack tab on the left of your inventory. The chest tab in the pack takes you back.
- Use a pack in your hand.
- Right-click a pack in your inventory, or press X on a controller.
- Use a placed pack.

Press the eye beside a worn pack to hide it on your player. It still opens and its upgrades still work.

Sneak while using the pack on a block to place it. Breaking it drops the filled pack when block drops are enabled. A backpack can hold other backpacks only with an Inception Upgrade.

The two buttons at the top of the pack sort it and store items it already holds. Press F1 to sort and Page Up to store, or click the right stick and press LT on a controller.

Contents are saved with the world and the pack carries only an ID, so a pack moved to another world opens empty.

## Upgrades

Put upgrades in the slots on the left of the pack. Each one adds a tab on the right with its settings. On a controller, LB and RB move between them. On a touch screen, each upgrade has its own page along the top: tap an empty one with an upgrade selected to put it in.

Every upgrade below needs an upgrade base, which is leather with 4 iron ingots and 4 string.

| Upgrade | What it does | Also needs |
| --- | --- | --- |
| Pickup | Items you pick up go into the pack first | Sticky piston, 2 string, 3 redstone |
| Magnet | Pulls in items within 3 blocks, or 5 when advanced | Pickup upgrade in place of the base, 3 iron ingots, 2 ender pearls, redstone, lapis lazuli |
| Refill | Keeps a full stack of each listed item in your inventory | 2 iron ingots, ender pearl, 2 redstone, chest |
| Filter | Chooses what hoppers can put in and take out of a placed pack | 4 redstone, 4 string |
| Deposit | Sneak and use the pack on a container to empty the pack into it | Piston, 2 iron ingots, 2 redstone, chest |
| Restock | Sneak and use the pack on a container to fill the pack from it | Sticky piston, 2 iron ingots, 2 redstone, chest |
| Void | Destroys listed items | Ender pearl, 3 obsidian, 2 redstone |
| Feeding | Feeds you from the pack | Golden carrot, golden apple, glistering melon slice, ender pearl |
| Compacting | Crafts items into their blocks | 2 iron ingots, 4 pistons, 2 redstone |
| Tool Swapper | Puts the right tool in your hand when you hit something | Wooden sword, pickaxe, axe and shovel, 2 iron ingots, 2 redstone |
| Smelting, Smoking, Blasting | A furnace, smoker or blast furnace in the pack | The matching block, 3 iron ingots, 4 redstone |
| Crafting | A crafting table in the pack | Crafting table, 2 iron ingots, chest |
| Stonecutter | A stonecutter in the pack | Stonecutter, 2 iron ingots, redstone |
| Jukebox | Plays a music disc while you carry the pack | Jukebox, 2 iron ingots, redstone |
| Everlasting | A dropped pack never burns or disappears | 6 end crystals, 2 nether stars |
| Inception | Lets the pack hold other packs | Nether star, 3 diamonds, 4 eyes of ender |
| Iron Stack | Each slot holds 2 times as many items | 4 iron blocks |

Surround a stack upgrade with 4 gold blocks for 4 times, then 4 diamond blocks for 8 times. A netherite ingot at a smithing table makes it 16 times.

Pickup to Blasting in the table also have an advanced version, made from the basic one with a diamond, 2 gold ingots and 3 redstone. It has a bigger filter and more settings. Advanced Refill can keep an item in a chosen slot, and the advanced furnaces take items and fuel from the pack by themselves.

## Achievements and hints

The Backpacks tab in the achievements menu has 12 achievements. The game's usual rules apply, so worlds that have been in creative mode do not count.

Hints explain your first pack, upgrade, worn pack and placed pack. Each shows once per profile and follows the game's Hints setting. "What's This?" describes every pack and upgrade.

## Build

Build the game's Release client first. Place ArcCurios and ArcBackpacks next to each other inside ArcMods, with ArcLoader, ArcLoaderAPI and ConsolesForever beside ArcMods.

Run `dotnet build -c Release` with .NET 10 from ArcBackpacks. The build also compiles ArcCurios. Each mod has its own `bin/Release/net10.0` output. Keep the two mod folders separate and load both with Arc API.

## License

GNU General Public License, version 3 or later. See [LICENSE](LICENSE).
