using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MyGame;

public static class TextureManager
{
    public static Texture2D wallTex;
    public static Texture2D floorTex;
    public static Texture2D playerTex;
    public static Texture2D enemyTex;
    public static Texture2D fruitTex;
    public static Texture2D pelletTex;

    public static void LoadTextures(ContentManager content, GraphicsDevice gd)
    {
        wallTex = content.Load<Texture2D>("Tileset");
        playerTex = content.Load<Texture2D>("pacman");
        enemyTex = content.Load<Texture2D>("SpriteSheet");
        fruitTex = content.Load<Texture2D>("SpriteSheet");
        pelletTex = content.Load<Texture2D>("pacman_pellets");

        floorTex = new Texture2D(gd, 1, 1);
        floorTex.SetData(new[] { Color.Black });
    }
}

