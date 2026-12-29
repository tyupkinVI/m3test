namespace M3BasicGame.Settings;

/// <summary>Читы для проверки игры: cheats.json.</summary>
public sealed record CheatSettings
{
    public required bool ChangePieceOnRightClick { get; init; }
}
