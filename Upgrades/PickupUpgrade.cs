using ConsolesForever.Items;

namespace ArcBackpacks.Upgrades;

public sealed class PickupUpgrade : FilteredUpgrade
{
    internal PickupUpgrade(bool advanced) : base("pickup", advanced, UpgradeOptions.Collecting)
    {
    }

    public override void Collect(PackHost host, UpgradeSettings settings, ItemInstance stack)
    {
        for (int i = 0; i < host.Space.Packs.Count; i++)
        {
            if (!settings.Allows(stack, host.Space.Packs[i].Inventory))
                continue;
            host.Space.Insert(stack);
            return;
        }
    }
}
