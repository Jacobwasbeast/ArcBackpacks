using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using ArcBackpacks.Achievements;
using ArcBackpacks.Blocks;
using ArcBackpacks.Stations;
using ArcBackpacks.Storage;
using ArcBackpacks.Upgrades;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Menus;

public sealed class BackpackMenu : AbstractContainerMenu, ITypedScreenHandler
{
    internal const int FilterSlots = 16;
    internal const int StationSlots = 10;
    internal const int HotbarSize = 9;
    private const int InventorySize = 27;
    private const int NoUpgrade = -1;
    private readonly BackpackStorage _storage;
    private readonly BackpackStorage _outerStorage;
    private readonly ItemInstance[] _filter = new ItemInstance[FilterSlots];
    private readonly MenuSync _sync;
    private UpgradeSettings _listed;

    internal BackpackMenu(Inventory inventory, PacketByteBuf data) : this(inventory, PackSource.Read(data),
        data.ReadItemStack(), null, data.ReadItemStack(),
        new BackpackStorage("", data.ReadVarInt(), data.ReadVarInt()))
    {
        _storage.SetInner(Source.IsInner);
    }

    internal BackpackMenu(Inventory inventory, PackSource source, ItemInstance outer, BackpackStorage outerStorage,
        ItemInstance pack, BackpackStorage storage)
    {
        Player = inventory.Player;
        Source = source;
        Outer = outer;
        Pack = pack;
        _storage = storage;
        _outerStorage = outerStorage;
        Array.Fill(_filter, ItemInstance.Empty);
        for (int slot = 0; slot < Capacity; slot++)
            AddSlot(new BackpackSlot(this, storage.Inventory, slot));
        for (int slot = 0; slot < UpgradeCount; slot++)
            AddSlot(new UpgradeSlot(this, storage, slot));
        var unused = new SimpleContainer("Unused", 0);
        for (int slot = 0; slot < FilterSlots; slot++)
            AddSlot(new FilterSlot(this, unused, slot));
        for (int slot = 0; slot < StationSlots; slot++)
            AddSlot(new StationSlot(this, unused, slot));
        for (int slot = 0; slot < InventorySize; slot++)
            AddSlot(new CarriedSlot(this, inventory, slot + HotbarSize));
        for (int slot = 0; slot < HotbarSize; slot++)
            AddSlot(new CarriedSlot(this, inventory, slot));
        if (outerStorage != null)
            _sync = new MenuSync(this);
    }

    internal Player Player { get; }
    internal PackSource Source { get; }
    internal ItemInstance Outer { get; }
    internal ItemInstance Pack { get; }
    internal int Capacity => _storage.Inventory.Size;
    internal int UpgradeCount => _storage.Upgrades.Size;
    internal int UpgradeStart => Capacity;
    internal int FilterStart => UpgradeStart + UpgradeCount;
    internal int StationStart => FilterStart + FilterSlots;
    internal int InventoryStart => StationStart + StationSlots;
    internal int HotbarStart => InventoryStart + InventorySize;
    internal int Selected { get; private set; } = NoUpgrade;
    internal int Editing { get; private set; } = -1;
    internal UpgradeSettings Settings => _storage.Upgrades.SettingsAt(Selected);
    internal Station Station => Selected < 0 ? null : _storage.StationAt(Selected);
    private bool OnServer => _sync != null;

    public ScreenHandlerTypeBase GetHandlerType() => Backpacks.MenuType;

    internal bool IsOpenPack(ItemInstance stack)
    {
        if (stack.GetItem() is not BackpackItem)
            return false;
        string id = BackpackStorage.IdOf(stack);
        return id.Length != 0 && (id == BackpackStorage.IdOf(Pack) || id == BackpackStorage.IdOf(Outer));
    }

    internal UpgradeItem UpgradeAt(int slot) => _storage.Upgrades.UpgradeAt(slot);

    internal bool IsEnabled(int slot) => _storage.Upgrades.SettingsAt(slot)?.Enabled == true;

    internal bool CanQuickMove(ItemInstance stack)
    {
        return stack.GetItem() is UpgradeItem || Slots[0].MayPlace(stack);
    }

    internal bool CanOpen(int slot)
    {
        return slot >= 0 && slot < Capacity && !Source.IsInner &&
               _storage.Inventory.GetItem((uint)slot).GetItem() is BackpackItem;
    }

