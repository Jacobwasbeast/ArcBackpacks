using Arc;
using Arc.Api.BlockEntities;
using Arc.Api.Event.Player;
using Arc.Api.ItemGroups;
using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using Arc.Api.Recipes;
using Arc.Api.ScreenHandler;
using Arc.Api.Util;
using ArcCurios;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcBackpacks;

public sealed class Backpacks : IModInitializer
{
    internal const int WornSlot = -1;
    internal static BlockEntityType<BackpackBlockEntity> EntityType { get; private set; }
    internal static ScreenHandlerType<BackpackMenu> MenuType { get; private set; }
    internal static Item UpgradeBase { get; private set; }

    public void OnInitialize()
    {
        Curios.RequestSlot(CurioSlots.Back);
        SmithingRecipeRegistry.RegisterCounted(new Identifier("arcbackpacks:smithing"));
        var builder = ArcBlockEntityTypeBuilder.Create(() => new BackpackBlockEntity());
        Register("leather_backpack", 9, 1);
        Register("iron_backpack", 18, 2);
        Register("gold_backpack", 36, 3);
        Register("diamond_backpack", 72, 4);
        Register("netherite_backpack", 144, 5, new ArcItemSettings().Fireproof());
        EntityType = Registry.Register(Registry.BlockEntityTypes, "arcbackpacks:backpack", builder.Build());
        UpgradeBase = Registry.Register(Registry.Items, "arcbackpacks:upgrade_base",
            new ArcItemSettings().Group(ItemGroup.Tools).Apply(new Item()));
        RegisterUpgrades("pickup", UpgradeKind.Pickup);
        RegisterUpgrades("magnet", UpgradeKind.Magnet);
        RegisterUpgrades("refill", UpgradeKind.Refill);
        MenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier("arcbackpacks:backpack"),
            (syncId, inventory, buffer) => new BackpackMenu(inventory, buffer));
        BackpackOpening.Register();
        PlayerItemPickupEvents.Insert.Register(UpgradeEffects.PickUp);

        void Register(string name, int capacity, int upgradeSlots, ArcItemSettings settings = null)
        {
            string id = "arcbackpacks:" + name;
            var block = Registry.Register(Registry.Blocks, id,
                ArcBlockSettings.Of(Material.Wool).Strength(0.8f).Sounds(SoundType.Cloth).NonOpaque()
                    .Apply(new BackpackBlock(capacity, upgradeSlots)));
            builder.AddBlock(block);
            Registry.Register(Registry.Items, id,
                (settings ?? new ArcItemSettings()).MaxCount(1).Group(ItemGroup.Tools).Apply(new BackpackItem(block)));
        }
    }

    private static void RegisterUpgrades(string name, UpgradeKind kind)
    {
        Registry.Register(Registry.Items, "arcbackpacks:" + name + "_upgrade",
            new ArcItemSettings().MaxCount(16).Group(ItemGroup.Tools).Apply(new UpgradeItem(kind, false)));
        Registry.Register(Registry.Items, "arcbackpacks:advanced_" + name + "_upgrade",
            new ArcItemSettings().MaxCount(16).Group(ItemGroup.Tools).Apply(new UpgradeItem(kind, true)));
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
