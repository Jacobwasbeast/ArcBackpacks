using ArcBackpacks.Achievements;
using ArcBackpacks.Storage;
using ArcBackpacks.Upgrades;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;

namespace ArcBackpacks.Menus;

internal sealed class UpgradeSlot : Slot
{
    private readonly BackpackMenu _menu;
    private readonly BackpackStorage _pack;

    internal UpgradeSlot(BackpackMenu menu, BackpackStorage pack, int index) : base(pack.Upgrades, index, 0, 0)
    {
        _menu = menu;
        _pack = pack;
    }

    public override void Set(ItemInstance item)
    {
        base.Set(item);
        if (item.GetItem() is UpgradeItem upgrade)
            BackpackAchievements.Installed(_menu.Player, upgrade, _pack.Upgrades);
    }

    public override bool MayPlace(ItemInstance item) => _pack.Upgrades.CanPlaceItem(ContainerSlot, item);

    public override bool MayPickup(Player player) => CanLeave(null);

    internal ItemInstance Exchange(Inventory inventory)
    {
        ItemInstance installed = GetItem();
        ItemInstance before = installed.Copy();
        ItemInstance offered = inventory.Carried;
        if (offered.GetCount() != 1 || !MayPlace(offered) || !CanLeave((UpgradeItem)offered.GetItem()))
            return before;
        Set(offered);
        inventory.SetCarried(installed);
        return before;
    }

    private bool CanLeave(UpgradeItem replacement)
    {
        return _pack.Upgrades.UpgradeAt(ContainerSlot)?.CanLeave(_pack, replacement) != false;
    }
}
