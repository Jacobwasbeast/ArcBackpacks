using System;
using System.Collections.Generic;
using ArcBackpacks.Menus;
using ArcBackpacks.Screens.Stations;
using ArcBackpacks.Upgrades;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcBackpacks.Screens;

internal sealed class HandWindow
{
    internal const int CanvasWidth = 380;
    internal const int CanvasHeight = 216;
    private const float Edge = 2.0f;
    private const float SideTabs = 38.0f;
    private const float TabHeight = 30.0f;
    private const float Pad = 8.0f;
    private const float Header = 14.0f;
    private const float Bar = 7.0f;
    private const float BarGap = 3.0f;
    private const float Gap = 9.0f;
    private const float MostPitch = 26.0f;
    private const float StationPitch = 1.25f;
    private const float WidestStation = 8.2f;
    private const float SmallStationWidth = 4.7f;
    private const float TabIcon = 20.0f;
    private const float PickerButtons = 27.0f;
    private const int FewestRows = 5;
    private const int MostTabs = 8;
    private const int BagColumns = 9;
    private const int WideColumns = 10;
    private const int Contents = -1;
    private const float DisabledAlpha = 0.5f;
    private const uint BarDark = 0xFF6E6E6E;
    private const uint BarFill = 0xFFD0D0D0;
    private const uint BarLight = 0xFFFFFFFF;
    private readonly BackpackScreen _screen;
    private readonly Sheet _sheet;
    private readonly UpgradePage _upgrade;
    private readonly HandStrip _strip;
    private readonly HandPick _pick;
    private readonly List<HandAction> _actions = new();
    private int _page = Contents;
    private int _row;
    private bool _about;
    private bool _hasMore;
    private ItemInstance _described;
    private SceneSection _tip = SceneSection.None;
    private int _columns;
    private int _rows;
    private float _pitch;
    private float _x;
    private float _top;
    private float _right;
    private float _bottom;
    private float _listX;
    private float _listTop;
    private float _bagX;
    private float _tabWidth;

    internal HandWindow(BackpackScreen screen)
    {
        _screen = screen;
        _sheet = new Sheet(screen, false);
        _upgrade = new UpgradePage(screen, _sheet, PageStyle.Hand);
        _strip = new HandStrip(screen, _sheet);
        _pick = new HandPick(screen);
    }

    internal float Left => _x;
    internal float TabTop => _top + Header;
    internal float ScrollStep => _pitch;
    internal int FirstShown => _row * _columns;
    private BackpackMenu Menu => _screen.Handler;
    private int LastRow => Math.Max(0, Menu.Capacity / _columns - _rows);
    private float ListWidth => _columns * _pitch;
    private float PageRight => _listX + ListWidth + Bar;

    internal bool ScrollsAt(float x, float y)
    {
        return _page == Contents && LastRow > 0 && _screen.IsIn(BackpackSections.Contents, x, y);
    }

    internal void ShowTip(SceneSection section) => _tip = section;

    internal void Layout()
    {
        Measure();
        _pick.ReleaseIfGone();
        for (int slot = 0; slot < Menu.UpgradeCount; slot++)
            _sheet.Button(BackpackSections.UpgradeTab + slot, _x + (slot + 1) * _tabWidth, _top - TabHeight,
                _x + (slot + 2) * _tabWidth, _top);
        if (_page == Contents)
            _sheet.Slots(BackpackSections.Contents, _listX, _listTop, _columns, _rows, _pitch);
        else if (_screen.Picker.Open)
            _screen.Picker.Layout(_sheet, PageStyle.Hand, _listX, _listTop + PickerButtons, PageRight - _listX, true);
        else if (Menu.Settings != null && Menu.Selected == _page)
            LayoutUpgrade(Menu.Settings);
        _sheet.Slots(BackpackSections.Inventory, _bagX, _listTop, BagColumns, 3, _pitch);
        _sheet.Slots(BackpackSections.Hotbar, _bagX, _listTop + _pitch * 3.0f + HandStrip.Space, BagColumns, 1, _pitch);
        ChooseActions();
        _strip.Layout(_bagX, _listTop + _pitch * 4.0f + HandStrip.Space * 2.0f, BagColumns * _pitch, _actions,
            LabelFor, HasMoreToSay(_pick.Item));
    }

