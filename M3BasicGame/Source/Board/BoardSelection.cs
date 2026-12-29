using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Board;

public static class BoardSelection
{
    /// <summary>Снимает выделение и возвращает элемент к обычному виду.</summary>
    public static void Clear(World world)
    {
        foreach (var entity in world.Query<Selected, GridPosition>())
        {
            world.Remove<Selected>(entity);
            world.Set(entity, new Transform(world.Get<GridPosition>(entity).Cell.ToVector2()));
        }
    }
}
