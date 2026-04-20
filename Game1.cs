using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MyGame;

public enum GameState
{
    Waiting, Playing, Win, GameOver
}
public class Game1 : Game
{
    private GraphicsDeviceManager graphics;
    private SpriteBatch spriteBatch;

    public static int tileSize = 40;
    public static Tile[,] tileArray;

    private Player player;
    private readonly List<Enemy> enemies = new();
    private readonly List<Fruit> fruits = new();
    private readonly List<Pellet> pellets = new();

    private int lives = 3;
    private float hurtCooldown = 0f;
    private const float hurtDelay = 1f;
    private GameState phase = GameState.Waiting;

    private Point playerStartGrid;
    private readonly List<Point> enemyStartGrids = new();
    private readonly List<Point> pelletGrids = new();
    private readonly List<Point> fruitGrids = new();

    private KeyboardState prevKeys;

    public Game1()
    {
        graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);
        TextureManager.LoadTextures(Content, GraphicsDevice);

        // TODO: use this.Content to load your game content here

        string path = Path.Combine(AppContext.BaseDirectory, "maze.txt");
        ParseLevelFromFile(path);

        graphics.PreferredBackBufferWidth = 1520;
        graphics.PreferredBackBufferHeight = 460;
        graphics.ApplyChanges();

