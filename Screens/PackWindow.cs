using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Util.Text;

namespace ArcBackpacks.Screens;

internal sealed class PackWindow
{
    private const float Centre = 640.0f;
    private const float Overhang = 210.0f;
    private const float StageSlide = 50.0f;
    private const float PanelCentre = 328.0f;
    private const float LabelText = 12.0f;
    private const float ToolTop = 8.0f;
    private const float ToolGap = 4.0f;
    private const float PickerWidth = 422.0f;
    private const float PickerHeight = 238.0f;
    private const float PickerPad = 22.0f;
    private const float PickerTop = 48.0f;
    private const float PickerButtons = 58.0f;
    private const float ShadeInset = 4.0f;
    private const uint Shade = 0x66000000;
    private readonly BackpackScreen _screen;
    private readonly Sheet _sheet;
    private readonly UpgradeFolds _folds;
    private readonly MenuShape _screenShape;
    private MenuShape _shape;
    private int _shapeWidth;
    private int _shapeHeight;

    internal PackWindow(BackpackScreen screen)
    {
        _screen = screen;
        _sheet = new Sheet(screen, true);
        _folds = new UpgradeFolds(screen, _sheet);
        _screenShape = MenuShape.ForScreen(screen.Handler.Capacity, screen.Handler.UpgradeCount);
        _shape = _screenShape;
    }

    internal float PanelLeft => _sheet.X(PanelX0);
    internal float PanelTop => _sheet.Y(BodyY);
    private float Pitch => _shape.Pitch;
    private float PanelX0 =>
        Centre - _shape.PanelWidth * 0.5f + (_shape.Full ? 0.0f : (_shape.Left - _shape.Right) * 0.5f);
    private float PanelX1 => PanelX0 + _shape.PanelWidth;
    private float BodyY => PanelCentre - _shape.BodyHeight * 0.5f;
    private float PanelBottom => BodyY + _shape.BodyHeight - (_shape.Beside ? 0.0f : _screen.InventoryCut);
    private float TitleY => BodyY + (_shape.TitleHeight - LabelText) * 0.5f;
    private float ListY => BodyY + _shape.TitleHeight;
    private float ListRight => PanelX0 + MenuShape.SidePad + _shape.Columns * Pitch;
    private float BelowList => ListY + _shape.Rows * Pitch + MenuShape.LabelGap;
    private float InventoryLabelY => _shape.Beside ? TitleY : BelowList + 3.0f;
    private float InventoryY => _shape.Beside ? ListY : BelowList + MenuShape.LabelHeight;
    private float InventoryX => _shape.Beside
        ? ListRight + MenuShape.SidePad
        : PanelX0 + (_shape.PanelWidth - MenuShape.InventoryColumns * Pitch) * 0.5f;
    private float PickerX => PanelX0 + (_shape.PanelWidth - PickerWidth) * 0.5f;
    private float PickerY => ListY + PickerTop;

    internal void Layout()
    {
        ChooseShape();
        _screen.SetInventoryCut(InventoryY, InventoryY + _shape.HotbarGap);
        _screen.PlaceStage(PanelX0 - (_shape.Full ? Overhang : _shape.Left), BodyY,
            PanelX1 + (_shape.Full ? Overhang : _shape.Right), PanelBottom, StageSlide);
        _sheet.Slots(BackpackSections.Contents, PanelX0 + MenuShape.SidePad, ListY, _shape.Columns, _shape.Rows, Pitch);
        float tool = _shape.ToolSize;
        float top = BodyY + ToolTop;
        _sheet.Button(BackpackSections.StoreMatching, ListRight - tool, top, ListRight, top + tool);
        _sheet.Button(BackpackSections.Sort, ListRight - tool * 2.0f - ToolGap, top, ListRight - tool - ToolGap,
            top + tool);
        _folds.Layout(_shape, PanelX0, PanelX1, BodyY);
        int rows = _screen.GetInventoryRows();
        if (rows > 0)
            _sheet.Slots(BackpackSections.Inventory, InventoryX, InventoryY, MenuShape.InventoryColumns, rows, Pitch);
        _sheet.Slots(BackpackSections.Hotbar, InventoryX, rows > 0 ? InventoryY + _shape.HotbarGap : InventoryY,
            MenuShape.InventoryColumns, 1, Pitch);
        if (_screen.Picker.Open)
            _screen.Picker.Layout(_sheet, PageStyle.Fold, PickerX + PickerPad, PickerY + PickerButtons,
                PickerWidth - PickerPad * 2.0f, false);
    }

    internal void Draw(MenuPainter painter)
    {
        _folds.DrawBehind(painter);
        _sheet.DrawPanel(painter, PanelX0, BodyY, PanelX1, PanelBottom);
        _sheet.DrawLabel(painter, _screen.GetTitle(), PanelX0 + MenuShape.SidePad + 1.0f, TitleY,
            ListRight - _shape.ToolSize * 2.5f);
        _sheet.DrawContents(painter);
        _sheet.DrawLabel(painter, L10N.GetString(StringId.Inventory), InventoryX + 1.0f, InventoryLabelY, PanelX1);
        _screen.DrawSection(painter, BackpackSections.Inventory);
        _screen.DrawSection(painter, BackpackSections.Hotbar);
        PackSymbols.DrawButton(_screen, painter, BackpackSections.Sort, PackSymbols.Sort);
        PackSymbols.DrawButton(_screen, painter, BackpackSections.StoreMatching, PackSymbols.Store);
        _folds.Draw(painter);
        if (_screen.Picker.Open)
            DrawPicker(painter);
    }

    private void DrawPicker(MenuPainter painter)
    {
        painter.Rect(_sheet.X(PanelX0 + ShadeInset), _sheet.Y(BodyY + ShadeInset), _sheet.X(PanelX1 - ShadeInset),
            _sheet.Y(PanelBottom - ShadeInset), Shade);
        _sheet.DrawPanel(painter, PickerX, PickerY, PickerX + PickerWidth, PickerY + PickerHeight);
        _screen.Picker.Draw(_sheet, painter, PickerX + PickerPad, PickerY + PickerPad - ShadeInset,
            PickerX + PickerWidth - PickerPad, MenuShape.SlotSize - ShadeInset);
    }

    private void ChooseShape()
    {
        if (!_screen.Frame.Split)
        {
            _shape = _screenShape;
            _shapeWidth = 0;
            return;
        }

        if (_shapeWidth == _screen.Frame.AreaWidth && _shapeHeight == _screen.Frame.AreaHeight)
            return;
        _shapeWidth = _screen.Frame.AreaWidth;
        _shapeHeight = _screen.Frame.AreaHeight;
        _shape = MenuShape.Fit(_screen.Handler.Capacity, _screen.Handler.UpgradeCount, _shapeWidth, _shapeHeight);
    }
}
