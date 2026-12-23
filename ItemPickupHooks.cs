using Arc;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcBackpacks;

[Mixin(typeof(ItemEntity))]
public static class ItemPickupHooks
{
    [Redirect(nameof(ItemEntity.PlayerTouch), "Inventory::Add(ItemInstance)")]
    public static bool StoreFirst(Inventory inventory, ItemInstance stack)
    {
        bool stored = inventory.Player is ServerPlayer player && UpgradeEffects.PickUp(player, stack);
        return stack.IsEmpty() ? stored : inventory.Add(stack) || stored;
    }
}
