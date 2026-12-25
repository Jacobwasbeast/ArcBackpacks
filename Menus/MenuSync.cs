using System.Collections.Generic;
using ArcBackpacks.Stations;
using ArcBackpacks.Storage;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Menus;

internal sealed class MenuSync
{
    private readonly BackpackMenu _menu;
    private readonly bool[] _unsent;
    private readonly List<int> _sentData = new();
    private Station _sentStation;

    internal MenuSync(BackpackMenu menu)
    {
        _menu = menu;
        _unsent = new bool[menu.Slots.Count];
    }

    internal void NoteUnsent()
    {
        for (int slot = 0; slot < _unsent.Length; slot++)
            _unsent[slot] |= !ItemInstance.Matches(_menu.Items[slot], _menu.Slots[slot].GetItem(), true);
    }

    internal void Send(ServerPlayer player)
    {
        bool clientKnows = player.IsChangingQuantityOnly;
        bool resendLarge = !_menu.IsSynched(player);
        bool resendStation = !clientKnows && _menu.Station != _sentStation;
        if (resendStation)
        {
            _sentStation = _menu.Station;
            _sentData.Clear();
        }

        for (int slot = 0; slot < _unsent.Length; slot++)
        {
            ItemInstance current = _menu.Slots[slot].GetItem();
            bool changed = !ItemInstance.Matches(_menu.Items[slot], current, true);
            bool inStation = slot >= _menu.StationStart && slot < _menu.InventoryStart;
            if (clientKnows && (_unsent[slot] || inStation))
            {
                _unsent[slot] |= changed;
                continue;
            }

            if (changed)
            {
                _menu.Items[slot] = current.IsEmpty() ? ItemInstance.Empty : current.Copy();
                _menu.RenderPending = true;
            }

            if (changed || _unsent[slot] || (resendLarge && slot < _menu.Capacity && LargeStack.Is(current)) ||
                (resendStation && inStation))
                SendSlot(slot);
            _unsent[slot] = false;
        }

        SendStationData();
    }

    private void SendSlot(int slot)
    {
        ItemInstance item = slot < _menu.Capacity ? LargeStack.Pack(_menu.Items[slot]) : _menu.Items[slot];
        for (int listener = 0; listener < _menu.Listeners.Count; listener++)
            _menu.Listeners[listener].SlotChanged(_menu, slot, item);
    }

    private void SendStationData()
    {
        int count = _sentStation?.DataCount ?? 0;
        for (int i = 0; i < count; i++)
        {
            int value = _sentStation.GetData(i);
            if (i < _sentData.Count && _sentData[i] == value)
                continue;
            if (i < _sentData.Count)
                _sentData[i] = value;
            else
                _sentData.Add(value);
            _menu.SendData(i, value);
        }
    }
}