        BuildWorld();
        phase = GameState.Waiting;
        lives = 3;
        UpdateWindowTitle();
    }

    //skapar alla spelobjekt baserat på maze filen
    private void BuildWorld()
    {
        player = new Player(GridToWorld(playerStartGrid.X, playerStartGrid.Y), TextureManager.playerTex);

        enemies.Clear();
        foreach (var eg in enemyStartGrids)
        {
            enemies.Add(new Enemy(GridToWorld(eg.X, eg.Y), TextureManager.enemyTex));
        }

        pellets.Clear();
        foreach (var pg in pelletGrids)
        {
            pellets.Add(new Pellet(pg));
        }

        fruits.Clear();
        if (fruitGrids.Count > 0)
        {
            const int TILE = 16;
            const int Fruit_ROW = 6;
            const int FRUIT_COL = 1;
            var src = new Rectangle(FRUIT_COL * TILE, Fruit_ROW * TILE, TILE, TILE);

            foreach (var fg in fruitGrids)
            {
                fruits.Add(new Fruit(fg, src));
            }
        }
    }

    //Skapar mappen
    private void ParseLevelFromFile(string file)
    {
        var lines = ReadLines(file);
        if (lines.Count == 0)
        {
            throw new Exception("maze.txt is empty");
        }

        int rows = lines.Count;
        int cols = lines.Max(l => l.Length);

        tileArray = new Tile[cols, rows];
        enemyStartGrids.Clear();
        pelletGrids.Clear();
        fruitGrids.Clear();
        playerStartGrid = new Point(0, 0);

        const int srcW = 32, srcH = 32;
        Rectangle wallSrc = new Rectangle(0, 0, srcW, srcH);

        for (int y = 0; y < rows; y++)
        {
            string line = lines[y];

            for (int x = 0; x < cols; x++)
            {
                char c = (x < line.Length) ? line[x] : ' ';
                Vector2 pos = new Vector2(x * tileSize, y * tileSize);

                bool wall = (c == 'w' || c == 'W');
                if (wall)
                {
                    tileArray[x, y] = new Tile(pos, TextureManager.wallTex, wall: true, wallSrc);
                    continue;
                }

                tileArray[x, y] = new Tile(pos, TextureManager.floorTex, wall: false, src: new Rectangle(0, 0, 1, 1));


                switch (c)
                {
                    case 'P':
                    case 'p':
                        playerStartGrid = new Point(x, y);
                        break;

                    case 'E':
                    case 'e':
                        enemyStartGrids.Add(new Point(x, y));
                        break;

                    case '.':
                        pelletGrids.Add(new Point(x, y));
                        break;

                    case 'F':
                    case 'f':
                        fruitGrids.Add(new Point(x, y));
                        break;

                    case ' ':
                    default:
                        break;
                }
            }
        }

        if (pelletGrids.Count == 0)
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    if (!tileArray[x, y].notWalkable)
                    {
                        pelletGrids.Add(new Point(x, y));
                    }
                }
            }
        }
    }

    private Vector2 GridToWorld(int gridX, int gridY) => new Vector2(gridX * tileSize, gridY * tileSize);


    //läser maze filen
    private List<string> ReadLines(string file)
    {
        var lines = new List<string>();
        using var sr = new StreamReader(file);
        while (!sr.EndOfStream)
        {
            lines.Add(sr.ReadLine() ?? "");
        }

        return lines;
    }

    public static bool GetTileAtPosition(Vector2 worldpos)
    {
        int tx = (int)(worldpos.X / tileSize);
        int ty = (int)(worldpos.Y / tileSize);

        if (tileArray == null)
        {
            return true;
        }

        if (tx < 0 || ty < 0 || tx >= tileArray.GetLength(0) || ty >= tileArray.GetLength(1))
        {
            return true;
        }
        return tileArray[tx, ty].notWalkable;
    }

    //skickar tillbaka spelaren där den började 
    private void ResetPlayerToStart()
    {
        var player = GridToWorld(playerStartGrid.X, playerStartGrid.Y);
        this.player.ForcePosition(player);
        phase = GameState.Waiting;
    }

    private void UpdateWindowTitle()
    {
        string suffix = phase switch
        {
            GameState.Waiting => " - Press any arrow to Start",
            GameState.Win => " - You Win! Press Enter to Restart",
            GameState.GameOver => " - Game Over! Press Enter to Restart",
            _ => ""
        };

        Window.Title = $"pacman - Lives: {lives}{suffix}";
    }

    private bool KeyPressed(Keys key, KeyboardState ks) => ks.IsKeyDown(key) && prevKeys.IsKeyUp(key);
    
    //startar om spelet
    private void RestartRound()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "maze.txt");
        ParseLevelFromFile(path);
        BuildWorld();
        lives = 3;
        hurtCooldown = 0f;
        phase = GameState.Waiting;
        UpdateWindowTitle();
    }
    
    protected override void Update(GameTime gameTime)
    {
        var keys = Keyboard.GetState();

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (hurtCooldown > 0f)
        {
            hurtCooldown -= deltaTime;
        }

        if ((phase == GameState.Win || phase == GameState.GameOver) && KeyPressed(Keys.Enter, keys))
        {
            RestartRound();
            prevKeys = keys;
            base.Update(gameTime);
            return;
        }

        if (phase == GameState.Waiting)
        {
            Vector2? startDir = null;
            if (KeyPressed(Keys.Right, keys))
            {
                startDir = new Vector2(1, 0);
            }
            else if (KeyPressed(Keys.Left, keys))
            {
                startDir = new Vector2(-1, 0);
            }
            else if (KeyPressed(Keys.Up, keys))
            {
                startDir = new Vector2(0, -1);
            }
            else if (KeyPressed(Keys.Down, keys))
            {
                startDir = new Vector2(0, 1);
            }

            if (startDir.HasValue)
            {
                if (player.TryForceMove(startDir.Value))
                {
                    phase = GameState.Playing;
                    UpdateWindowTitle();
                }
            }

            prevKeys = keys;
            base.Update(gameTime);
            return;
        }

        if (phase == GameState.Playing)
        {
            player.Update(gameTime);

            foreach (var enemy in enemies)
            {
                enemy.Update(gameTime);
            }

            var pRect = player.Rec;

            foreach (var fruit in fruits)
            {
                if (!fruit.collected && pRect.Intersects(fruit.Rec))
                {
                    fruit.Collect();
                }
            }

            for (int i = 0; i < pellets.Count; i++)
            {
                if (!pellets[i].collected && pRect.Intersects(pellets[i].Rec))
                {
                    pellets[i].Collect();
                }
            }

            if (hurtCooldown <= 0f)
            {
                bool hit = enemies.Any(e => pRect.Intersects(e.Rec));
                if (hit)
                {
                    lives = Math.Max(0, lives - 1);
                    hurtCooldown = hurtDelay;

                    if (lives <= 0)
                    {
                        phase = GameState.GameOver;
                    }
                    else
                    {
                        ResetPlayerToStart();
                    }
                    UpdateWindowTitle();
                }
            }
        }

        if (phase == GameState.Playing)
        {
            bool allFruits = fruits.All(f => f.collected);
            bool allPellets = pellets.All(p => p.collected);

            if (allFruits && allPellets)
            {
                phase = GameState.Win;
                UpdateWindowTitle();
            }
        }

        prevKeys = keys;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        foreach (var tile in tileArray)
        {
            tile.Draw(spriteBatch);
        }

        foreach (var pellet in pellets)
        {
            pellet.Draw(spriteBatch);
        }

        foreach (var fruit in fruits)
        {
            fruit.Draw(spriteBatch);
        }

        foreach (var enemy in enemies)
        {
            enemy.Draw(spriteBatch);
        }

        player.Draw(spriteBatch);
        
        spriteBatch.End();
        base.Draw(gameTime);
    }
}
