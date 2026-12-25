using System;
using Arc.Api.Configuration;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Tutorial;
using ConsolesForever.Items;

namespace ArcBackpacks.Hints;

internal sealed class CarriedHint : OnceHint
{
    private const int Interval = 10;
    private readonly Func<LocalPlayer, ItemInstance> _find;
    private int _ticks;

    internal CarriedHint(Tutorial tutorial, ModSettings settings, string name, Func<LocalPlayer, ItemInstance> find) :
        base(tutorial, settings, name)
    {
        _find = find;
    }

    public override string Tick()
    {
        if (Seen || ++_ticks % Interval != 0 || ConsoleUIController.Instance.GetMenuDisplayed(Tutorial.PlayerId))
            return null;
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[Tutorial.PlayerId];
        ItemInstance found = player == null ? ItemInstance.Empty : _find(player);
        if (!found.IsEmpty())
            Show(found);
        return null;
    }
}
