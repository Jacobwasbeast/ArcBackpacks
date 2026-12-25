using System;
using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcBackpacks.Storage;

internal sealed class PackSpace
{
    private readonly bool _innerFirst;

    internal PackSpace(List<BackpackStorage> packs, bool innerFirst)
    {
        Packs = packs;
        _innerFirst = innerFirst;
    }

    internal List<BackpackStorage> Packs { get; }

    internal BackpackInventory InventoryAt(int index)
    {
        return Packs[_innerFirst ? (index + 1) % Packs.Count : index].Inventory;
    }

    internal int Insert(ItemInstance stack)
    {
        int moved = 0;
        for (int i = 0; i < Packs.Count && !stack.IsEmpty(); i++)
            moved += InventoryAt(i).Merge(stack);
        for (int i = 0; i < Packs.Count && !stack.IsEmpty(); i++)
            moved += InventoryAt(i).Fill(stack);
        return moved;
    }

    internal int RoomFor(ItemInstance stack)
    {
        int room = 0;
        for (int i = 0; i < Packs.Count && room < stack.GetCount(); i++)
            room += Packs[i].Inventory.RoomFor(stack);
        return Math.Min(room, stack.GetCount());
    }

    internal bool Has(Item item)
    {
        for (int i = 0; i < Packs.Count; i++)
        {
            if (Packs[i].Inventory.Has(item))
                return true;
        }

        return false;
    }
}
