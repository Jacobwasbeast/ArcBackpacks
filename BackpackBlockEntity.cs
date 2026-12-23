using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;

namespace ArcBackpacks;

internal sealed class BackpackBlockEntity : BlockEntity, ITickable
{
    private const string Contents = "Backpack";
    private ItemInstance _pack = ItemInstance.Empty;

    internal ItemInstance Pack => _pack;

    public override ulong GetType() => Backpacks.EntityType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BackpackBlockEntity();
        Clone(copy);
        copy._pack = _pack.Copy();
        return copy;
    }

    public override void Tick()
    {
        if (Level is ServerLevel level)
            UpgradeEffects.TickPlaced(level, Pos, _pack);
    }

    internal ItemInstance OpenPack(BackpackBlock block)
    {
        if (_pack.IsEmpty())
            _pack = new ItemInstance(block);
        SetChanged();
        return _pack;
    }

    internal void Place(ItemInstance stack)
    {
        _pack = stack.Copy();
        _pack.SetCount(1);
        SetChanged();
    }

    internal ItemInstance PickUp(BackpackBlock block)
    {
        ItemInstance stack = _pack.IsEmpty() ? new ItemInstance(block) : _pack;
        _pack = ItemInstance.Empty;
        return stack;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _pack = tag.Contains(Contents, Tag.TagCompound)
            ? new ItemInstance(tag.GetCompound(Contents))
            : ItemInstance.Empty;
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        if (!_pack.IsEmpty())
            tag.Put(Contents, _pack.Save(new CompoundTag()));
        return tag;
    }
}
