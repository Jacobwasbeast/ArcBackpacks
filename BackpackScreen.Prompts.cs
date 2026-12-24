using System;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcBackpacks;

public sealed partial class BackpackScreen
{
    private const int PromptCount = 10;
    private const int AcceptPrompt = 0;
    private const int BackPrompt = 1;
    private const int TakeHalfPrompt = 2;
    private const int QuickMovePrompt = 3;
    private const int LeftTriggerPrompt = 4;
    private const int RightStickPrompt = 9;
    private const string KeepPrompt = null;
    private string[] _prompts = new string[PromptCount];
    private string[] _nextPrompts = new string[PromptCount];

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        bool fixedSlot = slotIsItem && handler.IsOpenPack(slotItem);
        if (_picking || fixedSlot || section == BackpackSections.Filter)
        {
            buttonA = _picking && section != SceneSection.None ? ToolTipItem.Select : ToolTipItem.None;
            buttonX = ToolTipItem.None;
            buttonY = ToolTipItem.None;
            if (_picking)
                buttonRT = ToolTipItem.None;
            return 0;
        }

        if (section > BackpackSections.Filter && section < BackpackSections.PageEnd)
        {
            buttonA = ToolTipItem.Select;
        }
        else if (section == BackpackSections.Upgrades && slotIsItem && !carriedIsItem &&
                 CurrentSlotY != handler.Selected)
        {
            buttonA = ToolTipItem.Select;
            buttonX = ToolTipItem.Take;
        }
        else if (slotIsItem && (section == BackpackSections.Inventory || section == BackpackSections.Hotbar) &&
                 !handler.CanQuickMove(slotItem))
        {
            buttonY = ToolTipItem.None;
        }

        return 0;
    }

    public override void UpdateMenuTooltips()
    {
        base.UpdateMenuTooltips();
        for (int prompt = 0; prompt < PromptCount; prompt++)
        {
            if (_prompts[prompt] == KeepPrompt)
                continue;
            ConsoleUIController.Instance.SetTooltipText((uint)PlayerId, (uint)prompt, _prompts[prompt]);
            ConsoleUIController.Instance.ShowTooltip((uint)PlayerId, (uint)prompt, true);
        }
    }

    private void RefreshPrompts()
    {
        Array.Clear(_nextPrompts);
        if (_picking)
            _nextPrompts[BackPrompt] = StringId.TooltipsBack;
        else if (handler.ShowsUpgrades)
            PromptUpgrades(_nextPrompts);
        else
            PromptContents(_nextPrompts);
        bool changed = false;
        for (int prompt = 0; prompt < PromptCount; prompt++)
            changed |= _prompts[prompt] != _nextPrompts[prompt];
        if (!changed)
            return;
        (_prompts, _nextPrompts) = (_nextPrompts, _prompts);
        UpdateMenuTooltips();
    }

    private void PromptContents(string[] prompts)
    {
        if (CurrentSection == BackpackSections.Sort)
            prompts[AcceptPrompt] = TextId("prompt.sort");
        else if (CurrentSection == BackpackSections.StoreMatching)
            prompts[AcceptPrompt] = TextId("prompt.store_matching");
        if (OnTouch || (!OnController && !HoveredItem().IsEmpty()))
            return;
        if (CurrentSection != BackpackSections.Sort)
            prompts[RightStickPrompt] = TextId("prompt.sort");
        if (HandEmpty && CurrentSection != BackpackSections.StoreMatching)
            prompts[LeftTriggerPrompt] = TextId("prompt.store_matching");
    }

    private ItemInstance HoveredItem()
    {
        if (!IsSectionSlotList(CurrentSection) || CurrentSlotX < 0 || CurrentSlotY < 0)
            return ItemInstance.Empty;
        return GetSlotItem(CurrentSection, CurrentSlotY * GetSectionColumns(CurrentSection) + CurrentSlotX);
    }

    private void PromptUpgrades(string[] prompts)
    {
        UpgradeSettings settings = handler.Settings;
        if (settings == null || !IsSectionSlotList(CurrentSection))
            return;
        ItemInstance hovered = HoveredItem();
        if (CurrentSection == BackpackSections.Filter)
        {
            if (!HandEmpty)
            {
                if (handler.CanFilter(playerInventory.Carried.GetItem()))
                    prompts[AcceptPrompt] = TextId("prompt.add_filter");
            }
            else if (!hovered.IsEmpty())
            {
                prompts[AcceptPrompt] = TextId(PicksSlots ? "prompt.choose_slot" : "prompt.remove");
                if (PicksSlots)
                    prompts[TakeHalfPrompt] = TextId("prompt.remove");
            }
        }
        else if (CurrentSection is BackpackSections.Inventory or BackpackSections.Hotbar && HandEmpty &&
                 !hovered.IsEmpty() && hovered.GetItem() is not UpgradeItem && settings.FirstFree() >= 0 &&
                 handler.CanFilter(hovered.GetItem()))
        {
            prompts[QuickMovePrompt] = TextId("prompt.add_filter");
        }
    }
}
