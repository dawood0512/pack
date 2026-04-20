using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame;

public class Tile
{
    public Vector2 pos;
    public bool notWalkable;
    private readonly Texture2D tex;
    private readonly Rectangle? src;

    public Tile(Vector2 pos, Texture2D tex, bool wall, Rectangle? src = null)
    {
        this.pos = pos;
        this.tex = tex;
        this.src = src;
        this.notWalkable = wall;
    }
    public void Draw(SpriteBatch spriteBatch)
    {
        var dest = new Rectangle((int)pos.X, (int)pos.Y, Game1.tileSize, Game1.tileSize);
        if (src.HasValue)
        {
            spriteBatch.Draw(tex, dest, src, Color.White);
        }
        else
        {
            spriteBatch.Draw(tex, dest, Color.White);
        }
    }
}