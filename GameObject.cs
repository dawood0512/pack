using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame;

public abstract class GameObject
{
    protected Vector2 pos;
    protected Texture2D tex;

    public GameObject(Vector2 pos, Texture2D tex)
    {
        this.pos = pos;
        this.tex = tex;
    }

    public virtual void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(tex, pos, Color.White);
    }
}