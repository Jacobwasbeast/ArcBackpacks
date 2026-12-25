using ArcBackpacks.Storage;
using ConsolesForever.Items;

namespace ArcBackpacks.Upgrades;

public sealed class CompactingUpgrade : FilteredUpgrade
{
    internal CompactingUpgrade(bool advanced) : base("compacting", advanced, UpgradeOptions.Listing,
        advanced ? UpgradeOptions.Compacting : null)
    {
    }

    public override int Interval => 20;

    public override void Tick(PackHost host, BackpackStorage pack, int slot)
    {
        UpgradeSettings settings = pack.Upgrades.SettingsAt(slot);
        bool all = settings.ValueOf(UpgradeOptions.Compacting) == (int)CompactingRecipes.All;
        for (int i = 0; i < host.Space.Packs.Count; i++)
            Compact(host, host.Space.Packs[i].Inventory, settings, all);
    }

    private static void Compact(PackHost host, BackpackInventory inventory, UpgradeSettings settings, bool all)
    {
        for (uint slot = 0; slot < inventory.Size; slot++)
        {
            ItemInstance stack = inventory.GetItem(slot);
            if (stack.IsEmpty() || stack.HasTag() || !settings.Allows(stack, inventory))
                continue;
            CompactRecipe recipe = CompactRecipes.For(stack, host.Level, all);
            if (recipe == null)
                continue;
            int times = CountOf(inventory, stack) / recipe.Needed;
            while (times-- > 0 && host.Space.RoomFor(recipe.Result) == recipe.Result.GetCount())
            {
                Take(inventory, stack.Copy(), recipe.Needed);
                host.Space.Insert(recipe.Result.Copy());
            }
        }
    }

    private static int CountOf(BackpackInventory inventory, ItemInstance wanted)
    {
        int count = 0;
        for (uint slot = 0; slot < inventory.Size; slot++)
        {
            ItemInstance stored = inventory.GetItem(slot);
            if (!stored.IsEmpty() && BackpackInventory.IsSameItem(stored, wanted))
                count += stored.GetCount();
        }

        return count;
    }

    private static void Take(BackpackInventory inventory, ItemInstance wanted, int count)
    {
        for (uint slot = inventory.GetContainerSize(); slot-- > 0 && count > 0;)
        {
            ItemInstance stored = inventory.GetItem(slot);
            if (!stored.IsEmpty() && BackpackInventory.IsSameItem(stored, wanted))
                count -= inventory.RemoveItem(slot, count).GetCount();
        }
    }
}
