using System.Collections.Generic;
using Arc.Api.Achievements;
using Arc.Api.Registries;
using Arc.Api.Util;
using ArcBackpacks.Blocks;
using ArcBackpacks.Menus;
using ArcBackpacks.Stations;
using ArcBackpacks.Storage;
using ArcBackpacks.Upgrades;
using ArcCurios;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Server.Players;
using ConsolesForever.Stats;

namespace ArcBackpacks.Achievements;

internal static class BackpackAchievements
{
    private const string Mod = "arcbackpacks:";
    private const int TallStack = 1024;
    private const int Blue = 0x3C44AA;
    private static readonly Dictionary<Item, Stat> s_made = new();
    private static readonly Dictionary<string, Stat> s_stations = new();
    private static AchievementPage s_page;
    private static Achievement s_worn;
    private static Achievement s_dyed;
    private static Achievement s_upgraded;
    private static Achievement s_nested;
    private static Achievement s_tallStack;
    private static Achievement s_filled;

    internal static Achievement Fed { get; private set; }
    internal static Achievement Unloaded { get; private set; }
    internal static Achievement PlayedDisc { get; private set; }

    internal static void Register()
    {
        BackpackItem leather = Backpacks.Packs[0];
        BackpackItem largest = Backpacks.Packs[^1];
        s_page = ArcAchievements.RegisterPage(new Identifier(Mod + "backpacks"), new ItemInstance(leather));
        s_made.Add(leather, Add("first_backpack", leather));
        var blue = new ItemInstance(leather);
        BackpackItem.SetColour(blue, Blue);
        s_worn = Add("wear_backpack", blue);
        s_dyed = Add("dye_backpack", Registry.Items.Get(new Identifier("minecraft:red_dye")));
        s_upgraded = Add("first_upgrade", Find("upgrade_base"));
        AddTiers(largest);
        AddWorkshop();
        Fed = Add("fed_by_backpack", Find("feeding_upgrade"));
        Unloaded = Add("unload_backpack", Find("deposit_upgrade"));
        PlayedDisc = Add("backpack_music", Find("jukebox_upgrade"));
        s_nested = Add("nested_backpack", Find("inception_upgrade"));
        s_tallStack = Add("tall_stack", Find("netherite_stack_upgrade"));
        s_filled = Add("full_upgrades", Find("everlasting_upgrade"));
        CurioChangeCallback.Event.Register(CurioChanged);
    }

    internal static void Award(Player player, Stat stat)
    {
        if (player is ServerPlayer server && !server.HasDisconnected())
            ArcAchievements.Award(server, stat);
    }

    internal static void Crafted(Player player, ItemInstance pack)
    {
        Award(player, WasInGrid(player, pack.GetItem()) ? s_dyed : s_made[pack.GetItem()]);
    }

    internal static void Dyed(Player player) => Award(player, s_dyed);

    internal static void Installed(Player player, UpgradeItem upgrade, UpgradeInventory upgrades)
    {
        Award(player, s_upgraded);
        if (upgrade.StationName != null && s_stations.TryGetValue(upgrade.StationName, out Stat station))
            Award(player, station);
        if (upgrades.Size >= Backpacks.Packs[^1].UpgradeSlots && upgrades.IsFull())
            Award(player, s_filled);
    }

    internal static void Closed(Player player, BackpackInventory contents)
    {
        if (contents.HasPacks())
            Award(player, s_nested);
        for (uint slot = 0; slot < contents.Size; slot++)
        {
            if (contents.GetItem(slot).GetCount() < TallStack)
                continue;
            Award(player, s_tallStack);
            return;
        }
    }

    private static void AddTiers(Item icon)
    {
        var steps = new AchievementStep[Backpacks.Packs.Count - 1];
        for (int tier = 1; tier < Backpacks.Packs.Count; tier++)
        {
            BackpackItem pack = Backpacks.Packs[tier];
            Stat made = ArcAchievements.RegisterStat(
                new Identifier(Mod + "made_" + Registry.Items.GetId(pack).GetPath()));
            s_made.Add(pack, made);
            steps[tier - 1] = new AchievementStep(new ItemInstance(pack), made);
        }

        Add("every_backpack", icon).SetGoal(new AchievementGoal(steps));
    }

    private static void AddWorkshop()
    {
        Add("backpack_workshop", Find("crafting_upgrade")).SetGoal(new AchievementGoal(
            Station("crafting_upgrade", CraftingStation.Kind),
            Station("stonecutter_upgrade", StonecutterStation.Kind),
            Station("smelting_upgrade", "smelting", "smoking", "blasting")));

        static AchievementStep Station(string icon, params string[] names)
        {
            Stat installed = ArcAchievements.RegisterStat(new Identifier(Mod + "installed_" + names[0]));
            foreach (string name in names)
                s_stations.Add(name, installed);
            return new AchievementStep(new ItemInstance(Find(icon)), installed);
        }
    }

    private static Achievement Add(string name, Item icon) => Add(name, new ItemInstance(icon));

    private static Achievement Add(string name, ItemInstance icon)
    {
        return ArcAchievements.Register(new Identifier(Mod + name), s_page, new Achievement(icon));
    }

    private static Item Find(string name) => Registry.Items.Get(new Identifier(Mod + name));

    private static void CurioChanged(Player player, CurioSlotType type, int index, ItemInstance previous,
        ItemInstance current)
    {
        if (current.GetItem() is BackpackItem && previous.GetItem() is not BackpackItem)
            Award(player, s_worn);
    }

    private static bool WasInGrid(Player player, Item item)
    {
        CraftingContainer grid = player.ContainerMenu switch
        {
            BackpackMenu menu => (menu.Station as CraftingStation)?.Grid,
            CraftingMenu menu => menu.CraftSlots,
            InventoryMenu menu => menu.CraftSlots,
            _ => null
        };
        for (uint slot = 0; slot < (grid?.GetContainerSize() ?? 0); slot++)
        {
            if (grid.GetItem(slot).GetItem() == item)
                return true;
        }

        return false;
    }
}
