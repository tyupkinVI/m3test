using Microsoft.Xna.Framework;

namespace M3BasicGame.Components;

public record struct LineBonus(bool IsHorizontal);

public record struct BombBonus;

public record struct Activated;

public record struct Explosion(Cell Center, float Delay, int Kind)
{
    public float Elapsed;
}

public record struct Blast(Cell Center, int Kind);

public record struct Thrown(Vector2 Direction);

public record struct BoardShake(Vector2 Offset);

public record struct Destroyer(Cell Origin, int ColumnStep, int RowStep, int Kind)
{
    public int PassedCells;

    public int TrailCount;
}

public record struct TrailParticle(int Kind);

public record struct LastMove(long Number);

public record struct MoveCounter(long Count);
