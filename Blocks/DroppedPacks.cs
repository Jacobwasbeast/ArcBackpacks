using System.Collections.Generic;
using ArcBackpacks.Storage;
using ConsolesForever.Entities;
using ConsolesForever.Server.Levels;

namespace ArcBackpacks.Blocks;

internal static class DroppedPacks
{
    private const double Floor = 1.0;
    private const double Pixel = 0.0625;
    private static readonly List<ItemEntity> s_kept = new();

    internal static void Watch(Entity entity, ServerLevel level)
    {
        if (entity is not ItemEntity item || item.GetItem().GetItem() is not BackpackItem ||
            BackpackStorage.IdOf(item.GetItem()).Length == 0 ||
            !BackpackStorage.Open(level, item.GetItem()).Upgrades.KeepsWhenDropped())
            return;
        item.SetInvulnerable(true);
        s_kept.Add(item);
    }

    internal static void Forget(Entity entity, ServerLevel level)
    {
        if (entity is ItemEntity item)
            s_kept.Remove(item);
    }

    internal static void Tick(ServerLevel level)
    {
        for (int i = s_kept.Count - 1; i >= 0; i--)
        {
            ItemEntity item = s_kept[i];
            if (item.Level != level)
                continue;
            if (item.Removed)
            {
                s_kept.RemoveAt(i);
                continue;
            }

            item.Age = 0;
            if (item.Y >= Floor)
            {
                item.SetNoGravity(item.Y < Floor + Pixel);
                continue;
            }

            item.SetNoGravity(true);
            item.Xd = 0.0;
            item.Yd = 0.0;
            item.Zd = 0.0;
            item.SetPos(item.X, Floor, item.Z);
        }
    }

    internal static void Clear() => s_kept.Clear();
}
