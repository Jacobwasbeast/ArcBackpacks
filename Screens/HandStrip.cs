using System;
using System.Collections.Generic;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Items;

namespace ArcBackpacks.Screens;

internal sealed class HandStrip
{
    internal const float Row = 22.0f;
    internal const float Button = 25.0f;
    internal const float Space = 3.0f;
    private const float TextDrop = 7.0f;
    private const float ItemInset = 2.0f;
    private const int LabelRoom = 6;
    private const string AboutMark = "?";
    private readonly BackpackScreen _screen;
    private readonly Sheet _sheet;
    private readonly List<HandAction> _shown = new();
    private readonly float[] _left = new float[(int)HandAction.Count];
    private readonly float[] _right = new float[(int)HandAction.Count];
    private float _x;
    private float _y;
    private float _width;

    internal HandStrip(BackpackScreen screen, Sheet sheet)
    {
        _screen = screen;
        _sheet = sheet;
    }

    private float ButtonY => _y + Row + Space;

    internal void Layout(float x, float y, float width, List<HandAction> actions,
        Func<HandAction, string> label, bool about)
    {
        _x = x;
        _y = y;
        _width = width;
        _shown.Clear();
        int letters = 0;
        for (int i = 0; i < actions.Count; i++)
            letters += label(actions[i]).Length + LabelRoom;
        float room = width - Space * (actions.Count - 1);
        float left = x;
        for (int i = 0; i < actions.Count; i++)
        {
            float button = room * (label(actions[i]).Length + LabelRoom) / letters;
            Place(actions[i], left, button);
            left += button + Space;
        }

        if (about)
            Place(HandAction.About, x + width - Row, Row);
    }

    internal HandAction? Hit(float x, float y)
    {
        for (int i = 0; i < _shown.Count; i++)
        {
            HandAction action = _shown[i];
            if (x >= _left[(int)action] && x < _right[(int)action] && y >= Top(action) && y < Bottom(action))
                return action;
        }

        return null;
    }

    internal void Draw(MenuPainter painter, ItemInstance item, string hint, Func<HandAction, string> label)
    {
        if (item.IsEmpty())
        {
            _sheet.DrawLabel(painter, hint, _x + 1.0f, _y + TextDrop, _x + _width);
        }
        else
        {
            _sheet.DrawSlot(painter, _x, _y, Row, false);
            _sheet.DrawItem(painter, item, _x + ItemInset, _y + ItemInset, Row - ItemInset * 2.0f, 1.0f, true);
            _sheet.DrawLabel(painter, item.GetHoverName(), _x + Row + 5.0f, _y + TextDrop, _x + _width - Row - Space);
        }

        for (int i = 0; i < _shown.Count; i++)
        {
            HandAction action = _shown[i];
            _screen.Art.Button(painter, _left[(int)action], Top(action), _right[(int)action], Bottom(action), false,
                true, action == HandAction.About ? AboutMark : label(action), 1.0f);
        }
    }

    private void Place(HandAction action, float x, float width)
    {
        _shown.Add(action);
        _left[(int)action] = x;
        _right[(int)action] = x + width;
    }

    private float Top(HandAction action) => action == HandAction.About ? _y : ButtonY;

    private float Bottom(HandAction action) => action == HandAction.About ? _y + Row : ButtonY + Button;
}
