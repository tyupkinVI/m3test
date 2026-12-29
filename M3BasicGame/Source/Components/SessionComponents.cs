using Microsoft.Xna.Framework;

namespace M3BasicGame.Components;

/// <summary>Набранные очки.</summary>
public record struct Score(int Points);

/// <summary>Сколько секунд осталось до конца игры.</summary>
public record struct Countdown(float Remaining);

/// <summary>Время вышло: новые ходы не принимаются.</summary>
public record struct TimeUp;

/// <summary>Очки за этот исчезающий элемент уже начислены.</summary>
public record struct Scored;

/// <summary>Сообщение об окончании игры.</summary>
public record struct GameOverMessage(Rectangle Bounds);
