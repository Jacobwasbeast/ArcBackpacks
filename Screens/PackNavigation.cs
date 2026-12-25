using System;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcBackpacks.Menus;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Slots;
using ApiScreens = Arc.Api.Client.Screen.Screens;

namespace ArcBackpacks.Screens;

internal sealed class PackNavigation
{
    private Action<LocalPlayer>[] _afterClose;

    internal void Tick(Minecraft client, int pad)
    {
        Action<LocalPlayer> open = _afterClose?[pad];
        LocalPlayer player = client.LocalPlayers[pad];
        if (open == null)
            return;
        _afterClose[pad] = null;
        if (client.Level == null || player == null)
            return;
        ConsoleUIController.Instance.CloseUIScenes(pad, false);
        open(player);
    }

    internal void Open(int pad, PackSource source)
    {
        if (PutDownCarried(pad))
            CloseThen(pad, player => Send(player, source));
    }

    internal void OpenOuter(int pad, PackSource source) => Open(pad, source.Outer);

    internal void OpenInventory(int pad)
    {
        if (PutDownCarried(pad))
            CloseThen(pad, _ => ApiScreens.OpenInventory(pad));
    }

    internal static void Send(LocalPlayer player, PackSource source)
    {
        PacketByteBuf buffer = PacketByteBufs.Create();
        source.Write(buffer);
        player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(BackpackOpening.Channel, buffer));
    }

    private void CloseThen(int pad, Action<LocalPlayer> open)
    {
        _afterClose ??= new Action<LocalPlayer>[Minecraft.GetInstance().LocalPlayers.Length];
        _afterClose[pad] = open;
    }

    private static bool PutDownCarried(int pad)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[pad];
        AbstractContainerMenu menu = player.ContainerMenu;
        for (int i = 0; i < menu.Slots.Count && !player.Inventory.Carried.IsEmpty(); i++)
        {
            Slot slot = menu.Slots[i];
            if (slot.Container == player.Inventory && slot.ContainerSlot < player.Inventory.Items.Size() &&
                !slot.HasItem())
                Minecraft.GetInstance().GameModes[pad]
                    .HandleInventoryMouseClick(menu.ContainerId, i, 0, ClickType.Pickup, player);
        }

        return player.Inventory.Carried.IsEmpty();
    }
}
