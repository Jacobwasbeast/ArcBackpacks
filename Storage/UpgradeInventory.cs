using System;
using ArcBackpacks.Upgrades;
using ConsolesForever.Items;

namespace ArcBackpacks.Storage;

public sealed class UpgradeInventory : StoredContainer
{
    private UpgradeSettings[] _settings = Array.Empty<UpgradeSettings>();

    internal UpgradeInventory(BackpackStorage storage, int size) : base("Upgrades", storage, size)
    {
    }

    public int StackFactor
    {
        get
        {
            int factor = 1;
            for (int slot = 0; slot < Size; slot++)
                factor = Math.Max(factor, UpgradeAt(slot)?.StackFactor ?? 1);
            return factor;
        }
    }

    public override int GetMaxStackSize() => 1;

    public override bool CanPlaceItem(int slot, ItemInstance item)
    {
        if (item.GetItem() is not UpgradeItem upgrade)
            return false;
        if (upgrade.Group == null)
            return true;
        for (int other = 0; other < Size; other++)
        {
            if (other != slot && UpgradeAt(other)?.Group == upgrade.Group)
                return false;
        }

        return true;
    }

    public UpgradeItem UpgradeAt(int slot)
    {
        return slot >= 0 && slot < Size ? GetItem((uint)slot).GetItem() as UpgradeItem : null;
    }

    public UpgradeSettings SettingsAt(int slot)
    {
        if (UpgradeAt(slot) == null)
            return null;
        ItemInstance upgrade = GetItem((uint)slot);
        if (_settings.Length < Size)
            Array.Resize(ref _settings, Size);
        if (_settings[slot]?.Reads(upgrade) != true)
            _settings[slot] = new UpgradeSettings(upgrade);
        return _settings[slot];
    }

    internal bool HoldsPacks()
    {
        for (int slot = 0; slot < Size; slot++)
        {
            if (UpgradeAt(slot)?.HoldsPacks == true)
                return true;
        }

        return false;
    }

    internal bool KeepsWhenDropped()
    {
        for (int slot = 0; slot < Size; slot++)
        {
            if (UpgradeAt(slot)?.KeepsWhenDropped == true)
                return true;
        }

        return false;
    }
}
