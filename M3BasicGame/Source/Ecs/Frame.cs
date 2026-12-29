using Microsoft.Xna.Framework;

namespace M3BasicGame.Ecs;

/// <summary>Входные данные кадра.</summary>
/// <param name="Seconds">Время с прошлого кадра.</param>
/// <param name="MousePosition">Положение курсора в окне.</param>
/// <param name="IsClicked">Левая кнопка мыши нажата именно в этом кадре.</param>
/// <param name="IsRightClicked">Правая кнопка мыши нажата именно в этом кадре.</param>
public readonly record struct Frame(float Seconds, Point MousePosition, bool IsClicked, bool IsRightClicked = false);
