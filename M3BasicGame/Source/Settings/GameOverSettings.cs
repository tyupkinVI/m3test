// Включено, чтобы null в файле настроек считался ошибкой.
#nullable enable

using Microsoft.Xna.Framework;

namespace M3BasicGame.Settings;

/// <summary>Сообщение об окончании игры: game-over.json.</summary>
public sealed record GameOverSettings
{
    private const string FileName = "game-over.json";

    public required string Text { get; init; }
    public required Color TextColor { get; init; }
    public required int PanelWidth { get; init; }
    public required int PanelHeight { get; init; }
    public required Color PanelColor { get; init; }

    /// <summary>Затемнение поля под панелью, от 0 до 1.</summary>
    public required float BoardShade { get; init; }

    /// <summary>Сколько секунд кнопка не реагирует на клики после появления.</summary>
    public required float ClickDelay { get; init; }

    public required ButtonSettings OkButton { get; init; }

    public void Validate()
    {
        OkButton.Validate(FileName);
        SettingsException.Require(OkButton.Width <= PanelWidth && OkButton.Height * 2 <= PanelHeight,
            $"{FileName}: кнопка должна быть не шире панели и не выше её половины.");
        SettingsException.Require(BoardShade is >= 0 and <= 1, $"{FileName}: boardShade должен быть от 0 до 1.");
        SettingsException.Require(ClickDelay >= 0, $"{FileName}: clickDelay не может быть меньше 0.");
    }
}
