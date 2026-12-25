using System;
using ConsolesForever.Client.Gui.Components;

namespace ArcBackpacks.Screens.Stations;

internal abstract class StationView
{
    private const float ResultShare = 1.22f;

    internal abstract float Width(float pitch, bool wide);

    internal abstract float Height(float pitch, bool wide);

    internal abstract void Layout(StationSpot spot);

    internal abstract void Draw(StationSpot spot, MenuPainter painter);

    internal virtual void Click(StationSpot spot, int button) => spot.Screen.PressStation(button);

    protected static float ResultSize(float pitch) => MathF.Round(pitch * ResultShare);
}
