using Microsoft.Xna.Framework;

namespace M3BasicGame.Components;

public record struct Piece(int Kind);

public record struct GridPosition(Cell Cell);

public record struct Transform(Vector2 Position, float Scale = 1, float Rotation = 0);

public record struct Selected(float Elapsed);
