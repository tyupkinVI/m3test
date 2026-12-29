using Microsoft.Xna.Framework;

namespace M3BasicGame.Components;

public record struct Button(Rectangle Bounds, string Text, SceneId Target)
{
    public bool IsHovered;

    public float ClickDelay;
}

public record struct SceneRequest(SceneId Target);
