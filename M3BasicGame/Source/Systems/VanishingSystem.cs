using System;
using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Systems;

/// <summary>Сжимает исчезающие элементы и уничтожает их, когда анимация закончилась.</summary>
public sealed class VanishingSystem : IUpdateSystem
{
    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Vanishing, Transform>())
        {
            ref var vanishing = ref world.Get<Vanishing>(entity);
            vanishing.Elapsed = Math.Min(vanishing.Elapsed + frame.Seconds, vanishing.Duration);

            var progress = vanishing.Elapsed / vanishing.Duration;
            world.Get<Transform>(entity).Scale = 1 - progress * progress;

            if (vanishing.Elapsed >= vanishing.Duration)
                world.Destroy(entity);
        }
    }
}
