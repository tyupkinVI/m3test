using System;
using Microsoft.Xna.Framework;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Сработавшая бомба не просто исчезает: раздувается и дрожит, а затем сжимается в точку.</summary>
public sealed class BombChargeSystem : IUpdateSystem
{
    /// <summary>Какую часть времени исчезновения бомба раздувается.</summary>
    private const float SwellPart = 0.45f;

    private const float TrembleSpeed = 150;
    private const float SwingSpeed = 110;
    private const float SwingAngle = 0.07f;

    private readonly ExplosionEffectSettings _settings;

    public BombChargeSystem(ExplosionEffectSettings settings) => _settings = settings;

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<BombBonus, Vanishing>())
        {
            var vanishing = world.Get<Vanishing>(entity);
            var tremble = MathF.Sin(vanishing.Elapsed * TrembleSpeed) * _settings.TrembleDistance;

            ref var transform = ref world.Get<Transform>(entity);
            transform.Position = world.Get<GridPosition>(entity).Cell.ToVector2() + new Vector2(tremble, 0);
            transform.Rotation = MathF.Sin(vanishing.Elapsed * SwingSpeed) * SwingAngle;
            transform.Scale = GetScale(vanishing.Elapsed / vanishing.Duration);
        }
    }

    private float GetScale(float progress)
    {
        if (progress < SwellPart)
            return 1 + _settings.SwellAmount * MathF.Sin(progress / SwellPart * MathHelper.PiOver2);

        var shrink = (progress - SwellPart) / (1 - SwellPart);
        return (1 + _settings.SwellAmount) * (1 - shrink * shrink);
    }
}
