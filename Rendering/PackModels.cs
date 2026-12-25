using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcBackpacks.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Items;

namespace ArcBackpacks.Rendering;

internal static class PackModels
{
    private const float Centre = 0.5f;
    private static readonly Dictionary<Item, Identifier> s_models = new();

    internal static void Register(BackpackItem item, string name)
    {
        var id = new Identifier("arcbackpacks:block/" + name);
        s_models.Add(item, id);
        ModelLoadingRegistry.Register(load => load.AddModel(id));
    }

    internal static void Draw(ItemInstance pack, float alpha)
    {
        GlStateManager.Translatef(-Centre, -Centre, -Centre);
        JavaModelTesselator.RenderItem(ModelLoadingRegistry.GetModel(s_models[pack.GetItem()]), pack,
            Minecraft.GetInstance().ItemColors, alpha);
    }
}
