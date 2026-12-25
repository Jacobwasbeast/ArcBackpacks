using ArcBackpacks.Menus;
using ArcBackpacks.Upgrades;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;

namespace ArcBackpacks.Screens;

internal sealed class SlotPicker
{
    private const float Gap = 3.0f;
    private const float RemoveShare = 0.65f;
    private const int HotbarSize = BackpackMenu.HotbarSize;
    private static readonly string[] s_handKeys = { "any_slot", "main_hand", "off_hand" };
    private readonly BackpackScreen _screen;
    private float _labelY;

    internal SlotPicker(BackpackScreen screen)
    {
        _screen = screen;
    }

    internal bool Open { get; private set; }

    internal void Show(int filter)
    {
        if (_screen.Handler.FilterItem(filter).IsEmpty())
            return;
        _screen.Press(MenuButton.EditFilter + filter);
        Open = true;
        _screen.LimitSections(BackpackSections.PickSlot, BackpackSections.PickEnd);
        int target = _screen.Handler.Settings.TargetAt(filter);
        if (target < (int)RefillTarget.Hotbar)
            _screen.PointAt(BackpackSections.PickSlot + target, 0);
        else
            _screen.PointAt(BackpackSections.PickHotbar, target - (int)RefillTarget.Hotbar);
    }

    internal void Close()
    {
        if (!Open)
            return;
        Open = false;
        _screen.LimitSections(BackpackSections.Hotbar, BackpackSections.PageEnd);
        _screen.PointAt(BackpackSections.Filter, _screen.Handler.Editing);
    }

    internal void CloseIfRemoved()
    {
        if (Open && (_screen.Handler.Editing < 0 || _screen.Handler.FilterItem(_screen.Handler.Editing).IsEmpty()))
            Close();
    }

    internal void ClickButton(SceneSection section)
    {
        if (section >= BackpackSections.PickSlot && section < BackpackSections.PickHotbar)
        {
            _screen.Press(MenuButton.SetTarget + (section - BackpackSections.PickSlot));
            return;
        }

        if (section == BackpackSections.PickRemove)
            _screen.Press(MenuButton.RemoveFilter);
        Close();
    }

    internal void ClickHotbar(int slot)
    {
        _screen.Press(MenuButton.SetTarget + (int)RefillTarget.Hotbar + slot);
    }

    internal void Layout(Sheet sheet, PageStyle style, float x, float y, float width, bool done)
    {
        float button = (width - Gap * 2.0f) / s_handKeys.Length;
        for (int hand = 0; hand < s_handKeys.Length; hand++)
        {
            float left = x + hand * (button + Gap);
            sheet.Button(BackpackSections.PickSlot + hand, left, y, left + button, y + style.Button);
        }

        _labelY = y + style.Button + Gap * 2.0f;
        float cell = width / HotbarSize;
        float space = style.Button * 0.5f;
        float hotbar = y + style.Button + sheet.LineHeight + Gap * 2.0f;
        float remove = hotbar + cell + space;
        sheet.Slots(BackpackSections.PickHotbar, x, hotbar, HotbarSize, 1, cell);
        float right = done ? x + (width - Gap) * RemoveShare : x + width;
        sheet.Button(BackpackSections.PickRemove, x, remove, right, remove + style.Button);
        if (done)
            sheet.Button(BackpackSections.PickDone, right + Gap, remove, x + width, remove + style.Button);
    }

    internal void Draw(Sheet sheet, MenuPainter painter, float x, float y, float right, float icon)
    {
        BackpackMenu menu = _screen.Handler;
        int target = menu.Settings?.TargetAt(menu.Editing) ?? 0;
        int slot = target - (int)RefillTarget.Hotbar;
        string place = slot < 0
            ? BackpackScreen.Text(s_handKeys[target])
            : BackpackScreen.Text("hotbar_slot").Replace("%s", (slot + 1).ToString());
        sheet.DrawItem(painter, menu.FilterItem(menu.Editing), x, y, icon, 1.0f);
        sheet.DrawLabel(painter, BackpackScreen.Text("keep_in").Replace("%s", place), x + icon * 1.25f,
            y + icon * 0.5f - sheet.LineHeight * 0.4f, right);
        for (int hand = 0; hand < s_handKeys.Length; hand++)
            sheet.DrawButton(painter, BackpackSections.PickSlot + hand, BackpackScreen.Text(s_handKeys[hand]),
                hand == target);
        sheet.DrawLabel(painter, BackpackScreen.Text("hotbar"), x, _labelY, right);
        DrawHotbar(painter, slot);
        sheet.DrawButton(painter, BackpackSections.PickRemove, BackpackScreen.Text("remove_filter"));
        sheet.DrawButton(painter, BackpackSections.PickDone, BackpackScreen.Text("done"));
    }

    private void DrawHotbar(MenuPainter painter, int chosen)
    {
        SectionLayout layout = _screen.FindSection(BackpackSections.PickHotbar);
        float size = layout.Pitch * MenuLegacyArt.SlotItem;
        float inset = (layout.Pitch - size) * 0.5f;
        for (int cell = 0; cell < HotbarSize; cell++)
        {
            float x = layout.X + cell * layout.Pitch;
            MenuLegacyArt.Slot(painter, x, layout.Y, layout.Pitch,
                cell == chosen || _screen.IsPointedAt(BackpackSections.PickHotbar, cell), 1.0f);
            _screen.DrawItemAt(_screen.GetSlotItem(BackpackSections.PickHotbar, cell), x + inset, layout.Y + inset,
                size, 1.0f, false);
        }
    }
}
