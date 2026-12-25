using ArcBackpacks.Storage;

namespace ArcBackpacks.Upgrades;

public sealed class InceptionUpgrade : UpgradeItem
{
    private static readonly UpgradeOption[] s_options = { UpgradeOptions.PackOrder };

    internal InceptionUpgrade() : base("inception")
    {
    }

    public override string Group => "inception";
    public override bool CanTurnOff => false;
    public override bool HoldsPacks => true;
    public override UpgradeOption[] Options => s_options;

    public override bool CanLeave(BackpackStorage pack, UpgradeItem replacement)
    {
        return replacement?.HoldsPacks == true || !pack.Inventory.HasPacks();
    }
}
