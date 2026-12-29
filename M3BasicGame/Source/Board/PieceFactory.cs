using System;
using Microsoft.Xna.Framework;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Board;

/// <summary>Создаёт сущности элементов и бонусов.</summary>
public sealed class PieceFactory
{
    private readonly BoardSettings _settings;
    private readonly Random _random;

    public PieceFactory(BoardSettings settings, Random random)
    {
        _settings = settings;
        _random = random;
    }

    /// <summary>Заполняет пустое поле так, чтобы на нём не было готовых рядов.</summary>
    public void FillBoard(World world)
    {
        var kinds = new int[_settings.Size, _settings.Size];

        foreach (var cell in BoardGrid.AllCells(_settings.Size))
        {
            do
                kinds[cell.Column, cell.Row] = NextKind();
            while (EndsMatch(kinds, cell, columnStep: 1, rowStep: 0)
                   || EndsMatch(kinds, cell, columnStep: 0, rowStep: 1));

            Create(world, cell, cell.ToVector2(), kinds[cell.Column, cell.Row]);
        }
    }

    /// <summary>Создаёт элемент, который принадлежит клетке, но виден в указанной позиции.</summary>
    public Entity CreateRandom(World world, Cell cell, Vector2 position) =>
        Create(world, cell, position, NextKind());

    /// <summary>Создаёт бонус Line того же вида, что и элементы ряда.</summary>
    public Entity CreateLineBonus(World world, Cell cell, int kind, bool isHorizontal)
    {
        var entity = Create(world, cell, cell.ToVector2(), kind);
        world.Set(entity, new LineBonus(isHorizontal));
        return entity;
    }

    /// <summary>Создаёт бонус Bomb того же вида, что и элементы ряда.</summary>
    public Entity CreateBombBonus(World world, Cell cell, int kind)
    {
        var entity = Create(world, cell, cell.ToVector2(), kind);
        world.Set(entity, new BombBonus());
        return entity;
    }

    private static Entity Create(World world, Cell cell, Vector2 position, int kind)
    {
        var entity = world.Create();
        world.Set(entity, new Piece(kind));
        world.Set(entity, new GridPosition(cell));
        world.Set(entity, new Transform(position));
        return entity;
    }

    // При заполнении по порядку AllCells достаточно проверить соседей слева и сверху.
    private bool EndsMatch(int[,] kinds, Cell cell, int columnStep, int rowStep)
    {
        for (var offset = 1; offset < _settings.MinMatchLength; offset++)
        {
            var column = cell.Column - columnStep * offset;
            var row = cell.Row - rowStep * offset;
            if (column < 0 || row < 0 || kinds[column, row] != kinds[cell.Column, cell.Row])
                return false;
        }

        return true;
    }

    private int NextKind() => _random.Next(_settings.KindCount);
}
