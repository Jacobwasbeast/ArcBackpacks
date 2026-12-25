using System;
using System.Collections.Generic;
using Arc.Api.Client.Screen;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Packs;
using ConsolesForever.Platform;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcBackpacks;

public sealed partial class BackpackScreen : HandledScreen<BackpackMenu>
{
    private const float PanelX0 = 400.0f;
    private const float PanelX1 = 880.0f;
    private const float GridX = 425.0f;
    private const float LabelX = 426.0f;
    private const float ColumnX = 813.0f;
    private const float ColumnWidth = 42.0f;
    private const float PanelBase = 289.0f;
    private const float PanelCentre = 359.5f;
    private const float TabHeight = 67.0f;
    private const float TabWidth = 83.0f;
    private const float TabPitch = 80.0f;
    private const float TabIcon = 40.0f;
    private const float TabIndent = 70.0f;
    private const float BumperGap = 7.0f;
    private const float SideWidth = 446.0f;
    private const float SideInset = 10.0f;
    private const float StageSlide = 50.0f;
    private const float TitleTop = 17.0f;
    private const float ListTop = 50.0f;
    private const float LabelGap = 6.0f;
    private const float ListGap = 30.0f;
    private const float HotbarGap = 140.0f;
    private const float InventoryHeight = 182.0f;
    private const float PanelBottom = 25.0f;
    private const float ItemInset = 5.0f;
    private const float ItemSize = 32.0f;
    private const uint SymbolColour = 0xFF3F3F3F;
    private const int WideColumns = 9;
    private const int NarrowRows = 3;
    private const int ShownRows = 6;
    private const int LeastRows = 4;
    private static readonly string[] s_sortSymbol =
    {
        "#########", "#########", ".........", "#######..", "#######..", ".........", "####.....", "####....."
    };

    private static readonly string[] s_storeSymbol =
    {
        "...###...", "...###...", "...###...", "#########", ".#######.", "..#####..", "...###...", "....#....",
        ".........", "#########"
    };

    private const string SymbolKeys = "#";
    private static readonly uint[] s_symbolColours = { SymbolColour };
    private readonly ItemInstance _upgradesIcon = new(Backpacks.UpgradeBase, 1, 0);
    private readonly float[] _bumper = new float[4];
    private readonly int _columns;
    private readonly int _rows;
    private readonly int _lastScroll;
    private int _scroll;
    private bool _draggingBar;
    private bool _clearingPick;
    private bool _choseUpgrade;
    private float _sideX;
    private float _sideY;

    internal BackpackScreen(BackpackMenu handler, Inventory inventory, string title) : base(handler, inventory, title)
    {
        _columns = handler.Capacity < WideColumns * NarrowRows ? handler.Capacity / NarrowRows : WideColumns;
        int rows = (handler.Capacity + _columns - 1) / _columns;
        _rows = Math.Min(ShownRows, rows);
        _lastScroll = rows - _rows;
        Initialize(false, PlayerId, handler, true, handler.InventoryStart, BackpackSections.Hotbar,
            BackpackSections.PageEnd, false);
    }

    private int BodyRows => Math.Max(LeastRows, _rows);

    private float BodyHeight => PanelBase + BodyRows * StageSlot;

    private float BodyY => PanelCentre + TabHeight * 0.5f - BodyHeight * 0.5f - (_rows == ShownRows ? 29.0f : 6.0f);

    private float ListY => BodyY + ListTop;

    private float InventoryLabelY => ListY + BodyRows * StageSlot + LabelGap;

    private float InventoryY => InventoryLabelY + ListGap;

    private float TabX => PanelX0 + (OnTouch ? 0.0f : TabIndent);

    private bool OnTouch => C4JInput.Instance.UsesTouch(PlayerId);

    private bool OnController => !OnTouch && !C4JInput.Instance.UsesKeyboard(PlayerId);

    private bool Scrolls => _lastScroll > 0 && !handler.ShowsUpgrades;

    private bool HandEmpty => playerInventory.Carried.IsEmpty();

    public override int GetSectionStartOffset(SceneSection section)
    {
        return section switch
        {
            BackpackSections.Hotbar or BackpackSections.TargetHotbar => handler.HotbarStart,
            BackpackSections.Inventory => handler.InventoryStart,
            BackpackSections.Upgrades => handler.UpgradeStart,
            BackpackSections.Filter => handler.FilterStart,
            _ => _scroll * _columns
        };
    }

