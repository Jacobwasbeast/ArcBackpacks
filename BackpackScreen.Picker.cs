using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcBackpacks;

public sealed partial class BackpackScreen
{
    private const float PickerX = PanelX0 + 29.0f;
    private const float PickerTop = 48.0f;
    private const float PickerWidth = 422.0f;
    private const float PickerHeight = 232.0f;
    private const float PickerInner = PickerX + 22.0f;
    private const float PickerRight = PickerInner + WideColumns * StageSlot;
    private const float PickerItemTop = 16.0f;
    private const float PickerLabelTop = 22.0f;
    private const float HandsTop = 58.0f;
    private const float HandPitch = 127.0f;
    private const float HandWidth = 124.0f;
    private const float TargetsTop = 110.0f;
    private const float RemoveTop = 168.0f;
    private const float ShadeInset = 4.0f;
    private const float PointerUnits = 2.0f;
    private const uint Shade = 0x66000000;
    private static readonly string[] s_handKeys = { "any_slot", "main_hand", "off_hand" };
    private bool _picking;

    private float PickerY => ListY + PickerTop;

    private static bool PickerHandles(ControllerActionId action)
    {
        return action is ControllerActionId.MenuA or ControllerActionId.MenuUp or ControllerActionId.MenuDown
            or ControllerActionId.MenuLeft or ControllerActionId.MenuRight;
    }

    private void OpenPicker(int filter)
    {
        if (handler.FilterItem(filter).IsEmpty())
            return;
        Press(MenuButton.EditFilter + filter);
        _picking = true;
        FirstSection = BackpackSections.AnySlot;
        MaxSection = BackpackSections.PickerEnd;
        ApplyLayout();
        int target = handler.Settings.TargetAt(filter);
        if (target < (int)RefillTarget.Hotbar)
            PointAt(BackpackSections.AnySlot + target, 0);
        else
            PointAt(BackpackSections.TargetHotbar, target - (int)RefillTarget.Hotbar);
    }

    private void ClosePicker()
    {
        _picking = false;
        FirstSection = BackpackSections.Hotbar;
        MaxSection = BackpackSections.PageEnd;
        PointAt(BackpackSections.Filter, handler.Editing);
    }

