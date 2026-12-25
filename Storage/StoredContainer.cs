using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcBackpacks.Storage;

public abstract class StoredContainer : SimpleContainer
{
    private const string Capacity = "Capacity";
    private const string ItemList = "Items";
    private const string SlotTag = "Slot";

    internal StoredContainer(string name, BackpackStorage storage, int size) : base(name, size)
    {
        Storage = storage;
    }

    internal BackpackStorage Storage { get; }

    public override void SetItem(uint slot, ItemInstance item)
    {
        if (slot >= Items.Size())
            return;
        Items.Set(slot, item);
        SetChanged();
    }

    public override void SetChanged()
    {
        Storage.Changed();
        base.SetChanged();
    }

    public override void ClearContent()
    {
        base.ClearContent();
        SetChanged();
    }

    internal void Grow(int size)
    {
        if (size <= Size)
            return;
        NonNullList<ItemInstance> old = Items;
        Items = NonNullList<ItemInstance>.WithSize((uint)size, ItemInstance.Empty);
        for (uint slot = 0; slot < Size; slot++)
            Items.Set(slot, old.OpIndex(slot));
        Size = size;
    }

    internal void Load(CompoundTag tag)
    {
        Grow(tag.GetInt(Capacity));
        ListTag list = tag.GetList(ItemList, Tag.TagCompound);
        for (int i = 0; i < list.Size(); i++)
        {
            CompoundTag stored = list.GetCompound(i);
            uint slot = stored.GetByte(SlotTag);
            if (slot < Items.Size())
                Items.Set(slot, LargeStack.Unpack(new ItemInstance(stored)));
        }
    }

    internal CompoundTag Save(CompoundTag tag)
    {
        tag.PutInt(Capacity, Size);
        var list = new ListTag();
        for (uint slot = 0; slot < Items.Size(); slot++)
        {
            ItemInstance stack = Items.OpIndex(slot);
            if (stack.IsEmpty())
                continue;
            var stored = new CompoundTag();
            stored.PutByte(SlotTag, (byte)slot);
            list.Add(LargeStack.Pack(stack).Save(stored));
        }

        tag.Put(ItemList, list);
        return tag;
    }
}
