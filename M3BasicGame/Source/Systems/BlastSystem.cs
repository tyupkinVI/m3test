using System;
using System.Linq;
using Microsoft.Xna.Framework;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Ведёт время видимой части взрывов и трясёт поле.</summary>
public sealed class BlastSystem : IUpdateSystem
{
    private const float HorizontalShakeSpeed = 95;
    private const float VerticalShakeSpeed = 78;
    private const float VerticalShakePart = 0.8f;

    private readonly ExplosionEffectSettings _settings;
    private readonly float _duration;

    public BlastSystem(ExplosionEffectSettings settings)
    {
        _settings = settings;
        _duration = new[]
        {
            settings.FlashDuration, settings.BallDuration, settings.WaveDuration,
            settings.LightDuration, settings.SparkDuration, settings.ShakeDuration
        }.Max();
    }

    public void Update(World world, in Frame frame)
    {
        var offset = Vector2.Zero;

        foreach (var entity in world.Query<Blast>())
        {
            ref var blast = ref world.Get<Blast>(entity);
            blast.Elapsed += frame.Seconds;
            offset += GetShake(blast.Elapsed);

            if (blast.Elapsed >= _duration)
                world.Destroy(entity);
        }

        foreach (var entity in world.Query<BoardShake>())
            world.Set(entity, new BoardShake(offset));
    }

    private Vector2 GetShake(float elapsed)
    {
        var fading = Math.Max(1 - elapsed / _settings.ShakeDuration, 0);
        return new Vector2(
                   MathF.Sin(elapsed * HorizontalShakeSpeed),
                   MathF.Cos(elapsed * VerticalShakeSpeed) * VerticalShakePart)
               * _settings.ShakeAmplitude * fading * fading;
    }
}
