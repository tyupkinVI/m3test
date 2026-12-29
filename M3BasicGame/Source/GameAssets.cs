using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using M3BasicGame.Components;
using M3BasicGame.Rendering;
using M3BasicGame.Settings;

namespace M3BasicGame;

public sealed class GameAssets
{
    public GameAssets(ContentManager content, GraphicsDevice graphicsDevice, GameSettings settings)
    {
        Font = content.Load<SpriteFont>("Fonts/Main");

        Texture2D Load(string fileName, string settingsFile) =>
            LoadTexture(graphicsDevice, $"{content.RootDirectory}/Match3", fileName, settingsFile);

        Pieces = settings.Board.Pieces.Select(piece => Load(piece.Texture, "board.json")).ToArray();
        PieceSilhouettes = Pieces.Select(CreateSilhouette).ToArray();
        LineBonus = Load(settings.Bonuses.Line.Texture, "bonuses.json");
        BombBonus = Load(settings.Bonuses.Bomb.Texture, "bonuses.json");
        Destroyer = Load(settings.Bonuses.Line.DestroyerTexture, "bonuses.json");

        Pixel = new Texture2D(graphicsDevice, 1, 1);
        Pixel.SetData(new[] { Color.White });

        Glow = RadialGradient.Create(graphicsDevice, 128, (0, 1), (0.35f, 0.6f), (1, 0));
        Spark = RadialGradient.Create(graphicsDevice, 32, (0, 1), (0.8f, 1), (1, 0));
        Wave = RadialGradient.Create(graphicsDevice, 256, (0.6f, 0), (0.88f, 0.9f), (0.92f, 0), (0.96f, 0.24f), (1, 0));
        WaveCrest = RadialGradient.Create(graphicsDevice, 256, (0.88f, 0), (0.92f, 0.95f), (0.96f, 0.24f), (1, 0));
    }

    public SpriteFont Font { get; }

    public Texture2D[] Pieces { get; }

    public Texture2D[] PieceSilhouettes { get; }

    public Texture2D LineBonus { get; }

    public Texture2D BombBonus { get; }

    public Texture2D Destroyer { get; }

    public Texture2D Pixel { get; }

    public Texture2D Glow { get; }

    public Texture2D Spark { get; }

    public Texture2D Wave { get; }

    public Texture2D WaveCrest { get; }

    private static Texture2D CreateSilhouette(Texture2D texture)
    {
        var pixels = new Color[texture.Width * texture.Height];
        texture.GetData(pixels);

        var silhouette = new Texture2D(texture.GraphicsDevice, texture.Width, texture.Height);
        silhouette.SetData(pixels.Select(pixel => new Color(pixel.A, pixel.A, pixel.A, pixel.A)).ToArray());
        return silhouette;
    }

    private static Texture2D LoadTexture(
        GraphicsDevice graphicsDevice, string directory, string fileName, string settingsFile)
    {
        try
        {
            using var stream = TitleContainer.OpenStream($"{directory}/{fileName}");
            return Texture2D.FromStream(graphicsDevice, stream, DefaultColorProcessors.PremultiplyAlpha);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new SettingsException($"{settingsFile}: не удалось прочитать картинку \"{fileName}\".", exception);
        }
    }
}
