namespace ArcBackpacks.Upgrades;

public sealed class UpgradeOption
{
    public UpgradeOption(string tag, params UpgradeChoice[] choices)
    {
        Tag = tag;
        Choices = choices;
    }

    public string Tag { get; }
    public UpgradeChoice[] Choices { get; }

    internal UpgradeChoice ChoiceOf(int value)
    {
        for (int i = 0; i < Choices.Length; i++)
        {
            if (Choices[i].Value == value)
                return Choices[i];
        }

        return Choices[0];
    }

    internal UpgradeChoice After(UpgradeChoice choice)
    {
        for (int i = 0; i < Choices.Length - 1; i++)
        {
            if (Choices[i] == choice)
                return Choices[i + 1];
        }

        return Choices[0];
    }
}
