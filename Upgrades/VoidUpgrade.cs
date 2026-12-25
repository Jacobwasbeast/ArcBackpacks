using ConsolesForever.Items;

namespace ArcBackpacks.Upgrades;

public sealed class VoidUpgrade : FilteredUpgrade
{
    internal VoidUpgrade(bool advanced) : base("void", advanced, UpgradeOptions.Destroying, UpgradeOptions.VoidWhen)
    {
    }

    public override bool Discards(PackHost host, UpgradeSettings settings, ItemInstance stack, bool collected)
    {
        bool always = settings.ValueOf(UpgradeOptions.VoidWhen) == (int)VoidTime.Always;
        if (always == collected || (!always && host.Space.RoomFor(stack) > 0))
            return false;
        for (int i = 0; i < host.Space.Packs.Count; i++)
        {
            if (settings.Allows(stack, host.Space.Packs[i].Inventory))
                return true;
        }

        return false;
    }
}
