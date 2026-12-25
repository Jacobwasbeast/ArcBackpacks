using System;
using ArcBackpacks.Blocks;
using ArcBackpacks.Storage;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Upgrades;

internal static class PackUpgrades
{
    private const int Interval = 5;

    internal static void Collect(ServerPlayer player, ItemInstance stack)
    {
        ForEachPack(player, host =>
        {
            if (!stack.IsEmpty())
                host.Collect(stack);
        });
    }

    internal static InteractionResult AttackBlock(Player player, Level level, InteractionHand hand, BlockPos pos,
        Direction direction)
    {
        if (player is ServerPlayer server && !server.IsCreative())
        {
            BlockState state = level.GetBlockState(pos);
            ForEachPack(server, host => host.Visit((settings, upgrade) => upgrade.AttackBlock(host, settings, state)));
        }

        return InteractionResult.Pass;
    }

    internal static InteractionResult AttackEntity(Player player, Level level, InteractionHand hand, Entity target,
        HitResult hit)
    {
        if (player is ServerPlayer server)
            ForEachPack(server, host =>
                host.Visit((settings, upgrade) => upgrade.AttackEntity(host, settings, target)));
        return InteractionResult.Pass;
    }

    internal static bool UseOnContainer(ServerPlayer player, ItemInstance pack, IContainer container)
    {
        if (BackpackStorage.IdOf(pack).Length == 0)
            return false;
        bool used = false;
        var host = new PackHost(player, BackpackStorage.Open((ServerLevel)player.Level, pack));
        host.Visit((settings, upgrade) => used |= upgrade.UseOnContainer(host, settings, container));
        return used;
    }

    internal static void Tick(ServerPlayer player, ItemInstance pack)
    {
        if (IsDue(player.Level, pack) && player.IsAlive() && !player.IsSpectator())
            TickCarried((ServerLevel)player.Level, player, pack);
    }

    internal static void TickPlaced(ServerLevel level, BlockPos pos, ItemInstance pack)
    {
        if (IsDue(level, pack))
            TickBlock(level, pos, pack);
    }

    private static bool IsDue(Level level, ItemInstance pack)
    {
        return level.GetGameTime() % Interval == 0 && BackpackStorage.IdOf(pack).Length != 0;
    }

    private static void TickCarried(ServerLevel level, ServerPlayer player, ItemInstance pack)
    {
        BackpackStorage storage = BackpackStorage.Open(level, pack);
        BackpackItem.MarkHoldsPacks(pack, storage.Inventory);
        Tick(storage.SpaceIn(level), level.GetGameTime(), () => new PackHost(player, storage));
    }

    private static void TickBlock(ServerLevel level, BlockPos pos, ItemInstance pack)
    {
        BackpackStorage storage = BackpackStorage.Open(level, pack);
        BackpackItem.MarkHoldsPacks(pack, storage.Inventory);
        Tick(storage.SpaceIn(level), level.GetGameTime(), () => new PackHost(level, pos, storage));
    }

    private static void Tick(PackSpace space, long time, Func<PackHost> open)
    {
        PackHost host = null;
        for (int i = 0; i < space.Packs.Count; i++)
        {
            BackpackStorage pack = space.Packs[i];
            for (int slot = 0; slot < pack.Upgrades.Size; slot++)
            {
                UpgradeItem upgrade = pack.Upgrades.UpgradeAt(slot);
                if (upgrade == null || upgrade.Interval == 0 || time % upgrade.Interval != 0)
                    continue;
                if (!pack.Upgrades.SettingsAt(slot).Enabled && upgrade.StationName == null)
                    continue;
                host ??= open();
                upgrade.Tick(host, pack, slot);
            }
        }
    }

    private static void ForEachPack(ServerPlayer player, Action<PackHost> visit)
    {
        for (int slot = Backpacks.WornSlot; slot < player.Inventory.GetContainerSize(); slot++)
        {
            ItemInstance pack = Backpacks.PackAt(player, slot);
            if (!pack.IsEmpty() && BackpackStorage.IdOf(pack).Length != 0)
                visit(new PackHost(player, BackpackStorage.Open((ServerLevel)player.Level, pack)));
        }
    }
}
