using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Срабатывание бонуса Bomb: на месте исчезающего бонуса начинается отсчёт до взрыва.</summary>
public sealed class BombBonusSystem : IUpdateSystem
{
    private readonly float _explosionDelay;

    public BombBonusSystem(BombBonusSettings settings) => _explosionDelay = settings.ExplosionDelay;

    public void Update(World world, in Frame frame)
    {
        // Причина исчезновения не важна: ряд, Разрушитель или другой взрыв.
        foreach (var entity in world.Query<Vanishing, BombBonus>())
        {
            if (world.Has<Activated>(entity))
                continue;

            world.Set(entity, new Activated());
            var cell = world.Get<GridPosition>(entity).Cell;
            world.Set(world.Create(), new Explosion(cell, _explosionDelay, world.Get<Piece>(entity).Kind));
        }
    }
}
