using System.Collections.Generic;
using Arc.Api.Client.Screen;
using ArcBackpacks.Menus;
using ArcBackpacks.Screens.Stations;
using ArcBackpacks.Stations;
using ArcBackpacks.Upgrades;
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

namespace ArcBackpacks.Screens;

public sealed class BackpackScreen : HandledScreen<BackpackMenu>
{
    private const string Key = "gui.arcbackpacks.";
    private const float PointerUnits = 2.0f;
    private const int NoUpgrade = -1;
    private readonly PackNavigation _navigation;
    private readonly PackWindow _window;
    private readonly HandWindow _hand;
    private readonly ScreenPrompts _prompts;
    private Station _viewed;

    internal BackpackScreen(BackpackMenu handler, Inventory inventory, string title, PackNavigation navigation) : base(
        handler, inventory, title)
    {
        _navigation = navigation;
        Picker = new SlotPicker(this);
        _window = new PackWindow(this);
        _hand = new HandWindow(this);
        _prompts = new ScreenPrompts(this);
        Initialize(false, PlayerId, handler, true, handler.InventoryStart, BackpackSections.Hotbar,
            BackpackSections.PageEnd, false);
    }

    internal BackpackMenu Handler => handler;
    internal Player Player => playerInventory.Player;
    internal ItemInstance Carried => playerInventory.Carried;
    internal bool HandEmpty => playerInventory.Carried.IsEmpty();
    internal bool OnTouch => C4JInput.Instance.UsesTouch(PlayerId);
    internal bool OnController => !OnTouch && !C4JInput.Instance.UsesKeyboard(PlayerId);
    internal SlotPicker Picker { get; }
    internal StationView StationView { get; private set; }
    internal StationSpot StationSpot { get; set; }

    internal static string Text(string key) => L10N.GetString(TextId(key));

    internal static string TextId(string key) => Key + key;

    internal static string About(UpgradeItem upgrade) => L10N.GetString(upgrade.AboutKey);

    public override int GetSectionStartOffset(SceneSection section)
    {
        return section switch
        {
            BackpackSections.Hotbar or BackpackSections.PickHotbar => handler.HotbarStart,
            BackpackSections.Inventory => handler.InventoryStart,
            BackpackSections.Upgrades => handler.UpgradeStart,
            BackpackSections.Filter => handler.FilterStart,
            >= BackpackSections.StationSlot and < BackpackSections.StationSlotEnd =>
                handler.StationStart + (section - BackpackSections.StationSlot),
            BackpackSections.Contents when OnTouch => _hand.FirstShown,
            _ => 0
        };
    }

    public override void Layout()
    {
        ChooseStationView();
        if (OnTouch)
            _hand.Layout();
        else
            _window.Layout();
    }

    public override bool Measure()
    {
        if (!OnTouch || Menu == null)
            return base.Measure();
        Layout();
        if (Frame.MinWidth == HandWindow.CanvasWidth && Frame.MinHeight == HandWindow.CanvasHeight)
            return false;
        SetMinimumCanvas(HandWindow.CanvasWidth, HandWindow.CanvasHeight);
        return true;
    }

    public override void DrawScene(MenuPainter painter)
    {
        if (OnTouch)
        {
            HighlightSection = SceneSection.None;
            HighlightSlot = -1;
            _hand.Draw(painter);
        }
        else
        {
            _window.Draw(painter);
        }
    }

    public override void Tick()
    {
        base.Tick();
        if (Menu == null)
            return;
        Picker.CloseIfRemoved();
        _prompts.Refresh();
    }

