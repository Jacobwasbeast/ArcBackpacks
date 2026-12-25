using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util;

namespace ArcBackpacks.Stations;

public sealed class CraftingStation : Station
{
    public const string Kind = "crafting";
    public const int Side = 3;
    public const int Result = Side * Side;

    internal CraftingStation() : base(Kind, Result + 1)
    {
    }

    internal CraftingContainer Grid { get; } = new(null, Side, Side);

    public override bool IsResult(int slot) => slot == Result;

    public override void SetItem(int slot, ItemInstance item, Level level)
    {
        base.SetItem(slot, item, level);
        if (slot != Result)
            Refresh(level);
    }

    public override void Refresh(Level level)
    {
        FillGrid();
        Items.Set(Result, Recipes.GetInstance().GetItemFor(Grid, level, null, RecipeCategory.Crafting));
    }

    public override void Taken(Player player, int slot, ItemInstance item, int count)
    {
        if (slot != Result)
            return;
        if (count > 0)
            item.OnCraftedBy(player.Level, player, count);
        FillGrid();
        NonNullList<ItemInstance> left =
            Recipes.GetInstance().GetRemainingItemsFor(Grid, player.Level, RecipeCategory.Crafting);
        for (int cell = 0; cell < Result; cell++)
        {
            ItemInstance used = GetItem(cell);
            ItemInstance remainder = left.OpIndex((uint)cell);
            bool keepsRemainder = !remainder.IsEmpty() && remainder != used;
            if (!used.IsEmpty())
                used.Shrink(1);
            if (used.IsEmpty())
                Items.Set((uint)cell, keepsRemainder ? remainder : ItemInstance.Empty);
            else if (keepsRemainder && !player.Inventory.Add(remainder))
                player.Drop(remainder, false);
        }

        Refresh(player.Level);
    }

    internal override bool KeepsItem(int slot) => slot != Result;

    private void FillGrid()
    {
        for (uint cell = 0; cell < Result; cell++)
            Grid.Items.Set(cell, Items.OpIndex(cell));
    }
}
