using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Rendering;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Рисует клетки поля и подсвечивает клетку выделенного элемента.</summary>
public sealed class CellDrawSystem : IDrawSystem
{
    private readonly GameAssets _assets;
    private readonly BoardLayout _layout;
    private readonly BoardSettings _settings;

    public CellDrawSystem(GameAssets assets, BoardLayout layout, BoardSettings settings)
    {
        _assets = assets;
        _layout = layout;
        _settings = settings;
    }

    public void Draw(World world, SpriteBatch spriteBatch)
    {
        BoardClipping.Begin(world, spriteBatch, _layout);

        foreach (var cell in BoardGrid.AllCells(_settings.Size))
            DrawCell(spriteBatch, cell, _settings.CellColor);

        foreach (var entity in world.Query<Selected, GridPosition>())
            DrawCell(spriteBatch, world.Get<GridPosition>(entity).Cell, _settings.SelectedCellColor);

        BoardClipping.End(spriteBatch);
    }

    private void DrawCell(SpriteBatch spriteBatch, Cell cell, Color color)
    {
        var bounds = _layout.GetCellBounds(cell);
        bounds.Inflate(-_settings.CellGap, -_settings.CellGap);
        spriteBatch.Draw(_assets.Pixel, bounds, color);
    }
}
