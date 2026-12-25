namespace ArcBackpacks.Screens;

internal sealed class PageStyle
{
    private PageStyle(float button, float gap, float toggle, float toggleGap, bool checkbox)
    {
        Button = button;
        Gap = gap;
        Toggle = toggle;
        ToggleGap = toggleGap;
        Checkbox = checkbox;
    }

    internal static PageStyle Fold { get; } = new(34.0f, 4.0f, 26.0f, 8.0f, true);
    internal static PageStyle Hand { get; } = new(25.0f, 3.0f, 25.0f, 3.0f, false);
    internal float Button { get; }
    internal float Gap { get; }
    internal float Toggle { get; }
    internal float ToggleGap { get; }
    internal bool Checkbox { get; }
}
