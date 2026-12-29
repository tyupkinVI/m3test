using M3BasicGame.Ecs;

namespace M3BasicGame.Components;

public record struct SwapRequest(Entity First, Entity Second, bool IsRevert);

public record struct UnconfirmedSwap(Entity First, Entity Second);
