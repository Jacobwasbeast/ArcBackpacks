using Arc;
using ArcBackpacks.Blocks;
using ArcBackpacks.Screens;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;

namespace ArcBackpacks.Hooks;

[Mixin(typeof(CraftingIngredientDisplay))]
public static class CraftingGridHooks
{
    [WrapCall("DisplayCustomRecipeIngredients", "CraftingIngredientDisplay::Preview")]
    public static bool ShowSelectedPack(ref ItemInstance ingredient, ref ItemInstance result, CraftingMenuScene scene,
        int recipe)
    {
        if (!BackpackDyeTab.IsOpen(scene) || ingredient.GetItem() is not BackpackItem)
            return true;
        ItemInstance selected = BackpackDyeTab.SelectedPack(scene);
        if (selected.IsEmpty())
            return true;
        result = selected.Copy();
        return false;
    }
}
