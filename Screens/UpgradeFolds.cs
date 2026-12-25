using System;
using ArcBackpacks.Menus;
using ArcBackpacks.Screens.Stations;
using ArcBackpacks.Upgrades;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;

namespace ArcBackpacks.Screens;

internal sealed class UpgradeFolds
{
    private const float RailPad = 11.0f;
    private const float RailTop = 72.0f;
    private const float Tuck = 12.0f;
    private const float Gap = 2.0f;
    private const float Pad = 14.0f;
    private const float Edge = 4.0f;
    private const float StationGap = 8.0f;
    private const float AboutHeight = 112.0f;
    private const float TextDrop = 18.0f;
    private const float DisabledAlpha = 0.5f;
    private const uint HoverFill = 0x40FFFFFF;
    private readonly BackpackScreen _screen;
    private readonly Sheet _sheet;
    private readonly UpgradePage _page;
    private MenuShape _shape;
    private float _panelX0;
    private float _panelX1;
    private float _top;

    internal UpgradeFolds(BackpackScreen screen, Sheet sheet)
    {
        _screen = screen;
        _sheet = sheet;
        _page = new UpgradePage(screen, sheet, PageStyle.Fold);
    }

    private BackpackMenu Menu => _screen.Handler;
    private float Pitch => _shape.Pitch;
    private float ItemSize => Pitch - 4.0f;
    private float Head => Pitch + 10.0f;
    private float RailX => _panelX0 - _shape.RailWidth;
    private float TabX => _panelX1 + Edge;
    private float TabRight => TabX + _shape.TabWidth - Edge;
    private float FoldX => _shape.FoldsAside ? _panelX1 + _shape.TabWidth : TabX;
    private float FoldRight => FoldX + _shape.FoldWidth;
    private float FirstTab => _top + MenuShape.FoldTop;

    internal void Layout(MenuShape shape, float panelX0, float panelX1, float top)
    {
        _shape = shape;
        _panelX0 = panelX0;
        _panelX1 = panelX1;
        _top = top;
        _sheet.Slots(BackpackSections.Upgrades, RailX + RailPad, top + RailTop + RailPad, 1, Menu.UpgradeCount, Pitch);
        float y = FirstTab;
        for (int slot = 0; slot < Menu.UpgradeCount; slot++)
        {
            if (Menu.UpgradeAt(slot) == null)
                continue;
            bool open = slot == Menu.Selected;
            _sheet.Button(BackpackSections.UpgradeTab + slot, panelX1, y,
                open && !shape.FoldsAside ? FoldRight : TabRight, y + shape.TabSize);
            if (open)
                LayoutOpen((shape.FoldsAside ? FirstTab : y) + Head);
            y += TabHeight(slot) + Gap;
        }
    }

    internal void DrawBehind(MenuPainter painter)
    {
        float top = _top + RailTop;
        _sheet.DrawPanel(painter, RailX, top, _panelX0 + Tuck, top + RailPad * 2.0f + Menu.UpgradeCount * Pitch);
        float y = FirstTab;
        for (int slot = 0; slot < Menu.UpgradeCount; slot++)
        {
            if (Menu.UpgradeAt(slot) == null)
                continue;
            bool open = slot == Menu.Selected;
            float right = !open ? TabRight : _shape.FoldsAside ? TabRight + Tuck : FoldRight;
            _sheet.DrawPanel(painter, _panelX1 - Tuck, y, right, y + TabHeight(slot));
            y += TabHeight(slot) + Gap;
        }

        if (_shape.FoldsAside && Menu.Settings != null)
            _sheet.DrawPanel(painter, FoldX, FirstTab, FoldRight, FirstTab + OpenHeight());
    }

    internal void Draw(MenuPainter painter)
    {
        float y = FirstTab;
        for (int slot = 0; slot < Menu.UpgradeCount; slot++)
        {
            ItemInstance stack = _screen.GetSlotItem(BackpackSections.Upgrades, slot);
            float railY = _top + RailTop + RailPad + slot * Pitch;
            _sheet.DrawSlot(painter, RailX + RailPad, railY, Pitch,
                _screen.IsPointedAt(BackpackSections.Upgrades, slot));
            if (Menu.UpgradeAt(slot) == null)
                continue;
            float alpha = Menu.IsEnabled(slot) ? 1.0f : DisabledAlpha;
            _sheet.DrawItem(painter, stack, RailX + RailPad + 2.0f, railY + 2.0f, ItemSize, alpha);
            if (slot != Menu.Selected && _screen.IsHovered(BackpackSections.UpgradeTab + slot))
                painter.Rect(_sheet.X(_panelX1 + 2.0f), _sheet.Y(y + 6.0f), _sheet.X(TabRight - 6.0f),
                    _sheet.Y(y + _shape.TabSize - 6.0f), HoverFill);
            _sheet.DrawItem(painter, stack, TabX + Edge, y + (_shape.TabSize - ItemSize) * 0.5f, ItemSize, alpha);
            if (slot == Menu.Selected)
                DrawOpen(painter, _shape.FoldsAside ? FirstTab : y);
            y += TabHeight(slot) + Gap;
        }
    }

    private float TabHeight(int slot)
    {
        return slot == Menu.Selected && !_shape.FoldsAside ? OpenHeight() : _shape.TabSize;
    }

    private float OpenHeight()
    {
        UpgradeSettings settings = Menu.Settings;
        bool controls = UpgradePage.HasControls(settings);
        float station = _screen.StationView?.Height(Pitch, false) ?? 0.0f;
        float content = controls ? _page.Height(settings, Pitch) : station > 0.0f ? 0.0f : AboutHeight;
        return Head + station + (controls && station > 0.0f ? StationGap : 0.0f) + content + Pad;
    }

    private void LayoutOpen(float y)
    {
        float x = FoldX + Pad - Edge;
        float right = FoldRight - Pad;
        StationView view = _screen.StationView;
        if (view != null)
        {
            _screen.StationSpot = new StationSpot(_screen, _sheet, Menu.Station,
                x + MathF.Round((right - x - view.Width(Pitch, false)) * 0.5f), y, Pitch, false);
            view.Layout(_screen.StationSpot);
            y += view.Height(Pitch, false) + StationGap;
        }

        _page.Layout(Menu.Settings, x, y, right, Pitch, false);
    }

    private void DrawOpen(MenuPainter painter, float y)
    {
        UpgradeSettings settings = Menu.Settings;
        float right = FoldRight - Pad;
        _sheet.DrawLabel(painter, BackpackScreen.Text(settings.Item.Key),
            FoldX + (_shape.FoldsAside ? Pad : Head), y + (Head - TextDrop) * 0.5f, right);
        if (_screen.StationView != null)
            _screen.StationView.Draw(_screen.StationSpot, painter);
        else if (!UpgradePage.HasControls(settings))
            _sheet.DrawText(painter, BackpackScreen.About(settings.Item), FoldX + Pad, y + Head, right,
                y + Head + AboutHeight);
        _page.Draw(painter, settings);
    }
}
