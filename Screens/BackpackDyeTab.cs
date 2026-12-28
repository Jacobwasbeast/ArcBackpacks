using System;
using System.Collections.Generic;
using ArcBackpacks.Blocks;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Util.Text;

namespace ArcBackpacks.Screens;

internal static class BackpackDyeTab
{
    private const int DyeMenu = (int)RecipeCategory.Dyeing;
    private const int Tab = 2;
    private const int PackColumn = 0;

    internal static bool IsOpen(CraftingMenuScene scene) => scene.CurrentTab == DyeMenu && scene.CurrentGroup == Tab;

    internal static bool CanAdd(CraftingMenuScene scene) => scene.HorizontalSlot != PackColumn;

    internal static void Show(CraftingMenuScene scene)
    {
        if (scene.CurrentTab != DyeMenu)
            return;
        scene.GroupCount = Tab + 1;
        scene.SetHTabItem(Tab, Icon());
        scene.SetHTabEnabled(Tab, true);
    }

    internal static void ShowTitle(CraftingMenuScene scene)
    {
        if (scene.HorizontalSlot == PackColumn)
            scene.SetSpinnerTitle(L10N.GetString("gui.arcbackpacks.backpack"));
    }

    internal static ItemInstance SelectedPack(CraftingMenuScene scene)
    {
        List<ItemInstance> packs = scene.RecipeIngredients;
        return packs.Count == 0 ? ItemInstance.Empty : packs[scene.CustomRecipeSlots[PackColumn]];
    }

    internal static int RecipeFor(CraftingMenuScene scene)
    {
        ItemInstance selected = SelectedPack(scene);
        Item pack = selected.IsEmpty() ? Backpacks.Packs[0] : selected.GetItem();
        return Recipes.GetInstance().GetRecipes(RecipeCategory.Dyeing)
            .FindIndex(recipe => recipe.GetResultItem().GetItem() == pack);
    }

    internal static void ListPacks(CraftingMenuScene scene, ItemInstance preferred)
    {
        List<ItemInstance> packs = scene.RecipeIngredients;
        packs.Clear();
        int chosen = -1;
        for (int slot = 0; slot < scene.Player.Inventory.Items.Size(); slot++)
        {
            ItemInstance item = scene.Player.Inventory.Items[slot];
            if (item.GetItem() is not BackpackItem || packs.Exists(pack => pack.SameItemWithTags(item, null)))
                continue;
            if (!preferred.IsEmpty() && preferred.SameItemWithTags(item, null))
                chosen = packs.Count;
            packs.Add(item.Copy());
        }

        if (chosen < 0)
            chosen = Math.Clamp(scene.CustomRecipeSlots[PackColumn], 0, Math.Max(0, packs.Count - 1));
        scene.CustomRecipeSlots[PackColumn] = chosen;
        if (scene.HorizontalSlot == PackColumn)
            scene.VerticalSlots[1] = chosen;
    }

    private static ItemInstance Icon()
    {
        var icon = new ItemInstance(Backpacks.Packs[0]);
        BackpackItem.SetColour(icon, DyeItem.DyeColors[DyeColor.Red.ItemData]);
        return icon;
    }
}
