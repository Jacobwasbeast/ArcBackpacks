using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcBackpacks.Upgrades;

public sealed class FilterUpgrade : FilteredUpgrade
{
    internal FilterUpgrade(bool advanced) : base("filter", advanced, UpgradeOptions.Collecting,
        UpgradeOptions.Direction)
    {
    }

    public override bool LetsThrough(UpgradeSettings settings, ItemInstance stack, IContainer contents, bool inwards)
    {
        int direction = settings.ValueOf(UpgradeOptions.Direction);
        bool covered = direction == (int)HopperDirection.Both ||
                       direction == (int)(inwards ? HopperDirection.In : HopperDirection.Out);
        return !covered || settings.Allows(stack, contents);
    }
}
