using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using Arc.Api.Util;
using ArcBackpacks.Blocks;
using ArcBackpacks.Storage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Menus;

internal sealed class BackpackOpening : IExtendedScreenHandlerFactory
{
    internal static readonly Identifier Channel = new("arcbackpacks:open");
    private readonly PackSource _source;
    private readonly ItemInstance _outer;
    private readonly ItemInstance _pack;
    private readonly BackpackStorage _outerStorage;
    private readonly BackpackStorage _storage;

    private BackpackOpening(PackSource source, ItemInstance outer, BackpackStorage outerStorage, ItemInstance pack,
        BackpackStorage storage)
    {
        _source = source;
        _outer = outer;
        _outerStorage = outerStorage;
        _pack = pack;
        _storage = storage;
    }

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Channel,
            (server, player, handler, buffer, sender) => Open(player, PackSource.Read(buffer)));
    }

    internal static void Open(ServerPlayer player, PackSource source)
    {
        if (!player.IsAlive() || player.IsSpectator())
            return;
        source = source.Resolve(player);
        ItemInstance outer = source.FindOuter(player);
        if (outer.IsEmpty())
            return;
        var level = (ServerLevel)player.Level;
        BackpackStorage outerStorage = BackpackStorage.Open(level, outer);
        if (!source.IsInner)
        {
            player.OpenHandledScreen(new BackpackOpening(source, outer, outerStorage, outer, outerStorage));
            return;
        }

        ItemInstance pack = outerStorage.Inventory.GetItem((uint)source.Inner);
        if (pack.GetItem() is BackpackItem)
            player.OpenHandledScreen(new BackpackOpening(source, outer, outerStorage, pack,
                outerStorage.OpenInner(level, pack)));
    }

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player)
    {
        return new BackpackMenu(inventory, _source, _outer, _outerStorage, _pack, _storage);
    }

    public string GetDisplayName() => _pack.GetHoverName();

    public void WriteScreenOpeningData(ServerPlayer player, PacketByteBuf buf)
    {
        _source.Write(buf);
        buf.WriteItemStack(_outer);
        buf.WriteItemStack(_pack);
        buf.WriteVarInt(_storage.Inventory.Size);
        buf.WriteVarInt(_storage.Upgrades.Size);
    }
}