    internal int UsedSlots()
    {
        int used = 0;
        for (uint slot = 0; slot < Capacity; slot++)
        {
            if (!_storage.Inventory.GetItem(slot).IsEmpty())
                used++;
        }

        return used;
    }

    internal ItemInstance FilterItem(int slot)
    {
        UpgradeSettings settings = Settings;
        if (settings != _listed)
        {
            _listed = settings;
            for (int i = 0; i < _filter.Length; i++)
            {
                Item item = settings?.HasList == true ? settings.FilterAt(i) : null;
                _filter[i] = item == null ? ItemInstance.Empty : new ItemInstance(item, 1, 0);
            }
        }

        return _filter[slot];
    }

    internal bool CanFilter(Item item) => Settings?.HasList == true && !Settings.Contains(item);

    internal void StationChanged() => _storage.SetDirty();

    public override List<ItemInstance> GetItems()
    {
        List<ItemInstance> items = base.GetItems();
        for (int slot = 0; slot < Capacity; slot++)
            items[slot] = LargeStack.Pack(items[slot]);
        return items;
    }

    public override void BroadcastChanges()
    {
        if (!OnServer)
        {
            base.BroadcastChanges();
            return;
        }

        var player = (ServerPlayer)Player;
        if (!player.IsChangingQuantityOnly)
            ReturnLeftovers(player);
        _sync.Send(player);
    }

    public override void SetData(int id, int value) => Station?.SetData(id, value);

    public override bool StillValid(Player player)
    {
        if (!OnServer)
            return true;
        if (Source.IsInner && BackpackStorage.IdOf(_outerStorage.Inventory.GetItem((uint)Source.Inner)) !=
            BackpackStorage.IdOf(Pack))
            return false;
        string id = BackpackStorage.IdOf(Outer);
        if (Source.IsPlaced)
            return BackpackStorage.IdOf(Source.FindOuter(player)) == id;
        for (int slot = Backpacks.WornSlot; slot < player.Inventory.GetContainerSize(); slot++)
        {
            if (BackpackStorage.IdOf(Backpacks.PackAt(player, slot)) == id)
                return true;
        }

        return false;
    }

    public override void Removed(Player player)
    {
        base.Removed(player);
        if (!OnServer)
            return;
        ReturnLeftovers((ServerPlayer)player);
        BackpackItem.MarkHoldsPacks(Pack, _storage.Inventory);
        BackpackAchievements.Closed(player, _storage.Inventory);
    }

    public override bool ClickMenuButton(Player player, int id)
    {
        if (id >= MenuButton.Station)
            return Station?.Press(player, id - MenuButton.Station) == true;
        if (id >= MenuButton.SetTarget)
            return id < MenuButton.SetTarget + (int)RefillTarget.Hotbar + HotbarSize &&
                   Change(settings => settings.SetTarget(Editing, id - MenuButton.SetTarget));
        if (id >= MenuButton.EditFilter)
        {
            Editing = id - MenuButton.EditFilter;
            return true;
        }

        if (id >= MenuButton.NextChoice)
            return Change(settings => settings.NextChoice(id - MenuButton.NextChoice));
        if (id >= MenuButton.SelectUpgrade && id < MenuButton.SelectUpgrade + UpgradeCount)
        {
            Select(id - MenuButton.SelectUpgrade);
            return true;
        }

        switch (id)
        {
            case MenuButton.CloseUpgrade:
                Select(NoUpgrade);
                return true;
            case MenuButton.ToggleEnabled:
                return Settings?.Item.CanTurnOff == true && Change(settings => settings.ToggleEnabled());
            case MenuButton.RemoveFilter:
                return Change(settings => settings.SetFilter(Editing, null));
            case MenuButton.Sort:
                _storage.Inventory.Sort();
                return true;
            case MenuButton.StoreMatching:
                StoreMatching();
                return true;
            default:
                return false;
        }
    }

