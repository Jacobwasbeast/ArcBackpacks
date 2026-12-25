using ArcBackpacks.Stations;
using ConsolesForever.Client.Gui.Components;

namespace ArcBackpacks.Screens.Stations;

internal sealed class CookingView : StationView
{
    private const string FireTexture = "block/fire_0";
    private const float Arrow = 32.0f;
    private const float WideArrow = 24.0f;
    private const uint Lit = 0xFFFFFFFF;
    private const uint Unlit = 0x38000000;
    private readonly MenuTexture _fire = new();

    internal override float Width(float pitch, bool wide)
    {
        return (wide ? pitch * 3.4f : pitch + 62.0f) + ResultSize(pitch);
    }

    internal override float Height(float pitch, bool wide) => wide ? pitch * 3.0f : pitch * 2.0f + 36.0f;

    internal override void Layout(StationSpot spot)
    {
        float pitch = spot.Pitch;
        float height = Height(pitch, spot.Wide);
        float size = ResultSize(pitch);
        spot.Slot(CookingStation.Input, 0.0f, 0.0f, pitch);
        spot.Slot(CookingStation.Fuel, 0.0f, height - pitch, pitch);
        spot.Slot(CookingStation.Output, Width(pitch, spot.Wide) - size, (height - size) * 0.5f, size);
    }

    internal override void Draw(StationSpot spot, MenuPainter painter)
    {
        spot.DrawSlots(painter);
        var station = (CookingStation)spot.Station;
        float pitch = spot.Pitch;
        float height = Height(pitch, spot.Wide);
        float between = height - pitch * 2.0f;
        float fire = between * 0.8f;
        DrawFire(spot, painter, (pitch - fire) * 0.5f, pitch + between * 0.1f, fire, station.FuelShare);
        float arrow = spot.Wide ? WideArrow : Arrow;
        float right = Width(pitch, spot.Wide) - ResultSize(pitch);
        spot.DrawArrow(painter, (pitch + right - arrow) * 0.5f, height * 0.5f - arrow * 0.4f, arrow,
            station.CookedShare);
    }

    private void DrawFire(StationSpot spot, MenuPainter painter, float x, float y, float size, float share)
    {
        if (!_fire.Ready())
            spot.Screen.LoadJavaTexture(_fire, FireTexture);
        if (!_fire.Ready())
            return;
        float frame = (float)_fire.Width / _fire.Height;
        float x0 = spot.Sheet.X(spot.X + x);
        float y0 = spot.Sheet.Y(spot.Y + y);
        float x1 = spot.Sheet.X(spot.X + x + size);
        float y1 = spot.Sheet.Y(spot.Y + y + size);
        painter.Image(_fire, x0, y0, x1, y1, 0.0f, 0.0f, 1.0f, frame, Unlit);
        if (share > 0.0f)
            painter.Image(_fire, x0, y1 - (y1 - y0) * share, x1, y1, 0.0f, frame * (1.0f - share), 1.0f, frame, Lit);
    }
}
