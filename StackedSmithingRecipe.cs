using ConsolesForever.Items.Recipes;
using ConsolesForever.Packs;
using ConsolesForever.Util.Io;

namespace ArcBackpacks;

internal sealed class StackedSmithingRecipe : SmithingRecipesRecipe
{
    private StackedSmithingRecipe(int count)
    {
        Count = count;
    }

    internal int Count { get; }

    internal static StackedSmithingRecipe Read(JsonValue root)
    {
        if (JavaData.JsonString(root, "type") != "arcbackpacks:smithing")
            return null;

        JsonValue input = JavaData.JsonMember(root, "base");
        JsonValue addition = JavaData.JsonMember(root, "addition");
        JsonValue result = JavaData.JsonMember(root, "result");
        if (input == null || addition == null || result == null)
            return null;

        double count = JavaData.JsonNumber(addition, "count", 0);
        if (count < 1 || count != (int)count)
            return null;

        var recipe = new StackedSmithingRecipe((int)count)
        {
            Result = JavaRecipes.ItemNamed(JavaData.JsonString(result, "item"))
        };
        bool unknown = false;
        JavaRecipes.AddItems(input, recipe.Base, ref unknown);
        JavaRecipes.AddItems(addition, recipe.Addition, ref unknown);
        if (unknown || recipe.Result == null || recipe.Base.Count == 0 || recipe.Addition.Count == 0)
            return null;
        return recipe;
    }
}
