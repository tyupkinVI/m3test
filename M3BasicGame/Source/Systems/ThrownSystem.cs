using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Rendering;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Отодвигает от центра взрыва и поворачивает элементы, которые он уничтожил.</summary>
public sealed class ThrownSystem : IUpdateSystem
{
    private readonly ExplosionEffectSettings _settings;

    public ThrownSystem(ExplosionEffectSettings settings) => _settings = settings;

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Thrown, Vanishing>())
        {
            var direction = world.Get<Thrown>(entity).Direction;
            var progress = world.Get<Vanishing>(entity).Progress;
            var distance = _settings.ThrowDistance * Curves.EaseOut(progress);

            ref var transform = ref world.Get<Transform>(entity);
            transform.Position = world.Get<GridPosition>(entity).Cell.ToVector2() + direction * distance;
            transform.Rotation = _settings.ThrowAngle * progress;
        }
    }
}
