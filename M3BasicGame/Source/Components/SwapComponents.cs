using M3BasicGame.Ecs;

namespace M3BasicGame.Components;

/// <summary>Просьба поменять два элемента местами.</summary>
/// <param name="IsRevert">Это возврат после неудачного обмена: проверять его результат не нужно.</param>
public record struct SwapRequest(Entity First, Entity Second, bool IsRevert);

/// <summary>Обмен выполнен, но ещё не известно, привёл ли он к исчезновению элементов.</summary>
public record struct UnconfirmedSwap(Entity First, Entity Second);
