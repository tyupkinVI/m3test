using Microsoft.Xna.Framework;

namespace M3BasicGame.Rendering;

/// <summary>Цвет света: он прибавляется к тому, что уже нарисовано, а не закрывает его.</summary>
public static class GlowColor
{
    // При обычном смешивании (premultiplied alpha) нулевая альфа как раз даёт сложение цветов.
    public static Color Create(Color color, float opacity) =>
        new Color(color.R, color.G, color.B, (byte)0) * MathHelper.Clamp(opacity, 0, 1);
}
