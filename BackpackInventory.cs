using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;

namespace ArcBackpacks;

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

    public override bool CanPlaceItem(int slot, ItemInstance item) => !HoldsBackpack(item);

    public void Sort()
    {
        var merged = new SimpleContainer(Name, Size);
        for (uint slot = 0; slot < Size; slot++)
        {
            ItemInstance stack = GetItem(slot);
            if (!stack.IsEmpty())
                merged.AddItem(stack);
        }

        var ordered = new List<ItemInstance>();
        for (uint slot = 0; slot < Size; slot++)
        {
            ItemInstance stack = merged.GetItem(slot);
            if (!stack.IsEmpty())
                ordered.Add(stack);
        }

        ordered.Sort(Compare);
        Items.Clear();
        for (int slot = 0; slot < ordered.Count; slot++)
            Items.Set((uint)slot, ordered[slot]);
        SetChanged();
    }

    internal int Insert(ItemInstance stack)
    {
        int before = stack.GetCount();
        stack.SetCount(AddItem(stack).GetCount());
        return before - stack.GetCount();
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

    private static bool HoldsBackpack(ItemInstance item)
    {
        if (item.GetItem() is BackpackItem)
            return true;
        if (item.GetItem() is not ShulkerBoxBlockItem || item.GetTagElement(BlockItem.BlockEntityTag) is not CompoundTag box)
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
