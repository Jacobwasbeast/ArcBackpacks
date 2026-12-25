using ArcBackpacks.Achievements;
using ArcBackpacks.Menus;
using ArcBackpacks.Storage;
using ArcBackpacks.Upgrades;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Blocks;

public sealed class BackpackItem : BlockItem
{
    internal const int Undyed = 0xB0855A;
    private const string ColourTag = "arcbackpacks:colour";
    private const string PacksTag = "arcbackpacks:packs";
    private const double Middle = 0.5;

    internal BackpackItem(BackpackBlock block) : base(block)
    {
    }

    public int Capacity => ((BackpackBlock)Block).Capacity;
    public int UpgradeSlots => ((BackpackBlock)Block).UpgradeSlots;

    public static int ColourOf(ItemInstance pack)
    {
        return pack.Tag?.Contains(ColourTag) == true ? pack.Tag.GetInt(ColourTag) : Undyed;
    }

    internal static bool IsDyed(ItemInstance pack) => pack.Tag?.Contains(ColourTag) == true;

    internal static void SetColour(ItemInstance pack, int colour)
    {
        if (pack.Tag == null)
            pack.SetTag(new CompoundTag());
        pack.Tag.PutInt(ColourTag, colour);
    }

    internal static bool HoldsPacks(ItemInstance pack) => pack.Tag?.GetBoolean(PacksTag) == true;

    internal static void MarkHoldsPacks(ItemInstance pack, BackpackInventory contents)
    {
        bool holds = contents.HasPacks();
        if (holds == HoldsPacks(pack))
            return;
        if (holds)
            pack.Tag.PutBoolean(PacksTag, true);
        else
            pack.Tag.Remove(PacksTag);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (!player.IsSneaking())
            return InteractionResult.Pass;
        IContainer target =
            HopperBlockEntity.GetContainerAt(level, pos.X + Middle, pos.Y + Middle, pos.Z + Middle);
        if (target != null)
        {
            if (player is not ServerPlayer server)
                return InteractionResult.Success;
            if (!simulate && PackUpgrades.UseOnContainer(server, player.GetItemInHand(hand), target))
                return InteractionResult.Success;
        }

        return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
    }

    public override bool TestUse(Level level, Player player, InteractionHand hand) => true;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance pack = player.GetItemInHand(hand);
        if (player is ServerPlayer server)
            BackpackOpening.Open(server, PackSource.At(hand == InteractionHand.MainHand
                ? server.Inventory.Selected
                : PackSource.OffHand));
        return new InteractionResultHolder(InteractionResult.Success, pack);
    }

    public override void OnCraftedBy(ItemInstance itemInstance, Level level, Player player)
    {
        BackpackAchievements.Crafted(player, itemInstance);
    }

    public override void InventoryTick(ItemInstance itemInstance, Level level, Entity owner, int slot, bool selected)
    {
        if (owner is ServerPlayer player)
            PackUpgrades.Tick(player, itemInstance);
    }
}
