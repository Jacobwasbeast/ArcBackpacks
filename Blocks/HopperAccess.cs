using ArcBackpacks.Storage;
using ArcBackpacks.Upgrades;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcBackpacks.Blocks;

internal sealed class HopperAccess : SimpleContainer, IWorldlyContainer
{
    private const int Inbox = 0;
    private readonly BackpackStorage _pack;
    private readonly int[] _slots;

    internal HopperAccess(BackpackStorage pack) : base("Backpack", pack.Inventory.Size + 1)
    {
        _pack = pack;
        _slots = new int[Size];
        for (int slot = 0; slot < _slots.Length; slot++)
            _slots[slot] = slot;
    }

    public override bool IsEmpty() => _pack.Inventory.IsEmpty();

    public override ItemInstance GetItem(uint slot)
    {
        return slot == Inbox ? ItemInstance.Empty : _pack.Inventory.GetItem(slot - 1);
    }

    public override ItemInstance RemoveItem(uint slot, int count)
    {
        return slot == Inbox ? ItemInstance.Empty : _pack.Inventory.RemoveItem(slot - 1, count);
    }

    public override ItemInstance RemoveItemNoUpdate(int slot)
    {
        return slot == Inbox ? ItemInstance.Empty : _pack.Inventory.RemoveItemNoUpdate(slot - 1);
    }

    public override void SetItem(uint slot, ItemInstance item)
    {
        if (slot == Inbox)
            _pack.Inventory.Insert(item);
        else
            _pack.Inventory.SetItem(slot - 1, item);
    }

    public override void SetChanged() => _pack.Changed();

    public override bool CanPlaceItem(int slot, ItemInstance item)
    {
        return slot == Inbox && _pack.Inventory.RoomFor(item) == item.GetCount() && LetsThrough(item, true);
    }

    public int[] GetSlotsForFace(Direction face) => _slots;

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => slot == Inbox;

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face)
    {
        return slot != Inbox && LetsThrough(item, false);
    }

    private bool LetsThrough(ItemInstance item, bool inwards)
    {
        for (int slot = 0; slot < _pack.Upgrades.Size; slot++)
        {
            UpgradeSettings settings = _pack.Upgrades.SettingsAt(slot);
            if (settings?.Enabled == true &&
                !settings.Item.LetsThrough(settings, item, _pack.Inventory, inwards))
                return false;
        }

        return true;
    }
}
