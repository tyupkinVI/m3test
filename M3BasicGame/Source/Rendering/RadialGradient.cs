using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace M3BasicGame.Rendering;

/// <summary>Создаёт белые круглые текстуры, прозрачность которых меняется от центра к краю.</summary>
public static class RadialGradient
{
    /// <param name="stops">Непрозрачность на расстоянии Radius от центра (1 — край), по возрастанию расстояния.</param>
    public static Texture2D Create(GraphicsDevice graphicsDevice, int size, params (float Radius, float Opacity)[] stops)
    {
        var pixels = new Color[size * size];
        var center = new Vector2((size - 1) / 2f);

        for (var i = 0; i < pixels.Length; i++)
        {
            var radius = Vector2.Distance(new Vector2(i % size, i / size), center) / (size / 2f);
            pixels[i] = Color.White * GetOpacity(stops, radius);
        }

        var texture = new Texture2D(graphicsDevice, size, size);
        texture.SetData(pixels);
        return texture;
    }

    private static float GetOpacity((float Radius, float Opacity)[] stops, float radius)
    {
        var next = Array.FindIndex(stops, stop => stop.Radius >= radius);
        if (next < 0)
            return stops[^1].Opacity;
        if (next == 0)
            return stops[0].Opacity;

        var (from, to) = (stops[next - 1], stops[next]);
        return MathHelper.Lerp(from.Opacity, to.Opacity, (radius - from.Radius) / (to.Radius - from.Radius));
    }
}
