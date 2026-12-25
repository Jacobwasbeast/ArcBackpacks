using Arc.Api.Networking;
using ArcBackpacks.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcBackpacks.Menus;

internal sealed class PackSource
{
    internal const int OffHand = 40;
    private const int FirstSlot = -2;
    private const int PlacedSlot = -3;
    private const int NoInner = -1;
    private const double Reach = 64.0;
    private readonly int _slot;
    private readonly BlockPos _pos;

    private PackSource(int slot, BlockPos pos, int inner)
    {
        _slot = slot;
        _pos = pos;
        Inner = inner;
    }

    internal static PackSource FirstPack { get; } = At(FirstSlot);
    internal int Inner { get; }
    internal bool IsInner => Inner >= 0;
    internal bool IsPlaced => _slot == PlacedSlot;
    internal PackSource Outer => new(_slot, _pos, NoInner);

    internal static PackSource At(int slot) => new(slot, new BlockPos(0, 0, 0), NoInner);

    internal static PackSource At(BlockPos pos) => new(PlacedSlot, pos, NoInner);

    internal static PackSource Read(PacketByteBuf data)
    {
        int slot = data.ReadVarInt();
        var pos = new BlockPos(data.ReadVarInt(), data.ReadVarInt(), data.ReadVarInt());
        return new PackSource(slot, pos, data.ReadVarInt());
    }

    internal PackSource Within(int slot) => new(_slot, _pos, slot);

    internal PackSource Resolve(Player player)
    {
        return _slot == FirstSlot && Backpacks.FindPack(player) is int found
            ? new PackSource(found, _pos, Inner)
            : this;
    }

    internal void Write(PacketByteBuf data)
    {
        data.WriteVarInt(_slot);
        data.WriteVarInt(_pos.X);
        data.WriteVarInt(_pos.Y);
        data.WriteVarInt(_pos.Z);
        data.WriteVarInt(Inner);
    }

    internal ItemInstance FindOuter(Player player)
    {
        if (!IsPlaced)
            return _slot >= Backpacks.WornSlot && _slot < player.Inventory.GetContainerSize()
                ? Backpacks.PackAt(player, _slot)
                : ItemInstance.Empty;
        return player.DistanceToSqr(_pos) <= Reach && player.Level.GetBlockEntity(_pos) is BackpackBlockEntity placed
            ? placed.Pack
            : ItemInstance.Empty;
    }
}