    internal void Draw(MenuPainter painter)
    {
        for (int tab = Menu.UpgradeCount; tab >= 0; tab--)
            DrawTab(painter, tab);
        _sheet.DrawPanel(painter, _x, _top, _right, _bottom);
        DrawTab(painter, _page + 1);
        float titleY = _top + Pad;
        if (_about && !_pick.Item.IsEmpty())
            DrawItemText(painter, titleY);
        else if (_page == Contents)
            DrawContents(painter, titleY);
        else
            DrawUpgrade(painter, titleY);
        _sheet.DrawLabel(painter, L10N.GetString(StringId.Inventory), _bagX + 1.0f, titleY, _right - Pad);
        _screen.DrawSection(painter, BackpackSections.Inventory);
        _screen.DrawSection(painter, BackpackSections.Hotbar);
        _pick.Draw(painter, !_about);
        _strip.Draw(painter, _pick.Part,
            BackpackScreen.Text(_screen.Picker.Open ? "pick_hint" : "touch_hint"), LabelFor);
    }

    internal bool Touch(float x, float y, bool pressed, int wheel)
    {
        if (wheel != 0)
        {
            _row = Math.Clamp(_row - wheel, 0, LastRow);
            Release();
            return true;
        }

        if (!pressed)
            return false;
        if (y >= _top - TabHeight && y < _top && x >= _x && x < _x + _tabWidth * (Menu.UpgradeCount + 1))
        {
            OpenPage((int)((x - _x) / _tabWidth) - 1);
            return true;
        }

        if (_strip.Hit(x, y) is HandAction action)
        {
            Run(action);
            return true;
        }

        return false;
    }

    internal void Tap(SceneSection section, int id)
    {
        _tip = SceneSection.None;
        _about = false;
        if (section == BackpackSections.PickHotbar)
        {
            _screen.Picker.ClickHotbar(id - Menu.HotbarStart);
        }
        else if (!_screen.HandEmpty)
        {
            _screen.ClickSlot(id, 0, ClickType.Pickup);
            Release();
        }
        else if (_pick.IsEmpty)
        {
            if (section == BackpackSections.Filter)
                TapFilter(id);
            else
                _pick.Take(id);
        }
        else if (_pick.Slot == id)
        {
            Run(HandAction.Across);
        }
        else
        {
            _pick.MoveTo(id);
        }
    }

