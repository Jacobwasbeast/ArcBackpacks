using ArcBackpacks.Menus;
using ArcBackpacks.Stations;
using ConsolesForever.Client.Gui.Components;

namespace ArcBackpacks.Screens.Stations;

internal sealed class StationSpot
{
    private const float ArrowRatio = 0.8f;

    internal StationSpot(BackpackScreen screen, Sheet sheet, Station station, float x, float y, float pitch, bool wide)
    {
        Screen = screen;
        Sheet = sheet;
        Station = station;
        X = x;
        Y = y;
        Pitch = pitch;
        Wide = wide;
    }

    internal BackpackScreen Screen { get; }
    internal Sheet Sheet { get; }
    internal Station Station { get; }
    internal float X { get; }
    internal float Y { get; }
    internal float Pitch { get; }
    internal bool Wide { get; }

    internal void Slot(int slot, float x, float y, float size)
    {
        Sheet.Slots(BackpackSections.StationSlot + slot, X + x, Y + y, 1, 1, size);
    }

    internal void Button(int button, float x0, float y0, float x1, float y1)
    {
        Sheet.Button(BackpackSections.StationButton + button, X + x0, Y + y0, X + x1, Y + y1);
    }

    internal void DrawSlots(MenuPainter painter)
    {
        for (int slot = 0; slot < BackpackMenu.StationSlots; slot++)
            Screen.DrawSection(painter, BackpackSections.StationSlot + slot);
    }

    internal void DrawArrow(MenuPainter painter, float x, float y, float width, float amount)
    {
        Sheet.DrawArrow(painter, X + x, Y + y, width, width * ArrowRatio, amount);
    }
}
