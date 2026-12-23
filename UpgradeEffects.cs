using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Stats;

namespace ArcBackpacks;

internal static class UpgradeEffects
{
    private const int RefillInterval = 5;
    private const int MagnetInterval = 10;
    private const int MainSlots = 36;
    private const uint OffHandSlot = 40;
    private const int ItemLife = 6000;
    private const int OwnerTime = 200;

    internal static bool PickUp(ServerPlayer player, ItemInstance stack)
    {
        ItemInstance original = stack.Copy();
        for (int slot = Backpacks.WornSlot; slot < player.Inventory.GetContainerSize() && !stack.IsEmpty(); slot++)
        {
            ItemInstance pack = Backpacks.PackAt(player, slot);
            if (!pack.IsEmpty() && BackpackStorage.IdOf(pack).Length != 0)
                PickUp(BackpackStorage.Open((ServerLevel)player.Level, pack), stack);
        }

        int stored = original.GetCount() - stack.GetCount();
        if (stored == 0)
            return false;
        original.SetCount(stored);
        player.HandleCollectItem(original);
        player.AwardStat(GenericStats.ItemsCollected(original), GenericStats.ParamItemsCollected(original));
        return true;
    }

    internal static void Tick(ServerPlayer player, ItemInstance pack)
    {
        long time = player.Level.GetGameTime();
        if (time % RefillInterval != 0 || !player.IsAlive() || player.IsSpectator() ||
            BackpackStorage.IdOf(pack).Length == 0)
            return;
        BackpackStorage storage = BackpackStorage.Open((ServerLevel)player.Level, pack);
        for (int i = 0; i < storage.Upgrades.Size; i++)
        {
            UpgradeSettings settings = storage.Upgrades.SettingsAt(i);
            if (settings?.Enabled != true)
                continue;
            if (settings.Item.Kind == UpgradeKind.Refill)
                Refill(player, storage.Inventory, settings);
            else if (settings.Item.Kind == UpgradeKind.Magnet && time % MagnetInterval == 0)
                Attract((ServerLevel)player.Level, player.BoundingBox, storage.Inventory, settings, player);
        }
    }

    internal static void TickPlaced(ServerLevel level, BlockPos pos, ItemInstance pack)
    {
        if (level.GetGameTime() % MagnetInterval != 0 || pack.IsEmpty() || BackpackStorage.IdOf(pack).Length == 0)
            return;
        BackpackStorage storage = BackpackStorage.Open(level, pack);
        for (int i = 0; i < storage.Upgrades.Size; i++)
        {
            UpgradeSettings settings = storage.Upgrades.SettingsAt(i);
            if (settings?.Enabled == true && settings.Item.Kind == UpgradeKind.Magnet)
                Attract(level, new AABB(0.0, 0.0, 0.0, 1.0, 1.0, 1.0).Move(pos), storage.Inventory, settings, null);
        }
    }

    private static void PickUp(BackpackStorage storage, ItemInstance stack)
    {
        for (int i = 0; i < storage.Upgrades.Size && !stack.IsEmpty(); i++)
        {
            UpgradeSettings settings = storage.Upgrades.SettingsAt(i);
            if (settings?.Enabled == true && settings.Item.Kind != UpgradeKind.Refill &&
                settings.Allows(stack, storage.Inventory))
                storage.Inventory.Insert(stack);
        }
    }

    private static void Attract(ServerLevel level, AABB centre, BackpackInventory contents, UpgradeSettings settings,
        ServerPlayer player)
    {
        List<Entity> found = level.GetEntitiesOfClass(typeof(ItemEntity), centre.Grow(settings.Item.Radius));
        for (int i = 0; i < found.Count; i++)
        {
            var entity = (ItemEntity)found[i];
            ItemInstance stack = entity.GetItem();
            if (entity.Removed || entity.PickupDelay != 0 || stack.IsEmpty() || IsReserved(entity, player) ||
                !settings.Allows(stack, contents))
                continue;
            int moved = contents.Insert(stack);
            if (moved == 0)
                continue;
            player?.Take(entity, moved);
            if (stack.IsEmpty())
                entity.Remove();
            else
                entity.SetItem(stack);
        }
    }

    private static bool IsReserved(ItemEntity entity, ServerPlayer player)
    {
        return entity.Owner.Length != 0 && ItemLife - entity.Age > OwnerTime && entity.Owner != player?.GetName();
    }

    private static void Refill(ServerPlayer player, BackpackInventory contents, UpgradeSettings settings)
    {
        if (player.ContainerMenu is BackpackMenu)
            return;
        for (int i = 0; i < settings.FilterSize; i++)
        {
            Item item = settings.FilterAt(i);
            if (item == null)
                continue;
            int target = settings.TargetAt(i);
            if (target == (int)RefillTarget.Any)
                RefillAnywhere(player, contents, item);
            else
                RefillSlot(player.Inventory, SlotFor(player.Inventory, target), contents, item);
        }
    }

    private static uint SlotFor(Inventory inventory, int target)
    {
        return target switch
        {
            (int)RefillTarget.MainHand => (uint)inventory.Selected,
            (int)RefillTarget.OffHand => OffHandSlot,
            _ => (uint)(target - (int)RefillTarget.Hotbar)
        };
    }

    private static void RefillAnywhere(ServerPlayer player, BackpackInventory contents, Item item)
    {
        Inventory inventory = player.Inventory;
        int missing = item.GetMaxStackSize() - CountOf(inventory.Carried, item) -
                      CountOf(inventory.GetItem(OffHandSlot), item);
        for (uint slot = 0; slot < MainSlots; slot++)
            missing -= CountOf(inventory.GetItem(slot), item);
        for (uint slot = 0; slot < MainSlots && missing > 0; slot++)
        {
            if (CountOf(inventory.GetItem(slot), item) != 0)
                missing -= Fill(inventory, slot, contents, item, missing);
        }

        for (uint slot = 0; slot < MainSlots && missing > 0; slot++)
        {
            if (inventory.GetItem(slot).IsEmpty())
                missing -= Fill(inventory, slot, contents, item, missing);
            if (!contents.Has(item))
                return;
        }
    }

    private static void RefillSlot(Inventory inventory, uint slot, BackpackInventory contents, Item item)
    {
        ItemInstance held = inventory.GetItem(slot);
        if (held.IsEmpty() || held.GetItem() == item)
            Fill(inventory, slot, contents, item, item.GetMaxStackSize());
    }

    private static int CountOf(ItemInstance stack, Item item)
    {
        return !stack.IsEmpty() && stack.GetItem() == item ? stack.GetCount() : 0;
    }

    private static int Fill(Inventory inventory, uint slot, BackpackInventory contents, Item item, int most)
    {
        int filled = 0;
        for (uint from = 0; from < contents.Size && filled < most; from++)
        {
            ItemInstance stored = contents.GetItem(from);
            if (CountOf(stored, item) == 0)
                continue;
            ItemInstance held = inventory.GetItem(slot);
            if (!held.IsEmpty() && (!held.SameItem(stored) || !ItemInstance.TagMatches(held, stored)))
                continue;
            int amount = Math.Min(most - filled, stored.GetMaxStackSize() - held.GetCount());
            if (amount <= 0)
                break;
            ItemInstance taken = contents.RemoveItem(from, Math.Min(amount, stored.GetCount()));
            filled += taken.GetCount();
            if (held.IsEmpty())
                inventory.SetItem(slot, taken);
            else
                held.Grow(taken.GetCount());
        }

        return filled;
    }
}
