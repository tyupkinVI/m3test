// Включено, чтобы null в файле настроек считался ошибкой.
#nullable enable

using Microsoft.Xna.Framework;

namespace M3BasicGame.Settings;

/// <summary>Строка с очками и временем: hud.json.</summary>
public sealed record HudSettings
{
    public required int Height { get; init; }
    public required int Margin { get; init; }
    public required string ScoreLabel { get; init; }
    public required string TimeLabel { get; init; }
    public required Color TextColor { get; init; }

    public void Validate() =>
        SettingsException.Require(Height > 0 && Margin >= 0,
            "hud.json: height должен быть больше 0, а margin — не меньше 0.");
}
