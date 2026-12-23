using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;

namespace ArcBackpacks;

internal sealed class BackpackSlot : Slot
{
    internal BackpackSlot(StoredContainer container, int index) : base(container, index, 0, 0)
    {
    }

    public override bool MayPlace(ItemInstance item) => Container.CanPlaceItem(ContainerSlot, item);
}
