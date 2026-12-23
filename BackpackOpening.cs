using Arc.Api.Network;
using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcBackpacks;

internal sealed class BackpackOpening : ExtendedScreenHandlerFactory
{
    internal const int FirstPack = -2;
    internal static readonly Identifier Channel = new("arcbackpacks:open");
    private readonly BackpackStorage _storage;
    private readonly ItemInstance _pack;
    private readonly BlockPos? _placed;

    private BackpackOpening(ServerPlayer player, ItemInstance pack, BlockPos? placed)
    {
        _storage = BackpackStorage.Open((ServerLevel)player.Level, pack);
        _pack = pack;
        _placed = placed;
    }

    internal static void Register()
    {
        ServerPlayNetworking.registerGlobalReceiver(Channel, (server, player, handler, buffer, sender) =>
        {
            int slot = buffer.readByte();
            Open(player, slot == FirstPack ? FindPack(player) : slot);
        });
    }

    internal static void Open(ServerPlayer player, int slot)
    {
        if (slot < Backpacks.WornSlot || slot >= player.Inventory.GetContainerSize())
            return;
        Open(player, Backpacks.PackAt(player, slot), null);
    }

    internal static void Open(ServerPlayer player, ItemInstance pack, BlockPos? placed)
    {
        if (!pack.IsEmpty() && player.IsAlive() && !player.IsSpectator())
            player.openHandledScreen(new BackpackOpening(player, pack, placed));
    }

    public AbstractContainerMenu createMenu(int syncId, Inventory inventory, Player player)
    {
        return new BackpackMenu(inventory, _storage, _pack, _placed);
    }

    public string GetDisplayName() => _pack.GetHoverName();

    public void writeScreenOpeningData(ServerPlayer player, PacketByteBuf buf)
    {
        buf.writeItemStack(_pack);
        buf.writeVarInt(_storage.Inventory.Size);
        buf.writeVarInt(_storage.Upgrades.Size);
    }

    private static int FindPack(ServerPlayer player)
    {
        for (int slot = Backpacks.WornSlot; slot < player.Inventory.GetContainerSize(); slot++)
        {
            if (!Backpacks.PackAt(player, slot).IsEmpty())
                return slot;
        }

        return FirstPack;
    }
}
