using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Board;

public static class BoardActivity
{
    public static bool IsAnimating(World world) =>
        world.Any<Movement>() || world.Any<Vanishing>() || world.Any<Explosion>();

    public static bool IsIdle(World world) =>
        !IsAnimating(world) && !world.Any<SwapRequest>() && !world.Any<UnconfirmedSwap>();
}
