using System;
using Arc.Api.Client.Screen;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Slots;

namespace ArcBackpacks;

internal static class BackpackTabs
{
    private static readonly Identifier s_backpack = new("arcbackpacks:backpack");
    private static readonly Identifier s_inventory = new("arcbackpacks:inventory");

    internal static void Register(Action<int> openPack, Action<int> openInventory)
    {
        ScreenEvents.AfterInit.Register((client, screen, width, height) =>
        {
            if (screen is BackpackScreen)
                Screens.AddTab(screen, s_inventory, "gui.arcbackpacks.inventory",
                    new ItemInstance(Blocks.Chest, 1, 0), pad => Leave(pad, openInventory));
            else if (screen is InventoryMenuScene inventory)
                AddPackTab(inventory, openPack);
        });
    }

    private static void AddPackTab(InventoryMenuScene screen, Action<int> openPack)
    {
        ContainerButton tab = Screens.AddTab(screen, s_backpack, "gui.arcbackpacks.backpack", ItemInstance.Empty,
            pad => Leave(pad, openPack));
        Follow(screen, tab);
        ScreenEvents.AfterTick(screen).Register(_ => Follow(screen, tab));
    }

    private static void Follow(InventoryMenuScene screen, ContainerButton tab)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[screen.GetPad()];
        int? slot = player == null ? null : Backpacks.FindPack(player);
        tab.Visible = slot.HasValue;
        if (slot.HasValue)
            tab.Item = Backpacks.PackAt(player, slot.Value);
    }

    private static void Leave(int pad, Action<int> open)
    {
        if (PutDownCarried(pad))
            open(pad);
    }

    private static bool PutDownCarried(int pad)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[pad];
        ItemInstance carried = player.Inventory.Carried;
        AbstractContainerMenu menu = player.ContainerMenu;
        for (int i = 0; i < menu.Slots.Count && !carried.IsEmpty(); i++)
        {
            Slot slot = menu.Slots[i];
            if (slot.Container != player.Inventory || slot.ContainerSlot >= player.Inventory.Items.Size() ||
                slot.HasItem())
                continue;
            Minecraft.GetInstance().GameModes[pad].HandleInventoryMouseClick(menu.ContainerId, i, 0,
                ClickType.Pickup, player);
            carried = player.Inventory.Carried;
        }

        return carried.IsEmpty();
    }
}
