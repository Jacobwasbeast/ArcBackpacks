using System;
using ArcBackpacks.Menus;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcBackpacks.Screens;

internal sealed class ScreenPrompts
{
    private const int Count = 10;
    private const int Accept = 0;
    private const int Back = 1;
    private const int Alternative = 2;
    private const int LeftTrigger = 4;
    private const int LeftBumper = 6;
    private const int RightBumper = 7;
    private const int RightStick = 9;
    private readonly BackpackScreen _screen;
    private string[] _shown = new string[Count];
    private string[] _next = new string[Count];

    internal ScreenPrompts(BackpackScreen screen)
    {
        _screen = screen;
    }

    private BackpackMenu Menu => _screen.Handler;
    private bool ShowsShortcuts => !_screen.OnTouch && HoveredItem().IsEmpty();

    internal void Override(SceneSection section, ItemInstance slotItem, bool carriedIsItem, bool slotIsItem,
        ref ToolTipItem buttonA, ref ToolTipItem buttonX, ref ToolTipItem buttonY, ref ToolTipItem buttonRT)
    {
        bool picking = _screen.Picker.Open;
        if (picking || section == BackpackSections.Filter || (slotIsItem && Menu.IsOpenPack(slotItem)))
        {
            buttonA = picking && section != SceneSection.None ? ToolTipItem.Select : ToolTipItem.None;
            buttonX = ToolTipItem.None;
            buttonY = ToolTipItem.None;
            if (picking)
                buttonRT = ToolTipItem.None;
            return;
        }

        if (section > BackpackSections.Filter && section < BackpackSections.PageEnd &&
            !_screen.IsSectionSlotList(section))
        {
            buttonA = ToolTipItem.Select;
        }
        else if (section == BackpackSections.Upgrades && slotIsItem && !carriedIsItem &&
                 _screen.CurrentSlotY != Menu.Selected)
        {
            buttonA = ToolTipItem.Select;
            buttonX = ToolTipItem.Take;
        }
        else if (slotIsItem && (section == BackpackSections.Inventory || section == BackpackSections.Hotbar) &&
                 !Menu.CanQuickMove(slotItem))
        {
            buttonY = ToolTipItem.None;
        }
    }

    internal void Refresh()
    {
        Array.Clear(_next);
        if (_screen.Picker.Open)
        {
            _next[Back] = StringId.TooltipsBack;
        }
        else
        {
            ChooseForContents();
            ChooseForUpgrades();
        }

        bool changed = false;
        for (int prompt = 0; prompt < Count; prompt++)
            changed |= _shown[prompt] != _next[prompt];
        if (!changed)
            return;
        (_shown, _next) = (_next, _shown);
        _screen.UpdateMenuTooltips();
    }

    internal void Show()
    {
        var player = (uint)_screen.GetPad();
        for (int prompt = 0; prompt < Count; prompt++)
        {
            if (_shown[prompt] == null)
                continue;
            ConsoleUIController.Instance.SetTooltipText(player, (uint)prompt, _shown[prompt]);
            ConsoleUIController.Instance.ShowTooltip(player, (uint)prompt, true);
        }
    }

    private void ChooseForContents()
    {
        SceneSection section = _screen.CurrentSection;
        if (section == BackpackSections.Sort)
            _next[Accept] = BackpackScreen.TextId("prompt.sort");
        else if (section == BackpackSections.StoreMatching)
            _next[Accept] = BackpackScreen.TextId("prompt.store_matching");
        if (section == BackpackSections.Contents && _screen.HandEmpty && Menu.CanOpen(HoveredSlot()))
            _next[Alternative] = BackpackScreen.TextId("prompt.open");
        if (Menu.Source.IsInner)
            _next[Back] = StringId.TooltipsBack;
        if (!ShowsShortcuts)
            return;
        if (section != BackpackSections.Sort)
            _next[RightStick] = BackpackScreen.TextId("prompt.sort");
        if (_screen.HandEmpty && section != BackpackSections.StoreMatching)
            _next[LeftTrigger] = BackpackScreen.TextId("prompt.store_matching");
    }

    private void ChooseForUpgrades()
    {
        if (_screen.OnController && ShowsShortcuts)
        {
            if (Menu.Settings != null)
                _next[LeftBumper] = BackpackScreen.TextId("prompt.previous_upgrade");
            if (HasUpgradeAfter(Menu.Selected))
                _next[RightBumper] = BackpackScreen.TextId("prompt.next_upgrade");
        }

        if (Menu.Settings == null || _screen.CurrentSection != BackpackSections.Filter)
            return;
        if (!_screen.HandEmpty)
        {
            if (Menu.CanFilter(_screen.Carried.GetItem()))
                _next[Accept] = BackpackScreen.TextId("prompt.add_filter");
            return;
        }

        if (HoveredItem().IsEmpty())
            return;
        bool picks = Menu.Settings.Item.PicksSlots;
        _next[Accept] = BackpackScreen.TextId(picks ? "prompt.choose_slot" : "prompt.remove");
        if (picks)
            _next[Alternative] = BackpackScreen.TextId("prompt.remove");
    }

    private bool HasUpgradeAfter(int slot)
    {
        while (++slot < Menu.UpgradeCount)
        {
            if (Menu.UpgradeAt(slot) != null)
                return true;
        }

        return false;
    }

    private int HoveredSlot()
    {
        SceneSection section = _screen.CurrentSection;
        if (!_screen.IsSectionSlotList(section) || _screen.CurrentSlotX < 0 || _screen.CurrentSlotY < 0)
            return -1;
        return _screen.CurrentSlotY * _screen.GetSectionColumns(section) + _screen.CurrentSlotX;
    }

    private ItemInstance HoveredItem()
    {
        int slot = HoveredSlot();
        return slot < 0 ? ItemInstance.Empty : _screen.GetSlotItem(_screen.CurrentSection, slot);
    }
}
