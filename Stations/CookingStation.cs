using System;
using ArcBackpacks.Storage;
using ArcBackpacks.Upgrades;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcBackpacks.Stations;

public sealed class CookingStation : Station
{
    public const int Input = 0;
    public const int Fuel = 1;
    public const int Output = 2;
    private const int Progress = 0;
    private const int Total = 1;
    private const int Lit = 2;
    private const int LitTotal = 3;
    private const string DataTag = "Cooking";
    private readonly FurnaceRecipesType _recipes;
    private readonly int _fuelShare;
    private readonly int[] _data = new int[4];
    private Item _cooking;
    private ItemInstance _result = ItemInstance.Empty;

    internal CookingStation(string name, FurnaceRecipesType recipes, int fuelShare) : base(name, 3)
    {
        _recipes = recipes;
        _fuelShare = fuelShare;
    }

    public override int DataCount => _data.Length;
    public float CookedShare => _data[Total] == 0 ? 0.0f : (float)_data[Progress] / _data[Total];
    public float FuelShare => _data[LitTotal] == 0 ? 0.0f : (float)_data[Lit] / _data[LitTotal];

    private FurnaceRecipes Recipes => FurnaceRecipes.GetInstance(_recipes);

    public override bool IsResult(int slot) => slot == Output;

    public override bool Accepts(int slot, ItemInstance item)
    {
        return slot switch
        {
            Input => !Recipes.GetResult(item).IsEmpty(),
            Fuel => FurnaceBlockEntity.IsFuel(item),
            _ => false
        };
    }

    public override void Taken(Player player, int slot, ItemInstance item, int count)
    {
        if (slot != Output || count == 0)
            return;
        item.OnCraftedBy(player.Level, player, count);
        if (player.Level.IsClientSide)
            return;
        float worth = count * Recipes.GetRecipeValue(item);
        int experience = (int)worth;
        if (player.Level.Random.NextFloat() < worth - experience)
            experience++;
        while (experience > 0)
        {
            int orb = ExperienceOrb.GetExperienceValue(experience);
            experience -= orb;
            player.Level.AddEntity(new ExperienceOrb(player.Level, player.X, player.Y + 0.5, player.Z + 0.5, orb));
        }
    }

    public override int GetData(int index) => _data[index];

    public override void SetData(int index, int value)
    {
        if (index < _data.Length)
            _data[index] = value;
    }

    internal bool Cook(int ticks)
    {
        if (_data[Lit] == 0 && _data[Progress] == 0 && (GetItem(Input).IsEmpty() || GetItem(Fuel).IsEmpty()))
            return false;
        bool changed = false;
        for (int tick = 0; tick < ticks; tick++)
            changed |= CookTick();
        return changed;
    }

    internal bool Load(PackSpace space, UpgradeSettings settings)
    {
        ItemInstance input = GetItem(Input);
        ItemInstance fuel = GetItem(Fuel);
        bool changed = false;
        if (input.GetCount() <= input.GetMaxStackSize() / 2 || input.IsEmpty())
            changed = Pull(space, Input, stack => (input.IsEmpty() || SimpleContainer.IsSameItem(input, stack)) &&
                                                  settings.Allows(stack, space.Packs[0].Inventory) &&
                                                  !Recipes.GetResult(stack).IsEmpty());
        if (!fuel.IsEmpty() && fuel.GetCount() <= fuel.GetMaxStackSize() / 2)
            changed |= Pull(space, Fuel, stack => SimpleContainer.IsSameItem(fuel, stack));
        return changed;
    }

    internal bool Unload(PackSpace space)
    {
        bool changed = Push(space, Output);
        if (!GetItem(Fuel).IsEmpty() && !FurnaceBlockEntity.IsFuel(GetItem(Fuel)))
            changed |= Push(space, Fuel);
        return changed;
    }

    internal override void Load(CompoundTag tag)
    {
        base.Load(tag);
        int[] saved = tag.GetIntArray(DataTag);
        Array.Copy(saved, _data, Math.Min(saved.Length, _data.Length));
    }

    internal override void Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutIntArray(DataTag, (int[])_data.Clone());
    }

    private bool Pull(PackSpace space, int slot, Predicate<ItemInstance> wanted)
    {
        for (int i = 0; i < space.Packs.Count; i++)
        {
            BackpackInventory inventory = space.InventoryAt(i);
            for (uint from = 0; from < inventory.Size; from++)
            {
                ItemInstance stored = inventory.GetItem(from);
                if (stored.IsEmpty() || !wanted(stored))
                    continue;
                ItemInstance held = GetItem(slot);
                int room = stored.GetMaxStackSize() - (held.IsEmpty() ? 0 : held.GetCount());
                ItemInstance taken = inventory.RemoveItem(from, Math.Min(room, stored.GetCount()));
                if (held.IsEmpty())
                    Items.Set((uint)slot, taken);
                else
                    held.Grow(taken.GetCount());
                return true;
            }
        }

        return false;
    }

    private bool Push(PackSpace space, int slot)
    {
        ItemInstance stack = GetItem(slot);
        if (stack.IsEmpty() || space.Insert(stack) == 0)
            return false;
        if (stack.IsEmpty())
            Items.Set((uint)slot, ItemInstance.Empty);
        return true;
    }

    private bool CookTick()
    {
        bool changed = _data[Lit] > 0;
        if (_data[Lit] > 0)
            _data[Lit]--;
        bool ready = CanCook();
        if (_data[Lit] == 0 && ready)
            changed |= Light();
        if (_data[Lit] == 0 || !ready)
        {
            changed |= _data[Progress] > 0;
            _data[Progress] = _data[Lit] > 0 ? 0 : Math.Max(0, _data[Progress] - 2);
            return changed;
        }

        _data[Total] = Recipes.GetCookingTime(GetItem(Input));
        if (++_data[Progress] < _data[Total])
            return true;
        _data[Progress] = 0;
        Finish();
        return true;
    }

    private bool Light()
    {
        ItemInstance fuel = GetItem(Fuel);
        int burn = FurnaceBlockEntity.GetBurnDuration(fuel) / _fuelShare;
        if (burn == 0)
            return false;
        _data[Lit] = burn;
        _data[LitTotal] = burn;
        Item left = fuel.GetItem().CraftingRemainingItem;
        fuel.Shrink(1);
        if (fuel.IsEmpty())
            Items.Set(Fuel, left == null ? ItemInstance.Empty : new ItemInstance(left));
        return true;
    }

    private bool CanCook()
    {
        ItemInstance input = GetItem(Input);
        if (input.IsEmpty())
            return false;
        if (input.GetItem() != _cooking)
        {
            _cooking = input.GetItem();
            _result = Recipes.GetResult(input);
        }

        ItemInstance output = GetItem(Output);
        return !_result.IsEmpty() && (output.IsEmpty() || (output.SameItemNotShared(_result) &&
                                                          output.GetCount() < output.GetMaxStackSize()));
    }

    private void Finish()
    {
        ItemInstance output = GetItem(Output);
        if (output.IsEmpty())
            Items.Set(Output, _result.Copy());
        else
            output.Grow(1);
        ItemInstance input = GetItem(Input);
        input.Shrink(1);
        if (input.IsEmpty())
            Items.Set(Input, ItemInstance.Empty);
    }
}
