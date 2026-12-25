using ArcBackpacks.Stations;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items.Recipes;

namespace ArcBackpacks.Screens.Stations;

internal sealed class StonecutterView : StationView
{
    private const int Columns = 4;
    private const int Rows = 3;
    private const int Cells = Columns * Rows;
    private const float Arrow = 32.0f;
    private const float WideArrow = 20.0f;
    private int _first;

    internal override float Width(float pitch, bool wide)
    {
        return wide ? pitch * 6.8f + ResultSize(pitch) : pitch * Columns;
    }

    internal override float Height(float pitch, bool wide) => pitch * Rows + (wide ? 0.0f : pitch + 18.0f);

    internal override void Layout(StationSpot spot)
    {
        float pitch = spot.Pitch;
        float size = ResultSize(pitch);
        float middle = pitch * Rows * 0.5f;
        spot.Slot(StonecutterStation.Input, 0.0f, spot.Wide ? middle - pitch * 0.5f : 4.0f, pitch);
        spot.Slot(StonecutterStation.Result, spot.Wide ? pitch * 6.8f : pitch + 62.0f,
            spot.Wide ? middle - size * 0.5f : 0.0f, size);
        int recipes = Station(spot).Recipes.Count;
        if (_first >= recipes)
            _first = 0;
        float left = spot.Wide ? pitch * 1.4f : 0.0f;
        float top = spot.Wide ? 0.0f : pitch + 18.0f;
        for (int cell = 0; cell < Cells; cell++)
        {
            if (!IsShown(Station(spot), cell))
                continue;
            float x = left + cell % Columns * pitch;
            float y = top + cell / Columns * pitch;
            spot.Button(cell, x, y, x + pitch, y + pitch);
        }
    }

    internal override void Draw(StationSpot spot, MenuPainter painter)
    {
        spot.DrawSlots(painter);
        StonecutterStation station = Station(spot);
        for (int cell = 0; cell < Cells; cell++)
        {
            if (!IsShown(station, cell))
                continue;
            SceneSection section = BackpackSections.StationButton + cell;
            if (IsMore(station, cell))
                spot.Sheet.DrawButton(painter, section, "...");
            else
                spot.Sheet.DrawItemButton(painter, section, StonecutterRecipes.Assemble(station.Recipes[_first + cell]),
                    _first + cell == station.Choice);
        }

        float pitch = spot.Pitch;
        if (spot.Wide)
            spot.DrawArrow(painter, pitch * 6.1f - WideArrow * 0.5f, pitch * Rows * 0.5f - WideArrow * 0.4f, WideArrow,
                0.0f);
        else
            spot.DrawArrow(painter, pitch + 15.0f, 9.0f, Arrow, 0.0f);
    }

    internal override void Click(StationSpot spot, int button)
    {
        StonecutterStation station = Station(spot);
        if (!IsMore(station, button))
            spot.Screen.PressStation(_first + button);
        else if (_first + Cells - 1 < station.Recipes.Count)
            _first += Cells - 1;
        else
            _first = 0;
    }

    private static StonecutterStation Station(StationSpot spot) => (StonecutterStation)spot.Station;

    private static bool IsMore(StonecutterStation station, int cell)
    {
        return station.Recipes.Count > Cells && cell == Cells - 1;
    }

    private bool IsShown(StonecutterStation station, int cell)
    {
        return IsMore(station, cell) || _first + cell < station.Recipes.Count;
    }
}
