using System.Collections.Generic;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcBackpacks.Stations;

public sealed class StonecutterStation : Station
{
    public const string Kind = "stonecutter";
    public const int Input = 0;
    public const int Result = 1;
    private const string ChoiceTag = "Choice";
    private Item _cut;

    internal StonecutterStation() : base(Kind, 2)
    {
    }

    public List<StonecutterRecipesRecipe> Recipes { get; } = new();
    public int Choice { get; private set; } = -1;
    public override int DataCount => 1;

    public override bool IsResult(int slot) => slot == Result;

    public override void SetItem(int slot, ItemInstance item, Level level)
    {
        base.SetItem(slot, item, level);
        if (slot == Input)
            Refresh(level);
    }

    public override void Refresh(Level level)
    {
        ItemInstance input = GetItem(Input);
        Item item = input.IsEmpty() ? null : input.GetItem();
        if (item != _cut)
        {
            _cut = item;
            Choice = -1;
            Recipes.Clear();
            if (item != null)
                StonecutterRecipes.GetRecipesFor(input, Recipes);
        }

        Items.Set(Result, item != null && Choice >= 0 && Choice < Recipes.Count
            ? StonecutterRecipes.Assemble(Recipes[Choice])
            : ItemInstance.Empty);
    }

    public override bool Press(Player player, int button)
    {
        if (button < 0 || button >= Recipes.Count)
            return false;
        Choice = button;
        Refresh(player.Level);
        return true;
    }

    public override void Taken(Player player, int slot, ItemInstance item, int count)
    {
        if (slot != Result)
            return;
        item.OnCraftedBy(player.Level, player, count);
        GetItem(Input).Shrink(1);
        if (GetItem(Input).IsEmpty())
            Items.Set(Input, ItemInstance.Empty);
        if (!player.Level.IsClientSide)
            player.Level.PlaySound(null, player.X, player.Y, player.Z, SoundEvents.UIStonecutterTakeResult,
                SoundSource.Blocks, 1.0f, 1.0f, 16.0f);
        Refresh(player.Level);
    }

    public override int GetData(int index) => Choice;

    public override void SetData(int index, int value)
    {
        Choice = value;
        Refresh(null);
    }

    internal override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Refresh(null);
        Choice = tag.GetInt(ChoiceTag);
        Refresh(null);
    }

    internal override void Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(ChoiceTag, Choice);
    }

    internal override bool KeepsItem(int slot) => slot == Input;
}
