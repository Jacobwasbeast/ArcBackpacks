using Arc;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Util.Io;

namespace ArcBackpacks;

[Mixin(typeof(SmithingRecipes))]
public static class SmithingRecipeHooks
{
    [Inject(nameof(SmithingRecipes.AddJavaRecipes), At.Tail)]
    public static void Load(ref CallbackInfo ci)
    {
        foreach (JsonValue root in JavaRecipes.GetRecipeFiles())
        {
            StackedSmithingRecipe recipe = StackedSmithingRecipe.Read(root);
            if (recipe != null)
                SmithingRecipes.Recipes.Add(recipe);
        }
    }

    [Inject(nameof(SmithingRecipes.Find), At.Return)]
    public static void CheckCount(ItemInstance input, ItemInstance addition, ref CallbackInfo ci,
        ref SmithingRecipesRecipe result)
    {
        if (result is StackedSmithingRecipe recipe && addition.GetCount() < recipe.Count)
            result = null;
    }
}
