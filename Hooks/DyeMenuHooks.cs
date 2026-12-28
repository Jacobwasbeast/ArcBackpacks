using Arc;
using ArcBackpacks.Achievements;
using ArcBackpacks.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcBackpacks.Hooks;

[Mixin(typeof(GameMode))]
public static class DyeMenuHooks
{
    [WrapCall("HandleCustomCraftItem", "ItemInstance::OnCraftedBy")]
    public static bool CountAsDyed(ItemInstance receiver, ref Level level, ref Player player, ref int amount,
        GameMode self)
    {
        if (receiver.GetItem() is not BackpackItem)
            return true;
        player.OnCrafted(receiver);
        BackpackAchievements.Dyed(player);
        return false;
    }
}
