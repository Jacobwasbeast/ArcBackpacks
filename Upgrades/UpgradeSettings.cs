using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcBackpacks.Upgrades;

public sealed class UpgradeSettings
{
    private const string Settings = "arcbackpacks:settings";
    private const string DisabledTag = "Disabled";
    private const string FilterTag = "Filter";
    private const string SlotTag = "Slot";
    private const string ItemTag = "Item";
    private const string TargetTag = "Target";
    private readonly ItemInstance _upgrade;
    private readonly CompoundTag _root;
    private readonly UpgradeChoice[] _choices;
    private readonly Item[] _items;
    private readonly int[] _targets;
    private bool _enabled;

    internal UpgradeSettings(ItemInstance upgrade)
    {
        _upgrade = upgrade;
        _root = upgrade.Tag;
        Item = (UpgradeItem)upgrade.GetItem();
        _items = new Item[Item.FilterSize];
        _targets = new int[Item.FilterSize];
        CompoundTag settings = _root?.GetCompound(Settings) ?? new CompoundTag();
        _enabled = !settings.GetBoolean(DisabledTag);
        _choices = new UpgradeChoice[Item.Options.Length];
        for (int i = 0; i < _choices.Length; i++)
        {
            UpgradeOption option = Item.Options[i];
            _choices[i] = settings.Contains(option.Tag)
                ? option.ChoiceOf(settings.GetInt(option.Tag))
                : option.Choices[0];
        }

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
    public bool Enabled => _enabled || !Item.CanTurnOff;
    public int FilterSize => _items.Length;

    public FilterMode Mode
    {
        get
        {
            for (int i = 0; i < _choices.Length; i++)
            {
                if (Item.Options[i].Tag == UpgradeOptions.Collecting.Tag)
                    return (FilterMode)_choices[i].Value;
            }

            return FilterMode.Only;
        }
    }

    public bool HasList => FilterSize != 0 && Mode != FilterMode.Match;

    public Item FilterAt(int slot) => slot >= 0 && slot < _items.Length ? _items[slot] : null;

    public int TargetAt(int slot) => Item.PicksSlots && slot >= 0 && slot < _targets.Length ? _targets[slot] : 0;

    public UpgradeChoice ChoiceAt(int option) => _choices[option];

    public int ValueOf(UpgradeOption option)
    {
        for (int i = 0; i < _choices.Length; i++)
        {
            if (Item.Options[i] == option)
                return _choices[i].Value;
        }

        return option.Choices[0].Value;
    }

    public bool Allows(ItemInstance stack, IContainer target)
    {
        FilterMode mode = Mode;
        if (mode != FilterMode.Match)
            return Lists(stack.GetItem()) == (mode == FilterMode.Only);
        for (uint slot = 0; slot < target.GetContainerSize(); slot++)
        {
            ItemInstance stored = target.GetItem(slot);
            if (!stored.IsEmpty() && Matches(stored.GetItem(), stack.GetItem()))
                return true;
        }

        return false;
    }

    public bool Lists(Item item)
    {
        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] != null && Matches(_items[i], item))
                return true;
        }

        return false;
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

    internal void ToggleEnabled()
    {
        _enabled = !_enabled;
        Write();
    }

    internal void NextChoice(int option)
    {
        if (option < 0 || option >= _choices.Length)
            return;
        _choices[option] = Item.Options[option].After(_choices[option]);
        Write();
    }

    internal void SetFilter(int slot, Item item)
    {
        if (slot < 0 || slot >= _items.Length)
            return;
        _items[slot] = item;
        _targets[slot] = 0;
        Write();
    }

    internal void SetTarget(int slot, int target)
    {
        if (FilterAt(slot) == null || !Item.PicksSlots)
            return;
        _targets[slot] = target;
        Write();
    }

    private bool Matches(Item filter, Item item)
    {
        return filter == item || (ValueOf(UpgradeOptions.Compare) == (int)FilterCompare.SameMod &&
                                  Registry.Items.GetId(filter).GetNamespace() ==
                                  Registry.Items.GetId(item).GetNamespace());
    }

    private void Write()
    {
        var settings = new CompoundTag();
        if (!_enabled)
            settings.PutBoolean(DisabledTag, true);
        for (int i = 0; i < _choices.Length; i++)
        {
            if (_choices[i] != Item.Options[i].Choices[0])
                settings.PutInt(Item.Options[i].Tag, _choices[i].Value);
        }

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
