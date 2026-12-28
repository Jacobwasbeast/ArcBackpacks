using Arc;
using ArcBackpacks.Screens;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;

namespace ArcBackpacks.Hooks;

[Mixin(typeof(CraftingMenuScene))]
public static class CraftingMenuHooks
{
    [Inject("UpdateTabs", At.Tail)]
    public static void ShowTab(CraftingMenuScene self, bool force, ref CallbackInfo ci)
    {
        BackpackDyeTab.Show(self);
    }

    [Inject("UpdateVerticalSlots", At.Tail)]
    public static void ShowTitle(CraftingMenuScene self, ref CallbackInfo ci)
    {
        if (BackpackDyeTab.IsOpen(self))
            BackpackDyeTab.ShowTitle(self);
    }

    [Inject("RefreshBaseItemSlots", At.Tail)]
    public static void ListPacks(CraftingMenuScene self, ItemInstance item, ref CallbackInfo ci)
    {
        if (BackpackDyeTab.IsOpen(self))
            BackpackDyeTab.ListPacks(self, item);
    }

    [Inject("GetRecipeId", At.Head)]
    public static void ChooseRecipe(CraftingMenuScene self, int group, int recipe, ref CallbackInfo ci,
        ref int result)
    {
        if (!BackpackDyeTab.IsOpen(self))
            return;
        result = BackpackDyeTab.RecipeFor(self);
        ci.Cancel();
    }

    [Inject("CanAddCustomRecipeIngredient", At.Head)]
    public static void OnlyAddDyes(CraftingMenuScene self, ItemInstance item, ref CallbackInfo ci, ref bool result)
    {
        if (!BackpackDyeTab.IsOpen(self) || BackpackDyeTab.CanAdd(self))
            return;
        result = false;
        ci.Cancel();
    }
}
