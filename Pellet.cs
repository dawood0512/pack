using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame;

public class Pellet
{
    public Point Grid { get; }

    // true om spelaren har tagit
    public bool collected { get; private set; }

    //Vart frukten ska ritas
    public Rectangle Rec
    {
        get
        {
            int cx = Grid.X * Game1.tileSize + Game1.tileSize / 2;
            int cy = Grid.Y * Game1.tileSize + Game1.tileSize / 2;
            int size = (int)(Game1.tileSize * 0.3f); // Pellets storlek
            return new Rectangle(cx - size / 2, cy - size / 2, size, size);
        }
    }

    public Pellet(Point grid)
    {
        Grid = grid;
        collected = false;
    }

    public void Collect()
    {
        collected = true;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (collected) return;

        const int pelletW = 16, pelletH = 16;
        var src = new Rectangle(2 * pelletW, 0, pelletW, pelletH);
        spriteBatch.Draw(TextureManager.pelletTex, Rec, src, Color.White);
    }
}