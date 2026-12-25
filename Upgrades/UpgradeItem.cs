using System;
using System.Collections.Generic;
using ArcBackpacks.Stations;
using ArcBackpacks.Storage;
using ConsolesForever.Blocks.States;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcBackpacks.Upgrades;

public abstract class UpgradeItem : Item
{
    private const int TooltipLine = 38;

    protected UpgradeItem(string name)
    {
        Key = name;
    }

    public string Key { get; }
    public virtual string AboutKey => "gui.arcbackpacks." + Key + ".about";
    public virtual string Group => null;
    public virtual bool CanTurnOff => true;
    public virtual int FilterColumns => 0;
    public virtual int FilterRows => 0;
    public int FilterSize => FilterColumns * FilterRows;
    public virtual bool PicksSlots => false;
    public virtual UpgradeOption[] Options => UpgradeOptions.None;
    public virtual string StationName => null;
    public virtual int Interval => 0;
    public virtual int StackFactor => 1;
    public virtual bool HoldsPacks => false;
    public virtual bool KeepsWhenDropped => false;

    public virtual Station CreateStation() => null;

    public virtual bool CanLeave(BackpackStorage pack, UpgradeItem replacement) => true;

    public virtual void Tick(PackHost host, BackpackStorage pack, int slot)
    {
    }

    public virtual void Collect(PackHost host, UpgradeSettings settings, ItemInstance stack)
    {
    }

    public virtual bool Discards(PackHost host, UpgradeSettings settings, ItemInstance stack, bool collected) => false;

    public virtual void AttackBlock(PackHost host, UpgradeSettings settings, BlockState state)
    {
    }

    public virtual void AttackEntity(PackHost host, UpgradeSettings settings, Entity target)
    {
    }

    public virtual bool UseOnContainer(PackHost host, UpgradeSettings settings, IContainer container) => false;

    public virtual bool LetsThrough(UpgradeSettings settings, ItemInstance stack, IContainer contents, bool inwards)
    {
        return true;
    }

    public override void AppendHoverText(ItemInstance item, Player player, List<HtmlString> lines, bool advanced)
    {
        string about = L10N.GetString(AboutKey);
        while (about.Length > 0)
        {
            int end = about.Length <= TooltipLine ? about.Length : about.LastIndexOf(' ', TooltipLine);
            if (end <= 0)
                end = about.Length;
            lines.Add(new HtmlString(about.Substring(0, end), MinecraftColour.HTMLColor7, false, false, 0));
            about = about.Substring(Math.Min(end + 1, about.Length));
        }
    }
}
