using ArcBackpacks.Achievements;
using ArcBackpacks.Storage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;
using ConsolesForever.Server.Players;

namespace ArcBackpacks.Upgrades;

public sealed class FeedingUpgrade : FilteredUpgrade
{
    internal FeedingUpgrade(bool advanced) : base("feeding", advanced, UpgradeOptions.Listing,
        advanced ? UpgradeOptions.Hunger : null)
    {
    }

    public override int Interval => 20;

    public override void Tick(PackHost host, BackpackStorage pack, int slot)
    {
        ServerPlayer player = host.Player;
        if (player == null || player.IsCreative() || !player.CanEat(false))
            return;
        UpgradeSettings settings = pack.Upgrades.SettingsAt(slot);
        int missing = (int)FoodConstants.MaxFood() - player.FoodData.FoodLevel;
        bool waste = settings.ValueOf(UpgradeOptions.Hunger) == (int)FeedingTime.WhenHungry || player.IsHurt();
        for (int i = 0; i < host.Space.Packs.Count; i++)
        {
            BackpackInventory inventory = host.Space.InventoryAt(i);
            for (uint stored = 0; stored < inventory.Size; stored++)
            {
                ItemInstance food = inventory.GetItem(stored);
                if (!food.IsEmpty() && food.GetItem() is FoodItem item && settings.Allows(food, inventory) &&
                    (settings.Mode == FilterMode.Only || IsPlain(item)) &&
                    (waste || item.GetNutrition(food) <= missing))
                {
                    Feed(host, inventory, stored);
                    return;
                }
            }
        }
    }

    private static bool IsPlain(FoodItem food)
    {
        return !food.CanAlwaysEat && food.EatEffect?.Effect.Harmful != true;
    }

    private static void Feed(PackHost host, BackpackInventory inventory, uint slot)
    {
        ItemInstance bite = inventory.RemoveItem(slot, 1);
        ItemInstance left = bite.GetItem().FinishUsingItem(bite, host.Level, host.Player);
        BackpackAchievements.Award(host.Player, BackpackAchievements.Fed);
        if (left.IsEmpty())
            return;
        host.Space.Insert(left);
        if (!left.IsEmpty())
            host.Player.Inventory.PlaceItemBackInInventory(host.Level, left);
    }
}
