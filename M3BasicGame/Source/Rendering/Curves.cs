using System;

namespace M3BasicGame.Rendering;

public static class Curves
{
    public static float EaseOut(float progress) => 1 - MathF.Pow(1 - progress, 3);
}
