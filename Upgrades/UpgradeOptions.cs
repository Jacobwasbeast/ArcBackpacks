using System;
using ArcBackpacks.Storage;

namespace ArcBackpacks.Upgrades;

public static class UpgradeOptions
{
    private const string Mode = "Mode";
    private static readonly UpgradeChoice s_except = new((int)FilterMode.Except, "except");
    private static readonly UpgradeChoice s_only = new((int)FilterMode.Only, "only");
    private static readonly UpgradeChoice s_matchPack = new((int)FilterMode.Match, "match_pack");
    private static readonly UpgradeChoice s_matchChest = new((int)FilterMode.Match, "match_chest");

    public static UpgradeOption[] None { get; } = Array.Empty<UpgradeOption>();
    public static UpgradeOption Collecting { get; } = new(Mode, s_except, s_only, s_matchPack);
    public static UpgradeOption Matching { get; } = new(Mode, s_matchPack, s_only, s_except);
    public static UpgradeOption Depositing { get; } = new(Mode, s_except, s_only, s_matchChest);
    public static UpgradeOption Destroying { get; } = new(Mode, s_only, s_matchPack);
    public static UpgradeOption Picking { get; } = new(Mode, s_only, s_except);
    public static UpgradeOption Listing { get; } = new(Mode, s_except, s_only);

    public static UpgradeOption Compare { get; } = new("Compare",
        new UpgradeChoice((int)FilterCompare.SameItem, "same_item"),
        new UpgradeChoice((int)FilterCompare.SameMod, "same_mod"));

    public static UpgradeOption Direction { get; } = new("Direction",
        new UpgradeChoice((int)HopperDirection.Both, "in_and_out"),
        new UpgradeChoice((int)HopperDirection.In, "in"),
        new UpgradeChoice((int)HopperDirection.Out, "out"));

    public static UpgradeOption VoidWhen { get; } = new("When",
        new UpgradeChoice((int)VoidTime.WhenFull, "when_full"),
        new UpgradeChoice((int)VoidTime.Always, "always"));

    public static UpgradeOption Hunger { get; } = new("Hunger",
        new UpgradeChoice((int)FeedingTime.WithoutWaste, "no_waste"),
        new UpgradeChoice((int)FeedingTime.WhenHungry, "any_hunger"));

    public static UpgradeOption Compacting { get; } = new("Recipes",
        new UpgradeChoice((int)CompactingRecipes.Reversible, "reversible"),
        new UpgradeChoice((int)CompactingRecipes.All, "all_recipes"));

    public static UpgradeOption PackOrder { get; } = new("Order",
        new UpgradeChoice((int)Storage.PackOrder.MainFirst, "main_first"),
        new UpgradeChoice((int)Storage.PackOrder.InnerFirst, "inner_first"));
}
