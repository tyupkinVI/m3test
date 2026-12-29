using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Начисляет очки за каждый элемент, который начал исчезать, независимо от причины.</summary>
public sealed class ScoreSystem : IUpdateSystem
{
    private readonly int _pointsPerPiece;

    public ScoreSystem(RulesSettings settings) => _pointsPerPiece = settings.PointsPerPiece;

    public void Update(World world, in Frame frame)
    {
        var points = 0;
        foreach (var piece in world.Query<Vanishing, Piece>())
        {
            if (world.Has<Scored>(piece))
                continue;

            world.Set(piece, new Scored());
            points += _pointsPerPiece;
        }

        foreach (var entity in world.Query<Score>())
            world.Get<Score>(entity).Points += points;
    }
}
