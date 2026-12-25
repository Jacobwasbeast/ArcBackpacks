using System;
using System.Collections.Generic;
using ArcBackpacks.Stations;

namespace ArcBackpacks.Screens.Stations;

internal static class StationViews
{
    private static readonly Dictionary<string, Func<StationView>> s_views = new();

    internal static void Register(string station, Func<StationView> create) => s_views.Add(station, create);

    internal static StationView Create(Station station) => s_views[station.Name]();
}
