# ArcBackpacks

ArcBackpacks adds wearable, placeable backpacks with upgrades to Consoles Forever.

## Backpacks

Craft the nine-slot leather pack with string in the top corners, a chest in the center and leather in the remaining six squares. At a smithing table, put your current pack on the left and stack the required materials on the right. Each upgrade doubles storage and keeps the contents.

| Upgrade | Material | Slots |
| --- | --- | ---: |
| Leather to iron | 1 iron block | 18 |
| Iron to gold | 2 gold blocks | 36 |
| Gold to diamond | 4 diamond blocks | 72 |
| Diamond to netherite | 1 netherite ingot | 144 |

Wear a pack in the back slot beside your inventory. There are five ways to open one:

- Press B for the pack you're wearing, or the first one in your inventory. The key and a controller button can be set in the controls menu.
- Press the backpack tab on the left of your inventory. The chest tab in the pack takes you back.
- Use a pack in your hand.
- Right-click a pack in your inventory, or press X on a controller.
- Use a placed pack.

Press the eye beside a worn pack to hide it on your player. It still opens and its upgrades still work.

Sneak while using the pack on a block to place it. Breaking it drops the filled pack when block drops are enabled. A backpack cannot hold another backpack.

The buttons beside the inventory sort the pack and store items it already holds. Press F1 to sort and Page Up to store, or click the right stick and press LT on a controller.

Contents are saved with the world and the pack carries only an ID, so a pack moved to another world opens empty.

## Upgrades

Upgrades go in the slots on the pack's second page. Leather holds one, and each better pack holds one more.

| Upgrade | What it does | Recipe |
| --- | --- | --- |
| Pickup | Items you pick up go into the pack first | Upgrade base, sticky piston, 2 string, 3 redstone |
| Magnet | Pulls items within 3 blocks into the pack, or 5 when advanced | Pickup upgrade, 3 iron ingots, 2 ender pearls, redstone, lapis lazuli |
| Refill | Keeps a full stack of each listed item in your inventory | Upgrade base, 2 iron ingots, ender pearl, 2 redstone, chest |

The upgrade base is leather with 4 iron ingots and 4 string. Add a gold block to any upgrade at a smithing table to make it advanced. Advanced upgrades have a bigger filter. Pickup and Magnet can also match every item from the same mod, and Refill can keep an item in a chosen slot.

Pickup and Magnet filters can block the listed items, allow only those, or allow only what the pack already holds.

## Build

Build the game's Release client first. Place ArcCurios and ArcBackpacks next to each other inside ArcMods, with ArcLoader, ArcLoaderAPI and ConsolesForever beside ArcMods.

Run `dotnet build -c Release` with .NET 10 from ArcBackpacks. The build also compiles ArcCurios. Each mod has its own `bin/Release/net10.0` output. Keep the two mod folders separate and load both with Arc API.

## License

GNU General Public License, version 3 or later. See [LICENSE](LICENSE).
