using Microsoft.Xna.Framework;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Оставляет за Разрушителями след и убирает растаявшие частицы.</summary>
public sealed class DestroyerTrailSystem : IUpdateSystem
{
    /// <summary>Расстояние между частицами в клетках: они перекрываются и сливаются в сплошную полосу.</summary>
    private const float Spacing = 0.1f;

    private readonly float _duration;

    public DestroyerTrailSystem(DestroyerAnimationSettings settings) => _duration = settings.TrailDuration;

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<TrailParticle>())
        {
            ref var particle = ref world.Get<TrailParticle>(entity);
            particle.Elapsed += frame.Seconds;
            if (particle.Elapsed >= _duration)
                world.Destroy(entity);
        }

        foreach (var entity in world.Query<Destroyer, Transform>())
            LeaveTrail(world, ref world.Get<Destroyer>(entity), world.Get<Transform>(entity).Position, frame.Seconds);
    }

    private static void LeaveTrail(World world, ref Destroyer destroyer, Vector2 position, float seconds)
    {
        var origin = destroyer.Origin.ToVector2();
        var direction = new Vector2(destroyer.ColumnStep, destroyer.RowStep);
        var count = (int)(Vector2.Distance(origin, position) / Spacing);
        var first = destroyer.TrailCount;

        for (; destroyer.TrailCount < count; destroyer.TrailCount++)
        {
            // Разрушитель прошёл эти точки в разные моменты кадра: без этого след был бы ступенчатым.
            var age = seconds * (count - 1 - destroyer.TrailCount) / (count - first);

            var particle = world.Create();
            world.Set(particle, new TrailParticle(destroyer.Kind) { Elapsed = age });
            world.Set(particle, new Transform(origin + direction * Spacing * (destroyer.TrailCount + 1)));
        }
    }
}
