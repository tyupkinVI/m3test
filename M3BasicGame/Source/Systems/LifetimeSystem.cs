using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Systems;

/// <summary>Уничтожает сущности, время жизни которых вышло.</summary>
public sealed class LifetimeSystem : IUpdateSystem
{
    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<Lifetime>())
        {
            ref var lifetime = ref world.Get<Lifetime>(entity);
            lifetime.Elapsed += frame.Seconds;

            if (lifetime.Elapsed >= lifetime.Duration)
                world.Destroy(entity);
        }
    }
}
