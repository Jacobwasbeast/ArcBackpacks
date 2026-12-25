using ArcBackpacks.Stations;

namespace ArcBackpacks.Upgrades;

public sealed class StonecutterUpgrade : UpgradeItem
{
    internal StonecutterUpgrade() : base("stonecutter")
    {
    }

    public override bool CanTurnOff => false;
    public override string StationName => StonecutterStation.Kind;

    public override Station CreateStation() => new StonecutterStation();
}
