using Microsoft.Xna.Framework;

namespace M3BasicGame.Rendering;

public static class GlowColor
{
    public static Color Create(Color color, float opacity) =>
        new Color(color.R, color.G, color.B, (byte)0) * MathHelper.Clamp(opacity, 0, 1);
}
