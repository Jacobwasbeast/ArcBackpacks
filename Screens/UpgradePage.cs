using ArcBackpacks.Upgrades;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;

namespace ArcBackpacks.Screens;

internal sealed class UpgradePage
{
    private const float FilterGap = 2.0f;
    private const float BesideGap = 8.0f;
    private readonly BackpackScreen _screen;
    private readonly Sheet _sheet;
    private readonly PageStyle _style;

    internal UpgradePage(BackpackScreen screen, Sheet sheet, PageStyle style)
    {
        _screen = screen;
        _sheet = sheet;
        _style = style;
    }

    internal static bool HasControls(UpgradeSettings settings)
    {
        return settings.Item.CanTurnOff || settings.Item.Options.Length != 0 || settings.HasList;
    }

    internal static string TipFor(UpgradeSettings settings, SceneSection section)
    {
        int option = section - BackpackSections.Option;
        return settings == null || option < 0 || option >= settings.Item.Options.Length
            ? null
            : BackpackScreen.Text(settings.ChoiceAt(option).Key + ".tip");
    }

    internal float ButtonsHeight(UpgradeSettings settings)
    {
        return (settings.Item.CanTurnOff ? _style.Toggle + _style.ToggleGap : 0.0f) +
               settings.Item.Options.Length * (_style.Button + _style.Gap);
    }

    internal float Height(UpgradeSettings settings, float pitch)
    {
        return ButtonsHeight(settings) + (settings.HasList ? FilterGap + settings.Item.FilterRows * pitch : 0.0f);
    }

    internal void Layout(UpgradeSettings settings, float x, float y, float right, float pitch, bool beside)
    {
        UpgradeItem upgrade = settings.Item;
        float grid = settings.HasList ? upgrade.FilterColumns * pitch : 0.0f;
        float filterX = beside ? right - grid : x + (right - x - grid) * 0.5f;
        float filterY = beside ? y : y + ButtonsHeight(settings) + FilterGap;
        if (beside && settings.HasList)
            right = filterX - BesideGap;
        if (upgrade.CanTurnOff)
        {
            _sheet.Button(BackpackSections.Enabled, x, y, right, y + _style.Toggle);
            y += _style.Toggle + _style.ToggleGap;
        }

        for (int option = 0; option < upgrade.Options.Length; option++)
        {
            _sheet.Button(BackpackSections.Option + option, x, y, right, y + _style.Button);
            y += _style.Button + _style.Gap;
        }

        if (settings.HasList)
            _sheet.Slots(BackpackSections.Filter, filterX, filterY, upgrade.FilterColumns, upgrade.FilterRows, pitch);
    }

    internal void Draw(MenuPainter painter, UpgradeSettings settings)
    {
        DrawEnabled(painter, settings.Enabled);
        for (int option = 0; option < settings.Item.Options.Length; option++)
            _sheet.DrawButton(painter, BackpackSections.Option + option,
                BackpackScreen.Text(settings.ChoiceAt(option).Key));
        _screen.DrawSection(painter, BackpackSections.Filter);
    }

    private void DrawEnabled(MenuPainter painter, bool enabled)
    {
        SectionLayout layout = _screen.FindSection(BackpackSections.Enabled);
        if (layout == null)
            return;
        if (_style.Checkbox)
            MenuLegacyArt.Checkbox(painter, layout.X, layout.Y, enabled,
                _screen.IsHovered(BackpackSections.Enabled), true, BackpackScreen.Text("enabled"), 1.0f);
        else
            _sheet.DrawButton(painter, BackpackSections.Enabled,
                BackpackScreen.Text(enabled ? "turned_on" : "turned_off"));
    }
}
