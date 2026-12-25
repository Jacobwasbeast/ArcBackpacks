using System;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcBackpacks.Menus;

internal static class LargeStackClicks
{
    private const int LeftButton = 0;

    internal static bool Handles(ClickType type) => type is ClickType.Pickup or ClickType.Swap;

    internal static ItemInstance Click(Slot slot, int button, ClickType type, Player player)
    {
        ItemInstance before = slot.GetItem().IsEmpty() ? ItemInstance.Empty : slot.GetItem().Copy();
        before.SetCount(Math.Min(before.GetCount(), before.GetMaxStackSize()));
        if (type == ClickType.Pickup)
            PickUp(slot, button == LeftButton, player);
        else
            SwapWithHotbar(slot, button, player.Inventory);
        return before;
    }

    private static void PickUp(Slot slot, bool all, Player player)
    {
        Inventory inventory = player.Inventory;
        ItemInstance stored = slot.GetItem();
        ItemInstance carried = inventory.Carried;
        if (carried.IsEmpty())
        {
            if (!stored.IsEmpty() && slot.MayPickup(player))
                inventory.SetCarried(Take(slot, all));
        }
        else if (stored.IsEmpty() || SimpleContainer.IsSameItem(stored, carried))
        {
            if (slot.MayPlace(carried))
                Put(slot, carried, all ? carried.GetCount() : 1);
        }
        else if (slot.MayPlace(carried) && stored.GetCount() <= stored.GetMaxStackSize())
        {
            slot.Set(carried);
            inventory.SetCarried(stored);
        }

        slot.SetChanged();
    }

    private static void SwapWithHotbar(Slot slot, int button, Inventory inventory)
    {
        if (button is < 0 or >= BackpackMenu.HotbarSize)
            return;
        var hotbar = (uint)button;
        ItemInstance stored = slot.GetItem();
        ItemInstance held = inventory.GetItem(hotbar);
        if (held.IsEmpty())
        {
            if (!stored.IsEmpty())
                inventory.SetItem(hotbar, Take(slot, true));
        }
        else if (slot.MayPlace(held) && (stored.IsEmpty() || SimpleContainer.IsSameItem(stored, held)))
        {
            Put(slot, held, held.GetCount());
            if (held.IsEmpty())
                inventory.SetItem(hotbar, ItemInstance.Empty);
        }
        else if (slot.MayPlace(held) && stored.GetCount() <= stored.GetMaxStackSize())
        {
            slot.Set(held);
            inventory.SetItem(hotbar, stored);
        }
    }

    private static ItemInstance Take(Slot slot, bool all)
    {
        ItemInstance stored = slot.GetItem();
        int most = Math.Min(stored.GetCount(), stored.GetMaxStackSize());
        ItemInstance taken = slot.Remove(all ? most : (most + 1) / 2);
        if (stored.IsEmpty())
            slot.Set(ItemInstance.Empty);
        return taken;
    }

    private static void Put(Slot slot, ItemInstance from, int most)
    {
        ItemInstance stored = slot.GetItem();
        int amount = Math.Min(most, slot.GetMaxStackSize(from) - (stored.IsEmpty() ? 0 : stored.GetCount()));
        if (amount <= 0)
            return;
        if (stored.IsEmpty())
        {
            slot.Set(from.Split(amount));
            return;
        }

        from.Shrink(amount);
        stored.Grow(amount);
    }
}
