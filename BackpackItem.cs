using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;

namespace ArcBackpacks;

public sealed class BackpackItem : BlockItem
{
    internal BackpackItem(BackpackBlock block) : base(block)
    {
    }

    public int Capacity => ((BackpackBlock)Block).Capacity;
    public int UpgradeSlots => ((BackpackBlock)Block).UpgradeSlots;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        return player.IsSneaking()
            ? base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate)
            : InteractionResult.Pass;
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand) => true;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance pack = player.GetItemInHand(hand);
        if (player is ServerPlayer server)
            BackpackOpening.Open(server, pack, null);
        return new InteractionResultHolder(InteractionResult.Success, pack);
    }

    public override void InventoryTick(ItemInstance itemInstance, Level level, Entity owner, int slot, bool selected)
    {
        if (owner is ServerPlayer player)
            UpgradeEffects.Tick(player, itemInstance);
    }
}
