namespace ArcBackpacks.Upgrades;

public abstract class FilteredUpgrade : UpgradeItem
{
    private const int BasicColumns = 3;
    private const int AdvancedColumns = 4;
    private const int LongestShortList = 2;

    protected FilteredUpgrade(string name, bool advanced, UpgradeOption mode, UpgradeOption extra = null) : this(name,
        advanced, Combine(advanced, mode, extra))
    {
    }

    protected FilteredUpgrade(string name, bool advanced, UpgradeOption[] options) : base(name)
    {
        Advanced = advanced;
        Options = options;
    }

    public bool Advanced { get; }
    public override UpgradeOption[] Options { get; }
    public override int FilterColumns => Advanced ? AdvancedColumns : BasicColumns;
    public override int FilterRows => Options.Length > LongestShortList ? FilterColumns - 1 : FilterColumns;

    public override string AboutKey => "gui.arcbackpacks." + Key + (Advanced ? ".advanced" : ".basic");

    private static UpgradeOption[] Combine(bool advanced, UpgradeOption mode, UpgradeOption extra)
    {
        if (extra == null)
            return advanced ? new[] { mode, UpgradeOptions.Compare } : new[] { mode };
        return advanced ? new[] { mode, UpgradeOptions.Compare, extra } : new[] { mode, extra };
    }
}
