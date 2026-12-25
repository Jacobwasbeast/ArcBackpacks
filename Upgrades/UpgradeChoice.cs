namespace ArcBackpacks.Upgrades;

public sealed class UpgradeChoice
{
    public UpgradeChoice(int value, string key)
    {
        Value = value;
        Key = key;
    }

    public int Value { get; }
    public string Key { get; }
}
