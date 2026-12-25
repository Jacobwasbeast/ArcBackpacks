using System;
using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcBackpacks.Blocks;

internal sealed class BackpackDyeRecipe : SpecialCraftingRecipe
{
    public override bool Matches(CraftingContainer grid, Level level)
    {
        int packs = 0;
        int dyes = 0;
        for (uint slot = 0; slot < grid.GetContainerSize(); slot++)
        {
            ItemInstance item = grid.GetItem(slot);
            if (item.IsEmpty())
                continue;
            if (item.GetItem() is BackpackItem)
                packs++;
            else if (DyeItem.IsDye(item.GetItem()))
                dyes++;
            else
                return false;
        }

        return packs == 1 && dyes > 0;
    }

    public override ItemInstance Assemble(CraftingContainer grid)
    {
        ItemInstance pack = ItemInstance.Empty;
        float red = 0.0f;
        float green = 0.0f;
        float blue = 0.0f;
        float bright = 0.0f;
        int colours = 0;
        for (uint slot = 0; slot < grid.GetContainerSize(); slot++)
        {
            ItemInstance item = grid.GetItem(slot);
            if (item.IsEmpty())
                continue;
            if (item.GetItem() is BackpackItem)
            {
                pack = item.Copy();
                pack.SetCount(1);
                if (!BackpackItem.IsDyed(item))
                    continue;
                int colour = BackpackItem.ColourOf(item);
                Add((colour >> 16 & 255) / 255.0f, (colour >> 8 & 255) / 255.0f, (colour & 255) / 255.0f);
            }
            else
            {
                float[] dye = DyeItem.GetColor(item.GetItem()).TextureDiffuseColors;
                Add(dye[0], dye[1], dye[2]);
            }
        }

        if (pack.IsEmpty() || colours == 0)
            return ItemInstance.Empty;
        float scale = 255.0f * bright / (colours * Math.Max(red, Math.Max(green, blue)));
        BackpackItem.SetColour(pack, (int)(red * scale) << 16 | (int)(green * scale) << 8 | (int)(blue * scale));
        return pack;

        void Add(float r, float g, float b)
        {
            red += r;
            green += g;
            blue += b;
            bright += Math.Max(r, Math.Max(g, b));
            colours++;
        }
    }
}