    public override ItemInstance Clicked(int index, int button, ClickType type, Player player)
    {
        _sync?.NoteUnsent();
        if (index >= FilterStart && index < StationStart && type != ClickType.QuickCraft)
        {
            if (type == ClickType.Pickup)
                ClickFilter(index - FilterStart, player.Inventory.Carried);
            return ItemInstance.Empty;
        }

        if (index >= 0 && index < Capacity && QuickcraftStatus == 0 && _storage.Upgrades.StackFactor > 1 &&
            LargeStackClicks.Handles(type))
            return LargeStackClicks.Click(Slots[index], button, type, player);
        if (index < UpgradeStart || index >= FilterStart)
            return base.Clicked(index, button, type, player);
        var slot = (UpgradeSlot)Slots[index];
        bool exchanges = type == ClickType.Pickup && QuickcraftStatus == 0 && slot.HasItem() &&
                         player.Inventory.Carried.GetItem() is UpgradeItem;
        ItemInstance result = exchanges
            ? slot.Exchange(player.Inventory)
            : base.Clicked(index, button, type, player);
        if (slot.HasItem())
            Select(index - UpgradeStart);
        return result;
    }

    public override bool CanTakeItemForPickAll(ItemInstance item, Slot slot)
    {
        return slot is not StationSlot { IsResult: true } && base.CanTakeItemForPickAll(item, slot);
    }

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        Slot slot = Slots[index];
        ItemInstance stack = slot.GetItem();
        if (stack.IsEmpty())
            return ItemInstance.Empty;
        if (index < Capacity)
            return TakeOut(slot, stack);
        if (index >= InventoryStart)
        {
            if (stack.GetItem() is not UpgradeItem || !AddUpgrade(slot, stack))
                Store(slot, stack);
            return ItemInstance.Empty;
        }

        bool computed = slot is StationSlot { IsComputed: true };
        ItemInstance before = stack.Copy();
        if (!MoveItemStackTo(stack, InventoryStart, Slots.Count, true, true, true))
            return ItemInstance.Empty;
        slot.OnQuickCraft(stack, before);
        Settle(slot, stack);
        slot.OnTake(player, before);
        if (computed)
            player.Drop(stack, false);
        return slot is StationSlot { IsResult: true } ? before : ItemInstance.Empty;
    }

    private ItemInstance TakeOut(Slot slot, ItemInstance stack)
    {
        ItemInstance part = stack.Copy();
        part.SetCount(Math.Min(stack.GetCount(), stack.GetMaxStackSize()));
        int offered = part.GetCount();
        MoveItemStackTo(part, InventoryStart, Slots.Count, true, true, true);
        stack.Shrink(offered - part.GetCount());
        Settle(slot, stack);
        return ItemInstance.Empty;
    }

    private void Store(Slot slot, ItemInstance stack)
    {
        if (!Slots[0].MayPlace(stack))
            return;
        _storage.Inventory.Insert(stack);
        Settle(slot, stack);
    }

    private bool AddUpgrade(Slot from, ItemInstance stack)
    {
        for (int slot = 0; slot < UpgradeCount; slot++)
        {
            if (UpgradeAt(slot) != null || !Slots[UpgradeStart + slot].MayPlace(stack))
                continue;
            Slots[UpgradeStart + slot].Set(stack.Split(1));
            Settle(from, stack);
            Select(slot);
            return true;
        }

        return false;
    }

    private static void Settle(Slot slot, ItemInstance rest)
    {
        if (rest.IsEmpty())
            slot.Set(ItemInstance.Empty);
        else
            slot.SetChanged();
    }

    private void Select(int slot)
    {
        Selected = slot;
        Editing = -1;
    }

    private void ClickFilter(int slot, ItemInstance carried)
    {
        if (Settings?.HasList != true)
            return;
        if (carried.IsEmpty())
            Change(settings => settings.SetFilter(slot, null));
        else if (CanFilter(carried.GetItem()))
            Change(settings => settings.SetFilter(slot, carried.GetItem()));
    }

    private void StoreMatching()
    {
        for (int index = InventoryStart; index < HotbarStart; index++)
        {
            ItemInstance stack = Slots[index].GetItem();
            if (!stack.IsEmpty() && _storage.Inventory.Has(stack.GetItem()))
                Store(Slots[index], stack);
        }
    }

    private bool Change(Action<UpgradeSettings> change)
    {
        UpgradeSettings settings = Settings;
        if (settings == null)
            return false;
        change(settings);
        _storage.Upgrades.SetChanged();
        return true;
    }

    private void ReturnLeftovers(ServerPlayer player)
    {
        List<ItemInstance> left = _storage.TakeLeftovers();
        for (int i = 0; left != null && i < left.Count; i++)
        {
            if (player.IsAlive() && !player.HasDisconnected())
                player.Inventory.PlaceItemBackInInventory(player.Level, left[i]);
            else
                player.Drop(left[i], false);
        }
    }
}
