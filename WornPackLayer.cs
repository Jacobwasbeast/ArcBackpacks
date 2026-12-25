using ArcCurios;
using ConsolesForever.Client;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcBackpacks;

internal sealed class WornPackLayer : RenderLayer
{
    private const float Pixel = 0.0625f;
    private const float Size = 0.75f;
    private const float Drop = 4.5f * Pixel;
    private const float Depth = 5.0f * Pixel;
    private const float ArmourDepth = Pixel;
    private readonly LivingEntityRenderer _renderer;

    internal WornPackLayer(LivingEntityRenderer renderer)
    {
        _renderer = renderer;
    }

    public override void Render(LivingEntity entity, float limbSwing, float limbSwingAmount, float partialTicks,
        float ageInTicks, float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (entity is not Player player || player.IsInvisible() || player.IsSpectator())
            return;
        ItemInstance pack = Backpacks.WornBy(player);
        if (pack.GetItem() is not BackpackItem item || !Curios.Of(player).IsShown(CurioSlots.Back))
            return;
        bool armoured = !player.GetItemSlot(EquipmentSlot.Chest).IsEmpty();
        GlStateManager.PushMatrix();
        if (player.IsSneaking() && player.GetFallFlyingTicks() <= 4)
            GlStateManager.Translatef(0.0f, 0.2f, 0.0f);
        ((HumanoidModel)_renderer.GetModel()).Body.TranslateTo(Pixel);
        GlStateManager.Translatef(0.0f, Drop, armoured ? Depth + ArmourDepth : Depth);
        GlStateManager.Scalef(-Size, -Size, Size);
        GlStateManager.Rotatef(180.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        _renderer.BindTexture(Textures.BlocksLocation);
        Minecraft.GetInstance().BlockRenderer.RenderSingleBlock(item.Block.DefaultBlockState, 1.0f, 1.0f, true);
        GlStateManager.PopMatrix();
    }

    public override bool ColorsOnDamage() => true;
}
