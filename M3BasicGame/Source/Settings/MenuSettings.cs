// Включено, чтобы null в файле настроек считался ошибкой.
#nullable enable

using Microsoft.Xna.Framework;

namespace M3BasicGame.Settings;

/// <summary>Настройки главного меню: menu.json.</summary>
public sealed record MenuSettings
{
    public required ButtonSettings PlayButton { get; init; }

    public void Validate() => PlayButton.Validate("menu.json");
}

public sealed record ButtonSettings
{
    public required string Text { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required Color Color { get; init; }
    public required Color HoveredColor { get; init; }
    public required Color TextColor { get; init; }

    public void Validate(string fileName) =>
        SettingsException.Require(Width > 0 && Height > 0,
            $"{fileName}: width и height кнопки должны быть больше 0.");
}
