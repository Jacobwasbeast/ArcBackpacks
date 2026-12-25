using ArcBackpacks.Storage;

namespace ArcBackpacks.Upgrades;

public sealed class StackUpgrade : UpgradeItem
{
    internal StackUpgrade(string name, int factor) : base(name)
    {
        StackFactor = factor;
    }

    public override string Group => "stack";
    public override bool CanTurnOff => false;
    public override int StackFactor { get; }

    public override bool CanLeave(BackpackStorage pack, UpgradeItem replacement)
    {
        return pack.Inventory.FitsWithin(replacement?.StackFactor ?? 1);
    }
}
