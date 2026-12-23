using System;
using ConsolesForever.Items;

namespace ArcBackpacks;

public sealed class UpgradeInventory : StoredContainer
{
    private UpgradeSettings[] _settings = Array.Empty<UpgradeSettings>();

    internal UpgradeInventory(BackpackStorage storage, int size) : base("Upgrades", storage, size)
    {
    }

    public override int GetMaxStackSize() => 1;

    public override bool CanPlaceItem(int slot, ItemInstance item) => item.GetItem() is UpgradeItem;

    public UpgradeSettings SettingsAt(int slot)
    {
        if (slot < 0 || slot >= Size)
            return null;
        ItemInstance upgrade = GetItem((uint)slot);
        if (upgrade.IsEmpty())
            return null;
        if (_settings.Length < Size)
            Array.Resize(ref _settings, Size);
        if (_settings[slot]?.Reads(upgrade) != true)
            _settings[slot] = new UpgradeSettings(upgrade);
        return _settings[slot];
    }
}