    public override void Layout()
    {
        float cut = SetInventoryCut(InventoryY, InventoryY + HotbarGap);
        float top = BodyY - TabHeight;
        bool beside = SplitLayout && Frame.AreaWidth * (BodyHeight + TabHeight) >
            Frame.AreaHeight * (2.0f * (PanelX1 - PanelX0));
        _sideX = 0.0f;
        _sideY = 0.0f;
        if (beside)
        {
            float half = SideWidth * 0.5f;
            float height = TabHeight + ListTop + Math.Max(BodyRows * StageSlot, InventoryHeight) + PanelBottom;
            PlaceStage(PanelX0 - half, top, PanelX1 + half, top + height, StageSlide);
            StageOriginX = WindowX0 - PanelX0 * StageScale;
            _sideX = SideWidth + SideInset;
            _sideY = ListY - InventoryY;
        }
        else
        {
            PlaceStage(PanelX0, top, PanelX1, BodyY + BodyHeight - cut, StageSlide);
        }

        StageButton(BackpackSections.ContentsTab, TabX, top, TabX + TabPitch, BodyY);
        StageButton(BackpackSections.UpgradesTab, TabX + TabPitch, top, TabX + TabPitch * 2.0f, BodyY);
        if (handler.ShowsUpgrades)
            LayoutUpgrades();
        else
            LayoutContents();
        LayoutInventory();
        if (_picking)
            LayoutPicker();
    }

    protected override float SideTabTop() => StageY(BodyY + SideTabInset);

    protected override bool ShowsSideTabs() => !_picking;

    public override void DrawScene(MenuPainter painter)
    {
        bool upgrades = handler.ShowsUpgrades;
        DrawTab(painter, upgrades ? 0 : 1, false);
        MenuLegacyArt.Panel(painter, WindowX0, StageY(BodyY), WindowX1, WindowY1, 1.0f);
        if (OnTouch)
            MenuLegacyArt.SquareTabCorners(painter, StageX(PanelX0), StageY(BodyY), WindowX1, true, false, 1.0f);
        else if (!_picking)
            DrawBumpers(painter);
        DrawTab(painter, upgrades ? 1 : 0, true);
        if (upgrades)
            DrawUpgrades(painter);
        else
            DrawContents(painter);
        StageLabel(painter, L10N.GetString(StringId.Inventory), LabelX + _sideX,
            InventoryLabelY + _sideY - (_sideX == 0.0f ? 0.0f : 3.0f), ColumnX + _sideX, false);
        DrawSection(painter, BackpackSections.Inventory);
        DrawSection(painter, BackpackSections.Hotbar);
        if (!upgrades)
        {
            DrawColumnButton(painter, BackpackSections.Sort, s_sortSymbol);
            DrawColumnButton(painter, BackpackSections.StoreMatching, s_storeSymbol);
        }

        if (upgrades && OnTouch)
            DrawTouchTip(painter);
        if (_picking)
            DrawPicker(painter);
    }

    public override void Tick()
    {
        base.Tick();
        if (Menu == null)
            return;
        for (int slot = 0; slot < handler.UpgradeCount && !_choseUpgrade; slot++)
        {
            if (!handler.HasUpgrade(slot))
                continue;
            _choseUpgrade = true;
            if (slot != handler.Selected)
                Press(MenuButton.SelectUpgrade + slot);
        }

        if (_picking && (handler.Editing < 0 || handler.FilterItem(handler.Editing).IsEmpty()))
            ClosePicker();
        RefreshPrompts();
    }

    public override bool HandleKeyDown(int pad, int action, bool repeat)
    {
        if (_picking && !PickerHandles((ControllerActionId)action))
        {
            if (!repeat && action is ((int)ControllerActionId.MenuB or (int)ControllerActionId.MenuStart))
                LeavePicker();
            return true;
        }

        switch ((ControllerActionId)action)
        {
            case ControllerActionId.MenuLeftScroll:
            case ControllerActionId.MenuRightScroll:
                if (!repeat)
                    ShowPage(action == (int)ControllerActionId.MenuRightScroll);
                return true;
            case ControllerActionId.MenuPageUp when !OnTouch && HandEmpty && !handler.ShowsUpgrades:
                if (!repeat)
                    PressWithSound(MenuButton.StoreMatching);
                return true;
            case ControllerActionId.MenuOtherStickPress when !OnTouch && !handler.ShowsUpgrades:
                if (!repeat)
                    PressWithSound(MenuButton.Sort);
                return true;
            case ControllerActionId.MenuOtherStickUp:
                ScrollTo(_scroll - 1);
                return true;
            case ControllerActionId.MenuOtherStickDown:
                ScrollTo(_scroll + 1);
                return true;
            default:
                return base.HandleKeyDown(pad, action, repeat);
        }
    }

    public override void HandleSlotListClicked(SceneSection section, int buttonNum, int quickKeyHeld)
    {
        bool plain = buttonNum == 0 && quickKeyHeld == 0;
        int index = GetCurrentIndex(section) - GetSectionStartOffset(section);
        if (section == BackpackSections.TargetHotbar)
        {
            if (plain)
                Press(MenuButton.SetTarget + (int)RefillTarget.Hotbar + index);
        }
        else if (section == BackpackSections.Upgrades && plain && HandEmpty && handler.HasUpgrade(index) &&
                 index != handler.Selected)
        {
            Press(MenuButton.SelectUpgrade + index);
        }
        else if (section == BackpackSections.Filter && plain && HandEmpty && PicksSlots)
        {
            OpenPicker(index);
        }
        else
        {
            base.HandleSlotListClicked(section, buttonNum, quickKeyHeld);
        }
    }

