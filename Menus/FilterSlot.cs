using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcBackpacks.Menus;

internal sealed class FilterSlot : Slot
{
    private readonly BackpackMenu _menu;

    internal FilterSlot(BackpackMenu menu, IContainer container, int index) : base(container, index, 0, 0)
    {
        _menu = menu;
    }

    public override ItemInstance GetItem() => _menu.FilterItem(ContainerSlot);

    public override void Set(ItemInstance item)
    {
    }

    public override ItemInstance Remove(int count) => ItemInstance.Empty;

    public override bool MayPlace(ItemInstance item) => false;

    public override bool MayPickup(Player player) => false;
}
