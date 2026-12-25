using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcBackpacks.Upgrades;

public sealed class RestockUpgrade : FilteredUpgrade
{
    internal RestockUpgrade(bool advanced) : base("restock", advanced, UpgradeOptions.Matching)
    {
    }

    public override bool UseOnContainer(PackHost host, UpgradeSettings settings, IContainer container)
    {
        bool moved = false;
        for (uint slot = 0; slot < container.GetContainerSize(); slot++)
        {
            ItemInstance stack = container.GetItem(slot);
            if (stack.IsEmpty() || !Wants(host, settings, stack) || host.Space.Insert(stack) == 0)
                continue;
            moved = true;
            if (stack.IsEmpty())
                container.SetItem(slot, ItemInstance.Empty);
        }

        if (moved)
            container.SetChanged();
        return moved;
    }

    private static bool Wants(PackHost host, UpgradeSettings settings, ItemInstance stack)
    {
        for (int i = 0; i < host.Space.Packs.Count; i++)
        {
            if (settings.Allows(stack, host.Space.Packs[i].Inventory))
                return true;
        }

        return false;
    }
}
