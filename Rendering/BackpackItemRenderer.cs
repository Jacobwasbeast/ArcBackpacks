using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcBackpacks.Blocks;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcBackpacks.Rendering;

internal static class BackpackItemRenderer
{
    private const float Centre = 0.5f;
    private const float BlockIconScale = 0.55f;
    private const float BlockIconPitch = 30.0f;
    private const float BlockIconYaw = 225.0f;
    private const float BlockHandYaw = 45.0f;
    private const float BlockLeftHandYaw = -225.0f;
    private const float IconScale = 0.9f;
    private const float IconPitch = 14.0f;
    private const float IconYaw = 204.0f;
    private const float HeldLift = 0.35f;
    private const float HeldPitch = 12.0f;
    private const float HeldYaw = 205.0f;
    private const float HeldScale = 0.75f;
    private const float CarriedOut = 0.08f;
    private const float CarriedDrop = 0.52f;
    private const float CarriedYaw = 90.0f;
    private const float CarriedScale = 1.5f;
    private const float FramedScale = 1.7f;

    internal static void Register(BackpackItem item)
    {
        string name = Item.ItemRegistry.GetKey(item).Path;
        ItemModelRegistry.RegisterModel(item, new Identifier("arcbackpacks:item/" + name));
        PackModels.Register(item, name);
        BuiltinItemRendererRegistry.Register(item, Render);
    }

    private static void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view,
        float alpha, bool leftHand)
    {
        GlStateManager.Translatef(Centre, Centre, Centre);
        switch (view)
        {
            case TransformType.GUI:
                PlaceIcon();
                break;
            case TransformType.FirstPersonRightHand:
                PlaceHeld(BlockHandYaw, 1.0f);
                break;
            case TransformType.FirstPersonLeftHand:
                PlaceHeld(BlockLeftHandYaw, -1.0f);
                break;
            case TransformType.ThirdPersonRightHand:
                PlaceCarried(1.0f);
                break;
            case TransformType.ThirdPersonLeftHand:
                PlaceCarried(-1.0f);
                break;
            case TransformType.Fixed:
                Scale(FramedScale);
                break;
        }

        PackModels.Draw(stack, alpha);
    }

    private static void PlaceIcon()
    {
        Scale(IconScale / BlockIconScale);
        Turn(-BlockIconYaw);
        Tilt(IconPitch - BlockIconPitch);
        Turn(IconYaw);
    }

    private static void PlaceHeld(float blockYaw, float side)
    {
        Turn(-blockYaw);
        GlStateManager.Translatef(0.0f, HeldLift, 0.0f);
        Tilt(HeldPitch);
        Turn(HeldYaw * side);
        Scale(HeldScale);
    }

    private static void PlaceCarried(float side)
    {
        Turn(-BlockHandYaw * side);
        GlStateManager.Translatef(CarriedOut * side, -CarriedDrop, 0.0f);
        Turn(-CarriedYaw * side);
        Scale(CarriedScale);
    }

    private static void Turn(float degrees) => GlStateManager.Rotatef(degrees, 0.0f, 1.0f, 0.0f);

    private static void Tilt(float degrees) => GlStateManager.Rotatef(degrees, 1.0f, 0.0f, 0.0f);

    private static void Scale(float size) => GlStateManager.Scalef(size, size, size);
}
