using ArcBackpacks.Stations;
using ArcBackpacks.Storage;
using ConsolesForever.Items.Recipes;

namespace ArcBackpacks.Upgrades;

public sealed class CookingUpgrade : FilteredUpgrade
{
    private const int CookingInterval = 5;
    private readonly FurnaceRecipesType _recipes;
    private readonly int _fuelShare;

    internal CookingUpgrade(string name, bool advanced, FurnaceRecipesType recipes) : base(name, advanced,
        advanced ? new[] { UpgradeOptions.Picking } : UpgradeOptions.None)
    {
        _recipes = recipes;
        _fuelShare = recipes == FurnaceRecipesType.Smelting ? 1 : 2;
    }

    public override bool CanTurnOff => Advanced;
    public override int FilterColumns => Advanced ? base.FilterColumns : 0;
    public override int FilterRows => Advanced ? base.FilterRows / 2 : 0;
    public override string StationName => Key;
    public override int Interval => CookingInterval;

    public override Station CreateStation() => new CookingStation(Key, _recipes, _fuelShare);

    public override void Tick(PackHost host, BackpackStorage pack, int slot)
    {
        var station = (CookingStation)pack.StationAt(slot);
        UpgradeSettings settings = pack.Upgrades.SettingsAt(slot);
        bool changed = station.Cook(CookingInterval);
        if (Advanced && settings.Enabled)
        {
            changed |= station.Unload(host.Space);
            changed |= station.Load(host.Space, settings);
        }

        if (changed)
            pack.SetDirty();
    }
}
