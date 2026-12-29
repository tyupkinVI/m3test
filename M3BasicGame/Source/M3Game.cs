using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using M3BasicGame.Components;
using M3BasicGame.Ecs;
using M3BasicGame.Scenes;
using M3BasicGame.Settings;

namespace M3BasicGame;

public class M3Game : Game
{
    private readonly GameSettings _settings;
    private readonly GraphicsDeviceManager _graphics;
    private MouseState _previousMouse;

    // Создаются в LoadContent, который вызывается до первого кадра.
    private SpriteBatch _spriteBatch = null!;
    private SceneFactory _sceneFactory = null!;
    private Scene _scene = null!;

    public M3Game(GameSettings settings)
    {
        _settings = settings;
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = settings.Window.Width,
            PreferredBackBufferHeight = settings.Window.Height
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = settings.Window.Title;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        var assets = new GameAssets(Content, GraphicsDevice, _settings);
        _sceneFactory = new SceneFactory(assets, _settings, new Random());
        _scene = _sceneFactory.Create(SceneId.MainMenu);
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (_scene.Update(ReadFrame(gameTime)) is { } nextScene)
            _scene = _sceneFactory.Create(nextScene);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(_settings.Window.BackgroundColor);

        _spriteBatch.Begin();
        _scene.Draw(_spriteBatch);
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private Frame ReadFrame(GameTime gameTime)
    {
        var mouse = Mouse.GetState();
        var isClicked = IsActive && IsPressedNow(mouse.LeftButton, _previousMouse.LeftButton);
        var isRightClicked = IsActive && IsPressedNow(mouse.RightButton, _previousMouse.RightButton);
        _previousMouse = mouse;

        return new Frame(
            (float)gameTime.ElapsedGameTime.TotalSeconds, mouse.Position, isClicked, isRightClicked);
    }

    private static bool IsPressedNow(ButtonState current, ButtonState previous) =>
        current == ButtonState.Pressed && previous == ButtonState.Released;
}
