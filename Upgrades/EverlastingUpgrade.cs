namespace ArcBackpacks.Upgrades;

public sealed class EverlastingUpgrade : UpgradeItem
{
    internal EverlastingUpgrade() : base("everlasting")
    {
    }

    public override string Group => "everlasting";
    public override bool CanTurnOff => false;
    public override bool KeepsWhenDropped => true;
}
