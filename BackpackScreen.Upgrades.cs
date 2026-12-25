using System;
using System.Collections.Generic;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;

namespace ArcBackpacks;

public sealed partial class BackpackScreen
{
    private const float SettingsX = GridX + 60.0f;
    private const float SettingsRight = ColumnX + ColumnWidth;
    private const float ButtonWidth = 190.0f;
    private const float ButtonHeight = 40.0f;
    private const float EnabledTop = 42.0f;
    private const float EnabledHeight = 32.0f;
    private const float ModeTop = 84.0f;
    private const float CompareTop = 128.0f;
    private const float TextTop = 174.0f;
    private const float TextBottom = 252.0f;
    private const float TextInset = 12.0f;
    private const float TextLead = 7.0f;
    private const float TextStep = 22.0f;
    private const float OffAlpha = 0.4f;
    private const float DisabledAlpha = 0.5f;
    private const uint SelectionColour = 0xFF000000;

    private SceneSection _touchTip = SceneSection.None;

    private bool PicksSlots => handler.Settings is { Item: { Kind: UpgradeKind.Refill, Advanced: true } };

    private static string ModeKey(UpgradeSettings settings)
    {
        return settings?.Mode switch
        {
            FilterMode.Only => "only",
            FilterMode.MatchPack => "match_pack",
            _ => "except"
        };
    }

    private static string CompareKey(UpgradeSettings settings)
    {
        return settings?.SameMod == true ? "same_mod" : "same_item";
    }

    private void LayoutUpgrades()
    {
        StageSlots(BackpackSections.Upgrades, GridX, ListY, 1, handler.UpgradeCount, StageSlot);
        UpgradeSettings settings = handler.Settings;
        if (settings == null)
            return;
        UpgradeItem upgrade = settings.Item;
        StageButton(BackpackSections.Enabled, SettingsX, ListY + EnabledTop, SettingsX + ButtonWidth,
            ListY + EnabledTop + EnabledHeight);
        if (upgrade.Kind != UpgradeKind.Refill)
        {
            StageSettingButton(BackpackSections.Mode, ModeTop);
            if (upgrade.Advanced)
                StageSettingButton(BackpackSections.Compare, CompareTop);
        }

        if (settings.Mode != FilterMode.MatchPack)
            StageSlots(BackpackSections.Filter, SettingsRight - upgrade.FilterColumns * StageSlot, ListY,
                upgrade.FilterColumns, upgrade.FilterRows, StageSlot);
    }

    private void StageSettingButton(SceneSection section, float top)
    {
        StageButton(section, SettingsX, ListY + top, SettingsX + ButtonWidth, ListY + top + ButtonHeight);
    }

    private void DrawUpgrades(MenuPainter painter)
    {
        StageLabel(painter, Text("upgrades"), LabelX, BodyY + TitleTop, ColumnX, false);
        for (int slot = 0; slot < handler.UpgradeCount; slot++)
            DrawUpgradeSlot(painter, slot);
        DrawSelection(painter);
        UpgradeSettings settings = handler.Settings;
        if (settings == null)
        {
            DrawLines(painter, Text("no_upgrade"), SettingsX, ListY + ItemInset, SettingsRight - SettingsX);
            return;
        }

        UpgradeItem upgrade = settings.Item;
        float filterX = SettingsRight - upgrade.FilterColumns * StageSlot;
        StageLabel(painter, Text("filter"), filterX, BodyY + TitleTop, SettingsRight, false);
        ItemInstance stack = GetSlotItem(BackpackSections.Upgrades, handler.Selected);
        string name = painter.Trim(stack.GetHoverName(), (int)((filterX - SettingsX - LabelGap) * StageScale));
        StageLabel(painter, name, SettingsX, ListY + 1.0f, filterX, false);
        MenuLegacyArt.Checkbox(painter, StageX(SettingsX), StageY(ListY + EnabledTop), settings.Enabled,
            IsHovered(BackpackSections.Enabled), true, Text("enabled"), 1.0f);
        DrawButton(painter, BackpackSections.Mode, Text(ModeKey(settings)), false);
        DrawButton(painter, BackpackSections.Compare, Text(CompareKey(settings)), false);
        DrawDescription(painter, upgrade);
        if (settings.Mode != FilterMode.MatchPack)
        {
            DrawSection(painter, BackpackSections.Filter);
            return;
        }

        for (int cell = 0; cell < upgrade.FilterSize; cell++)
            MenuLegacyArt.Slot(painter, StageX(filterX + cell % upgrade.FilterColumns * StageSlot),
                StageY(ListY + cell / upgrade.FilterColumns * StageSlot), StageSlot * StageScale, false, OffAlpha);
    }

