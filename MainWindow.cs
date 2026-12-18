using EntropyLib.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntropyLib;

public class MainWindow : Game
{
    private static MainWindow instance;
    public static MainWindow Instance => instance ?? throw new InvalidOperationException("No MainWindow instance available");

    public static GraphicsDeviceManager Graphics { get; private set; }
    public static new GraphicsDevice GraphicsDevice { get; private set; }
    public static SpriteBatch SpriteBatch { get; private set; }

    public static new ContentManager Content { get; private set; }

    public static InputManager Input { get; private set; }

    public static int Width => Graphics.PreferredBackBufferWidth;
    public static int Height => Graphics.PreferredBackBufferHeight;

    public Random Random;

    public MainWindow(string title, int width, int height, bool fullScreen, int seed)
    {
        if (instance != null)
            throw new InvalidOperationException("MainWindow instance already exists");
        instance = this;
        Graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = width,
            PreferredBackBufferHeight = height,
            IsFullScreen = fullScreen
        };
        Graphics.ApplyChanges();

        Content = base.Content;
        Content.RootDirectory = "Content";

        IsMouseVisible = true;

        Window.Title = title;

        Random = new(seed);
    }

    protected override void Initialize()
    {
        base.Initialize();

        GraphicsDevice = base.GraphicsDevice;

        SpriteBatch = new SpriteBatch(GraphicsDevice);

        Input = new();
    }

    protected override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        Input.Update();
    }
}
