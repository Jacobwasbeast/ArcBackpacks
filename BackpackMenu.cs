using System;
using Arc.Api.Network;
using Arc.Api.ScreenHandler;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcBackpacks;

public sealed class BackpackMenu : AbstractContainerMenu, ITypedScreenHandler
{
    internal const int FilterSlots = 16;
    internal const int HotbarSize = 9;
    private const int InventorySize = 27;
    private const double Reach = 64.0;
    private readonly BackpackInventory _contents;
    private readonly UpgradeInventory _upgrades;
    private readonly BlockPos? _placed;
    private readonly bool _server;
    private readonly ItemInstance[] _filter = new ItemInstance[FilterSlots];
    private UpgradeSettings _shown;

    internal BackpackMenu(Inventory inventory, PacketByteBuf data) : this(inventory, data.ReadItemStack(),
        new BackpackInventory(null, data.ReadVarInt()), new UpgradeInventory(null, data.ReadVarInt()))
    {
    }

    internal BackpackMenu(Inventory inventory, BackpackStorage storage, ItemInstance pack, BlockPos? placed) : this(
        inventory, pack, storage.Inventory, storage.Upgrades)
    {
        _placed = placed;
        _server = true;
    }

    private BackpackMenu(Inventory inventory, ItemInstance pack, BackpackInventory contents,
        UpgradeInventory upgrades)
    {
        _contents = contents;
        _upgrades = upgrades;
        Pack = pack;
        Array.Fill(_filter, ItemInstance.Empty);
        for (int slot = 0; slot < contents.Size; slot++)
            AddSlot(new BackpackSlot(contents, slot));
        for (int slot = 0; slot < upgrades.Size; slot++)
            AddSlot(new BackpackSlot(upgrades, slot));
        var filter = new SimpleContainer("Filter", 0);
        for (int slot = 0; slot < FilterSlots; slot++)
            AddSlot(new FilterSlot(this, filter, slot));
        for (int slot = 0; slot < InventorySize; slot++)
            AddSlot(new CarriedSlot(this, inventory, slot + HotbarSize));
        for (int slot = 0; slot < HotbarSize; slot++)
            AddSlot(new CarriedSlot(this, inventory, slot));
    }

    internal ItemInstance Pack { get; }
    internal int Capacity => _contents.Size;
    internal int UpgradeCount => _upgrades.Size;
    internal int UpgradeStart => Capacity;
    internal int FilterStart => UpgradeStart + UpgradeCount;
    internal int InventoryStart => FilterStart + FilterSlots;
    internal int HotbarStart => InventoryStart + InventorySize;
    internal int Selected { get; private set; }
    internal int Editing { get; private set; } = -1;
    internal bool ShowsUpgrades { get; private set; }
    internal UpgradeSettings Settings => _upgrades.SettingsAt(Selected);

    public ScreenHandlerTypeBase GetHandlerType() => Backpacks.MenuType;

    internal bool IsOpenPack(ItemInstance stack)
    {
        return stack.GetItem() is BackpackItem && BackpackStorage.IdOf(stack) == BackpackStorage.IdOf(Pack);
    }

    internal bool HasUpgrade(int slot) => _upgrades.SettingsAt(slot) != null;

    internal bool CanQuickMove(ItemInstance stack)
    {
        return ShowsUpgrades ? stack.GetItem() is UpgradeItem : _contents.CanPlaceItem(0, stack);
    }

    internal bool IsEnabled(int slot) => _upgrades.SettingsAt(slot)?.Enabled == true;

    internal int UsedSlots()
    {
        int used = 0;
        for (uint slot = 0; slot < Capacity; slot++)
        {
            if (!_contents.GetItem(slot).IsEmpty())
                used++;
        }

        return used;
    }

    internal ItemInstance FilterItem(int slot)
    {
        UpgradeSettings settings = Settings;
        if (settings != _shown)
        {
            _shown = settings;
            for (int i = 0; i < _filter.Length; i++)
            {
                Item item = settings == null || settings.Mode == FilterMode.MatchPack ? null : settings.FilterAt(i);
                _filter[i] = item == null ? ItemInstance.Empty : new ItemInstance(item, 1, 0);
            }
        }

        return _filter[slot];
    }

    internal bool CanFilter(Item item)
    {
        UpgradeSettings settings = Settings;
        return settings != null && settings.Mode != FilterMode.MatchPack && !settings.Contains(item);
    }

    public override bool StillValid(Player player)
    {
        if (!_server)
            return true;
        if (_placed is BlockPos placed)
            return player.Level.GetBlockEntity(placed) is BackpackBlockEntity entity && IsOpenPack(entity.Pack) &&
                   player.DistanceToSqr(placed) <= Reach;
        for (int slot = Backpacks.WornSlot; slot < player.Inventory.GetContainerSize(); slot++)
        {
            if (IsOpenPack(Backpacks.PackAt(player, slot)))
                return true;
        }

        return false;
    }

