using ArcBackpacks.Stations;

namespace ArcBackpacks.Upgrades;

public sealed class CraftingUpgrade : UpgradeItem
{
    internal CraftingUpgrade() : base("crafting")
    {
    }

    public override bool CanTurnOff => false;
    public override string StationName => CraftingStation.Kind;

    public override Station CreateStation() => new CraftingStation();
}