    public override void HandleOtherClicked(int pad, SceneSection section, int buttonNum, bool quickKey)
    {
        if (buttonNum != 0 || quickKey)
            return;
        switch (section)
        {
            case BackpackSections.ContentsTab:
            case BackpackSections.UpgradesTab:
                ShowPage(section == BackpackSections.UpgradesTab);
                break;
            case BackpackSections.Sort:
                Press(MenuButton.Sort);
                break;
            case BackpackSections.StoreMatching:
                Press(MenuButton.StoreMatching);
                break;
            case BackpackSections.Enabled:
                Press(MenuButton.ToggleEnabled);
                break;
            case BackpackSections.Mode:
                Press(MenuButton.NextMode);
                _touchTip = section;
                break;
            case BackpackSections.Compare:
                Press(MenuButton.ToggleSameMod);
                _touchTip = section;
                break;
            default:
                if (_picking)
                    ClickPicker(section);
                break;
        }
    }

    public override void HandleOutsideClicked(int pad, int buttonNum, int quickKeyHeld)
    {
        if (_picking)
            LeavePicker();
        else
            base.HandleOutsideClicked(pad, buttonNum, quickKeyHeld);
    }

    public override void SlotClicked(int slotId, int buttonNum, ClickType clickType)
    {
        if (!_picking)
            base.SlotClicked(slotId, buttonNum, clickType);
    }

    public override bool TouchScrollsAt(float x, float y)
    {
        return Scrolls && Hit(BackpackSections.Contents, x, y) >= 0;
    }

    public override bool TouchActionColumn() => !_clearingPick;

    public override void SetSectionFocus(SceneSection section, int pad)
    {
        base.SetSectionFocus(section, pad);
        if (IsSectionSlotList(section))
            return;
        HighlightSection = SceneSection.None;
        HighlightSlot = -1;
    }

