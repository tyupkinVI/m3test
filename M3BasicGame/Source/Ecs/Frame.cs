using Microsoft.Xna.Framework;

namespace M3BasicGame.Ecs;

public readonly record struct Frame(float Seconds, Point MousePosition, bool IsClicked, bool IsRightClicked = false);
