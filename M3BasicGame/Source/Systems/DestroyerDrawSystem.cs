using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Rendering;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Рисует Разрушителей поверх элементов, в цвет их бонуса.</summary>
public sealed class DestroyerDrawSystem : IDrawSystem
{
    private readonly GameAssets _assets;
    private readonly BoardLayout _layout;
    private readonly BoardSettings _board;
    private readonly LineBonusSettings _settings;

    public DestroyerDrawSystem(GameAssets assets, BoardLayout layout, BoardSettings board, LineBonusSettings settings)
    {
        _assets = assets;
        _layout = layout;
        _board = board;
        _settings = settings;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        BoardClipping.Begin(world, spriteBatch, _layout);

        foreach (var entity in world.Query<Destroyer, Transform>())
        {
            var destroyer = world.Get<Destroyer>(entity);
            var transform = world.Get<Transform>(entity);

            // На картинке Разрушитель летит вверх.
            transform.Rotation = MathF.Atan2(destroyer.RowStep, destroyer.ColumnStep) + MathHelper.PiOver2;
            _layout.DrawInCell(spriteBatch, _assets.Destroyer, transform, _settings.DestroyerScale,
                _board.Pieces[destroyer.Kind].Color);
        }

        BoardClipping.End(spriteBatch);
    }
}
