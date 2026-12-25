using Arc.Api.Client.Rendering;
using ArcBackpacks.Blocks;
using ConsolesForever.Blocks;

namespace ArcBackpacks.Rendering;

internal static class BackpackColours
{
    internal static void Register()
    {
        var blocks = new Block[Backpacks.Packs.Count];
        for (int i = 0; i < blocks.Length; i++)
            blocks[i] = Backpacks.Packs[i].Block;
        BlockEntityRenderData.Register(Backpacks.EntityType, entity => entity.Colour);
        ColorProviderRegistry.Block.Register((state, world, pos, tint) =>
            pos.HasValue && BlockEntityRenderData.Get(world, pos.Value) is int colour ? colour : BackpackItem.Undyed,
            blocks);
        ColorProviderRegistry.Item.Register((stack, tint) => BackpackItem.ColourOf(stack), Backpacks.Packs.ToArray());
    }
}
