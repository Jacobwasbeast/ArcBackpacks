using System;
using ArcBackpacks.Menus;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Sounds;

namespace ArcBackpacks.Screens;

internal sealed class HandPick
{
    private const int Nothing = -1;
    private const int Outside = -999;
    private const uint Outline = 0xFFFFFFFF;
    private static readonly SceneSection[] s_lists =
    {
        BackpackSections.Contents, BackpackSections.Inventory, BackpackSections.Hotbar
    };

    private readonly BackpackScreen _screen;

    internal HandPick(BackpackScreen screen)
    {
        _screen = screen;
    }

    internal int Slot { get; private set; } = Nothing;
    internal bool Half { get; private set; }
    internal bool IsEmpty => Slot == Nothing;
    private BackpackMenu Menu => _screen.Handler;

    internal ItemInstance Item
    {
        get
        {
            if (!_screen.HandEmpty)
                return _screen.Carried;
            return IsEmpty ? ItemInstance.Empty : Menu.GetSlot(Slot).GetItem();
        }
    }

    internal ItemInstance Part
    {
        get
        {
            ItemInstance item = Item;
            if (item.IsEmpty() || !Half || !_screen.HandEmpty)
                return item;
            ItemInstance part = item.Copy();
            part.SetCount((Math.Min(item.GetCount(), item.GetMaxStackSize()) + 1) / 2);
            return part;
        }
    }

    internal void Take(int slot)
    {
        Release();
        if (!Menu.GetSlot(slot).GetItem().IsEmpty())
            Slot = slot;
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIFocus);
    }

    internal void Release()
    {
        Slot = Nothing;
        Half = false;
    }

    internal void ReleaseIfGone()
    {
        if (!IsEmpty && Menu.GetSlot(Slot).GetItem().IsEmpty())
            Release();
    }

    internal void ToggleHalf() => Half = !Half;

    internal void MoveTo(int target)
    {
        if (_screen.HandEmpty && !CanTrade(target))
        {
            Take(target);
            return;
        }

        if (_screen.HandEmpty)
            _screen.ClickSlot(Slot, Half ? 1 : 0, ClickType.Pickup);
        _screen.ClickSlot(target, 0, ClickType.Pickup);
        if (!_screen.HandEmpty && !IsEmpty)
            _screen.ClickSlot(Slot, 0, ClickType.Pickup);
        Release();
    }

    internal void Drop()
    {
        if (_screen.HandEmpty && !Half)
        {
            _screen.ClickSlot(Slot, 1, ClickType.Throw);
            return;
        }

        if (_screen.HandEmpty)
            _screen.ClickSlot(Slot, 1, ClickType.Pickup);
        _screen.ClickSlot(Outside, 0, ClickType.Pickup);
    }

    internal void Draw(MenuPainter painter, bool contentsShown)
    {
        for (int i = 0; i < s_lists.Length && !IsEmpty; i++)
        {
            SectionLayout layout = _screen.FindSection(s_lists[i]);
            int slot = Slot - _screen.GetSectionStartOffset(s_lists[i]);
            if (layout == null || (!contentsShown && s_lists[i] == BackpackSections.Contents) || slot < 0 ||
                slot >= layout.Columns * layout.Rows)
                continue;
            float x = layout.X + slot % layout.Columns * layout.Pitch;
            float y = layout.Y + slot / layout.Columns * layout.Pitch;
            float end = layout.Pitch;
            painter.Rect(x - 1.0f, y - 1.0f, x + end + 1.0f, y + 1.0f, Outline);
            painter.Rect(x - 1.0f, y + end - 1.0f, x + end + 1.0f, y + end + 1.0f, Outline);
            painter.Rect(x - 1.0f, y, x + 1.0f, y + end, Outline);
            painter.Rect(x + end - 1.0f, y, x + end + 1.0f, y + end, Outline);
        }
    }

    private bool CanTrade(int target)
    {
        ItemInstance held = Menu.GetSlot(Slot).GetItem();
        ItemInstance there = Menu.GetSlot(target).GetItem();
        if (there.IsEmpty() || Menu.GetSlot(target) is Menus.FilterSlot)
            return true;
        return (!Half && held.GetCount() <= held.GetMaxStackSize()) ||
               (held.SameItem(there) && ItemInstance.TagMatches(held, there));
    }
}
