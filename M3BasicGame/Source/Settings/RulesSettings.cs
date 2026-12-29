// Включено, чтобы null в файле настроек считался ошибкой.
#nullable enable

namespace M3BasicGame.Settings;

/// <summary>Правила игры: rules.json.</summary>
public sealed record RulesSettings
{
    /// <summary>Длительность игры в секундах.</summary>
    public required float GameDuration { get; init; }

    public required int PointsPerPiece { get; init; }

    public void Validate()
    {
        SettingsException.Require(GameDuration > 0, "rules.json: gameDuration должен быть больше 0.");
        SettingsException.Require(PointsPerPiece >= 0, "rules.json: pointsPerPiece не может быть меньше 0.");
    }
}
