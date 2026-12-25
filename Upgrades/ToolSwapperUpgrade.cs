using ArcBackpacks.Storage;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Items.Tools;

namespace ArcBackpacks.Upgrades;

public sealed class ToolSwapperUpgrade : FilteredUpgrade
{
    internal ToolSwapperUpgrade(bool advanced) : base("swapper", advanced, UpgradeOptions.Listing)
    {
    }

    public override void AttackBlock(PackHost host, UpgradeSettings settings, BlockState state)
    {
        Swap(host, settings, stack => stack.GetItem() is DiggerItem or ShearsItem or SwordItem
            ? stack.GetDestroySpeed(state) + (stack.CanDestroySpecial(state) ? 1.0f : 0.0f)
            : 1.0f);
    }

    public override void AttackEntity(PackHost host, UpgradeSettings settings, Entity target)
    {
        if (Advanced && target is LivingEntity)
            Swap(host, settings, Damage);
    }

    private static void Swap(PackHost host, UpgradeSettings settings, System.Func<ItemInstance, float> rate)
    {
        ItemInstance held = host.Player.GetItemInHand(InteractionHand.MainHand);
        if (!held.IsEmpty() && !IsTool(held))
            return;
        float best = held.IsEmpty() ? 1.0f : rate(held);
        BackpackInventory from = null;
        uint chosen = 0;
        for (int i = 0; i < host.Space.Packs.Count; i++)
        {
            BackpackInventory inventory = host.Space.InventoryAt(i);
            for (uint slot = 0; slot < inventory.Size; slot++)
            {
                ItemInstance stack = inventory.GetItem(slot);
                if (stack.IsEmpty() || !IsTool(stack) || !settings.Allows(stack, inventory))
                    continue;
                float value = rate(stack);
                if (value <= best)
                    continue;
                best = value;
                from = inventory;
                chosen = slot;
            }
        }

        if (from == null)
            return;
        ItemInstance tool = from.GetItem(chosen);
        from.SetItem(chosen, held);
        host.Player.Inventory.SetItem((uint)host.Player.Inventory.Selected, tool);
    }

    private static bool IsTool(ItemInstance stack)
    {
        return stack.GetItem() is DiggerItem or SwordItem or ShearsItem;
    }

    private static float Damage(ItemInstance stack)
    {
        return stack.GetItem().GetDefaultAttributeModifiers(EquipmentSlot.Mainhand)
            .TryGetValue(AttributeId.AttackDamage, out AttributeModifier modifier)
            ? 1.0f + (float)modifier.Amount
            : 1.0f;
    }
}
