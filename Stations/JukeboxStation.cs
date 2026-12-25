using ArcBackpacks.Achievements;
using ArcBackpacks.Music;
using ArcBackpacks.Upgrades;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;

namespace ArcBackpacks.Stations;

public sealed class JukeboxStation : Station
{
    public const string Kind = "jukebox";
    public const int Disc = 0;
    public const int Play = 0;
    public const int Stop = 1;
    private PackSong _song;
    private bool _restart;

    internal JukeboxStation() : base(Kind, 1)
    {
    }

    public bool Playing { get; private set; }
    public override int DataCount => 1;

    public override bool Accepts(int slot, ItemInstance item) => item.GetItem() is RecordItem;

    public override int LimitAt(int slot) => 1;

    public override bool Press(Player player, int button)
    {
        if (button is not (Play or Stop))
            return false;
        Playing = button == Play && !GetItem(Disc).IsEmpty();
        _restart = Playing;
        if (Playing)
            BackpackAchievements.Award(player, BackpackAchievements.PlayedDisc);
        return true;
    }

    public override int GetData(int index) => Playing ? 1 : 0;

    public override void SetData(int index, int value) => Playing = value != 0;

    internal void Tick(PackHost host)
    {
        Item disc = GetItem(Disc).GetItem();
        if (Playing && disc is not RecordItem)
            Playing = false;
        if (_song != null && (!Playing || _restart || !_song.IsFrom(host, disc)))
        {
            _song.Stop();
            _song = null;
        }

        if (!Playing)
            return;
        _restart = false;
        _song ??= PackSong.Start(host, disc);
        _song.Keep(host.Level.GetGameTime());
    }
}
