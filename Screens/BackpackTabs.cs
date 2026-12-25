using Arc.Api.Client.Screen;
using Arc.Api.Util;
using ArcBackpacks.Menus;
using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;
using ApiScreens = Arc.Api.Client.Screen.Screens;

namespace ArcBackpacks.Screens;

internal sealed class BackpackTabs
{
    private static readonly Identifier s_backpack = new("arcbackpacks:backpack");
    private static readonly Identifier s_inventory = new("arcbackpacks:inventory");
    private readonly PackNavigation _navigation;

    internal BackpackTabs(PackNavigation navigation)
    {
        _navigation = navigation;
    }

    internal void Register()
    {
        ScreenEvents.AfterInit.Register((client, screen, width, height) =>
        {
            if (screen is BackpackScreen backpack)
                AddBackTab(backpack);
            else if (screen is InventoryMenuScene inventory)
                AddPackTab(inventory);
        });
    }

    private static void Follow(InventoryMenuScene screen, ContainerButton tab)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[screen.GetPad()];
        int? slot = player == null ? null : Backpacks.FindPack(player);
        tab.Visible = slot.HasValue;
        if (slot.HasValue)
            tab.Item = Backpacks.PackAt(player, slot.Value);
    }

    private void AddBackTab(BackpackScreen screen)
    {
        PackSource source = screen.Handler.Source;
        if (source.IsInner)
            ApiScreens.AddTab(screen, s_backpack, "gui.arcbackpacks.main_backpack", screen.Handler.Outer,
                pad => _navigation.OpenOuter(pad, source));
        else
            ApiScreens.AddTab(screen, s_inventory, "gui.arcbackpacks.inventory",
                new ItemInstance(ConsolesForever.Blocks.Blocks.Chest, 1, 0), _navigation.OpenInventory);
    }

    private void AddPackTab(InventoryMenuScene screen)
    {
        ContainerButton tab = ApiScreens.AddTab(screen, s_backpack, "gui.arcbackpacks.backpack", ItemInstance.Empty,
            pad => _navigation.Open(pad, PackSource.FirstPack));
        Follow(screen, tab);
        ScreenEvents.AfterTick(screen).Register(_ => Follow(screen, tab));
    }
}
