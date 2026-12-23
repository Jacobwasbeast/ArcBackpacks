using ConsolesForever.Items;

namespace ArcBackpacks;

public sealed class UpgradeItem : Item
{
    private const int BasicRadius = 3;
    private const int AdvancedRadius = 5;

    internal UpgradeItem(UpgradeKind kind, bool advanced)
    {
        Kind = kind;
        Advanced = advanced;
    }

    public UpgradeKind Kind { get; }
    public bool Advanced { get; }
    public int Radius => Advanced ? AdvancedRadius : BasicRadius;
    public int FilterColumns => Advanced ? 4 : 3;
    public int FilterRows => Kind == UpgradeKind.Refill ? FilterColumns - 1 : FilterColumns;
    public int FilterSize => FilterColumns * FilterRows;
}
