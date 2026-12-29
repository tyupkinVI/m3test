using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Rendering;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Рисует целые элементы, а вместо бонусов — их картинки в цвет элемента, обрезая то, что ещё не влетело на поле.</summary>
public sealed class PieceDrawSystem : IDrawSystem
{
    private readonly GameAssets _assets;
    private readonly BoardLayout _layout;
    private readonly BoardSettings _board;
    private readonly BonusSettings _bonuses;

    public PieceDrawSystem(GameAssets assets, BoardLayout layout, BoardSettings board, BonusSettings bonuses)
    {
        _assets = assets;
        _layout = layout;
        _board = board;
        _bonuses = bonuses;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        BoardClipping.Begin(world, spriteBatch, _layout);

        var entities = world.Query<Piece, Transform>();

        // Новый бонус рисуется поверх исчезающего элемента, вместо которого он появился.
        foreach (var entity in entities.Where(entity => !IsBonus(world, entity) && !world.Has<Shattered>(entity)))
            _layout.DrawInCell(spriteBatch, _assets.Pieces[world.Get<Piece>(entity).Kind],
                world.Get<Transform>(entity), _board.PieceScale);

        foreach (var entity in entities.Where(entity => IsBonus(world, entity)))
            DrawBonus(world, spriteBatch, entity);

        BoardClipping.End(spriteBatch);
    }

    private static bool IsBonus(World world, Entity entity) =>
        world.Has<LineBonus>(entity) || world.Has<BombBonus>(entity);

    private void DrawBonus(World world, SpriteBatch spriteBatch, Entity entity)
    {
        var color = _board.Pieces[world.Get<Piece>(entity).Kind].Color;
        var transform = world.Get<Transform>(entity);

        if (world.Has<BombBonus>(entity))
        {
            _layout.DrawInCell(spriteBatch, _assets.BombBonus, transform, _bonuses.Bomb.Scale, color);
            return;
        }

        // На картинке бонус горизонтальный.
        if (!world.Get<LineBonus>(entity).IsHorizontal)
            transform.Rotation += MathHelper.PiOver2;

        _layout.DrawInCell(spriteBatch, _assets.LineBonus, transform, _bonuses.Line.Scale, color);
    }
}