    public override bool InterceptPointer(float x, float y, bool moved, uint clicks, int wheel)
    {
        bool pressed = (clicks & (uint)PcMenuClick.Primary) != 0;
        if (OnTouch && (_picking || handler.ShowsUpgrades) && TouchUpgrades(x, y, pressed))
            return true;
        if (wheel != 0 && Hit(BackpackSections.Filter, x, y) >= 0)
            return true;
        if (!Scrolls)
            return false;
        float bottom = ListY + _rows * StageSlot;
        if (pressed && StageContains(x, y, ColumnX, ListY, ColumnX + ColumnWidth, bottom))
            _draggingBar = true;
        if (_draggingBar)
        {
            _draggingBar = pressed || C4JInput.Instance.MenuPointerHeld(PlayerId);
            ScrollTo((int)MathF.Round(StageScrollFraction(y, ListY, bottom) * _lastScroll));
            return true;
        }

        if (wheel == 0 || !StageContains(x, y, GridX, ListY, ColumnX + ColumnWidth, bottom))
            return false;
        ScrollTo(_scroll - wheel);
        return true;
    }

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        string text = section switch
        {
            BackpackSections.ContentsTab => "contents",
            BackpackSections.UpgradesTab => "upgrades",
            BackpackSections.Sort => "sort",
            BackpackSections.StoreMatching => "store_matching",
            BackpackSections.Mode => ModeKey(handler.Settings) + ".tip",
            BackpackSections.Compare => CompareKey(handler.Settings) + ".tip",
            _ => null
        };
        return text == null
            ? null
            : new List<HtmlString> { new(Text(text), MinecraftColour.HTMLColorWhite, false, false, 0) };
    }

    private static string Text(string key) => L10N.GetString(TextId(key));

    private static string TextId(string key) => "gui.arcbackpacks." + key;

    private void LayoutContents()
    {
        float x = GridX + (WideColumns - _columns) * StageSlot * 0.5f;
        float y = ListY + (BodyRows - _rows) * StageSlot * 0.5f;
        StageSlots(BackpackSections.Contents, x, y, _columns, _rows, StageSlot);
        float buttonX = ColumnX + _sideX;
        float buttonY = InventoryY + _sideY;
        StageButton(BackpackSections.Sort, buttonX, buttonY, buttonX + ColumnWidth, buttonY + ColumnWidth);
        StageButton(BackpackSections.StoreMatching, buttonX, buttonY + ColumnWidth, buttonX + ColumnWidth,
            buttonY + ColumnWidth * 2.0f);
    }

    private void LayoutInventory()
    {
        float x = GridX + _sideX;
        float y = InventoryY + _sideY;
        int rows = GetInventoryRows();
        if (rows > 0)
            StageSlots(BackpackSections.Inventory, x, y, WideColumns, rows, StageSlot);
        StageSlots(BackpackSections.Hotbar, x, rows > 0 ? y + HotbarGap : y, WideColumns, 1, StageSlot);
    }

    private void DrawContents(MenuPainter painter)
    {
        string count = handler.UsedSlots() + " / " + handler.Capacity;
        float right = _lastScroll > 0 ? ColumnX + ColumnWidth : GridX + WideColumns * StageSlot;
        float countX = right - painter.ScaledWidth(count, 1.0f) / StageScale;
        string name = painter.Trim(GetTitle(), (int)((countX - LabelX - ListGap) * StageScale));
        StageLabel(painter, name, LabelX, BodyY + TitleTop, countX, false);
        StageLabel(painter, count, countX, BodyY + TitleTop, right + ColumnWidth, false);
        DrawSection(painter, BackpackSections.Contents);
        if (_lastScroll > 0)
            StageScrollbar(painter, ColumnX + ItemInset, ListY, ListY + _rows * StageSlot,
                _scroll / (float)_lastScroll, true);
    }

    private void DrawTab(MenuPainter painter, int index, bool active)
    {
        float x = TabX + index * TabPitch;
        float y = BodyY - TabHeight + (active ? 0.0f : 3.0f);
        MenuLegacyArt.JoinedTab(painter, StageX(x), StageY(y), StageX(x + TabWidth), StageY(BodyY), active,
            index == 0 && OnTouch, false, 1.0f);
        DrawItemAt(index == 0 ? handler.Pack : _upgradesIcon, Snap(StageX(x + (TabWidth - TabIcon) * 0.5f)),
            Snap(StageY(y + TitleTop)), TabIcon * StageScale, 1.0f, false);
    }

    private void DrawBumpers(MenuPainter painter)
    {
        float bottom = StageY(BodyY) - LabelGap * StageScale;
        UIMenuGlyphs.MenuButtonTab(painter, PlayerId, (int)ControllerActionId.MenuLeftScroll,
            (uint)JoypadButton.LeftBumper, StageX(TabX - BumperGap), bottom, true, false, 28.0f, _bumper);
        UIMenuGlyphs.MenuButtonTab(painter, PlayerId, (int)ControllerActionId.MenuRightScroll,
            (uint)JoypadButton.RightBumper, StageX(TabX + TabPitch + TabWidth + BumperGap), bottom, false, false,
            28.0f, _bumper);
    }

    private void DrawColumnButton(MenuPainter painter, SceneSection section, string[] symbol)
    {
        float x0 = 0.0f;
        float y0 = 0.0f;
        float x1 = 0.0f;
        float y1 = 0.0f;
        if (!ButtonRect(section, ref x0, ref y0, ref x1, ref y1))
            return;
        MenuLegacyArt.GroupButton(painter, x0, y0, x1, y1, false, IsHovered(section), 1.0f);
        float cell = StageScale * 2.0f;
        painter.Pixels(symbol, symbol.Length, SymbolKeys, s_symbolColours,
            (x0 + x1 - symbol[0].Length * cell) * 0.5f, (y0 + y1 - symbol.Length * cell) * 0.5f, cell, 1.0f);
    }

    private bool IsHovered(SceneSection section) => !OnTouch && CurrentSection == section;

    private int Hit(SceneSection section, float x, float y)
    {
        SectionLayout layout = FindSection(section);
        if (layout == null || x < layout.X || y < layout.Y || x >= layout.X + layout.Width ||
            y >= layout.Y + layout.Height)
            return -1;
        return layout.SlotList
            ? (int)((y - layout.Y) / layout.Pitch) * layout.Columns + (int)((x - layout.X) / layout.Pitch)
            : 0;
    }

    private void ShowPage(bool upgrades)
    {
        if (upgrades == handler.ShowsUpgrades)
            return;
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        Press(upgrades ? MenuButton.ShowUpgrades : MenuButton.ShowContents);
    }

    private void ScrollTo(int row)
    {
        int next = Scrolls ? Math.Clamp(row, 0, _lastScroll) : _scroll;
        if (next == _scroll)
            return;
        _scroll = next;
        PointerLabelSlot = null;
    }

    private void PressWithSound(int button)
    {
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        Press(button);
    }

    private void Press(int button)
    {
        Minecraft minecraft = Minecraft.GetInstance();
        if (button != MenuButton.Sort && button != MenuButton.StoreMatching)
            handler.ClickMenuButton(minecraft.LocalPlayers[PlayerId], button);
        minecraft.GameModes[PlayerId].HandleInventoryButtonClick(handler.ContainerId, button);
    }
}