    public override bool HandleKeyDown(int pad, int action, bool repeat)
    {
        var pressed = (ControllerActionId)action;
        if (Picker.Open && !MovesPicker(pressed))
        {
            if (!repeat && pressed is ControllerActionId.MenuB or ControllerActionId.MenuStart)
                LeavePicker();
            return true;
        }

        switch (pressed)
        {
            case ControllerActionId.MenuB when handler.Source.IsInner:
                if (!repeat)
                    _navigation.OpenOuter(pad, handler.Source);
                return true;
            case ControllerActionId.MenuLeftScroll:
            case ControllerActionId.MenuRightScroll:
                if (!repeat)
                    CycleUpgrade(pressed == ControllerActionId.MenuRightScroll ? 1 : -1);
                return true;
            case ControllerActionId.MenuPageUp when !OnTouch && HandEmpty:
                if (!repeat)
                    PressWithSound(MenuButton.StoreMatching);
                return true;
            case ControllerActionId.MenuOtherStickPress when !OnTouch:
                if (!repeat)
                    PressWithSound(MenuButton.Sort);
                return true;
            default:
                return base.HandleKeyDown(pad, action, repeat);
        }
    }

    public override void HandleSlotListClicked(SceneSection section, int buttonNum, int quickKeyHeld)
    {
        int id = GetCurrentIndex(section);
        int index = id - GetSectionStartOffset(section);
        bool plain = quickKeyHeld == 0 && HandEmpty;
        if (OnTouch)
            _hand.Tap(section, id);
        else if (section == BackpackSections.PickHotbar)
            Picker.ClickHotbar(index);
        else if (section == BackpackSections.Filter && buttonNum == 0 && plain &&
                 handler.Settings.Item.PicksSlots && handler.GetSlot(id).HasItem())
            Picker.Show(index);
        else if (section == BackpackSections.Contents && buttonNum == 1 && plain && handler.CanOpen(index))
            OpenInner(index);
        else
            base.HandleSlotListClicked(section, buttonNum, quickKeyHeld);
    }

    public override void HandleOtherClicked(int pad, SceneSection section, int buttonNum, bool quickKey)
    {
        if (buttonNum != 0 || quickKey)
            return;
        switch (section)
        {
            case >= BackpackSections.UpgradeTab and < BackpackSections.UpgradeTabEnd:
                int slot = section - BackpackSections.UpgradeTab;
                Press(slot == handler.Selected ? MenuButton.CloseUpgrade : MenuButton.SelectUpgrade + slot);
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
            case >= BackpackSections.Option and < BackpackSections.OptionEnd:
                Press(MenuButton.NextChoice + (section - BackpackSections.Option));
                _hand.ShowTip(section);
                break;
            case >= BackpackSections.StationButton and < BackpackSections.PageEnd:
                StationView?.Click(StationSpot, section - BackpackSections.StationButton);
                break;
            case >= BackpackSections.PickSlot and < BackpackSections.PickEnd:
                Picker.ClickButton(section);
                break;
        }
    }

    public override void HandleOutsideClicked(int pad, int buttonNum, int quickKeyHeld)
    {
        if (Picker.Open)
            LeavePicker();
        else
            base.HandleOutsideClicked(pad, buttonNum, quickKeyHeld);
    }

    public override void SlotClicked(int slotId, int buttonNum, ClickType clickType)
    {
        if (!Picker.Open)
            base.SlotClicked(slotId, buttonNum, clickType);
    }

    public override bool TouchOwnLayout() => OnTouch;

    public override bool TouchActionColumn() => false;

    public override float TouchScrollStep() => _hand.ScrollStep;

    public override bool TouchScrollsAt(float x, float y) => OnTouch && _hand.ScrollsAt(x, y);

    public override bool InterceptPointer(float x, float y, bool moved, uint clicks, int wheel)
    {
        return OnTouch && _hand.Touch(x, y, (clicks & (uint)PcMenuClick.Primary) != 0, wheel);
    }

    public override void SetPointerText(List<HtmlString> description, bool newSlot)
    {
        base.SetPointerText(OnTouch ? null : description, newSlot);
    }

