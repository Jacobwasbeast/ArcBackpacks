using System;
using ArcBackpacks.Storage;
using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;

namespace ArcBackpacks.Menus;

internal sealed class BackpackSlot : Slot
{
    private readonly BackpackMenu _menu;
    private readonly BackpackInventory _contents;

    internal BackpackSlot(BackpackMenu menu, BackpackInventory contents, int index) : base(contents, index, 0, 0)
    {
        _menu = menu;
        _contents = contents;
    }

    public override bool MayPlace(ItemInstance item)
    {
        return !_menu.IsOpenPack(item) && _contents.CanPlaceItem(ContainerSlot, item);
    }

    public override int GetMaxStackSize(ItemInstance item) => _contents.LimitFor(item);

    public override void Set(ItemInstance item) => base.Set(LargeStack.Unpack(item));

    public override ItemInstance Remove(int count)
    {
        return base.Remove(Math.Min(count, GetItem().GetMaxStackSize()));
    }
}
