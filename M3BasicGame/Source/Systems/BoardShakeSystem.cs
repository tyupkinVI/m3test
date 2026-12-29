using System;
using Microsoft.Xna.Framework;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Трясёт поле, пока видны взрывы.</summary>
public sealed class BoardShakeSystem : IUpdateSystem
{
    private const float HorizontalSpeed = 95;
    private const float VerticalSpeed = 78;
    private const float VerticalPart = 0.8f;

    private readonly ExplosionEffectSettings _settings;

    public BoardShakeSystem(ExplosionEffectSettings settings) => _settings = settings;

    public void Update(World world, in Frame frame)
    {
        var offset = Vector2.Zero;
        foreach (var entity in world.Query<Blast, Lifetime>())
            offset += GetShake(world.Get<Lifetime>(entity).Elapsed);

        foreach (var entity in world.Query<BoardShake>())
            world.Set(entity, new BoardShake(offset));
    }

    private Vector2 GetShake(float elapsed)
    {
        var fading = Math.Max(1 - elapsed / _settings.ShakeDuration, 0);
        return new Vector2(
                   MathF.Sin(elapsed * HorizontalSpeed),
                   MathF.Cos(elapsed * VerticalSpeed) * VerticalPart)
               * _settings.ShakeAmplitude * fading * fading;
    }
}
