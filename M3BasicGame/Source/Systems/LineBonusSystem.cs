using System;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

public sealed class LineBonusSystem : IUpdateSystem
{
    private readonly int _boardSize;
    private readonly DestroyerAnimationSettings _settings;

    public LineBonusSystem(BoardSettings board, AnimationSettings animation)
    {
        _boardSize = board.Size;
        _settings = animation.Destroyer;
    }

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Vanishing, LineBonus>())
        {
            if (world.Has<Activated>(entity))
                continue;

            world.Set(entity, new Activated());
            var isHorizontal = world.Get<LineBonus>(entity).IsHorizontal;
            var origin = world.Get<GridPosition>(entity).Cell;
            var kind = world.Get<Piece>(entity).Kind;

            var (columnStep, rowStep) = isHorizontal ? (1, 0) : (0, 1);
            var position = isHorizontal ? origin.Column : origin.Row;
            Launch(world, new Destroyer(origin, -columnStep, -rowStep, kind), distance: position + 1);
            Launch(world, new Destroyer(origin, columnStep, rowStep, kind), distance: _boardSize - position);
        }
    }

    private void Launch(World world, Destroyer destroyer, int distance)
    {
        var origin = destroyer.Origin;
        var target = new Cell(
            origin.Column + destroyer.ColumnStep * distance, origin.Row + destroyer.RowStep * distance);

        var entity = world.Create();
        world.Set(entity, destroyer);
        world.Set(entity, new Transform(origin.ToVector2()));

        var (duration, accelerationPart) = GetFlightTime(distance);
        world.Set(entity, new Movement(origin.ToVector2(), target.ToVector2(), duration, Easing.Launch)
        {
            AccelerationPart = accelerationPart
        });
    }

    private (float Duration, float AccelerationPart) GetFlightTime(int distance)
    {
        var acceleration = _settings.AccelerationDuration;
        var cruise = distance * _settings.CellDuration - acceleration / 2;
        if (cruise >= 0)
            return (acceleration + cruise, acceleration / (acceleration + cruise));

        return (MathF.Sqrt(2 * distance * acceleration * _settings.CellDuration), 1);
    }
}
