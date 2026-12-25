using System;
using System.Collections.Generic;
using ArcBackpacks.Storage;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Upgrades;

public sealed class PackHost
{
    private const float Below = 0.5f;
    private readonly AABB _area;
    private List<ItemEntity> _found;
    private float _searched;

    internal PackHost(ServerPlayer player, BackpackStorage pack) : this((ServerLevel)player.Level, player.BoundingBox,
        pack)
    {
        Player = player;
    }

    internal PackHost(ServerLevel level, BlockPos pos, BackpackStorage pack) : this(level,
        new AABB(0.0, 0.0, 0.0, 1.0, 1.0, 1.0).Move(pos), pack)
    {
    }

    private PackHost(ServerLevel level, AABB area, BackpackStorage pack)
    {
        Level = level;
        _area = area;
        Space = pack.SpaceIn(level);
    }

    public ServerLevel Level { get; }
    public ServerPlayer Player { get; }
    internal PackSpace Space { get; }
    public double X => (_area.MinX + _area.MaxX) * 0.5;
    public double Y => _area.MinY + Below;
    public double Z => (_area.MinZ + _area.MaxZ) * 0.5;

    internal List<ItemEntity> DroppedItems(float radius)
    {
        if (_found != null && _searched >= radius)
            return _found;
        _searched = radius;
        _found = new List<ItemEntity>();
        List<Entity> entities = Level.GetEntitiesOfClass(typeof(ItemEntity), _area.Grow(radius));
        for (int i = 0; i < entities.Count; i++)
        {
            var item = (ItemEntity)entities[i];
            if (item.CanBePickedUpBy(Player) && !item.GetItem().IsEmpty())
                _found.Add(item);
        }

        return _found;
    }

    internal bool IsWithin(ItemEntity item, float radius)
    {
        return radius >= _searched || _area.Grow(radius).Intersects(item.BoundingBox);
    }

    internal void Collect(ItemInstance stack)
    {
        Discard(stack, false);
        Visit((settings, upgrade) =>
        {
            if (!stack.IsEmpty())
                upgrade.Collect(this, settings, stack);
        });
        Discard(stack, true);
    }

    internal void Store(ItemInstance stack)
    {
        Discard(stack, false);
        if (!stack.IsEmpty())
            Space.Insert(stack);
        Discard(stack, true);
    }

    private void Discard(ItemInstance stack, bool collected)
    {
        if (stack.IsEmpty())
            return;
        Visit((settings, upgrade) =>
        {
            if (!stack.IsEmpty() && upgrade.Discards(this, settings, stack, collected))
                stack.SetCount(0);
        });
    }

    internal void Visit(Action<UpgradeSettings, UpgradeItem> visit)
    {
        for (int i = 0; i < Space.Packs.Count; i++)
        {
            UpgradeInventory upgrades = Space.Packs[i].Upgrades;
            for (int slot = 0; slot < upgrades.Size; slot++)
            {
                UpgradeSettings settings = upgrades.SettingsAt(slot);
                if (settings?.Enabled == true)
                    visit(settings, settings.Item);
            }
        }
    }
}
