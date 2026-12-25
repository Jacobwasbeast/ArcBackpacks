using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcBackpacks.Storage;

internal static class LargeStack
{
    private const string CountTag = "arcbackpacks:count";
    private const int Normal = 64;

    internal static bool Is(ItemInstance stack) => stack.GetCount() > Normal;

    internal static ItemInstance Pack(ItemInstance stack)
    {
        if (!Is(stack))
            return stack;
        ItemInstance packed = stack.Copy();
        if (packed.Tag == null)
            packed.SetTag(new CompoundTag());
        packed.Tag.PutInt(CountTag, stack.GetCount());
        packed.SetCount(1);
        return packed;
    }

    internal static ItemInstance Unpack(ItemInstance stack)
    {
        if (stack.IsEmpty() || stack.Tag?.Contains(CountTag) != true)
            return stack;
        ItemInstance unpacked = stack.Copy();
        unpacked.SetCount(unpacked.Tag.GetInt(CountTag));
        unpacked.Tag.Remove(CountTag);
        if (unpacked.Tag.IsEmpty())
            unpacked.SetTag(null);
        return unpacked;
    }
}
