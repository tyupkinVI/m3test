// Включено, чтобы null в файле настроек считался ошибкой.
#nullable enable

using Microsoft.Xna.Framework;

namespace M3BasicGame.Settings;

/// <summary>Настройки окна: window.json.</summary>
public sealed record WindowSettings
{
    public required string Title { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required Color BackgroundColor { get; init; }

    public Point Size => new(Width, Height);

    public void Validate() =>
        SettingsException.Require(Width > 0 && Height > 0, "window.json: width и height должны быть больше 0.");
}
