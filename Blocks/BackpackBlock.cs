using ArcBackpacks.Menus;
using ArcBackpacks.Storage;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Blocks;

internal sealed class BackpackBlock : BaseEntityBlock, IWorldlyContainerHolder
{
    private const double Pixel = 1.0 / 16.0;
    private static readonly AABB s_wide =
        AABB.NewPermanent(Pixel, 0.0, 3.0 * Pixel, 15.0 * Pixel, 15.0 * Pixel, 12.0 * Pixel);
    private static readonly AABB s_wideBack =
        AABB.NewPermanent(Pixel, 0.0, 4.0 * Pixel, 15.0 * Pixel, 15.0 * Pixel, 13.0 * Pixel);
    private static readonly AABB s_deep =
        AABB.NewPermanent(4.0 * Pixel, 0.0, Pixel, 13.0 * Pixel, 15.0 * Pixel, 15.0 * Pixel);
    private static readonly AABB s_deepBack =
        AABB.NewPermanent(3.0 * Pixel, 0.0, Pixel, 12.0 * Pixel, 15.0 * Pixel, 15.0 * Pixel);

    internal BackpackBlock(int capacity, int upgradeSlots) : base(Material.Wool)
    {
        Capacity = capacity;
        UpgradeSlots = upgradeSlots;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North));
    }

    internal int Capacity { get; }
    internal int UpgradeSlots { get; }
    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return Backpacks.EntityType.Instantiate();
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Undefined;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        Direction facing = state.GetValue(Facing);
        if (facing == Direction.East)
            return s_deep;
        if (facing == Direction.West)
            return s_deepBack;
        return facing == Direction.South ? s_wideBack : s_wide;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return placer == null
            ? DefaultBlockState
            : DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite());
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(state.GetValue(Facing)));
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Facing, Direction.From2DDataValue(data & 3));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Facing).Data2D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { HorizontalDirectionalBlock.FacingProperty }, 1);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player is ServerPlayer server && level.GetBlockEntity(pos) is BackpackBlockEntity entity)
        {
            entity.OpenPack(this);
            BackpackOpening.Open(server, PackSource.At(pos));
        }

        return true;
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (level is not ServerLevel server || level.GetBlockEntity(pos) is not BackpackBlockEntity entity)
            return;
        bool keepsItem = placer is Player player && player.IsCreative();
        entity.Place(keepsItem ? BackpackStorage.Duplicate(server, itemInstance) : itemInstance);
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return level is ServerLevel server && level.GetBlockEntity(pos) is BackpackBlockEntity entity
            ? entity.AccessFor(server, this)
            : null;
    }

    public override int GetResourceCount(ConsolesForever.Util.Math.Random random) => 0;

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is BackpackBlockEntity entity)
            PopResource(level, pos, entity.PickUp(this));
        base.OnRemove(level, pos, state);
    }
}
