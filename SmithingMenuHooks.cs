using Arc;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Menus;

namespace ArcBackpacks;

[Mixin(typeof(SmithingMenu))]
public static class SmithingMenuHooks
{
    [Inject(nameof(SmithingMenu.OnTakeResult), At.Head)]
    public static void ConsumeExtraMaterials(SmithingMenu self, Player player, ItemInstance item,
        ref CallbackInfo ci, ref ItemInstance result)
    {
        ItemInstance input = self.InputSlots.GetItem(0);
        ItemInstance addition = self.InputSlots.GetItem(1);
        if (SmithingRecipes.Find(input, addition) is StackedSmithingRecipe recipe)
            addition.Shrink(recipe.Count - 1);
    }
}
