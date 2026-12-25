using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;

namespace ArcBackpacks.Screens;

internal static class PackSymbols
{
    private const string Keys = "#";
    private static readonly uint[] s_colours = { 0xFF3F3F3F };

    internal static string[] Sort { get; } =
    {
        "#########", "#########", ".........", "#######..", "#######..", ".........", "####.....", "####....."
    };

    internal static string[] Store { get; } =
    {
        "...###...", "...###...", "...###...", "#########", ".#######.", "..#####..", "...###...", "....#....",
        ".........", "#########"
    };

    internal static void DrawButton(BackpackScreen screen, MenuPainter painter, SceneSection section, string[] symbol)
    {
        SectionLayout layout = screen.FindSection(section);
        if (layout == null)
            return;
        MenuLegacyArt.GroupButton(painter, layout.X, layout.Y, layout.X + layout.Width, layout.Y + layout.Height, false,
            screen.IsHovered(section), 1.0f);
        float cell = UINativeContainerScene.StageScale * 2.0f;
        painter.Pixels(symbol, symbol.Length, Keys, s_colours,
            layout.X + (layout.Width - symbol[0].Length * cell) * 0.5f,
            layout.Y + (layout.Height - symbol.Length * cell) * 0.5f, cell, 1.0f);
    }
}
