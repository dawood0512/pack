using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame;

public class Fruit
{
    public Point Grid { get; }
    public bool collected { get; private set; }
    private readonly Rectangle src;

    //Vart frukten ska ritas
    public Rectangle Rec
    {
        get
        {
            int cx = Grid.X * Game1.tileSize + Game1.tileSize / 2;
            int cy = Grid.Y * Game1.tileSize + Game1.tileSize / 2;
            int size = (int)(Game1.tileSize * 0.9f);
            return new Rectangle(cx - size / 2, cy - size / 2, size, size);
        }
    }

    public Fruit(Point grid, Rectangle srcRect)
    {
        Grid = grid;
        src = srcRect;
    }

    public void Collect()
    {
        collected = true;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (!collected)
        {
            spriteBatch.Draw(TextureManager.fruitTex, Rec, src, Color.White);
        }
    }
}