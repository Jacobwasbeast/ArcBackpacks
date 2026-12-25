using Arc;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Hints;
using Arc.Api.Client.KeyBindings;
using Arc.Api.Client.Rendering;
using Arc.Api.Client.Screen;
using ArcBackpacks.Blocks;
using ArcBackpacks.Hints;
using ArcBackpacks.Menus;
using ArcBackpacks.Music;
using ArcBackpacks.Rendering;
using ArcBackpacks.Screens;
using ArcBackpacks.Screens.Stations;
using ArcBackpacks.Stations;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Menus;
using ConsolesForever.Network;
using ConsolesForever.Platform.Pc;

namespace ArcBackpacks;

public sealed class BackpacksClient : IClientModInitializer
{
    private readonly PackNavigation _navigation = new();
    private readonly PackHints _hints = new(GameNetworkManager.MaxLocalPlayers);
    private KeyBinding _open;

    public void OnInitializeClient()
    {
        ScreenRegistry.Register(Backpacks.MenuType,
            (handler, inventory, title) => new BackpackScreen(handler, inventory, title, _navigation));
        RegisterStationViews();
        _open = KeyBindingHelper.RegisterKeyBinding(new KeyBinding("key.arcbackpacks.open", Sdl3.SdlScancodeB,
            "category.arcbackpacks"));
        var open = new InventorySlotAction("gui.arcbackpacks.prompt.open", (screen, slot) =>
        {
            var inventory = (InventoryMenu)screen.Menu;
            _navigation.Open(screen.GetPad(), PackSource.At(slot.Container == inventory.Player.Inventory
                ? slot.ContainerSlot
                : Backpacks.WornSlot));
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
        new BackpackTabs(_navigation).Register();
        BackpackColours.Register();
        foreach (BackpackItem item in Backpacks.Packs)
            BackpackItemRenderer.Register(item);
        PackMusic.Register();
        PackHints.Describe();
        ClientTickEvents.EndClientTick.Register(Tick);
        ButtonPromptCallback.Event.Register(OfferOpen);
        LivingEntityFeatureRendererRegistrationCallback.Event.Register((entityType, renderer, helper) =>
        {
            if (renderer is PlayerRenderer)
                helper.Register(new WornPackLayer(renderer));
        });
    }

    private static void RegisterStationViews()
    {
        StationViews.Register(CraftingStation.Kind, () => new CraftingView());
        StationViews.Register(StonecutterStation.Kind, () => new StonecutterView());
        StationViews.Register(JukeboxStation.Kind, () => new JukeboxView());
        StationViews.Register("smelting", () => new CookingView());
        StationViews.Register("smoking", () => new CookingView());
        StationViews.Register("blasting", () => new CookingView());
    }

    private void Tick(Minecraft client)
    {
        PackMusic.Follow(client);
        for (int pad = 0; pad < client.LocalPlayers.Length; pad++)
        {
            _navigation.Tick(client, pad);
            _hints.Follow(client, pad);
            bool pressed = false;
            while (_open.WasPressed(pad))
                pressed = true;
            LocalPlayer player = client.LocalPlayers[pad];
            if (pressed && client.Level != null && player != null &&
                !ConsoleUIController.Instance.GetMenuDisplayed(pad))
                PackNavigation.Send(player, PackSource.FirstPack);
        }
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
