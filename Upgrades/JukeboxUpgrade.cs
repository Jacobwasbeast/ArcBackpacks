using ArcBackpacks.Stations;
using ArcBackpacks.Storage;

namespace ArcBackpacks.Upgrades;

public sealed class JukeboxUpgrade : UpgradeItem
{
    internal JukeboxUpgrade() : base("jukebox")
    {
    }

    public override string Group => "jukebox";
    public override bool CanTurnOff => false;
    public override string StationName => JukeboxStation.Kind;
    public override int Interval => 5;

    public override Station CreateStation() => new JukeboxStation();

    public override void Tick(PackHost host, BackpackStorage pack, int slot)
    {
        ((JukeboxStation)pack.StationAt(slot)).Tick(host);
    }
}
