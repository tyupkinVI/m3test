namespace M3BasicGame.Settings;

public sealed record RulesSettings
{
    public required float GameDuration { get; init; }

    public required int PointsPerPiece { get; init; }

    public void Validate()
    {
        SettingsException.Require(GameDuration > 0, "rules.json: gameDuration должен быть больше 0.");
        SettingsException.Require(PointsPerPiece >= 0, "rules.json: pointsPerPiece не может быть меньше 0.");
    }
}