    private void LeavePicker()
    {
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIBack);
        ClosePicker();
    }

    private void PointAt(SceneSection section, int index)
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

    private void ClickPicker(SceneSection section)
    {
        if (section is >= BackpackSections.AnySlot and <= BackpackSections.OffHand)
        {
            Press(MenuButton.SetTarget + (section - BackpackSections.AnySlot));
        }
        else if (section == BackpackSections.RemoveFilter)
        {
            Press(MenuButton.RemoveFilter);
            ClosePicker();
        }
        else
        {
            ClosePicker();
        }
    }

    private bool TouchUpgrades(float x, float y, bool pressed)
    {
        if (_picking)
        {
            if (pressed)
                TouchPicker(x, y);
            return true;
        }

        if (!pressed)
            return false;
        _touchTip = SceneSection.None;
        int upgrade = Hit(BackpackSections.Upgrades, x, y);
        if (upgrade >= 0 && HandEmpty && handler.HasUpgrade(upgrade))
        {
            if (upgrade != handler.Selected)
            {
                PressWithSound(MenuButton.SelectUpgrade + upgrade);
                ClearTouchPick();
                return true;
            }

            if (CurrentSection != BackpackSections.Upgrades)
                ClearTouchPick();
            return false;
        }

        int filter = Hit(BackpackSections.Filter, x, y);
        if (filter < 0)
            return false;
        if (HandEmpty && TouchActionsOpen() &&
            CurrentSection is BackpackSections.Inventory or BackpackSections.Hotbar)
        {
            HandleKeyDown(PlayerId, (int)ControllerActionId.QuickMoveModifier, false);
            return true;
        }

        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        if (HandEmpty && PicksSlots)
            OpenPicker(filter);
        else
            SlotClicked(handler.FilterStart + filter, 0, ConsolesForever.Menus.ClickType.Pickup);
        return true;
    }

    private void ClearTouchPick()
    {
        _clearingPick = true;
        ApplyLayout();
        _clearingPick = false;
        ApplyLayout();
    }

    private void TouchPicker(float x, float y)
    {
        if (StageContains(x, y, PickerX, PickerY, PickerX + PickerWidth, PickerY + PickerHeight))
        {
            int slot = Hit(BackpackSections.TargetHotbar, x, y);
            if (slot >= 0)
            {
                PressWithSound(MenuButton.SetTarget + (int)RefillTarget.Hotbar + slot);
                return;
            }

            for (SceneSection section = BackpackSections.AnySlot; section < BackpackSections.PickerEnd; section++)
            {
                if (Hit(section, x, y) < 0)
                    continue;
                ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
                ClickPicker(section);
                return;
            }

            return;
        }

        LeavePicker();
    }

    private void LayoutPicker()
    {
        for (int hand = 0; hand < s_handKeys.Length; hand++)
        {
            float x = PickerInner + hand * HandPitch;
            StageButton(BackpackSections.AnySlot + hand, x, PickerY + HandsTop, x + HandWidth,
                PickerY + HandsTop + ButtonHeight);
        }

        StageSlots(BackpackSections.TargetHotbar, PickerInner, PickerY + TargetsTop, WideColumns, 1, StageSlot);
        StageButton(BackpackSections.RemoveFilter, PickerInner, PickerY + RemoveTop, PickerRight,
            PickerY + RemoveTop + ButtonHeight);
    }

    private void DrawPicker(MenuPainter painter)
    {
        float inset = ShadeInset * StageScale;
        painter.Rect(WindowX0 + inset, StageY(BodyY + ShadeInset), WindowX1 - inset, WindowY1 - inset, Shade);
        for (int tab = 0; tab < 2; tab++)
        {
            float x = TabX + tab * TabPitch + ShadeInset;
            float top = BodyY - TabHeight + ShadeInset + (tab == 1 ? 0.0f : 3.0f);
            painter.Rect(StageX(x), StageY(top), StageX(x + TabWidth - ShadeInset * 2.0f),
                StageY(BodyY + (tab == 1 ? ShadeInset : 0.0f)), Shade);
        }

        StagePanel(painter, PickerX, PickerY, PickerX + PickerWidth, PickerY + PickerHeight);
        int target = handler.Settings?.TargetAt(handler.Editing) ?? 0;
        int slot = target - (int)RefillTarget.Hotbar;
        string place = slot < 0
            ? Text(s_handKeys[target])
            : Text("hotbar_slot").Replace("%s", (slot + 1).ToString());
        StageItem(handler.FilterItem(handler.Editing), PickerInner, PickerY + PickerItemTop, ItemSize, 1.0f);
        StageLabel(painter, Text("keep_in").Replace("%s", place), PickerInner + StageSlot, PickerY + PickerLabelTop,
            PickerRight, false);
        for (int hand = 0; hand < s_handKeys.Length; hand++)
            DrawButton(painter, BackpackSections.AnySlot + hand, Text(s_handKeys[hand]), hand == target);
        for (int cell = 0; cell < WideColumns; cell++)
        {
            float x = PickerInner + cell * StageSlot;
            bool hovered = !OnTouch && HighlightSection == BackpackSections.TargetHotbar && HighlightSlot == cell;
            MenuLegacyArt.Slot(painter, StageX(x), StageY(PickerY + TargetsTop), StageSlot * StageScale,
                hovered || cell == slot, 1.0f);
            StageItem(GetSlotItem(BackpackSections.Hotbar, cell), x + ItemInset, PickerY + TargetsTop + ItemInset,
                ItemSize, 1.0f);
        }

        DrawButton(painter, BackpackSections.RemoveFilter, Text("remove_filter"), false);
    }
}
