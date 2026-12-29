using System;

namespace M3BasicGame.Rendering;

public static class StableRandom
{
    public static float Get(int seed, int index, int parameter)
    {
        var value = Math.Sin(seed * 12.9898 + index * 78.233 + parameter * 37.719) * 43758.5453;
        return (float)(value - Math.Floor(value));
    }
}
