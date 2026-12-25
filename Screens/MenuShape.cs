namespace ArcBackpacks.Screens;

internal sealed class MenuShape
{
    internal const int InventoryColumns = 9;
    internal const float SidePad = 22.0f;
    internal const float LabelHeight = 26.0f;
    internal const float LabelGap = 6.0f;
    internal const float FoldTop = 10.0f;
    internal const float SlotSize = 36.0f;
    private const float TabRoom = 14.0f;
    private const float PanelBottom = 18.0f;
    private const float ScreenHeight = 720.0f;
    private const float PromptRoom = 64.0f;
    private const float SideMargin = 20.0f;
    private const int WideColumns = 12;
    private const int WideFrom = 100;
    private const int MostColumns = 20;

    private MenuShape(int capacity, int upgrades, int columns, bool beside, float pitch, bool full)
    {
        Upgrades = upgrades;
        Columns = columns;
        Rows = capacity / columns;
        Beside = beside;
        Pitch = pitch;
        Full = full;
    }

    internal int Upgrades { get; }
    internal int Columns { get; }
    internal int Rows { get; }
    internal bool Beside { get; }
    internal bool Full { get; }
    internal float Pitch { get; }
    internal float ToolSize => Pitch - 6.0f;
    internal float TitleHeight => ToolSize + 12.0f;
    internal float HotbarGap => Pitch * 3.0f + 6.0f;
    internal float RailWidth => Pitch + 10.0f;
    internal float TabStep
    {
        get
        {
            float even = Full && Upgrades > 1
                ? (BodyHeight - FoldTop * 2.0f - FoldHeight) / (Upgrades - 1)
                : (BodyHeight - FoldTop * 2.0f) / Upgrades;
            return even < Pitch + TabRoom ? even : Pitch + TabRoom;
        }
    }

    internal float TabSize => TabStep - 2.0f;
    internal float TabWidth => Pitch + 12.0f;
    internal float FoldWidth => Pitch * 4.0f + 56.0f;
    internal float FoldHeight => Pitch * 5.0f + 140.0f;
    internal bool FoldsAside => !Full && FoldHeight + (Upgrades - 1) * (Pitch + TabRoom) > BodyHeight;
    internal float Left => RailWidth;
    internal float Right => FoldsAside ? TabWidth + FoldWidth : FoldWidth + 4.0f;

    internal float PanelWidth =>
        Columns * Pitch + SidePad * 2.0f + (Beside ? InventoryColumns * Pitch + SidePad : 0.0f);

    internal float BodyHeight
    {
        get
        {
            float list = Rows * Pitch;
            float inventory = HotbarGap + Pitch;
            float middle = !Beside ? list + LabelHeight + LabelGap + inventory : list > inventory ? list : inventory;
            return TitleHeight + middle + PanelBottom;
        }
    }

    internal static MenuShape ForScreen(int capacity, int upgrades)
    {
        int columns = capacity < WideFrom ? InventoryColumns : WideColumns;
        return new MenuShape(capacity, upgrades, columns, false, SlotSize, true);
    }

    internal static MenuShape Fit(int capacity, int upgrades, float areaWidth, float areaHeight)
    {
        float width = areaWidth / areaHeight * ScreenHeight - SideMargin;
        float height = ScreenHeight - PromptRoom;
        MenuShape best = null;
        float bestSlot = 0.0f;
        for (int columns = InventoryColumns; columns <= MostColumns; columns++)
        {
            if (capacity % columns != 0)
                continue;
            for (int side = 0; side < 2; side++)
            {
                var shape = new MenuShape(capacity, upgrades, columns, side == 1, SlotSize, false);
                float slot = shape.LargestPitch(width, height);
                if (best != null && slot <= bestSlot)
                    continue;
                best = shape;
                bestSlot = slot;
            }
        }

        return best;
    }

    private float LargestPitch(float width, float height)
    {
        float across = width / (Left + PanelWidth + Right);
        float down = height / BodyHeight;
        return SlotSize * (across < down ? across : down);
    }
}
