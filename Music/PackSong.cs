using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcBackpacks.Upgrades;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Server;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Music;

internal sealed class PackSong
{
    internal const int NoDisc = 0;
    internal const int NoCarrier = -1;
    internal static readonly Identifier Channel = new("arcbackpacks:music");
    private const long Forgotten = 20;
    private const double Range = 64.0;
    private static readonly List<PackSong> s_songs = new();
    private readonly ServerLevel _level;
    private readonly ServerPlayer _carrier;
    private readonly BlockPos _pos;
    private readonly Item _disc;
    private long _kept;

    private PackSong(PackHost host, Item disc)
    {
        _level = host.Level;
        _carrier = host.Player;
        _pos = PosOf(host);
        _disc = disc;
        _kept = _level.GetGameTime();
    }

    internal static PackSong Start(PackHost host, Item disc)
    {
        var song = new PackSong(host, disc);
        s_songs.Add(song);
        song.Send(Item.GetId(disc));
        return song;
    }

    internal static void Clear() => s_songs.Clear();

    internal static void StopForgotten(MinecraftServer server)
    {
        for (int i = s_songs.Count - 1; i >= 0; i--)
        {
            PackSong song = s_songs[i];
            if (song._level.GetGameTime() - song._kept > Forgotten)
                song.Stop();
        }
    }

    internal void Keep(long time) => _kept = time;

    internal bool IsFrom(PackHost host, Item disc)
    {
        return _disc == disc && _level == host.Level && _carrier == host.Player &&
               (_carrier != null || _pos.Equals(PosOf(host))) && s_songs.Contains(this);
    }

    internal void Stop()
    {
        if (s_songs.Remove(this))
            Send(NoDisc);
    }

    private static BlockPos PosOf(PackHost host) => new(host.X, host.Y, host.Z);

    private void Send(int disc)
    {
        double x = _carrier?.X ?? _pos.X;
        double y = _carrier?.Y ?? _pos.Y;
        double z = _carrier?.Z ?? _pos.Z;
        foreach (var player in _level.Players)
        {
            if (player is not ServerPlayer listener ||
                (disc != NoDisc && listener.DistanceToSqr(x, y, z) > Range * Range))
                continue;
            PacketByteBuf buffer = PacketByteBufs.Create();
            buffer.WriteVarInt(disc);
            buffer.WriteVarInt(_carrier?.Id ?? NoCarrier);
            buffer.WriteVarInt(_pos.X);
            buffer.WriteVarInt(_pos.Y);
            buffer.WriteVarInt(_pos.Z);
            ServerPlayNetworking.Send(listener, Channel, buffer);
        }
    }
}
