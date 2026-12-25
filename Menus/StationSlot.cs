using System;
using ArcBackpacks.Stations;
using ArcBackpacks.Storage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcBackpacks.Menus;

internal sealed class StationSlot : Slot
{
    private readonly BackpackMenu _menu;
    private int _taken;

    internal StationSlot(BackpackMenu menu, IContainer container, int index) : base(container, index, 0, 0)
    {
        _menu = menu;
    }

    internal bool IsResult => _menu.Station?.IsResult(ContainerSlot) == true;

    internal bool IsComputed => IsResult && !_menu.Station.KeepsItem(ContainerSlot);

    public override ItemInstance GetItem() => _menu.Station?.GetItem(ContainerSlot) ?? ItemInstance.Empty;

    public override void Set(ItemInstance item)
    {
        _menu.Station?.SetItem(ContainerSlot, item, _menu.Player.Level);
        SetChanged();
    }

    public override void SetChanged()
    {
        Station station = _menu.Station;
        if (station == null)
            return;
        if (!station.IsResult(ContainerSlot))
            station.Refresh(_menu.Player.Level);
        _menu.StationChanged();
    }

    public override int GetMaxStackSize() => _menu.Station?.LimitAt(ContainerSlot) ?? 0;

    public override bool MayPlace(ItemInstance item)
    {
        return _menu.Station?.Accepts(ContainerSlot, item) == true && !BackpackInventory.IsOrHoldsPack(item);
    }

    public override bool MayCombine(ItemInstance item) => !IsResult && base.MayCombine(item);

    public override ItemInstance Remove(int count)
    {
        ItemInstance stack = GetItem();
        if (stack.IsEmpty())
            return ItemInstance.Empty;
        ItemInstance removed = stack.Split(IsResult ? stack.GetCount() : Math.Min(count, stack.GetCount()));
        _taken += removed.GetCount();
        if (stack.IsEmpty())
            _menu.Station.SetItem(ContainerSlot, ItemInstance.Empty, _menu.Player.Level);
        SetChanged();
        return removed;
    }

    public override void OnQuickCraft(ItemInstance item, int count) => _taken += count;

    public override void OnSwapCraft(int count) => _taken += count;

    public override ItemInstance OnTake(Player player, ItemInstance item)
    {
        int taken = _taken;
        _taken = 0;
        _menu.Station?.Taken(player, ContainerSlot, item, taken);
        SetChanged();
        return item;
    }
}