    private void DrawSelection(MenuPainter painter)
    {
        float x0 = StageX(GridX);
        float y0 = StageY(ListY + handler.Selected * StageSlot);
        float x1 = x0 + StageSlot * StageScale;
        float y1 = y0 + StageSlot * StageScale;
        painter.Rect(x0 - 1.0f, y0 - 1.0f, x1 + 1.0f, y0, SelectionColour);
        painter.Rect(x0 - 1.0f, y1, x1 + 1.0f, y1 + 1.0f, SelectionColour);
        painter.Rect(x0 - 1.0f, y0, x0, y1, SelectionColour);
        painter.Rect(x1, y0, x1 + 1.0f, y1, SelectionColour);
    }

    private void DrawUpgradeSlot(MenuPainter painter, int slot)
    {
        float y = ListY + slot * StageSlot;
        bool hovered = !OnTouch && HighlightSection == BackpackSections.Upgrades && HighlightSlot == slot;
        MenuLegacyArt.Slot(painter, StageX(GridX), StageY(y), StageSlot * StageScale,
            hovered || slot == handler.Selected, 1.0f);
        ItemInstance upgrade = GetSlotItem(BackpackSections.Upgrades, slot);
        if (!upgrade.IsEmpty())
            StageItem(upgrade, GridX + ItemInset, y + ItemInset, ItemSize,
                handler.IsEnabled(slot) ? 1.0f : DisabledAlpha);
    }

    private void DrawButton(MenuPainter painter, SceneSection section, string label, bool chosen)
    {
        float x0 = 0.0f;
        float y0 = 0.0f;
        float x1 = 0.0f;
        float y1 = 0.0f;
        if (!ButtonRect(section, ref x0, ref y0, ref x1, ref y1))
            return;
        if (!chosen)
        {
            Art.Button(painter, x0, y0, x1, y1, IsHovered(section), true, label, 1.0f);
            return;
        }

        MenuLegacyArt.GroupButton(painter, x0, y0, x1, y1, true, false, 1.0f);
        MenuLegacyArt.Label(painter, label, x0, y0, x1, y1, true, 1.0f, MenuLegacyArt.DefaultLabel, 1.0f);
    }

    private void DrawDescription(MenuPainter painter, UpgradeItem upgrade)
    {
        string kind = upgrade.Kind switch
        {
            UpgradeKind.Pickup => "pickup",
            UpgradeKind.Magnet => "magnet",
            UpgradeKind.Refill => "refill",
            _ => throw new InvalidOperationException("No description for upgrade " + (int)upgrade.Kind)
        };
        string key = kind + (upgrade.Advanced ? ".advanced" : ".basic");
        if (_rows == ShownRows)
        {
            StageWell(painter, SettingsX, ListY + TextTop, SettingsRight, ListY + TextBottom, MenuLegacyArt.WellFill);
            DrawLines(painter, Text(key), SettingsX + TextInset, ListY + TextTop + TextLead,
                SettingsRight - SettingsX - TextInset * 2.0f);
        }
        else if (upgrade.Kind == UpgradeKind.Refill)
        {
            DrawLines(painter, Text(upgrade.Advanced ? key + ".short" : key), SettingsX, ListY + ModeTop,
                SettingsRight - upgrade.FilterColumns * StageSlot - SettingsX - TextInset);
        }
    }

    private void DrawTouchTip(MenuPainter painter)
    {
        if (_touchTip != SceneSection.None && handler.Settings != null)
            DrawLegacyText(painter, GetSectionHoverText(_touchTip), StageX(LabelX), StageY(InventoryLabelY - LabelGap),
                1.0f);
    }

    private void DrawLines(MenuPainter painter, string text, float x, float y, float width)
    {
        List<string> lines = painter.Wrap(text, (int)(width * StageScale));
        for (int line = 0; line < lines.Count; line++)
            StageLabel(painter, lines[line], x, y + line * TextStep, x + width * 2.0f, false);
    }
}
