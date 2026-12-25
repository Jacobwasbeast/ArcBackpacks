using System;
using ArcBackpacks.Achievements;
using ArcBackpacks.Storage;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcBackpacks.Upgrades;

public sealed class DepositUpgrade : FilteredUpgrade
{
    internal DepositUpgrade(bool advanced) : base("deposit", advanced, UpgradeOptions.Depositing)
    {
    }

    public override bool UseOnContainer(PackHost host, UpgradeSettings settings, IContainer container)
    {
        bool moved = false;
        for (int i = 0; i < host.Space.Packs.Count; i++)
        {
            BackpackInventory inventory = host.Space.InventoryAt(i);
            for (uint slot = 0; slot < inventory.Size; slot++)
            {
                ItemInstance stack = inventory.GetItem(slot);
                if (stack.IsEmpty() || !settings.Allows(stack, container))
                    continue;
                moved |= Deposit(stack, container);
                if (stack.IsEmpty())
                    inventory.SetItem(slot, ItemInstance.Empty);
            }

            if (moved)
                inventory.SetChanged();
        }

        if (moved)
            BackpackAchievements.Award(host.Player, BackpackAchievements.Unloaded);
        return moved;
    }

    private static bool Deposit(ItemInstance stack, IContainer container)
    {
        bool moved = false;
        int offered = stack.GetMaxStackSize();
        while (!stack.IsEmpty() && offered > 0)
        {
            offered = Math.Min(offered, stack.GetCount());
            ItemInstance part = stack.Copy();
            part.SetCount(offered);
            int taken = offered - HopperBlockEntity.AddItem(null, container, part, null).GetCount();
            stack.Shrink(taken);
            moved |= taken > 0;
            if (taken == 0)
                offered /= 2;
        }

        return moved;
    }
}
