using System;
using Microsoft.Xna.Framework;
using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Отсчитывает время до взрывов и уничтожает элементы вокруг.</summary>
public sealed class ExplosionSystem : IUpdateSystem
{
    private readonly int _boardSize;
    private readonly int _radius;
    private readonly float _vanishDuration;

    public ExplosionSystem(BoardSettings board, BombBonusSettings bomb, AnimationSettings animation)
    {
        _boardSize = board.Size;
        _radius = bomb.ExplosionRadius;
        _vanishDuration = animation.VanishDuration;
    }

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Explosion>())
        {
            ref var explosion = ref world.Get<Explosion>(entity);
            explosion.Elapsed += frame.Seconds;
            if (explosion.Elapsed < explosion.Delay)
                continue;

            DestroyPieces(world, explosion.Center);
            world.Set(world.Create(), new Blast(explosion.Center, explosion.Kind));
            world.Destroy(entity);
        }
    }

    private void DestroyPieces(World world, Cell center)
    {
        var grid = new BoardGrid(world, _boardSize);
        foreach (var cell in BoardGrid.AllCells(_boardSize))
        {
            var distance = Math.Max(Math.Abs(cell.Column - center.Column), Math.Abs(cell.Row - center.Row));
            if (distance > _radius || grid[cell] is not { } piece)
                continue;

            world.Set(piece, new Vanishing(_vanishDuration));

            // Задетая бомба остаётся на месте: у неё своя анимация перед взрывом.
            if (!world.Has<BombBonus>(piece))
                world.Set(piece, new Thrown((cell.ToVector2() - center.ToVector2()) / _radius));
        }
    }
}
