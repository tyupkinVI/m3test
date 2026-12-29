using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Systems;

/// <summary>Когда обмен завершился, проверяет, дал ли он ряд, и если нет — просит вернуть элементы обратно.</summary>
public sealed class SwapConfirmationSystem : IUpdateSystem
{
    public void Update(World world, in Frame frame)
    {
        // До обмена рядов на поле не было, поэтому любой ряд содержит один из двух элементов.
        var hasMatches = world.Any<MatchesFound>();
        if (!hasMatches && BoardActivity.IsAnimating(world))
            return;

        foreach (var entity in world.Query<UnconfirmedSwap>())
        {
            var swap = world.Get<UnconfirmedSwap>(entity);
            world.Destroy(entity);

            if (!hasMatches)
                world.Set(world.Create(), new SwapRequest(swap.First, swap.Second, IsRevert: true));
        }
    }
}
