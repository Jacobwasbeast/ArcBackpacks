using Arc.Api.World;
using ConsolesForever.Items;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Math;

namespace ArcBackpacks;

internal sealed class BackpackStorage : SavedData
{
    private const string IdTag = "arcbackpacks:id";
    private const string UpgradesTag = "Upgrades";

    private BackpackStorage(string id) : base(id)
    {
        Inventory = new BackpackInventory(this, 0);
        Upgrades = new UpgradeInventory(this, 0);
    }

    internal BackpackInventory Inventory { get; }
    internal UpgradeInventory Upgrades { get; }

    internal static string IdOf(ItemInstance pack) => pack.Tag?.GetString(IdTag) ?? "";

    internal static BackpackStorage Open(ServerLevel level, ItemInstance pack)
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
        return storage;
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

    internal static ItemInstance Duplicate(ServerLevel level, ItemInstance pack)
    {
        ItemInstance copy = pack.Copy();
        if (copy.Tag == null || !copy.Tag.Contains(IdTag))
            return copy;
        BackpackStorage original = Open(level, pack);
        copy.Tag.Remove(IdTag);
        BackpackStorage duplicate = Open(level, copy);
        duplicate.Load(original.Save(new CompoundTag()));
        duplicate.SetDirty();
        return copy;
    }

    public override void Load(CompoundTag tag)
    {
        Inventory.Load(tag);
        Upgrades.Load(tag.GetCompound(UpgradesTag));
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        tag.Put(UpgradesTag, Upgrades.Save(new CompoundTag()));
        return Inventory.Save(tag);
    }
}
