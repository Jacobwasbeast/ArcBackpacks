using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Items.Recipes;

namespace ArcBackpacks.Crafting;

internal static class DyeMenuRecipes
{
    private const char Ungrouped = '0';

    internal static void Add(Recipes recipes)
    {
        var dyes = new List<Item>();
        foreach (DyeColor colour in DyeColor.Colors)
            dyes.Add(DyeItem.FromColor(colour));
        var anyDye = new ItemInstance(dyes[0], 1, ItemTags.TagAux(DataTags.AddItemList(dyes)));
        foreach (Item pack in Backpacks.Packs)
        {
            recipes.AddShapedRecipe(new ItemInstance(pack), (int)RecipeCategory.Dyeing, "ssczcig", " D", " P", 'D',
                anyDye, 'P', pack, Ungrouped);
        }
    }
}
