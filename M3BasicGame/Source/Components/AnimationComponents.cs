using Microsoft.Xna.Framework;

namespace M3BasicGame.Components;

public enum Easing
{
    /// <summary>Постоянная скорость.</summary>
    Linear,

    /// <summary>Разгон с постоянным ускорением.</summary>
    Accelerate,

    /// <summary>Плавное начало и плавное завершение.</summary>
    Smooth,

    /// <summary>Разгон, а затем постоянная скорость. Доля разгона — в <see cref="Movement.AccelerationPart"/>.</summary>
    Launch
}

/// <summary>Сущность движется. По завершении компонент снимается.</summary>
public record struct Movement(Vector2 From, Vector2 To, float Duration, Easing Easing)
{
    public float Elapsed;

    /// <summary>Какую часть времени занимает разгон при <see cref="Components.Easing.Launch"/>: от 0 до 1.</summary>
    public float AccelerationPart;
}

/// <summary>Элемент исчезает. По завершении сущность уничтожается.</summary>
public record struct Vanishing
{
    public float Elapsed;

    /// <summary>Пройденная часть анимации, от 0 до 1.</summary>
    public float Progress;
}

/// <summary>Сущность уничтожается через Duration секунд.</summary>
public record struct Lifetime(float Duration)
{
    public float Elapsed;
}

/// <summary>Исчезающий элемент раскололся: вместо него рисуются осколки (<see cref="Shatter"/>).</summary>
public record struct Shattered;

/// <summary>Осколки элемента. Живут дольше него и на ход игры не влияют.</summary>
/// <param name="Kind">Разновидность элемента.</param>
public record struct Shatter(Cell Cell, int Kind);
