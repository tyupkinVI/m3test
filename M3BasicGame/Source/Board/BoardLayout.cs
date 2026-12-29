using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Components;
using M3BasicGame.Settings;

namespace M3BasicGame.Board;

/// <summary>Расположение поля на экране: по центру области под строкой очков.</summary>
public sealed class BoardLayout
{
    public BoardLayout(Point screenSize, int hudHeight, BoardSettings settings)
    {
        var boardSize = settings.PixelSize;
        CellSize = settings.CellSize;
        Bounds = new Rectangle(
            (screenSize.X - boardSize) / 2,
            hudHeight + (screenSize.Y - hudHeight - boardSize) / 2,
            boardSize,
            boardSize);
    }

    public int CellSize { get; }

    public Rectangle Bounds { get; }

    /// <summary>Клетка под точкой экрана или null, если точка вне поля.</summary>
    public Cell? CellAt(Point point) =>
        Bounds.Contains(point)
            ? new Cell((point.X - Bounds.X) / CellSize, (point.Y - Bounds.Y) / CellSize)
            : null;

    public Rectangle GetCellBounds(Cell cell) =>
        new(Bounds.X + cell.Column * CellSize, Bounds.Y + cell.Row * CellSize, CellSize, CellSize);

    /// <summary>Точка экрана, где находится центр элемента с такой позицией.</summary>
    /// <param name="position">Позиция в клетках, как в <see cref="Transform"/>.</param>
    public Vector2 ToScreen(Vector2 position) =>
        Bounds.Location.ToVector2() + (position + new Vector2(0.5f)) * CellSize;

    /// <summary>Рисует картинку на поле.</summary>
    /// <param name="size">Размер картинки относительно клетки.</param>
    public void DrawInCell(SpriteBatch spriteBatch, Texture2D texture, Transform transform, float size) =>
        DrawInCell(spriteBatch, texture, transform, size, Color.White);

    /// <inheritdoc cref="DrawInCell(SpriteBatch, Texture2D, Transform, float)"/>
    /// <param name="color">Оттенок картинки.</param>
    public void DrawInCell(SpriteBatch spriteBatch, Texture2D texture, Transform transform, float size, Color color)
    {
        var scale = transform.Scale * size * CellSize / texture.Width;
        spriteBatch.Draw(texture, ToScreen(transform.Position), null, color, transform.Rotation,
            texture.Bounds.Size.ToVector2() / 2, scale, SpriteEffects.None, 0);
    }
}
