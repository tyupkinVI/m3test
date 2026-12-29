using Microsoft.Xna.Framework;

namespace M3BasicGame.Components;

public enum Easing
{
    Linear,

    Accelerate,

    Smooth,

    Launch
}

public record struct Movement(Vector2 From, Vector2 To, float Duration, Easing Easing)
{
    public float Elapsed;

    public float AccelerationPart;
}

public record struct Vanishing
{
    public float Elapsed;

    public float Progress;
}

public record struct Lifetime(float Duration)
{
    public float Elapsed;
}

public record struct Shattered;

public record struct Shatter(Cell Cell, int Kind);