    private void TapFilter(int id)
    {
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIFocus);
        if (Menu.Settings.Item.PicksSlots && Menu.GetSlot(id).HasItem())
            _screen.Picker.Show(id - Menu.FilterStart);
        else
            _screen.ClickSlot(id, 0, ClickType.Pickup);
    }

    private void Measure()
    {
        _columns = Menu.Capacity % BagColumns == 0 ? BagColumns : WideColumns;
        float left = _screen.Frame.LeftEdge() - _screen.Left() + Edge;
        float right = _screen.Frame.RightEdge() - _screen.Left() - Edge;
        float top = _screen.VisibleTop() + Edge;
        float bottom = _screen.VisibleBottom() - Edge;
        float fixedWidth = Pad * 2.0f + Bar + BarGap + Gap;
        float inner = bottom - top - TabHeight - Pad * 2.0f - Header;
        float buttons = HandStrip.Space * 3.0f + HandStrip.Row + HandStrip.Button;
        float wide = (right - left - SideTabs - fixedWidth) / (_columns + BagColumns);
        _pitch = MathF.Floor(MathF.Min(MostPitch, MathF.Min(wide, (inner - buttons) / 4.0f)));
        float width = fixedWidth + (_columns + BagColumns) * _pitch;
        _x = _screen.Snap(MathF.Max(left + SideTabs, (left + right - width) * 0.5f));
        _right = _x + width;
        _rows = Math.Min(Menu.Capacity / _columns, (int)(inner / _pitch));
        float need = MathF.Max(MathF.Max(_rows, FewestRows) * _pitch, _pitch * 4.0f + buttons);
        float height = TabHeight + Pad * 2.0f + Header + need;
        float start = _screen.Snap(top + MathF.Max(0.0f, bottom - top - height) * 0.5f);
        _top = start + TabHeight;
        _bottom = start + height;
        _listX = _x + Pad;
        _listTop = _top + Pad + Header;
        _bagX = _listX + ListWidth + Bar + BarGap + Gap;
        _tabWidth = _screen.Snap(width / MostTabs);
        _row = Math.Clamp(_row, 0, LastRow);
        _screen.BeginLayout(_x, _top, _right, _bottom);
        _screen.ExtendReach(_x, start, _right, _bottom);
    }

    private void LayoutUpgrade(UpgradeSettings settings)
    {
        StationView view = _screen.StationView;
        bool controls = UpgradePage.HasControls(settings);
        float x = _listX;
        if (view != null)
        {
            float pitch = MathF.Floor(controls
                ? _pitch
                : MathF.Min(_pitch * StationPitch, (PageRight - _listX - Pad) / WidestStation));
            float room = controls ? pitch * SmallStationWidth : PageRight - _listX;
            _screen.StationSpot = new StationSpot(_screen, _sheet, Menu.Station,
                _screen.Snap(_listX + (room - view.Width(pitch, true)) * 0.5f),
                _screen.Snap(_listTop + (_bottom - Pad - _listTop - view.Height(pitch, true)) * 0.5f), pitch, true);
            view.Layout(_screen.StationSpot);
            x += room + Pad;
        }

        if (controls)
            _upgrade.Layout(settings, x, _listTop, PageRight, _pitch, view == null);
    }

    private void ChooseActions()
    {
        _actions.Clear();
        ItemInstance shown = _pick.Item;
        if (!_screen.HandEmpty)
        {
            _actions.Add(HandAction.Drop);
        }
        else if (!shown.IsEmpty())
        {
            if (!_pick.Half)
                _actions.Add(HandAction.Across);
            if (Menu.CanOpen(_pick.Slot))
                _actions.Add(HandAction.Open);
            else if (shown.GetCount() > 1)
                _actions.Add(HandAction.Half);
            _actions.Add(HandAction.Drop);
        }
        else if (_page == Contents)
        {
            _actions.Add(HandAction.Sort);
            _actions.Add(HandAction.Store);
        }
        else if (Menu.UpgradeAt(_page) != null && !_screen.Picker.Open)
        {
            _actions.Add(HandAction.TakeOut);
        }
    }

    private void Release()
    {
        _pick.Release();
        _about = false;
    }

    private void OpenPage(int page)
    {
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        _screen.Picker.Close();
        if (page != Contents && Menu.UpgradeAt(page) == null && _pick.Item.GetItem() is UpgradeItem)
            _pick.MoveTo(Menu.UpgradeStart + page);
        Release();
        _tip = SceneSection.None;
        _page = page;
        if (page != Contents && Menu.UpgradeAt(page) != null && Menu.Selected != page)
            _screen.Press(MenuButton.SelectUpgrade + page);
    }

    private void Run(HandAction action)
    {
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        switch (action)
        {
            case HandAction.Half:
                _pick.ToggleHalf();
                return;
            case HandAction.About:
                _about = !_about;
                return;
            case HandAction.Sort:
                _screen.Press(MenuButton.Sort);
                break;
            case HandAction.Store:
                _screen.Press(MenuButton.StoreMatching);
                break;
            case HandAction.Across:
                _screen.ClickSlot(_pick.Slot, 0, ClickType.QuickMove);
                break;
            case HandAction.TakeOut:
                _screen.ClickSlot(Menu.UpgradeStart + _page, 0, ClickType.QuickMove);
                break;
            case HandAction.Open:
                _screen.OpenInner(_pick.Slot);
                break;
            case HandAction.Drop:
                _pick.Drop();
                break;
        }

        Release();
    }

    private string LabelFor(HandAction action)
    {
        return BackpackScreen.Text(action switch
        {
            HandAction.Sort => "sort",
            HandAction.Store => "prompt.store_matching",
            HandAction.Half => _pick.Half ? "whole_stack" : "take_half",
            HandAction.Across => _pick.Slot < Menu.InventoryStart ? "take_out" : "put_in",
            HandAction.TakeOut => "remove_upgrade",
            HandAction.Open => "prompt.open",
            _ => "drop"
        });
    }

    private void DrawTab(MenuPainter painter, int tab)
    {
        bool active = tab == _page + 1;
        float start = _top - TabHeight;
        float x = _x + tab * _tabWidth;
        MenuLegacyArt.JoinedTab(painter, x, start + (active ? 0.0f : 2.0f), x + _tabWidth, _top, active, tab == 0,
            false, 1.0f);
        ItemInstance icon = tab == 0 ? Menu.Pack : Menu.GetSlot(Menu.UpgradeStart + tab - 1).GetItem();
        float iconX = _screen.Snap(x + (_tabWidth - TabIcon) * 0.5f);
        float iconY = _screen.Snap(start + (active ? 6.0f : 7.0f));
        if (icon.IsEmpty())
            _sheet.DrawSlot(painter, iconX, iconY, TabIcon, false);
        else
            _sheet.DrawItem(painter, icon, iconX, iconY, TabIcon,
                tab == 0 || Menu.IsEnabled(tab - 1) ? 1.0f : DisabledAlpha);
    }

    private void DrawContents(MenuPainter painter, float titleY)
    {
        string used = Menu.UsedSlots() + " / " + Menu.Capacity;
        float usedX = _listX + ListWidth - painter.Width(used);
        _sheet.DrawLabel(painter, _screen.GetTitle(), _listX + 1.0f, titleY, usedX - 6.0f);
        _sheet.DrawLabel(painter, used, usedX, titleY, _listX + ListWidth + 4.0f);
        _sheet.DrawContents(painter);
        if (LastRow == 0)
            return;
        float x = _listX + ListWidth + BarGap;
        float height = _rows * _pitch;
        float thumb = height * _rows / (_rows + LastRow);
        float y = _listTop + (height - thumb) * _row / LastRow;
        painter.Rect(x, _listTop, x + Bar, _listTop + height, BarDark);
        painter.Rect(x + 1.0f, y + 1.0f, x + Bar - 1.0f, y + thumb - 1.0f, BarFill);
        painter.Rect(x + 1.0f, y + 1.0f, x + Bar - 1.0f, y + 2.0f, BarLight);
    }

    private void DrawUpgrade(MenuPainter painter, float titleY)
    {
        if (_screen.Picker.Open)
        {
            _screen.Picker.Draw(_sheet, painter, _listX, titleY, PageRight, TabIcon);
            return;
        }

        float top = _listTop;
        float bottom = _bottom - Pad;
        if (Menu.UpgradeAt(_page) == null)
        {
            _sheet.DrawLabel(painter, BackpackScreen.Text("empty_slot"), _listX + 1.0f, titleY, PageRight);
            _sheet.DrawText(painter, BackpackScreen.Text("empty_slot.tip"), _listX + 1.0f, top, PageRight, bottom);
            return;
        }

        UpgradeSettings settings = Menu.Settings;
        if (settings == null || Menu.Selected != _page)
            return;
        _sheet.DrawLabel(painter, Menu.GetSlot(Menu.UpgradeStart + _page).GetItem().GetHoverName(), _listX + 1.0f,
            titleY, PageRight);
        _upgrade.Draw(painter, settings);
        if (_screen.StationView != null)
        {
            _screen.StationView.Draw(_screen.StationSpot, painter);
            return;
        }

        float filter = settings.HasList ? settings.Item.FilterRows * _pitch : 0.0f;
        float used = MathF.Max(filter, _upgrade.ButtonsHeight(settings));
        DrawAbout(painter, settings, top + used + (used > 0.0f ? HandStrip.Space * 2.0f : 0.0f), bottom);
    }

    private void DrawAbout(MenuPainter painter, UpgradeSettings settings, float y, float bottom)
    {
        float x = _listX + 1.0f;
        if (UpgradePage.TipFor(settings, _tip) is string changed)
        {
            _sheet.DrawText(painter, changed, x, y, PageRight, bottom);
            return;
        }

        y = _sheet.DrawText(painter, BackpackScreen.About(settings.Item), x, y, PageRight, bottom);
        for (int option = 0; option < settings.Item.Options.Length; option++)
        {
            string tip = UpgradePage.TipFor(settings, BackpackSections.Option + option);
            if (y + HandStrip.Space + _sheet.TextHeight(painter, tip, PageRight - x) > bottom)
                return;
            y = _sheet.DrawText(painter, tip, x, y + HandStrip.Space, PageRight, bottom);
        }
    }

    private bool HasMoreToSay(ItemInstance item)
    {
        if (item != _described)
        {
            _described = item;
            _hasMore = !item.IsEmpty() && item.GetTooltipLines(_screen.Player, false).Count > 1;
        }

        return _hasMore;
    }

    private void DrawItemText(MenuPainter painter, float titleY)
    {
        List<HtmlString> lines = _pick.Item.GetTooltipLines(_screen.Player, false);
        float y = titleY;
        for (int i = 0; i < lines.Count && y + _sheet.LineHeight <= _bottom - Pad; i++)
        {
            _sheet.DrawLabel(painter, MenuPainter.PlainText(lines[i].Text), _listX + 1.0f, y, PageRight);
            y += i == 0 ? Header : _sheet.LineHeight;
        }
    }
}
