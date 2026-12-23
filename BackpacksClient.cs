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

public sealed class BackpacksClient : IClientModInitializer
{
    private const int None = -3;
    private static readonly int[] s_requested = { None, None, None, None };
    private KeyBinding _open;

    public void OnInitializeClient()
    {
        ScreenRegistry.Register(Backpacks.MenuType,
            (handler, inventory, title) => new BackpackScreen(handler, inventory, title));
        _open = KeyBindingHelper.RegisterKeyBinding(new KeyBinding("key.arcbackpacks.open", Sdl3.SdlScancodeB,
            "category.arcbackpacks"));
        ClientTickEvents.EndClientTick.Register(Tick);
        ButtonPromptCallback.Event.Register(OfferOpen);
        LivingEntityFeatureRendererRegistrationCallback.Event.Register((entityType, renderer, helper) =>
        {
            if (renderer is PlayerRenderer)
                helper.Register(new WornPackLayer(renderer));
        });
    }

    internal static void OpenFromInventory(int pad, int slot)
    {
        s_requested[pad] = slot;
    }

    private void Tick(Minecraft client)
    {
        bool pressed = false;
        while (_open.WasPressed())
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
