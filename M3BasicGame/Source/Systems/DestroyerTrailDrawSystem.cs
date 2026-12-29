using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Rendering;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Рисует светящийся след Разрушителей: он сужается и тает.</summary>
public sealed class DestroyerTrailDrawSystem : IDrawSystem
{
    private readonly GameAssets _assets;
    private readonly BoardLayout _layout;
    private readonly BoardSettings _board;
    private readonly LineBonusSettings _bonus;
    private readonly DestroyerAnimationSettings _settings;

    public DestroyerTrailDrawSystem(
        GameAssets assets, BoardLayout layout, BoardSettings board,
        LineBonusSettings bonus, DestroyerAnimationSettings settings)
    {
        _assets = assets;
        _layout = layout;
        _board = board;
        _bonus = bonus;
        _settings = settings;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        BoardClipping.Begin(world, spriteBatch, _layout);

        foreach (var entity in world.Query<TrailParticle, Transform>())
        {
            var particle = world.Get<TrailParticle>(entity);
            var transform = world.Get<Transform>(entity);
            var fading = 1 - world.Get<Lifetime>(entity).Elapsed / _settings.TrailDuration;
            var opacity = _settings.TrailOpacity * fading * fading;
            var size = 0.75f * _bonus.DestroyerScale * (0.3f + 0.7f * fading);

            _layout.DrawInCell(spriteBatch, _assets.Glow, transform, size,
                GlowColor.Create(_board.Pieces[particle.Kind].Color, opacity));
            _layout.DrawInCell(spriteBatch, _assets.Glow, transform, size / 2,
                GlowColor.Create(Color.White, opacity * fading / 2));
        }

        BoardClipping.End(spriteBatch);
    }
}
