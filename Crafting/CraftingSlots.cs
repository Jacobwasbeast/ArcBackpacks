using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcBackpacks.Crafting;

internal static class CraftingSlots
{
    private const int First = 0x41425000;
    private static readonly Dictionary<Item, int> s_order = new();

    internal static void AddPack(Item item) => Add(item, First);

    internal static void AddUpgrade(Item item) => Add(item, First + 1);

    internal static void AddAdvancedUpgrade(Item item) => Add(item, First + 2);

    internal static void Arrange(List<Recipe> recipes)
    {
        var ours = new List<Recipe>();
        foreach (Recipe recipe in recipes)
        {
            if (IsOurs(recipe))
                ours.Add(recipe);
        }

        recipes.RemoveAll(IsOurs);
        ours.Sort((a, b) => OrderOf(a).CompareTo(OrderOf(b)));
        recipes.AddRange(ours);
    }

    private static void Add(Item item, int slot)
    {
        item.BaseItemType = slot;
        s_order.Add(item, s_order.Count);
    }

    private static bool IsOurs(Recipe recipe)
    {
        ItemInstance result = recipe.GetResultItem();
        return !result.IsEmpty() && s_order.ContainsKey(result.GetItem());
    }

    private static int OrderOf(Recipe recipe) => s_order[recipe.GetResultItem().GetItem()];
}
