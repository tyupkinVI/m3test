using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Settings;

namespace M3BasicGame.Systems;

/// <summary>Выполняет просьбы об обмене: меняет клетки двух элементов и запускает их движение.</summary>
public sealed class SwapSystem : IUpdateSystem
{
    private readonly float _swapDuration;

    public SwapSystem(AnimationSettings settings) => _swapDuration = settings.SwapDuration;

    public void Update(World world, in Frame frame)
    {
        foreach (var entity in world.Query<SwapRequest>())
        {
            var request = world.Get<SwapRequest>(entity);
            world.Destroy(entity);

            var firstPosition = world.Get<GridPosition>(request.First);
            var secondPosition = world.Get<GridPosition>(request.Second);
            MoveTo(world, request.First, secondPosition);
            MoveTo(world, request.Second, firstPosition);

            if (!request.IsRevert)
                world.Set(world.Create(), new UnconfirmedSwap(request.First, request.Second));
        }
    }

    private void MoveTo(World world, Entity piece, GridPosition target)
    {
        var from = world.Get<Transform>(piece).Position;
        world.Set(piece, target);
        world.Set(piece, new Movement(from, target.Cell.ToVector2(), _swapDuration, Easing.Smooth));
    }
}
