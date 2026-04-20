using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame;

public abstract class MovingGameObject : GameObject
{
    protected Rectangle rec;
    protected Vector2 direction;
    protected float speed;
    protected bool moving;
    protected Vector2 destination;

    public MovingGameObject(Vector2 pos, Texture2D tex) : base(pos, tex)
    {
        speed = 200;
        moving = false;
        direction = new Vector2(0, 0);
        destination = Vector2.Zero;
        rec = new Rectangle((int)pos.X, (int)pos.Y, Game1.tileSize, Game1.tileSize);
    }

    public abstract int NextDirectionInput();

    public virtual void Update(GameTime gameTime)
    {
        if (moving)
        {
            if (NextDirectionInput() == 0)
            {
                ChangeDirection(new Vector2(0, -1)); // Upp
            }
            else if (NextDirectionInput() == 1)
            {
                ChangeDirection(new Vector2(-1, 0)); //vänster
            }
            else if (NextDirectionInput() == 2)
            {
                ChangeDirection(new Vector2(1, 0)); // Höger
            }
            else if (NextDirectionInput() == 3)
            {
                ChangeDirection(new Vector2(0, 1)); // Ner
            }
        }
        else
        {
            pos += direction * speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
            rec.X = (int)pos.X;
            rec.Y = (int)pos.Y;

            if (Vector2.Distance(pos, destination) < 1f)
            {
                pos = destination;
                moving = false;
            }

        }
    }
    
    public void ChangeDirection(Vector2 dir)
    {
        direction = dir;
        Vector2 NewDestination = pos + direction * Game1.tileSize;

        if (!Game1.GetTileAtPosition(NewDestination))
        {
            destination = NewDestination;
            moving = true;
        }
    }
}