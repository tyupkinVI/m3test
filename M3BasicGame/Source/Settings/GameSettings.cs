// Включено, чтобы null в файле настроек считался ошибкой.
#nullable enable

using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;

namespace M3BasicGame.Settings;

/// <summary>Все настройки игры. Читаются из папки Settings рядом с исполняемым файлом.</summary>
public sealed record GameSettings(
    WindowSettings Window,
    RulesSettings Rules,
    BoardSettings Board,
    BonusSettings Bonuses,
    AnimationSettings Animation,
    MenuSettings Menu,
    HudSettings Hud,
    GameOverSettings GameOver,
    CheatSettings Cheats)
{
    private const string Directory = "Settings";

    // Опечатка в имени параметра или его отсутствие — ошибка, а не молчаливое значение по умолчанию.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        Converters = { new ColorJsonConverter() }
    };

    /// <exception cref="SettingsException">Файла нет, он не читается или содержит недопустимое значение.</exception>
    public static GameSettings Load()
    {
        var settings = new GameSettings(
            Read<WindowSettings>("window.json"),
            Read<RulesSettings>("rules.json"),
            Read<BoardSettings>("board.json"),
            Read<BonusSettings>("bonuses.json"),
            Read<AnimationSettings>("animation.json"),
            Read<MenuSettings>("menu.json"),
            Read<HudSettings>("hud.json"),
            Read<GameOverSettings>("game-over.json"),
            Read<CheatSettings>("cheats.json"));

        settings.Validate();
        return settings;
    }

    private static T Read<T>(string fileName)
    {
        try
        {
            using var stream = TitleContainer.OpenStream($"{Directory}/{fileName}");
            return JsonSerializer.Deserialize<T>(stream, JsonOptions)
                   ?? throw new SettingsException($"{fileName}: файл пуст.");
        }
        catch (JsonException exception)
        {
            throw new SettingsException($"{fileName}, строка {exception.LineNumber + 1}, {exception.Path}: {exception.Message}", exception);
        }
        catch (IOException exception)
        {
            throw new SettingsException($"{fileName}: не удалось прочитать файл. {exception.Message}", exception);
        }
    }

    private void Validate()
    {
        Window.Validate();
        Rules.Validate();
        Board.Validate();
        Bonuses.Validate(Board);
        Animation.Validate();
        Menu.Validate();
        Hud.Validate();
        GameOver.Validate();

        SettingsException.Require(Board.PixelSize <= Window.Width && Board.PixelSize + Hud.Height <= Window.Height,
            $"Поле {Board.PixelSize}x{Board.PixelSize} и строка очков высотой {Hud.Height} " +
            $"не помещаются в окно {Window.Width}x{Window.Height}: " +
            "уменьшите size или cellSize в board.json либо увеличьте окно в window.json.");
    }
}
