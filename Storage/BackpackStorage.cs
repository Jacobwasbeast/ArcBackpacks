using System;
using System.Collections.Generic;
using Arc.Api.World;
using ArcBackpacks.Blocks;
using ArcBackpacks.Stations;
using ArcBackpacks.Upgrades;
using ConsolesForever.Items;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcBackpacks.Storage;

public sealed class BackpackStorage : SavedData
{
    private const string IdTag = "arcbackpacks:id";
    private const string UpgradesTag = "Upgrades";
    private const string StationsTag = "Stations";
    private const string SlotTag = "Slot";
    private readonly string _name;
    private Station[] _stations = Array.Empty<Station>();
    private List<ItemInstance> _leftovers;
    private PackSpace _space;
    private bool _inner;

    internal BackpackStorage(string id, int capacity = 0, int upgradeSlots = 0) : base(id)
    {
        _name = id;
        Inventory = new BackpackInventory(this, capacity);
        Upgrades = new UpgradeInventory(this, upgradeSlots);
    }

    public BackpackInventory Inventory { get; }
    public UpgradeInventory Upgrades { get; }

    internal static string IdOf(ItemInstance pack) => pack.Tag?.GetString(IdTag) ?? "";

    public static BackpackStorage Open(ServerLevel level, ItemInstance pack)
    {
        string id = IdOf(pack);
        if (id.Length == 0)
        {
            id = NewId(level);
            if (pack.Tag == null)
                pack.SetTag(new CompoundTag());
            pack.Tag.PutString(IdTag, id);
        }

        BackpackStorage storage =
            PersistentStateManager.GetOrCreate(level, StateName(id), name => new BackpackStorage(name));
        var item = (BackpackItem)pack.GetItem();
        storage.Inventory.Grow(item.Capacity);
        storage.Upgrades.Grow(item.UpgradeSlots);
        storage.SetInner(false);
        return storage;
    }

    internal static ItemInstance Duplicate(ServerLevel level, ItemInstance pack)
    {
        ItemInstance copy = pack.Copy();
        if (IdOf(copy).Length == 0)
            return copy;
        BackpackStorage original = Open(level, pack);
        copy.Tag.Remove(IdTag);
        BackpackStorage duplicate = Open(level, copy);
        duplicate.Load(original.Save(new CompoundTag()));
        for (uint slot = 0; slot < duplicate.Inventory.Size; slot++)
        {
            ItemInstance stored = duplicate.Inventory.GetItem(slot);
            if (stored.GetItem() is BackpackItem)
                duplicate.Inventory.Items.Set(slot, Duplicate(level, stored));
        }

        duplicate.Changed();
        return copy;
    }

    internal BackpackStorage OpenInner(ServerLevel level, ItemInstance pack)
    {
        if (IdOf(pack).Length == 0)
            SetDirty();
        BackpackStorage storage = Open(level, pack);
        storage.SetInner(true);
        return storage;
    }

    internal PackSpace SpaceIn(ServerLevel level)
    {
        if (_space != null)
            return _space;
        var packs = new List<BackpackStorage> { this };
        bool innerFirst = false;
        for (int slot = 0; slot < Upgrades.Size && !_inner; slot++)
        {
            if (Upgrades.UpgradeAt(slot)?.HoldsPacks != true)
                continue;
            innerFirst = Upgrades.SettingsAt(slot).ValueOf(UpgradeOptions.PackOrder) == (int)PackOrder.InnerFirst;
            for (uint stored = 0; stored < Inventory.Size; stored++)
            {
                ItemInstance pack = Inventory.GetItem(stored);
                if (pack.GetItem() is BackpackItem)
                    packs.Add(OpenInner(level, pack));
            }

            break;
        }

        return _space = new PackSpace(packs, innerFirst);
    }

    internal void SetInner(bool inner)
    {
        if (_inner == inner)
            return;
        _inner = inner;
        _space = null;
    }

    internal bool Accepts(ItemInstance pack)
    {
        return !_inner && Upgrades.HoldsPacks() && !BackpackItem.HoldsPacks(pack) && StateName(IdOf(pack)) != _name;
    }

    internal void Changed()
    {
        _space = null;
        SetDirty();
    }

    internal Station StationAt(int slot)
    {
        UpgradeItem upgrade = Upgrades.UpgradeAt(slot);
        if (upgrade?.StationName == null)
            return null;
        if (_stations.Length < Upgrades.Size)
            Array.Resize(ref _stations, Upgrades.Size);
        if (_stations[slot]?.Name != upgrade.StationName)
        {
            TakeStation(slot);
            _stations[slot] = upgrade.CreateStation();
        }

        return _stations[slot];
    }

    internal List<ItemInstance> TakeLeftovers()
    {
        for (int slot = 0; slot < _stations.Length; slot++)
        {
            Station station = _stations[slot];
            if (station == null || Upgrades.UpgradeAt(slot)?.StationName == station.Name)
                continue;
            TakeStation(slot);
        }

        List<ItemInstance> left = _leftovers;
        _leftovers = null;
        return left;
    }

    public override void Load(CompoundTag tag)
    {
        Inventory.Load(tag);
        Upgrades.Load(tag.GetCompound(UpgradesTag));
        ListTag stations = tag.GetList(StationsTag, Tag.TagCompound);
        for (int i = 0; i < stations.Size(); i++)
        {
            CompoundTag stored = stations.GetCompound(i);
            StationAt(stored.GetInt(SlotTag))?.Load(stored);
        }
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        tag.Put(UpgradesTag, Upgrades.Save(new CompoundTag()));
        var stations = new ListTag();
        for (int slot = 0; slot < _stations.Length; slot++)
        {
            if (_stations[slot] == null)
                continue;
            var stored = new CompoundTag();
            stored.PutInt(SlotTag, slot);
            _stations[slot].Save(stored);
            stations.Add(stored);
        }

        if (!stations.IsEmpty())
            tag.Put(StationsTag, stations);
        return Inventory.Save(tag);
    }

    private void TakeStation(int slot)
    {
        if (_stations[slot] == null)
            return;
        _leftovers ??= new List<ItemInstance>();
        _stations[slot].TakeAll(_leftovers);
        _stations[slot] = null;
        Changed();
    }

    private static string StateName(string id) => "arcbackpacks_" + id;

    private static string NewId(ServerLevel level)
    {
        var random = new Random();
        string id;
        do
        {
            id = random.NextLong().ToString("x16") + random.NextLong().ToString("x16");
        } while (PersistentStateManager.Get(level, StateName(id), name => new BackpackStorage(name)) != null);

        return id;
    }
}
