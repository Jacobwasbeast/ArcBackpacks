using ConsolesForever.Client.Audio;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcBackpacks.Music;

internal sealed class PlayingSong
{
    private readonly BlockPos _start;
    private float _x;
    private float _y;
    private float _z;

    internal PlayingSong(int carrier, BlockPos start)
    {
        Carrier = carrier;
        _start = start;
        _x = start.X;
        _y = start.Y;
        _z = start.Z;
    }

    internal int Carrier { get; }

    internal bool IsFrom(int carrier, BlockPos start) => Carrier == carrier && _start.Equals(start);

    internal bool IsPlayingOn(SoundEngine sounds)
    {
        return (sounds.MusicIsRecord || sounds.PendingRecord) && sounds.RecordX == _x && sounds.RecordY == _y &&
               sounds.RecordZ == _z;
    }

    internal void MoveTo(SoundEngine sounds, Entity carrier)
    {
        sounds.RecordX = _x = (float)carrier.X;
        sounds.RecordY = _y = (float)carrier.Y;
        sounds.RecordZ = _z = (float)carrier.Z;
    }
}
