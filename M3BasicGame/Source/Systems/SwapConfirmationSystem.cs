using M3BasicGame.Board;
using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Systems;

public sealed class SwapConfirmationSystem : IUpdateSystem
{
    public void Update(World world, in Frame frame)
    {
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
