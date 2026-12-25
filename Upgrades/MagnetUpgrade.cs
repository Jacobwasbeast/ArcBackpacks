using System.Collections.Generic;
using ArcBackpacks.Storage;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcBackpacks.Upgrades;

public sealed class MagnetUpgrade : FilteredUpgrade
{
    private const float BasicRadius = 3.0f;
    private const float AdvancedRadius = 5.0f;

    internal MagnetUpgrade(bool advanced) : base("magnet", advanced, UpgradeOptions.Collecting)
    {
    }

    public override int Interval => 10;

    public override void Tick(PackHost host, BackpackStorage pack, int slot)
    {
        UpgradeSettings settings = pack.Upgrades.SettingsAt(slot);
        float radius = Advanced ? AdvancedRadius : BasicRadius;
        List<ItemEntity> found = host.DroppedItems(radius);
        for (int i = 0; i < found.Count; i++)
        {
            ItemEntity entity = found[i];
            ItemInstance stack = entity.GetItem();
            if (entity.Removed || !host.IsWithin(entity, radius) || !settings.Allows(stack, pack.Inventory))
                continue;
            int before = stack.GetCount();
            host.Store(stack);
            int moved = before - stack.GetCount();
            if (moved == 0)
                continue;
            host.Player?.Take(entity, moved);
            if (stack.IsEmpty())
                entity.Remove();
            else
                entity.SetItem(stack);
        }
    }
}
