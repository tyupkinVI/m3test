using System;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Rendering;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Рисует отсвет взрыва на клетках, под элементами.</summary>
public sealed class BlastLightDrawSystem : IDrawSystem
{
    /// <summary>Размер отсвета относительно области взрыва.</summary>
    private const float Size = 1.4f;

    private readonly GameAssets _assets;
    private readonly BoardLayout _layout;
    private readonly BoardSettings _board;
    private readonly BombBonusSettings _settings;

    public BlastLightDrawSystem(GameAssets assets, BoardLayout layout, BoardSettings board, BombBonusSettings settings)
    {
        _assets = assets;
        _layout = layout;
        _board = board;
        _settings = settings;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        BoardClipping.Begin(world, spriteBatch, _layout);

        foreach (var entity in world.Query<Blast>())
        {
            var blast = world.Get<Blast>(entity);
            var fading = Math.Max(1 - world.Get<Lifetime>(entity).Elapsed / _settings.Effect.LightDuration, 0);
            var color = GlowColor.Create(
                _board.Pieces[blast.Kind].Color, _settings.Effect.LightOpacity * fading * fading);

            _layout.DrawInCell(spriteBatch, _assets.Glow, new Transform(blast.Center.ToVector2()),
                Size * (1 + 2 * _settings.ExplosionRadius), color);
        }

        BoardClipping.End(spriteBatch);
    }
}
