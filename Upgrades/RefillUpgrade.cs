using System;
using ArcBackpacks.Menus;
using ArcBackpacks.Storage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Upgrades;

public sealed class RefillUpgrade : FilteredUpgrade
{
    private const int MainSlots = 36;
    private const uint OffHandSlot = 40;

    internal RefillUpgrade(bool advanced) : base("refill", advanced, UpgradeOptions.None)
    {
    }

    public override int FilterRows => FilterColumns - 1;
    public override bool PicksSlots => Advanced;
    public override int Interval => 5;

    public override void Tick(PackHost host, BackpackStorage pack, int slot)
    {
        if (host.Player == null || host.Player.ContainerMenu is BackpackMenu)
            return;
        UpgradeSettings settings = pack.Upgrades.SettingsAt(slot);
        Inventory inventory = host.Player.Inventory;
        for (int i = 0; i < settings.FilterSize; i++)
        {
            Item item = settings.FilterAt(i);
            if (item == null)
                continue;
            int target = settings.TargetAt(i);
            if (target == (int)RefillTarget.Any)
                RefillAnywhere(host.Player, host.Space, item);
            else
                RefillSlot(inventory, SlotFor(inventory, target), host.Space, item);
        }
    }

    private static uint SlotFor(Inventory inventory, int target)
    {
        return target switch
        {
            (int)RefillTarget.MainHand => (uint)inventory.Selected,
            (int)RefillTarget.OffHand => OffHandSlot,
            _ => (uint)(target - (int)RefillTarget.Hotbar)
        };
    }

    private static void RefillAnywhere(ServerPlayer player, PackSpace space, Item item)
    {
        Inventory inventory = player.Inventory;
        int missing = item.GetMaxStackSize() - CountOf(inventory.Carried, item) -
                      CountOf(inventory.GetItem(OffHandSlot), item);
        for (uint slot = 0; slot < MainSlots; slot++)
            missing -= CountOf(inventory.GetItem(slot), item);
        if (missing <= 0 || !space.Has(item))
            return;
        for (uint slot = 0; slot < MainSlots && missing > 0; slot++)
        {
            if (CountOf(inventory.GetItem(slot), item) != 0)
                missing -= Fill(inventory, slot, space, item, missing);
        }

        for (uint slot = 0; slot < MainSlots && missing > 0 && space.Has(item); slot++)
        {
            if (inventory.GetItem(slot).IsEmpty())
                missing -= Fill(inventory, slot, space, item, missing);
        }
    }

    private static void RefillSlot(Inventory inventory, uint slot, PackSpace space, Item item)
    {
        ItemInstance held = inventory.GetItem(slot);
        if (held.IsEmpty() || (held.GetItem() == item && held.GetCount() < held.GetMaxStackSize()))
            Fill(inventory, slot, space, item, item.GetMaxStackSize());
    }

    private static int CountOf(ItemInstance stack, Item item)
    {
        return !stack.IsEmpty() && stack.GetItem() == item ? stack.GetCount() : 0;
    }

    private static int Fill(Inventory inventory, uint slot, PackSpace space, Item item, int most)
    {
        int filled = 0;
        for (int i = 0; i < space.Packs.Count && filled < most; i++)
            filled += Fill(inventory, slot, space.InventoryAt(i), item, most - filled);
        return filled;
    }

    private static int Fill(Inventory inventory, uint slot, BackpackInventory contents, Item item, int most)
    {
        int filled = 0;
        for (uint from = 0; from < contents.Size && filled < most; from++)
        {
            ItemInstance stored = contents.GetItem(from);
            if (CountOf(stored, item) == 0)
                continue;
            ItemInstance held = inventory.GetItem(slot);
            if (!held.IsEmpty() && (!held.SameItem(stored) || !ItemInstance.TagMatches(held, stored)))
                continue;
            int amount = Math.Min(most - filled, stored.GetMaxStackSize() - held.GetCount());
            if (amount <= 0)
                break;
            ItemInstance taken = contents.RemoveItem(from, Math.Min(amount, stored.GetCount()));
            filled += taken.GetCount();
            if (held.IsEmpty())
                inventory.SetItem(slot, taken);
            else
                held.Grow(taken.GetCount());
        }

        return filled;
    }
}
