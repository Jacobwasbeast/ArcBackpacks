using Arc;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Slots;
using ConsolesForever.Util.Text;

namespace ArcBackpacks;

[Mixin(typeof(UINativeContainerScene))]
public static class InventoryScreenHooks
{
    private const int NoPack = -2;
    private const uint OpenPrompt = 2;
    private static readonly bool[] s_offered = new bool[4];

    [Inject(nameof(UINativeContainerScene.SlotClicked), At.Head)]
    public static void Open(UINativeContainerScene self, int slotId, int buttonNum, ClickType clickType,
        ref CallbackInfo ci)
    {
        if (self is not InventoryMenuScene || clickType != ClickType.Pickup || buttonNum != 1)
            return;
        int pack = PackIn(self, slotId);
        if (pack == NoPack)
            return;
        BackpacksClient.OpenFromInventory(self.GetPad(), pack);
        ci.Cancel();
    }

    [Inject(nameof(UINativeContainerScene.OnMouseTick), At.Return)]
    public static void Refresh(UINativeContainerScene self, ref CallbackInfo ci)
    {
        if (self is InventoryMenuScene && HoversPack(self) != s_offered[self.GetPad()])
            self.UpdateMenuTooltips();
    }

    [Inject(nameof(UINativeContainerScene.UpdateMenuTooltips), At.Tail)]
    public static void Offer(UINativeContainerScene self, ref CallbackInfo ci)
    {
        if (self is not InventoryMenuScene)
            return;
        bool offered = HoversPack(self);
        s_offered[self.GetPad()] = offered;
        if (!offered)
            return;
        ConsoleUIController.Instance.SetTooltipText((uint)self.GetPad(), OpenPrompt,
            L10N.KeyId("gui.arcbackpacks.prompt.open"));
        ConsoleUIController.Instance.ShowTooltip((uint)self.GetPad(), OpenPrompt, true);
    }

    private static bool HoversPack(UINativeContainerScene scene)
    {
        if (scene.CurrentSection == SceneSection.None || scene.CurrentSlotX < 0 || scene.CurrentSlotY < 0 ||
            !scene.IsSectionSlotList(scene.CurrentSection))
            return false;
        return PackIn(scene, scene.GetCurrentIndex(scene.CurrentSection)) != NoPack;
    }

    private static int PackIn(UINativeContainerScene scene, int slotId)
    {
        Player player = Minecraft.GetInstance().LocalPlayers[scene.GetPad()];
        if (player == null || slotId < 0 || slotId >= scene.Menu.Slots.Count || !player.Inventory.Carried.IsEmpty())
            return NoPack;
        Slot slot = scene.Menu.Slots[slotId];
        if (slot.GetItem().GetItem() is not BackpackItem)
            return NoPack;
        if (slot.Container == player.Inventory)
            return slot.ContainerSlot;
        return slot.GetItem() == Backpacks.WornBy(player) ? Backpacks.WornSlot : NoPack;
    }
}
