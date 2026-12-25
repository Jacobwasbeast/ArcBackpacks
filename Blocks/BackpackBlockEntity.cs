using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcBackpacks.Storage;
using ArcBackpacks.Upgrades;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Java;

namespace ArcBackpacks.Blocks;

internal sealed class BackpackBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable
{
    private const string Contents = "Backpack";
    private const string ColourTag = "Colour";
    private ItemInstance _pack = ItemInstance.Empty;
    private HopperAccess _access;
    private int _shownColour = BackpackItem.Undyed;

    internal ItemInstance Pack => _pack;
    internal int Colour => _pack.IsEmpty() ? _shownColour : BackpackItem.ColourOf(_pack);

    public override ulong GetType() => Backpacks.EntityType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new BackpackBlockEntity();
        Clone(copy);
        copy._pack = _pack.Copy();
        copy._shownColour = _shownColour;
        return copy;
    }

    public override void Tick()
    {
        if (Level is ServerLevel level)
            PackUpgrades.TickPlaced(level, Pos, _pack);
    }

    public void FromClientTag(CompoundTag tag) => _shownColour = tag.GetInt(ColourTag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutInt(ColourTag, Colour);
        return tag;
    }

    internal ItemInstance OpenPack(BackpackBlock block)
    {
        if (_pack.IsEmpty())
            _pack = new ItemInstance(block);
        if (BackpackStorage.IdOf(_pack).Length == 0)
            SetChanged();
        return _pack;
    }

    internal HopperAccess AccessFor(ServerLevel level, BackpackBlock block)
    {
        return _access ??= new HopperAccess(BackpackStorage.Open(level, OpenPack(block)));
    }

    internal void Place(ItemInstance stack)
    {
        _pack = stack.Copy();
        _pack.SetCount(1);
        _access = null;
        SetChanged();
    }

    internal ItemInstance PickUp(BackpackBlock block)
    {
        ItemInstance stack = _pack.IsEmpty() ? new ItemInstance(block) : _pack;
        _pack = ItemInstance.Empty;
        _access = null;
        return stack;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _pack = tag.Contains(Contents, Tag.TagCompound)
            ? new ItemInstance(tag.GetCompound(Contents))
            : ItemInstance.Empty;
        _access = null;
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        if (!_pack.IsEmpty())
            tag.Put(Contents, _pack.Save(new CompoundTag()));
        return tag;
    }
}
