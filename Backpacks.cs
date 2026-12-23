using Arc;
using Arc.Api.BlockEntities;
using Arc.Api.ItemGroups;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.ScreenHandler;
using Arc.Api.Util;
using ArcCurios;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcBackpacks;

public sealed class Backpacks : ModInitializer
{
    internal const int WornSlot = -1;
    internal static BlockEntityType<BackpackBlockEntity> EntityType { get; private set; }
    internal static ScreenHandlerType<BackpackMenu> MenuType { get; private set; }
    internal static Item UpgradeBase { get; private set; }

    public void onInitialize()
    {
        Curios.RequestSlot(CurioSlots.Back);
        var builder = ArcBlockEntityTypeBuilder.create(() => new BackpackBlockEntity());
        Register("leather_backpack", 9, 1);
        Register("iron_backpack", 18, 2);
        Register("gold_backpack", 36, 3);
        Register("diamond_backpack", 72, 4);
        Register("netherite_backpack", 144, 5, new ArcItemSettings().fireproof());
        EntityType = Registry.register(Registry.BLOCK_ENTITY_TYPE, "arcbackpacks:backpack", builder.build());
        UpgradeBase = Registry.register(Registry.ITEM, "arcbackpacks:upgrade_base",
            new ArcItemSettings().group(ItemGroup.TOOLS).apply(new Item()));
        RegisterUpgrades("pickup", UpgradeKind.Pickup);
        RegisterUpgrades("magnet", UpgradeKind.Magnet);
        RegisterUpgrades("refill", UpgradeKind.Refill);
        MenuType = ScreenHandlerRegistry.registerExtended(new Identifier("arcbackpacks:backpack"),
            (syncId, inventory, buffer) => new BackpackMenu(inventory, buffer));
        BackpackOpening.Register();

        void Register(string name, int capacity, int upgradeSlots, ArcItemSettings settings = null)
        {
            string id = "arcbackpacks:" + name;
            var block = Registry.register(Registry.BLOCK, id,
                ArcBlockSettings.of(Material.Wool).strength(0.8f).sounds(SoundType.Cloth).nonOpaque()
                    .apply(new BackpackBlock(capacity, upgradeSlots)));
            builder.addBlock(block);
            Registry.register(Registry.ITEM, id,
                (settings ?? new ArcItemSettings()).maxCount(1).group(ItemGroup.TOOLS).apply(new BackpackItem(block)));
        }
    }

    private static void RegisterUpgrades(string name, UpgradeKind kind)
    {
        Registry.register(Registry.ITEM, "arcbackpacks:" + name + "_upgrade",
            new ArcItemSettings().maxCount(16).group(ItemGroup.TOOLS).apply(new UpgradeItem(kind, false)));
        Registry.register(Registry.ITEM, "arcbackpacks:advanced_" + name + "_upgrade",
            new ArcItemSettings().maxCount(16).group(ItemGroup.TOOLS).apply(new UpgradeItem(kind, true)));
    }

    internal static ItemInstance PackAt(Player player, int slot)
    {
        if (slot == WornSlot)
            return WornBy(player);
        ItemInstance stack = player.Inventory.GetItem((uint)slot);
        return stack.GetItem() is BackpackItem ? stack : ItemInstance.Empty;
    }

    public static ItemInstance WornBy(Player player)
    {
        ItemInstance stack = Curios.Of(player)?.Get(CurioSlots.Back) ?? ItemInstance.Empty;
        return stack.GetItem() is BackpackItem ? stack : ItemInstance.Empty;
    }
}
