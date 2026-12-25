using ArcBackpacks.Stations;
using ConsolesForever.Client.Gui.Components;

namespace ArcBackpacks.Screens.Stations;

internal sealed class JukeboxView : StationView
{
    private const float ButtonHeight = 34.0f;
    private const float WideButtonHeight = 25.0f;
    private const float WideButtonWidth = 60.0f;
    private const float Gap = 4.0f;

    internal override float Width(float pitch, bool wide)
    {
        return wide ? pitch + (WideButtonWidth + Gap) * 2.0f : pitch * 4.0f + 32.0f;
    }

    internal override float Height(float pitch, bool wide)
    {
        return wide ? pitch : pitch + Gap * 2.0f + ButtonHeight;
    }

    internal override void Layout(StationSpot spot)
    {
        float pitch = spot.Pitch;
        float width = Width(pitch, spot.Wide);
        if (spot.Wide)
        {
            float x = pitch + Gap;
            float top = (pitch - WideButtonHeight) * 0.5f;
            spot.Slot(JukeboxStation.Disc, 0.0f, 0.0f, pitch);
            spot.Button(JukeboxStation.Play, x, top, x + WideButtonWidth, top + WideButtonHeight);
            spot.Button(JukeboxStation.Stop, x + WideButtonWidth + Gap, top, width, top + WideButtonHeight);
            return;
        }

        float y = pitch + Gap * 2.0f;
        spot.Slot(JukeboxStation.Disc, (width - pitch) * 0.5f, 0.0f, pitch);
        spot.Button(JukeboxStation.Play, 0.0f, y, (width - Gap) * 0.5f, y + ButtonHeight);
        spot.Button(JukeboxStation.Stop, (width + Gap) * 0.5f, y, width, y + ButtonHeight);
    }

    internal override void Draw(StationSpot spot, MenuPainter painter)
    {
        spot.DrawSlots(painter);
        bool playing = ((JukeboxStation)spot.Station).Playing;
        spot.Sheet.DrawButton(painter, BackpackSections.StationButton + JukeboxStation.Play,
            BackpackScreen.Text("play"), playing);
        spot.Sheet.DrawButton(painter, BackpackSections.StationButton + JukeboxStation.Stop,
            BackpackScreen.Text("stop"));
    }
}
