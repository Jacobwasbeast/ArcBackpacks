using System.Collections.Generic;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcBackpacks.Stations;

public abstract class Station
{
    protected Station(string name, int size)
    {
        Name = name;
        Items = NonNullList<ItemInstance>.WithSize((uint)size, ItemInstance.Empty);
    }

    public string Name { get; }
    public int Size => (int)Items.Size();
    public virtual int DataCount => 0;
    protected NonNullList<ItemInstance> Items { get; }

    public ItemInstance GetItem(int slot) => slot < Size ? Items.OpIndex((uint)slot) : ItemInstance.Empty;

    public virtual void SetItem(int slot, ItemInstance item, Level level)
    {
        if (slot < Size)
            Items.Set((uint)slot, item);
    }

    public virtual void Refresh(Level level)
    {
    }

    public virtual bool IsResult(int slot) => false;

    public virtual bool Accepts(int slot, ItemInstance item) => slot < Size && !IsResult(slot);

    public virtual int LimitAt(int slot) => 64;

    public virtual void Taken(Player player, int slot, ItemInstance item, int count)
    {
    }

    public virtual bool Press(Player player, int button) => false;

    public virtual int GetData(int index) => 0;

    public virtual void SetData(int index, int value)
    {
    }

    internal virtual bool KeepsItem(int slot) => true;

    internal void TakeAll(List<ItemInstance> into)
    {
        for (int slot = 0; slot < Size; slot++)
        {
            ItemInstance stack = GetItem(slot);
            if (!stack.IsEmpty() && KeepsItem(slot))
                into.Add(stack);
            Items.Set((uint)slot, ItemInstance.Empty);
        }
    }

    internal virtual void Load(CompoundTag tag)
    {
        ContainerHelper.LoadAllItems(tag, Items);
    }

    internal virtual void Save(CompoundTag tag)
    {
        ContainerHelper.SaveAllItems(tag, Items);
    }
}
