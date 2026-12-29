using Microsoft.Xna.Framework;

namespace M3BasicGame.Components;

/// <summary>Элемент — бонус Line. Когда он исчезает, вылетают Разрушители.</summary>
/// <param name="IsHorizontal">Направление бонуса: горизонтальное или вертикальное.</param>
public record struct LineBonus(bool IsHorizontal);

/// <summary>Элемент — бонус Bomb. Когда он исчезает, начинается отсчёт до взрыва.</summary>
public record struct BombBonus;

/// <summary>Бонус уже сработал и доигрывает анимацию исчезновения.</summary>
public record struct Activated;

/// <summary>Взрыв, который произойдёт через Delay секунд после срабатывания бонуса.</summary>
/// <param name="Kind">Разновидность бонуса: от неё зависит цвет взрыва.</param>
public record struct Explosion(Cell Center, float Delay, int Kind)
{
    public float Elapsed;
}

/// <summary>Видимая часть случившегося взрыва: вспышка, волна, искры. На ход игры не влияет.</summary>
public record struct Blast(Cell Center, int Kind);

/// <summary>Исчезающий элемент отброшен взрывом. Direction — направление от центра взрыва.</summary>
public record struct Thrown(Vector2 Direction);

/// <summary>Смещение всего поля на экране в пикселях: тряска от взрывов.</summary>
public record struct BoardShake(Vector2 Offset);

/// <summary>Разрушитель: летит от клетки Origin и уничтожает элементы, над которыми пролетает.</summary>
/// <param name="ColumnStep">Направление полёта по горизонтали: -1, 0 или 1.</param>
/// <param name="RowStep">Направление полёта по вертикали: -1, 0 или 1.</param>
/// <param name="Kind">Разновидность бонуса, из которого вылетел Разрушитель: от неё зависит цвет.</param>
public record struct Destroyer(Cell Origin, int ColumnStep, int RowStep, int Kind)
{
    /// <summary>Сколько клеток уже пройдено.</summary>
    public int PassedCells;

    /// <summary>Сколько частиц следа уже оставлено.</summary>
    public int TrailCount;
}

/// <summary>Частица следа Разрушителя: остаётся на месте и тает. На ход игры не влияет.</summary>
/// <param name="Kind">Разновидность бонуса: от неё зависит цвет.</param>
public record struct TrailParticle(int Kind);

/// <summary>Когда элемент двигался в последний раз: чем больше номер, тем позже.</summary>
public record struct LastMove(long Number);

/// <summary>Сколько всего движений завершилось: отсюда берутся номера для <see cref="LastMove"/>.</summary>
public record struct MoveCounter(long Count);
