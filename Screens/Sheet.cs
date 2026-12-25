using System.Collections.Generic;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Items;

namespace ArcBackpacks.Screens;

internal sealed class Sheet
{
    private const uint TextColour = 0xFF3F3F3F;
    private const uint CountColour = 0xFFFFFFFF;
    private const float LabelHeight = 9.0f;
    private const float ItemSize = 16.0f;
    private const float SmallText = 0.75f;
    private const int Thousand = 1000;
    private const int MostSmall = 64;
    private readonly BackpackScreen _screen;
    private readonly bool _staged;

    internal Sheet(BackpackScreen screen, bool staged)
    {
        _screen = screen;
        _staged = staged;
    }

    internal float Scale => _staged ? UINativeContainerScene.StageScale : 1.0f;
    internal float LineHeight => _staged ? 22.0f : 11.0f;

    internal float X(float x) => _staged ? _screen.StageX(x) : x;

    internal float Y(float y) => _staged ? _screen.StageY(y) : y;

    internal void Slots(SceneSection section, float x, float y, int columns, int rows, float pitch)
    {
        _screen.SetFrameSlots(section, X(x), Y(y), columns, rows, pitch * Scale);
    }

    internal void Button(SceneSection section, float x0, float y0, float x1, float y1)
    {
        _screen.SetFrameButton(section, X(x0), Y(y0), X(x1), Y(y1));
    }

    internal void DrawPanel(MenuPainter painter, float x0, float y0, float x1, float y1)
    {
        MenuLegacyArt.Panel(painter, X(x0), Y(y0), X(x1), Y(y1), 1.0f);
    }

    internal void DrawLabel(MenuPainter painter, string text, float x, float y, float right)
    {
        if (_staged)
            _screen.StageLabel(painter, painter.Trim(text, (int)((right - x) * Scale)), x, y, right, false);
        else
            MenuLegacyArt.Label(painter, painter.Trim(text, (int)(right - x)), x, y, right, y + LabelHeight, false,
                1.0f, TextColour, 1.0f);
    }

    internal float TextHeight(MenuPainter painter, string text, float width)
    {
        return painter.Wrap(text, (int)(width * Scale)).Count * LineHeight;
    }

    internal float DrawText(MenuPainter painter, string text, float x, float y, float right, float bottom)
    {
        List<string> lines = painter.Wrap(text, (int)((right - x) * Scale));
        for (int i = 0; i < lines.Count && y + LineHeight <= bottom; i++)
        {
            DrawLabel(painter, lines[i], x, y, right + 1.0f / Scale);
            y += LineHeight;
        }

        return y;
    }

    internal void DrawButton(MenuPainter painter, SceneSection section, string label, bool chosen = false)
    {
        SectionLayout layout = _screen.FindSection(section);
        if (layout == null)
            return;
        float right = layout.X + layout.Width;
        float bottom = layout.Y + layout.Height;
        if (!chosen)
        {
            _screen.Art.Button(painter, layout.X, layout.Y, right, bottom, _screen.IsHovered(section), true, label,
                1.0f);
            return;
        }

        MenuLegacyArt.GroupButton(painter, layout.X, layout.Y, right, bottom, true, false, 1.0f);
        MenuLegacyArt.Label(painter, label, layout.X, layout.Y, right, bottom, true, 1.0f, MenuLegacyArt.DefaultLabel,
            1.0f);
    }

    internal void DrawItemButton(MenuPainter painter, SceneSection section, ItemInstance item, bool chosen)
    {
        SectionLayout layout = _screen.FindSection(section);
        if (layout == null)
            return;
        MenuLegacyArt.GroupButton(painter, layout.X, layout.Y, layout.X + layout.Width, layout.Y + layout.Height,
            chosen, _screen.IsHovered(section), 1.0f);
        float size = layout.Height * MenuLegacyArt.SlotItem;
        _screen.DrawItemAt(item, layout.X + (layout.Width - size) * 0.5f, layout.Y + (layout.Height - size) * 0.5f,
            size, 1.0f, false);
    }

    internal void DrawArrow(MenuPainter painter, float x, float y, float width, float height, float amount)
    {
        MenuLegacyArt.CraftArrow(painter, X(x), Y(y), X(x + width), Y(y + height), amount, 1.0f);
    }

    internal void DrawSlot(MenuPainter painter, float x, float y, float size, bool highlighted)
    {
        MenuLegacyArt.Slot(painter, X(x), Y(y), size * Scale, highlighted, 1.0f);
    }

    internal void DrawItem(MenuPainter painter, ItemInstance item, float x, float y, float size, float alpha,
        bool counted = false)
    {
        DrawItemAt(painter, item, X(x), Y(y), size * Scale, alpha, counted);
    }

    internal void DrawContents(MenuPainter painter)
    {
        SectionLayout layout = _screen.FindSection(BackpackSections.Contents);
        for (int slot = 0; layout != null && slot < layout.Columns * layout.Rows; slot++)
        {
            ItemInstance item = _screen.GetSlotItem(BackpackSections.Contents, slot);
            if (item.GetCount() <= MostSmall)
            {
                _screen.DrawSlot(painter, BackpackSections.Contents, slot, null);
                continue;
            }

            float x = layout.X + slot % layout.Columns * layout.Pitch;
            float y = layout.Y + slot / layout.Columns * layout.Pitch;
            float size = layout.Pitch * MenuLegacyArt.SlotItem;
            float inset = (layout.Pitch - size) * 0.5f;
            MenuLegacyArt.Slot(painter, x, y, layout.Pitch, _screen.IsPointedAt(BackpackSections.Contents, slot), 1.0f);
            DrawItemAt(painter, item, x + inset, y + inset, size, 1.0f, true);
        }
    }

    private void DrawItemAt(MenuPainter painter, ItemInstance item, float x, float y, float size, float alpha,
        bool counted)
    {
        bool large = item.GetCount() > MostSmall;
        _screen.DrawItemAt(item, x, y, size, alpha, counted && !large);
        if (!counted || !large)
            return;
        int count = item.GetCount();
        string text = count < Thousand ? count.ToString() : count / Thousand + "k";
        float scale = size / ItemSize * SmallText;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + size, y + size, 0.0f);
        GlStateManager.Scalef(scale, scale, 1.0f);
        GlStateManager.DisableDepthTest();
        painter.Text(text, -painter.Width(text), -(int)LabelHeight + 1, CountColour, true);
        GlStateManager.EnableDepthTest();
        GlStateManager.PopMatrix();
    }
}
