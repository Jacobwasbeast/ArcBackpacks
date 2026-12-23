using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcBackpacks;

public abstract class StoredContainer : SimpleContainer
{
    private const string Capacity = "Capacity";
    private readonly BackpackStorage _storage;

    internal StoredContainer(string name, BackpackStorage storage, int size) : base(name, size)
    {
        _storage = storage;
    }

    public override void SetItem(uint slot, ItemInstance item)
    {
        if (item.IsEmpty() || CanPlaceItem((int)slot, item))
            base.SetItem(slot, item);
    }

    public override ItemInstance AddItem(ItemInstance item)
    {
        return CanPlaceItem(0, item) ? base.AddItem(item) : item;
    }

    public override void SetChanged()
    {
        _storage?.SetDirty();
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
        ContainerHelper.LoadAllItems(tag, Items);
    }

    internal CompoundTag Save(CompoundTag tag)
    {
        tag.PutInt(Capacity, Size);
        return ContainerHelper.SaveAllItems(tag, Items);
    }
}
