using Arc.Api.Client.Hints;
using Arc.Api.Configuration;
using ArcBackpacks.Blocks;
using ArcBackpacks.Upgrades;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Tutorial;
using ConsolesForever.Client.Tutorial.Hints;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Platform;

namespace ArcBackpacks.Hints;

internal sealed class PackHints
{
    private static readonly string[] s_tips =
        { "keeps_items", "place", "tab", "hoppers", "everlasting", "deposit" };

    private readonly Tutorial[] _tutorials;

    internal PackHints(int players)
    {
        _tutorials = new Tutorial[players];
    }

    internal static void Describe()
    {
        foreach (BackpackItem pack in Backpacks.Packs)
            ItemHints.Set(pack.Block, pack.Block.GetDescriptionId(0) + ".hint");
        foreach (Item upgrade in Backpacks.Upgrades)
            ItemHints.Set(upgrade, upgrade is UpgradeItem item ? item.AboutKey : "item.arcbackpacks.upgrade_base.hint");
        foreach (string tip in s_tips)
            LoadingTips.Add("tip.arcbackpacks." + tip);
    }

    internal void Follow(Minecraft client, int pad)
    {
        Tutorial tutorial = client.LocalPlayers[pad] == null ? null : client.GameModes[pad]?.GetTutorial();
        if (tutorial == _tutorials[pad])
            return;
        if (tutorial != null && C4JProfile.GetPlayerUID(pad, false) == default)
            return;
        _tutorials[pad] = tutorial;
        if (tutorial != null)
            Add(tutorial, ModSettings.ForProfile("arcbackpacks", pad));
    }

    private static void Add(Tutorial tutorial, ModSettings settings)
    {
        Add(new CarriedHint(tutorial, settings, "worn", Backpacks.WornBy));
        Add(new CarriedHint(tutorial, settings, "carried", CarriedPack));
        Add(new CarriedHint(tutorial, settings, "upgrade", CarriedUpgrade));
        Add(new PlacedHint(tutorial, settings));

        void Add(TutorialHint hint) => tutorial.AddHint(TutorialState.Gameplay, hint);
    }

    private static ItemInstance CarriedPack(LocalPlayer player)
    {
        int? slot = Backpacks.FindPack(player);
        return slot is null or Backpacks.WornSlot ? ItemInstance.Empty : Backpacks.PackAt(player, slot.Value);
    }

    private static ItemInstance CarriedUpgrade(LocalPlayer player)
    {
        Inventory inventory = player.Inventory;
        for (uint slot = 0; slot < inventory.GetContainerSize(); slot++)
        {
            if (inventory.GetItem(slot).GetItem() is UpgradeItem)
                return inventory.GetItem(slot);
        }

        return ItemInstance.Empty;
    }
}
