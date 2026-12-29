using Microsoft.Xna.Framework;

namespace M3BasicGame.Components;

public record struct Score(int Points);

public record struct Countdown(float Remaining);

public record struct TimeUp;

public record struct Scored;

public record struct GameOverMessage(Rectangle Bounds);
