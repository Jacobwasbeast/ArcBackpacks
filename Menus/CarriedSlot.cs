using ConsolesForever.Entities.Players;
using ConsolesForever.Menus.Slots;

namespace ArcBackpacks.Menus;

internal sealed class CarriedSlot : Slot
{
    private readonly BackpackMenu _menu;

    internal CarriedSlot(BackpackMenu menu, Inventory inventory, int index) : base(inventory, index, 0, 0)
    {
        _menu = menu;
    }

    public override bool MayPickup(Player player) => !_menu.IsOpenPack(GetItem());
}
