using Arc.Api.Configuration;
using ConsolesForever.Client.Tutorial;
using ConsolesForever.Client.Tutorial.Hints;
using ConsolesForever.Items;

namespace ArcBackpacks.Hints;

internal abstract class OnceHint : TutorialHint
{
    private const int DefaultTime = -1;
    private readonly string _name;
    private readonly ModSettings _settings;

    protected OnceHint(Tutorial tutorial, ModSettings settings, string name) : base(TutorialHintId.General, tutorial,
        null, HintType.None, true, false, DefaultTime)
    {
        _name = name;
        _settings = settings;
        Seen = settings.GetBoolean(Setting, false);
    }

    protected bool Seen { get; private set; }
    private string Setting => "seen_" + _name;

    protected uint Show(ItemInstance about)
    {
        var details = new PopupMessageDetails
        {
            IsItem = true,
            TitleId = "hint.arcbackpacks." + _name,
            ItemDescription = about.GetHoverName(),
            ItemDescriptionId = about.GetDescriptionId(-1),
            ItemInstance = about.Copy(),
            ItemId = Item.GetId(about.GetItem())
        };
        if (Tutorial.SetMessage(this, details) == 0)
            return 0;
        Seen = true;
        _settings.Set(Setting, true);
        _settings.Save();
        return 1;
    }
}