    public override bool ClickMenuButton(Player player, int id)
    {
        if (id >= MenuButton.SetTarget && id < MenuButton.SetTarget + (int)RefillTarget.Hotbar + HotbarSize)
            return Change(settings => settings.SetTarget(Editing, id - MenuButton.SetTarget));
        if (id >= MenuButton.EditFilter && id < MenuButton.EditFilter + FilterSlots)
        {
            Editing = id - MenuButton.EditFilter;
            return true;
        }

        if (id >= MenuButton.SelectUpgrade && id < MenuButton.SelectUpgrade + UpgradeCount)
        {
            Selected = id - MenuButton.SelectUpgrade;
            Editing = -1;
            return true;
        }

        switch (id)
        {
            case MenuButton.ToggleEnabled:
                return Change(settings => settings.ToggleEnabled());
            case MenuButton.NextMode:
                return Settings?.Item.Kind != UpgradeKind.Refill && Change(settings => settings.NextMode());
            case MenuButton.ToggleSameMod:
                return Settings?.Item.Advanced == true && Change(settings => settings.ToggleSameMod());
            case MenuButton.RemoveFilter:
                return Change(settings => settings.SetFilter(Editing, null));
            case MenuButton.ShowContents:
            case MenuButton.ShowUpgrades:
                ShowsUpgrades = id == MenuButton.ShowUpgrades;
                return true;
            case MenuButton.Sort:
                _contents.Sort();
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
        if (index >= FilterStart && index < InventoryStart && type != ClickType.QuickCraft)
        {
            if (type == ClickType.Pickup)
                ClickFilter(index - FilterStart, player.Inventory.Carried);
            return ItemInstance.Empty;
        }

        ItemInstance result = base.Clicked(index, button, type, player);
        if (index >= UpgradeStart && index < FilterStart && Slots[index].HasItem())
            Selected = index - UpgradeStart;
        return result;
    }

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        Slot slot = Slots[index];
        if (!slot.HasItem())
            return ItemInstance.Empty;
        ItemInstance stack = slot.GetItem();
        ItemInstance before = stack.Copy();
        bool moved;
        bool single = false;
        if (index < FilterStart)
        {
            moved = MoveItemStackTo(stack, InventoryStart, Slots.Count, true, true, true);
        }
        else if (!ShowsUpgrades)
        {
            moved = Slots[0].MayPlace(stack) && MoveItemStackTo(stack, 0, Capacity, false, true, true);
        }
        else
        {
            single = true;
            moved = stack.GetItem() is UpgradeItem ? AddUpgrade(stack) : AddFilter(stack.GetItem());
        }

        if (!moved)
            return ItemInstance.Empty;
        if (stack.IsEmpty())
            slot.Set(ItemInstance.Empty);
        else
            slot.SetChanged();
        return single ? ItemInstance.Empty : before;
    }

    private bool AddUpgrade(ItemInstance stack)
    {
        for (int slot = 0; slot < UpgradeCount; slot++)
        {
            if (HasUpgrade(slot))
                continue;
            Slots[UpgradeStart + slot].Set(stack.Split(1));
            Selected = slot;
            return true;
        }

        return false;
    }

    private bool AddFilter(Item item)
    {
        if (CanFilter(item))
            Change(settings => settings.SetFilter(settings.FirstFree(), item));
        return false;
    }

    private void ClickFilter(int slot, ItemInstance carried)
    {
        if (Settings == null || Settings.Mode == FilterMode.MatchPack)
            return;
        if (carried.IsEmpty())
            Change(settings => settings.SetFilter(slot, null));
        else if (CanFilter(carried.GetItem()))
            Change(settings => settings.SetFilter(slot, carried.GetItem()));
    }

    private void StoreMatching()
    {
        for (int slot = InventoryStart; slot < HotbarStart; slot++)
        {
            ItemInstance stack = Slots[slot].GetItem();
            if (stack.IsEmpty() || !_contents.Has(stack.GetItem()) || !Slots[0].MayPlace(stack))
                continue;
            _contents.Insert(stack);
            if (stack.IsEmpty())
                Slots[slot].Set(ItemInstance.Empty);
            else
                Slots[slot].SetChanged();
        }
    }

    private bool Change(Action<UpgradeSettings> change)
    {
        UpgradeSettings settings = Settings;
        if (settings == null)
            return false;
        change(settings);
        _upgrades.SetChanged();
        return true;
    }
}
