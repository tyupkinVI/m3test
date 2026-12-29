using System;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Сжимает исчезающие элементы и уничтожает их, когда анимация закончилась.</summary>
public sealed class VanishingSystem : IUpdateSystem
{
    private readonly float _duration;

    public VanishingSystem(AnimationSettings settings) => _duration = settings.VanishDuration;

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Vanishing, Transform>())
        {
            ref var vanishing = ref world.Get<Vanishing>(entity);
            vanishing.Elapsed = Math.Min(vanishing.Elapsed + frame.Seconds, _duration);
            vanishing.Progress = vanishing.Elapsed / _duration;
            world.Get<Transform>(entity).Scale = 1 - vanishing.Progress * vanishing.Progress;

            if (vanishing.Elapsed >= _duration)
                world.Destroy(entity);
        }
    }
}
