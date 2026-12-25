using Arc.Api.Configuration;
using ArcBackpacks.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Tutorial;
using ConsolesForever.Items;

namespace ArcBackpacks.Hints;

internal sealed class PlacedHint : OnceHint
{
    internal PlacedHint(Tutorial tutorial, ModSettings settings) : base(tutorial, settings, "placed")
    {
    }

    public override uint OnLookAt(BlockState state)
    {
        return Seen || state.GetBlock() is not BackpackBlock block
            ? 0
            : Show(new ItemInstance(Item.ByBlock(block)));
    }
}
