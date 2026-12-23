using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcBackpacks;

public sealed class UpgradeSettings
{
    private const string Settings = "arcbackpacks:settings";
    private const string DisabledTag = "Disabled";
    private const string ModeTag = "Mode";
    private const string SameModTag = "SameMod";
    private const string FilterTag = "Filter";
    private const string SlotTag = "Slot";
    private const string ItemTag = "Item";
    private const string TargetTag = "Target";
    private readonly ItemInstance _upgrade;
    private readonly CompoundTag _root;
    private readonly Item[] _items;
    private readonly int[] _targets;

    internal UpgradeSettings(ItemInstance upgrade)
    {
        _upgrade = upgrade;
        _root = upgrade.Tag;
        Item = (UpgradeItem)upgrade.GetItem();
        _items = new Item[Item.FilterSize];
        _targets = new int[Item.FilterSize];
        CompoundTag settings = _root?.GetCompound(Settings) ?? new CompoundTag();
        Enabled = !settings.GetBoolean(DisabledTag);
        Mode = Item.Kind == UpgradeKind.Refill ? FilterMode.Only : (FilterMode)settings.GetInt(ModeTag);
        SameMod = Item.Advanced && settings.GetBoolean(SameModTag);
        ListTag filter = settings.GetList(FilterTag, Tag.TagCompound);
        for (int i = 0; i < filter.Size(); i++)
        {
            CompoundTag entry = filter.GetCompound(i);
            int slot = entry.GetInt(SlotTag);
            if (slot < 0 || slot >= _items.Length)
                continue;
            _items[slot] = Registry.Items.Get(new Identifier(entry.GetString(ItemTag)));
            _targets[slot] = entry.GetInt(TargetTag);
        }
    }

    public UpgradeItem Item { get; }
    public bool Enabled { get; }
    public FilterMode Mode { get; }
    public bool SameMod { get; }
    public int FilterSize => _items.Length;

    public Item FilterAt(int slot) => slot >= 0 && slot < _items.Length ? _items[slot] : null;

    public int TargetAt(int slot) => Item.Advanced && slot >= 0 && slot < _targets.Length ? _targets[slot] : 0;

    public bool Allows(ItemInstance stack, IContainer contents)
    {
        if (Mode == FilterMode.MatchPack)
        {
            for (uint slot = 0; slot < contents.GetContainerSize(); slot++)
            {
                ItemInstance stored = contents.GetItem(slot);
                if (!stored.IsEmpty() && Matches(stored.GetItem(), stack.GetItem()))
                    return true;
            }

            return false;
        }

        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] != null && Matches(_items[i], stack.GetItem()))
                return Mode == FilterMode.Only;
        }

        return Mode == FilterMode.Except;
    }

    internal bool Reads(ItemInstance upgrade) => _upgrade == upgrade && _root == upgrade.Tag;

    internal bool Contains(Item item)
    {
        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] == item)
                return true;
        }

        return false;
    }

    internal int FirstFree()
    {
        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] == null)
                return i;
        }

        return -1;
    }

    internal void ToggleEnabled() => Write(!Enabled, Mode, SameMod);

    internal void NextMode() => Write(Enabled, (FilterMode)(((int)Mode + 1) % 3), SameMod);

    internal void ToggleSameMod() => Write(Enabled, Mode, !SameMod);

    internal void SetFilter(int slot, Item item)
    {
        if (slot < 0 || slot >= _items.Length)
            return;
        _items[slot] = item;
        _targets[slot] = 0;
        Write(Enabled, Mode, SameMod);
    }

    internal void SetTarget(int slot, int target)
    {
        if (FilterAt(slot) == null)
            return;
        _targets[slot] = target;
        Write(Enabled, Mode, SameMod);
    }

    private bool Matches(Item filter, Item item)
    {
        return filter == item || (SameMod && Registry.Items.GetId(filter).GetNamespace() ==
            Registry.Items.GetId(item).GetNamespace());
    }

    private void Write(bool enabled, FilterMode mode, bool sameMod)
    {
        var settings = new CompoundTag();
        if (!enabled)
            settings.PutBoolean(DisabledTag, true);
        if (mode != FilterMode.Except && Item.Kind != UpgradeKind.Refill)
            settings.PutInt(ModeTag, (int)mode);
        if (sameMod)
            settings.PutBoolean(SameModTag, true);
        var filter = new ListTag();
        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] == null)
                continue;
            var entry = new CompoundTag();
            entry.PutInt(SlotTag, i);
            entry.PutString(ItemTag, Registry.Items.GetId(_items[i]).ToString());
            if (_targets[i] != 0)
                entry.PutInt(TargetTag, _targets[i]);
            filter.Add(entry);
        }

        if (!filter.IsEmpty())
            settings.Put(FilterTag, filter);
        CompoundTag root = _root?.Copy() ?? new CompoundTag();
        if (settings.IsEmpty())
            root.Remove(Settings);
        else
            root.Put(Settings, settings);
        _upgrade.SetTag(root.IsEmpty() ? null : root);
    }
}
