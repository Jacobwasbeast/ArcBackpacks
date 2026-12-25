using System;
using Arc;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Hints;
using Arc.Api.Client.KeyBindings;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using Arc.Api.Client.Screen;
using Arc.Api.Network;
using Arc.Api.Networking;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Menus;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Platform.Pc;

namespace ArcBackpacks;

public sealed class BackpacksClient : IClientModInitializer
{
    private Action<LocalPlayer>[] _afterClose;
    private KeyBinding _open;

    public void OnInitializeClient()
    {
        ScreenRegistry.Register(Backpacks.MenuType,
            (handler, inventory, title) => new BackpackScreen(handler, inventory, title));
        _open = KeyBindingHelper.RegisterKeyBinding(new KeyBinding("key.arcbackpacks.open", Sdl3.SdlScancodeB,
            "category.arcbackpacks"));
        InventorySlotAction open = new InventorySlotAction("gui.arcbackpacks.prompt.open", (screen, slot) =>
        {
            var inventory = (InventoryMenu)screen.Menu;
            int pack = slot.Container == inventory.Player.Inventory ? slot.ContainerSlot : Backpacks.WornSlot;
            CloseThen(screen.GetPad(), player => Send(player, pack));
        });
        InventorySlotAction.Secondary.Register((screen, slot) =>
        {
            if (slot.GetItem().GetItem() is not BackpackItem)
                return null;
            var inventory = (InventoryMenu)screen.Menu;
            return slot.Container == inventory.Player.Inventory || slot.GetItem() == Backpacks.WornBy(inventory.Player)
                ? open
                : null;
        });
        BackpackTabs.Register(pad => CloseThen(pad, player => Send(player, BackpackOpening.FirstPack)),
            pad => CloseThen(pad, _ => Screens.OpenInventory(pad)));
        ClientTickEvents.EndClientTick.Register(Tick);
        ButtonPromptCallback.Event.Register(OfferOpen);
        LivingEntityFeatureRendererRegistrationCallback.Event.Register((entityType, renderer, helper) =>
        {
            if (renderer is PlayerRenderer)
                helper.Register(new WornPackLayer(renderer));
        });
    }

    private void CloseThen(int pad, Action<LocalPlayer> open)
    {
        _afterClose ??= new Action<LocalPlayer>[Minecraft.GetInstance().LocalPlayers.Length];
        _afterClose[pad] = open;
    }

    private void Tick(Minecraft client)
    {
        for (int pad = 0; pad < client.LocalPlayers.Length; pad++)
        {
            bool pressed = false;
            while (_open.WasPressed(pad))
                pressed = true;
            Action<LocalPlayer> afterClose = _afterClose?[pad];
            if (afterClose != null)
                _afterClose[pad] = null;
            LocalPlayer player = client.LocalPlayers[pad];
            if (client.Level == null || player == null)
                continue;
            if (afterClose != null)
            {
                ConsoleUIController.Instance.CloseUIScenes(pad, false);
                afterClose(player);
            }
            else if (pressed && !ConsoleUIController.Instance.GetMenuDisplayed(pad))
                Send(player, BackpackOpening.FirstPack);
        }
    }

    private static void Send(LocalPlayer player, int slot)
    {
        PacketByteBuf buffer = PacketByteBufs.Create();
        buffer.WriteByte(slot);
        player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(BackpackOpening.Channel, buffer));
    }

    private static void OfferOpen(ButtonPrompts prompts)
    {
        bool sneaking = prompts.GetPlayer().IsSneaking();
        if (prompts.GetTargetBlock()?.GetBlock() is BackpackBlock && !sneaking)
            prompts.SetUse("gui.arcbackpacks.prompt.open");
        else if (prompts.GetHeldItem().GetItem() is BackpackItem)
            prompts.SetUse(sneaking && prompts.GetTargetBlock() != null
                ? "gui.arcbackpacks.prompt.place"
                : "gui.arcbackpacks.prompt.open");
    }
}
