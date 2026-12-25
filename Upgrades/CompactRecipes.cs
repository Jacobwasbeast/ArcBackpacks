using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcBackpacks.Upgrades;

internal static class CompactRecipes
{
    private static readonly uint[] s_sides = { 3, 2 };
    private static readonly Dictionary<int, CompactRecipe> s_known = new();
    private static Recipes s_recipes;

    internal static CompactRecipe For(ItemInstance stack, Level level, bool all)
    {
        Recipes recipes = Recipes.GetInstance();
        if (s_recipes != recipes)
        {
            s_recipes = recipes;
            s_known.Clear();
        }

        int key = Item.GetId(stack.GetItem()) << 16 | (stack.AuxValue & 0xFFFF);
        if (!s_known.TryGetValue(key, out CompactRecipe recipe))
            s_known[key] = recipe = Find(stack, level);
        return recipe?.Reversible == false && !all ? null : recipe;
    }

    private static CompactRecipe Find(ItemInstance stack, Level level)
    {
        CompactRecipe found = null;
        for (int i = 0; i < s_sides.Length; i++)
        {
            uint side = s_sides[i];
            ItemInstance result = Craft(stack, side, side * side, level);
            if (result.IsEmpty() || result.GetCount() >= side * side)
                continue;
            ItemInstance back = Craft(result, side, 1, level);
            bool reversible = result.GetCount() == 1 && !back.IsEmpty() && back.SameItem(stack) &&
                              back.GetCount() == side * side;
            if (reversible)
                return new CompactRecipe(result, (int)(side * side), true);
            found ??= new CompactRecipe(result, (int)(side * side), false);
        }

        return found;
    }

    private static ItemInstance Craft(ItemInstance stack, uint side, uint filled, Level level)
    {
        var grid = new CraftingContainer(null, side, side);
        for (uint slot = 0; slot < filled; slot++)
        {
            ItemInstance one = stack.Copy();
            one.SetCount(1);
            grid.SetItem(slot, one);
        }

        return Recipes.GetInstance().GetItemFor(grid, level, null, RecipeCategory.Crafting);
    }
}
