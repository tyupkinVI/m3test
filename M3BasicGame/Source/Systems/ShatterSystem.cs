using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Раскалывает обычные элементы, которые начали исчезать.</summary>
public sealed class ShatterSystem : IUpdateSystem
{
    private readonly float _duration;

    public ShatterSystem(ShatterAnimationSettings settings) =>
        _duration = settings.FlashDuration + settings.PartDuration;

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Vanishing, Piece>())
        {
            if (!IsPlain(world, entity) || world.Has<Shattered>(entity))
                continue;

            world.Set(entity, new Shattered());

            var shatter = world.Create();
            world.Set(shatter, new Shatter(world.Get<GridPosition>(entity).Cell, world.Get<Piece>(entity).Kind));
            world.Set(shatter, new Lifetime(_duration));
        }
    }

    /// <summary>Бонусы и элементы, отброшенные взрывом, исчезают по-своему.</summary>
    private static bool IsPlain(World world, Entity entity) =>
        !world.Has<LineBonus>(entity) && !world.Has<BombBonus>(entity) && !world.Has<Thrown>(entity);
}
