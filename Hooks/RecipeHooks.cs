using Arc;
using ArcBackpacks.Crafting;
using ConsolesForever.Items.Recipes;

namespace ArcBackpacks.Hooks;

[Mixin(typeof(Recipes))]
public static class RecipeHooks
{
    [Inject("AddJavaRecipes", At.Tail)]
    public static void AddOurs(Recipes self, ref CallbackInfo ci)
    {
        CraftingSlots.Arrange(self.GetRecipes(RecipeCategory.Crafting));
        DyeMenuRecipes.Add(self);
    }
}
