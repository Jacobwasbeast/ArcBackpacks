using System;
using System.Collections.Generic;
using ArcBackpacks.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;

namespace ArcBackpacks.Storage;

public sealed class BackpackInventory : StoredContainer
{
    private const string BoxItems = "Items";

    internal BackpackInventory(BackpackStorage storage, int size) : base("Backpack", storage, size)
    {
    }

    public static BackpackInventory Open(ServerLevel level, ItemInstance pack)
    {
        return BackpackStorage.Open(level, pack).Inventory;
    }

    public override bool CanPlaceItem(int slot, ItemInstance item)
    {
        if (item.GetItem() is BackpackItem)
            return Storage.Accepts(item);
        return !BoxHoldsPack(item);
    }

    public override ItemInstance AddItem(ItemInstance item)
    {
        ItemInstance rest = item.Copy();
        Insert(rest);
        return rest.IsEmpty() ? ItemInstance.Empty : rest;
    }

    public int LimitFor(ItemInstance item)
    {
        int most = item.GetMaxStackSize();
        return most == 1 ? 1 : most * Storage.Upgrades.StackFactor;
    }

    public void Sort()
    {
        var merged = new List<ItemInstance>();
        for (uint slot = 0; slot < Size; slot++)
        {
            ItemInstance stack = GetItem(slot);
            for (int i = 0; i < merged.Count && !stack.IsEmpty(); i++)
                Pour(stack, merged[i]);
            if (!stack.IsEmpty())
                merged.Add(stack);
        }

        merged.Sort(Compare);
        Items.Clear();
        for (int slot = 0; slot < merged.Count; slot++)
            Items.Set((uint)slot, merged[slot]);
        SetChanged();
    }

    internal int Insert(ItemInstance stack)
    {
        int moved = Merge(stack);
        return moved + Fill(stack);
    }

    internal int Merge(ItemInstance stack)
    {
        int moved = 0;
        if (stack.GetMaxStackSize() == 1)
            return 0;
        for (uint slot = 0; slot < Size && !stack.IsEmpty(); slot++)
            moved += Pour(stack, GetItem(slot));
        if (moved != 0)
            SetChanged();
        return moved;
    }

    internal int Fill(ItemInstance stack)
    {
        int moved = 0;
        if (stack.IsEmpty() || !CanPlaceItem(0, stack))
            return 0;
        for (uint slot = 0; slot < Size && !stack.IsEmpty(); slot++)
        {
            if (!GetItem(slot).IsEmpty())
                continue;
            int amount = Math.Min(stack.GetCount(), LimitFor(stack));
            moved += amount;
            SetItem(slot, stack.Split(amount));
        }

        return moved;
    }

    internal int RoomFor(ItemInstance stack)
    {
        int empty = CanPlaceItem(0, stack) ? LimitFor(stack) : 0;
        int wanted = stack.GetCount();
        int room = 0;
        for (uint slot = 0; slot < Size && room < wanted; slot++)
        {
            ItemInstance stored = GetItem(slot);
            if (stored.IsEmpty())
                room += empty;
            else if (IsSameItem(stored, stack))
                room += Math.Max(0, LimitFor(stored) - stored.GetCount());
        }

        return Math.Min(room, wanted);
    }

    internal bool Has(Item item)
    {
        for (uint slot = 0; slot < Size; slot++)
        {
            ItemInstance stored = GetItem(slot);
            if (!stored.IsEmpty() && stored.GetItem() == item)
                return true;
        }

        return false;
    }

    internal bool HasPacks()
    {
        for (uint slot = 0; slot < Size; slot++)
        {
            if (GetItem(slot).GetItem() is BackpackItem)
                return true;
        }

        return false;
    }

    internal bool FitsWithin(int stackFactor)
    {
        for (uint slot = 0; slot < Size; slot++)
        {
            ItemInstance stored = GetItem(slot);
            if (!stored.IsEmpty() && stored.GetCount() > stored.GetMaxStackSize() * stackFactor)
                return false;
        }

        return true;
    }

    private int Pour(ItemInstance from, ItemInstance into)
    {
        if (into.IsEmpty() || !IsSameItem(from, into))
            return 0;
        int amount = Math.Min(from.GetCount(), LimitFor(into) - into.GetCount());
        if (amount <= 0)
            return 0;
        into.Grow(amount);
        from.Shrink(amount);
        return amount;
    }

    internal static bool IsOrHoldsPack(ItemInstance item) => item.GetItem() is BackpackItem || BoxHoldsPack(item);

    private static bool BoxHoldsPack(ItemInstance item)
    {
        if (item.GetItem() is not ShulkerBoxBlockItem ||
            item.GetTagElement(BlockItem.BlockEntityTag) is not CompoundTag box)
            return false;
        ListTag stored = box.GetList(BoxItems, Tag.TagCompound);
        for (int i = 0; i < stored.Size(); i++)
        {
            if (new ItemInstance(stored.GetCompound(i)).GetItem() is BackpackItem)
                return true;
        }

        return false;
    }

    private static int Compare(ItemInstance left, ItemInstance right)
    {
        int order = string.CompareOrdinal(Item.ItemRegistry.GetKey(left.GetItem()).ToString(),
            Item.ItemRegistry.GetKey(right.GetItem()).ToString());
        if (order == 0)
            order = left.AuxValue.CompareTo(right.AuxValue);
        return order != 0 ? order : right.GetCount().CompareTo(left.GetCount());
    }
}
