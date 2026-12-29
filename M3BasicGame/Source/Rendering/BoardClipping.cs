using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Rendering;

/// <summary>Рисование, обрезанное по границам поля и смещённое его тряской.</summary>
public static class BoardClipping
{
    private static readonly RasterizerState ClippingRasterizer = new() { ScissorTestEnable = true };

    public static void Begin(World world, SpriteBatch spriteBatch, BoardLayout layout)
    {
        var offset = Vector2.Zero;
        foreach (var entity in world.Query<BoardShake>())
            offset = world.Get<BoardShake>(entity).Offset;

        spriteBatch.End();
        spriteBatch.GraphicsDevice.ScissorRectangle = layout.Bounds;
        spriteBatch.Begin(
            rasterizerState: ClippingRasterizer,
            transformMatrix: Matrix.CreateTranslation(offset.X, offset.Y, 0));
    }

    public static void End(SpriteBatch spriteBatch)
    {
        spriteBatch.End();
        spriteBatch.Begin();
    }
}
