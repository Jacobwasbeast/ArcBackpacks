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
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Platform.Pc;

namespace ArcBackpacks;

public sealed class BackpacksClient : ClientModInitializer
{
    private const int None = -3;
    private static readonly int[] s_requested = { None, None, None, None };
    private KeyBinding _open;

    public void onInitializeClient()
    {
        ScreenRegistry.register(Backpacks.MenuType,
            (handler, inventory, title) => new BackpackScreen(handler, inventory, title));
        _open = KeyBindingHelper.registerKeyBinding(new KeyBinding("key.arcbackpacks.open", Sdl3.SdlScancodeB,
            "category.arcbackpacks"));
        ClientTickEvents.END_CLIENT_TICK.register(Tick);
        ButtonPromptCallback.EVENT.register(OfferOpen);
        LivingEntityFeatureRendererRegistrationCallback.EVENT.register((entityType, renderer, helper) =>
        {
            if (renderer is PlayerRenderer)
                helper.register(new WornPackLayer(renderer));
        });
    }

    internal static void OpenFromInventory(int pad, int slot)
    {
        s_requested[pad] = slot;
    }

    private void Tick(Minecraft client)
    {
        bool pressed = false;
        while (_open.wasPressed())
            pressed = true;
        if (client.Level == null)
            return;
        if (pressed && client.Player != null && !ConsoleUIController.Instance.GetMenuDisplayed(client.Player.UserIndex))
            Send(client.Player, BackpackOpening.FirstPack);
        for (int pad = 0; pad < s_requested.Length; pad++)
        {
            int slot = s_requested[pad];
            s_requested[pad] = None;
            if (slot == None || client.LocalPlayers[pad] == null)
                continue;
            ConsoleUIController.Instance.CloseUIScenes(pad, false);
            Send(client.LocalPlayers[pad], slot);
        }
    }

    private static void Send(LocalPlayer player, int slot)
    {
        PacketByteBuf buffer = PacketByteBufs.create();
        buffer.writeByte(slot);
        player.PacketListener.Send(ClientPlayNetworking.createC2SPacket(BackpackOpening.Channel, buffer));
    }

    private static void OfferOpen(ButtonPrompts prompts)
    {
        bool sneaking = prompts.getPlayer().IsSneaking();
        if (prompts.getTargetBlock()?.GetBlock() is BackpackBlock && !sneaking)
            prompts.setUse("gui.arcbackpacks.prompt.open");
        else if (prompts.getHeldItem().GetItem() is BackpackItem)
            prompts.setUse(sneaking && prompts.getTargetBlock() != null
                ? "gui.arcbackpacks.prompt.place"
                : "gui.arcbackpacks.prompt.open");
    }
}
