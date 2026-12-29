using System;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Покачивает выделенный элемент и меняет его размер.</summary>
public sealed class SelectionAnimationSystem : IUpdateSystem
{
    private readonly SelectionAnimationSettings _settings;

    public SelectionAnimationSystem(SelectionAnimationSettings settings) => _settings = settings;

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Selected, Transform>())
        {
            ref var selected = ref world.Get<Selected>(entity);
            selected.Elapsed += frame.Seconds;

            ref var transform = ref world.Get<Transform>(entity);
            transform.Rotation = _settings.SwingAngle * MathF.Sin(selected.Elapsed * _settings.SwingSpeed);
            transform.Scale = 1 + _settings.PulseAmount * MathF.Sin(selected.Elapsed * _settings.PulseSpeed);
        }
    }
}
