using Arc.Api.Client.Networking;
using ConsolesForever.Client;
using ConsolesForever.Client.Audio;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;

namespace ArcBackpacks.Music;

internal static class PackMusic
{
    private static PlayingSong s_song;

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(PackSong.Channel, (client, handler, buffer, sender) =>
        {
            int disc = buffer.ReadVarInt();
            int carrier = buffer.ReadVarInt();
            var pos = new BlockPos(buffer.ReadVarInt(), buffer.ReadVarInt(), buffer.ReadVarInt());
            if (disc != PackSong.NoDisc)
                Start(client, Item.ById(disc) as RecordItem, carrier, pos);
            else if (s_song?.IsFrom(carrier, pos) == true)
                Stop(client.SoundEngine);
        });
    }

    internal static void Follow(Minecraft client)
    {
        if (s_song == null || !client.SoundEngine.MusicIsRecord)
            return;
        if (!s_song.IsPlayingOn(client.SoundEngine))
            s_song = null;
        else if (client.Level?.GetEntity(s_song.Carrier) is Entity carrier)
            s_song.MoveTo(client.SoundEngine, carrier);
    }

    private static void Start(Minecraft client, RecordItem record, int carrier, BlockPos pos)
    {
        if (record == null)
            return;
        client.SoundEngine.PlayStreaming(record.Sound, pos.X, pos.Y, pos.Z, 1.0f, 1.0f, false, false,
            AudioDelayType.Random);
        client.Gui.SetNowPlaying(record.GetDisplayName());
        s_song = new PlayingSong(carrier, pos);
    }

    private static void Stop(SoundEngine sounds)
    {
        if (s_song.IsPlayingOn(sounds))
            sounds.PlayStreaming(null, 0.0f, 0.0f, 0.0f, 1.0f, 1.0f, false, false, AudioDelayType.Random);
        s_song = null;
    }
}