    public override void SetSectionFocus(SceneSection section, int pad)
    {
        base.SetSectionFocus(section, pad);
        if (IsSectionSlotList(section))
            return;
        HighlightSection = SceneSection.None;
        HighlightSlot = -1;
    }

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        string text = section switch
        {
            BackpackSections.Sort => Text("sort"),
            BackpackSections.StoreMatching => Text("store_matching"),
            _ => UpgradePage.TipFor(handler.Settings, section)
        };
        return text == null
            ? null
            : new List<HtmlString> { new(text, MinecraftColour.HTMLColorWhite, false, false, 0) };
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        _prompts.Override(section, slotItem, carriedIsItem, slotIsItem, ref buttonA, ref buttonX, ref buttonY,
            ref buttonRT);
        return 0;
    }

    public override void UpdateMenuTooltips()
    {
        base.UpdateMenuTooltips();
        _prompts.Show();
    }

    protected override float LeftEdge() => OnTouch ? _hand.Left : _window.PanelLeft;

    protected override float SideTabTop() => OnTouch ? _hand.TabTop : _window.PanelTop + SideTabInset * StageScale;

    protected override bool ShowsSideTabs() => !Picker.Open;

    internal bool IsHovered(SceneSection section) => !OnTouch && CurrentSection == section;

    internal bool IsPointedAt(SceneSection section, int slot)
    {
        return !OnTouch && HighlightSection == section && HighlightSlot == slot;
    }

    internal bool IsIn(SceneSection section, float x, float y)
    {
        SectionLayout layout = FindSection(section);
        return layout != null && x >= layout.X && y >= layout.Y && x < layout.X + layout.Width &&
               y < layout.Y + layout.Height;
    }

    internal void LimitSections(SceneSection first, SceneSection end)
    {
        FirstSection = first;
        MaxSection = end;
        ApplyLayout();
    }

    internal void PointAt(SceneSection section, int index)
    {
        SectionLayout layout = FindSection(section);
        if (!OnController || layout == null || index < 0)
            return;
        float width = layout.SlotList ? layout.Pitch : layout.Width;
        float height = layout.SlotList ? layout.Pitch : layout.Height;
        PointerPos.X = (layout.X + (index % layout.Columns + 0.5f) * width) * PointerUnits;
        PointerPos.Y = (layout.Y + (index / layout.Columns + 0.5f) * height) * PointerUnits;
        CurrentSection = section;
        CurrentSlotX = index % layout.Columns;
        CurrentSlotY = index / layout.Columns;
    }

    internal void ClickSlot(int slot, int button, ClickType type) => base.SlotClicked(slot, button, type);

    internal void OpenInner(int slot) => _navigation.Open(PlayerId, handler.Source.Within(slot));

    internal void PressStation(int button) => Press(MenuButton.Station + button);

    internal void Press(int button)
    {
        Minecraft minecraft = Minecraft.GetInstance();
        if (button != MenuButton.Sort && button != MenuButton.StoreMatching)
            handler.ClickMenuButton(minecraft.LocalPlayers[PlayerId], button);
        minecraft.GameModes[PlayerId].HandleInventoryButtonClick(handler.ContainerId, button);
    }

    private static bool MovesPicker(ControllerActionId action)
    {
        return action is ControllerActionId.MenuA or ControllerActionId.MenuUp or ControllerActionId.MenuDown
            or ControllerActionId.MenuLeft or ControllerActionId.MenuRight;
    }

    private void ChooseStationView()
    {
        Station station = handler.Station;
        if (station == _viewed)
            return;
        _viewed = station;
        StationView = station == null ? null : StationViews.Create(station);
    }

    private void LeavePicker()
    {
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIBack);
        Picker.Close();
    }

    private void CycleUpgrade(int step)
    {
        for (int slot = handler.Selected + step; slot >= 0 && slot < handler.UpgradeCount; slot += step)
        {
            if (handler.UpgradeAt(slot) == null)
                continue;
            PressWithSound(MenuButton.SelectUpgrade + slot);
            return;
        }

        if (step < 0 && handler.Selected != NoUpgrade)
            PressWithSound(MenuButton.CloseUpgrade);
    }

    private void PressWithSound(int button)
    {
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        Press(button);
    }
}
