using ArcBackpacks.Stations;
using ConsolesForever.Client.Gui.Components;

namespace ArcBackpacks.Screens.Stations;

internal sealed class CraftingView : StationView
{
    private const int Side = CraftingStation.Side;
    private const float Arrow = 32.0f;
    private const float WideArrow = 22.0f;

    internal override float Width(float pitch, bool wide)
    {
        return wide ? pitch * 5.0f + ResultSize(pitch) : pitch * Side;
    }

    internal override float Height(float pitch, bool wide)
    {
        return pitch * Side + (wide ? 0.0f : 12.0f + ResultSize(pitch));
    }

    internal override void Layout(StationSpot spot)
    {
        float pitch = spot.Pitch;
        for (int cell = 0; cell < CraftingStation.Result; cell++)
            spot.Slot(cell, cell % Side * pitch, cell / Side * pitch, pitch);
        float size = ResultSize(pitch);
        if (spot.Wide)
            spot.Slot(CraftingStation.Result, pitch * 5.0f, (pitch * Side - size) * 0.5f, size);
        else
            spot.Slot(CraftingStation.Result, pitch * 1.5f, pitch * Side + 8.0f, size);
    }

    internal override void Draw(StationSpot spot, MenuPainter painter)
    {
        spot.DrawSlots(painter);
        float pitch = spot.Pitch;
        if (spot.Wide)
            spot.DrawArrow(painter, pitch * 4.0f - WideArrow * 0.5f, pitch * 1.5f - WideArrow * 0.4f, WideArrow, 0.0f);
        else
            spot.DrawArrow(painter, pitch * 1.5f - Arrow - 16.0f, pitch * Side + 16.0f, Arrow, 0.0f);
    }
}
