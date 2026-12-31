using System;
using System.Collections.Generic;
using Arc;
using Arc.Api.BlockEntities;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Event.Player;
using Arc.Api.ItemGroups;
using Arc.Api.ObjectBuilder;
using Arc.Api.Recipes;
using Arc.Api.Registries;
using Arc.Api.ScreenHandler;
using Arc.Api.Util;
using ArcBackpacks.Achievements;
using ArcBackpacks.Blocks;
using ArcBackpacks.Crafting;
using ArcBackpacks.Menus;
using ArcBackpacks.Music;
using ArcBackpacks.Upgrades;
using ArcCurios;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Util.Io;

namespace ArcBackpacks;

public sealed class Backpacks : IModInitializer
{
    internal const int WornSlot = -1;
    private const string Mod = "arcbackpacks:";

    internal static BlockEntityType<BackpackBlockEntity> EntityType { get; private set; }
    internal static ScreenHandlerType<BackpackMenu> MenuType { get; private set; }
    internal static List<BackpackItem> Packs { get; } = new();
    internal static List<Item> Upgrades { get; } = new();

    private static ItemGroup s_group;

    public void OnInitialize()
    {
        s_group = ArcItemGroupBuilder.Build(new Identifier(Mod + "backpacks"), () => new ItemInstance(Packs[0]));
        Curios.RequestSlot(CurioSlots.Back);
        CraftingRecipeTypeRegistry.Register(new Identifier(Mod + "keep_data"), ReadKeepingData);
        CraftingRecipeTypeRegistry.Register(new Identifier(Mod + "dye_backpack"), json => new BackpackDyeRecipe());
        RegisterPacks();
        RegisterUpgrades();
        BackpackAchievements.Register();
        MenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(Mod + "backpack"),
            (syncId, inventory, buffer) => new BackpackMenu(inventory, buffer));
        BackpackOpening.Register();
        PlayerItemPickupEvents.Insert.Register(PackUpgrades.Collect);
        AttackBlockCallback.Event.Register(PackUpgrades.AttackBlock);
        AttackEntityCallback.Event.Register(PackUpgrades.AttackEntity);
        ServerEntityEvents.EntityLoad.Register(DroppedPacks.Watch);
        ServerEntityEvents.EntityUnload.Register(DroppedPacks.Forget);
        ServerTickEvents.EndWorldTick.Register(DroppedPacks.Tick);
        ServerTickEvents.EndServerTick.Register(PackSong.StopForgotten);
        ServerLifecycleEvents.ServerStopping.Register(server =>
        {
            DroppedPacks.Clear();
            PackSong.Clear();
        });
    }

    private static void RegisterPacks()
    {
        var builder = ArcBlockEntityTypeBuilder.Create(() => new BackpackBlockEntity());
        Register("leather_backpack", 27, 1, new ArcItemSettings());
        Register("iron_backpack", 54, 2, new ArcItemSettings());
        Register("gold_backpack", 81, 3, new ArcItemSettings());
        Register("diamond_backpack", 108, 5, new ArcItemSettings());
        Register("netherite_backpack", 120, 7, new ArcItemSettings().Fireproof());
        EntityType = Registry.Register(Registry.BlockEntityTypes, Mod + "backpack", builder.Build());

        void Register(string name, int capacity, int upgradeSlots, ArcItemSettings settings)
        {
            var block = Registry.Register(Registry.Blocks, Mod + name,
                ArcBlockSettings.Of(Material.Wool).Strength(0.8f).Sounds(SoundType.Cloth).NonOpaque()
                    .Apply(new BackpackBlock(capacity, upgradeSlots)));
            builder.AddBlock(block);
            BackpackItem pack = Registry.Register(Registry.Items, Mod + name,
                settings.MaxCount(1).Group(s_group).Apply(new BackpackItem(block)));
            Packs.Add(pack);
            CraftingSlots.AddPack(pack);
        }
    }

    private static void RegisterUpgrades()
    {
        Register("upgrade_base", new Item());
        RegisterBoth("pickup", advanced => new PickupUpgrade(advanced));
        RegisterBoth("magnet", advanced => new MagnetUpgrade(advanced));
        RegisterBoth("refill", advanced => new RefillUpgrade(advanced));
        RegisterBoth("filter", advanced => new FilterUpgrade(advanced));
        RegisterBoth("deposit", advanced => new DepositUpgrade(advanced));
        RegisterBoth("restock", advanced => new RestockUpgrade(advanced));
        RegisterBoth("void", advanced => new VoidUpgrade(advanced));
        RegisterBoth("feeding", advanced => new FeedingUpgrade(advanced));
        RegisterBoth("compacting", advanced => new CompactingUpgrade(advanced));
        RegisterBoth("swapper", advanced => new ToolSwapperUpgrade(advanced));
        RegisterBoth("smelting", advanced => new CookingUpgrade("smelting", advanced, FurnaceRecipesType.Smelting));
        RegisterBoth("smoking", advanced => new CookingUpgrade("smoking", advanced, FurnaceRecipesType.Smoking));
        RegisterBoth("blasting", advanced => new CookingUpgrade("blasting", advanced, FurnaceRecipesType.Blasting));
        Register("crafting_upgrade", new CraftingUpgrade());
        Register("stonecutter_upgrade", new StonecutterUpgrade());
        Register("jukebox_upgrade", new JukeboxUpgrade());
        Register("everlasting_upgrade", new EverlastingUpgrade());
        Register("inception_upgrade", new InceptionUpgrade());
        Register("iron_stack_upgrade", new StackUpgrade("iron_stack", 2));
        Register("gold_stack_upgrade", new StackUpgrade("gold_stack", 4));
        Register("diamond_stack_upgrade", new StackUpgrade("diamond_stack", 8));
        Register("netherite_stack_upgrade", new StackUpgrade("netherite_stack", 16));

        void RegisterBoth(string name, Func<bool, UpgradeItem> create)
        {
            Register(name + "_upgrade", create(false));
            CraftingSlots.AddAdvancedUpgrade(RegisterItem("advanced_" + name + "_upgrade", create(true)));
        }

        void Register(string name, Item item)
        {
            CraftingSlots.AddUpgrade(RegisterItem(name, item));
        }

        Item RegisterItem(string name, Item item)
        {
            Registry.Register(Registry.Items, Mod + name,
                new ArcItemSettings().MaxCount(16).Group(s_group).Apply(item));
            Upgrades.Add(item);
            return item;
        }
    }

    private static Recipe ReadKeepingData(JsonValue json)
    {
        ShapedRecipe recipe = CraftingRecipeTypeRegistry.ReadShaped(json);
        recipe.KeepTag = true;
        return recipe;
    }

    internal static ItemInstance PackAt(Player player, int slot)
    {
        if (slot == WornSlot)
            return WornBy(player);
        ItemInstance stack = player.Inventory.GetItem((uint)slot);
        return stack.GetItem() is BackpackItem ? stack : ItemInstance.Empty;
    }

    internal static int? FindPack(Player player)
    {
        for (int slot = WornSlot; slot < player.Inventory.GetContainerSize(); slot++)
        {
            if (!PackAt(player, slot).IsEmpty())
                return slot;
        }

        return null;
    }

    public static ItemInstance WornBy(Player player)
    {
        ItemInstance stack = Curios.Of(player)?.Get(CurioSlots.Back) ?? ItemInstance.Empty;
        return stack.GetItem() is BackpackItem ? stack : ItemInstance.Empty;
    }
}
