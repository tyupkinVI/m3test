using System;
using Microsoft.Xna.Framework;
using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Systems;

/// <summary>Передвигает сущности с компонентом <see cref="Movement"/> и запоминает, какие двигались последними.</summary>
public sealed class MovementSystem : IUpdateSystem
{
    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Movement, Transform>())
        {
            ref var movement = ref world.Get<Movement>(entity);
            movement.Elapsed = Math.Min(movement.Elapsed + frame.Seconds, movement.Duration);

            var progress = Ease(movement, movement.Elapsed / movement.Duration);
            world.Get<Transform>(entity).Position = Vector2.Lerp(movement.From, movement.To, progress);

            if (movement.Elapsed >= movement.Duration)
            {
                world.Remove<Movement>(entity);
                world.Set(entity, new LastMove(NextMoveNumber(world)));
            }
        }
    }

    private static long NextMoveNumber(World world)
    {
        foreach (var entity in world.Query<MoveCounter>())
            return ++world.Get<MoveCounter>(entity).Count;

        throw new InvalidOperationException("В мире нет счётчика движений.");
    }

    private static float Ease(in Movement movement, float progress) => movement.Easing switch
    {
        Easing.Linear => progress,
        Easing.Accelerate => progress * progress,
        Easing.Smooth => progress * progress * (3 - 2 * progress),
        Easing.Launch => EaseLaunch(progress, movement.AccelerationPart),
        _ => throw new ArgumentOutOfRangeException(nameof(movement), movement.Easing, null)
    };

    private static float EaseLaunch(float progress, float accelerationPart) =>
        progress < accelerationPart
            ? progress * progress / (accelerationPart * (2 - accelerationPart))
            : (2 * progress - accelerationPart) / (2 - accelerationPart);
}
