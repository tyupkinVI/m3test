using Microsoft.Xna.Framework;
using M3BasicGame.Board;

namespace M3BasicGame.Components;

/// <summary>Элемент поля. Kind — разновидность: номер картинки в настройках, начиная с 0.</summary>
public record struct Piece(int Kind);

/// <summary>Клетка, которую занимает сущность. Во время движения — уже конечная.</summary>
public record struct GridPosition(Cell Cell);

/// <summary>Видимое состояние. Позиция измеряется в клетках.</summary>
public record struct Transform(Vector2 Position, float Scale = 1, float Rotation = 0);

/// <summary>Элемент выделен игроком.</summary>
public record struct Selected(float Elapsed);
