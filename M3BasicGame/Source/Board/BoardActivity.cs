using M3BasicGame.Components;
using M3BasicGame.Ecs;

namespace M3BasicGame.Board;

/// <summary>Чем сейчас занято поле.</summary>
public static class BoardActivity
{
    /// <summary>На поле идёт анимация или готовится взрыв: нужно дождаться окончания.</summary>
    public static bool IsAnimating(World world) =>
        world.Any<Movement>() || world.Any<Vanishing>() || world.Any<Explosion>();

    /// <summary>Поле готово принять клик игрока.</summary>
    public static bool IsIdle(World world) =>
        !IsAnimating(world) && !world.Any<SwapRequest>() && !world.Any<UnconfirmedSwap>();
}
