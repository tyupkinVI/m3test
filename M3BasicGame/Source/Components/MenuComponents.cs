using Microsoft.Xna.Framework;
using M3BasicGame.Scenes;

namespace M3BasicGame.Components;

/// <summary>Кнопка, открывающая другую сцену.</summary>
public record struct Button(Rectangle Bounds, string Text, SceneId Target)
{
    public bool IsHovered;

    /// <summary>Сколько секунд кнопка ещё не реагирует на мышь.</summary>
    public float ClickDelay;
}

/// <summary>Просьба перейти к другой сцене.</summary>
public record struct SceneRequest(SceneId Target);
