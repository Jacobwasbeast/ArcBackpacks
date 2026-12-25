using ConsolesForever.Items;

namespace ArcBackpacks.Upgrades;

internal sealed class CompactRecipe
{
    internal CompactRecipe(ItemInstance result, int needed, bool reversible)
    {
        Result = result;
        Needed = needed;
        Reversible = reversible;
    }

    internal ItemInstance Result { get; }
    internal int Needed { get; }
    internal bool Reversible { get; }
}
