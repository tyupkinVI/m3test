using System;

namespace M3BasicGame.Rendering;

/// <summary>
/// Случайные числа для эффектов, одинаковые во всех кадрах: благодаря этому искры и осколки
/// не нужно хранить, их положение вычисляется по времени.
/// </summary>
public static class StableRandom
{
    /// <summary>Число от 0 до 1.</summary>
    /// <param name="seed">Номер эффекта.</param>
    /// <param name="index">Номер частицы в эффекте.</param>
    /// <param name="parameter">Номер случайной величины у частицы.</param>
    public static float Get(int seed, int index, int parameter)
    {
        var value = Math.Sin(seed * 12.9898 + index * 78.233 + parameter * 37.719) * 43758.5453;
        return (float)(value - Math.Floor(value));
    }
}
