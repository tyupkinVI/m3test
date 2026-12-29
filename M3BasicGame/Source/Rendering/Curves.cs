using System;

namespace M3BasicGame.Rendering;

/// <summary>Кривые для эффектов: на входе доля времени от 0 до 1.</summary>
public static class Curves
{
    /// <summary>Быстрое начало и плавное торможение.</summary>
    public static float EaseOut(float progress) => 1 - MathF.Pow(1 - progress, 3);
}
