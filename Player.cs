using System.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MyGame;

public class Player : MovingGameObject
{
    private readonly int[] movingFrames = { 0, 1, 3 };
    private const int idleFrame = 2;
    private float animTimer = 0f;
    private int movingFrameIndex = 0;

    private Vector2 currentDir = Vector2.Zero;
    private Vector2 queuedDir = Vector2.Zero;
    private Vector2 lastFacing = new Vector2(1, 0);

    public Rectangle Rec => rec;

    public Player(Vector2 pos, Texture2D tex) : base(pos, TextureManager.playerTex)
    {
        speed = 200f;
        ForcePosition(pos, clearDirection: true);
    }

    // röra sig åt en specifik riktning
    public bool TryForceMove(Vector2 dir)
    {
        if (moving) return false;
        if (dir == Vector2.Zero) return false;

        queuedDir = dir;
        if (CanStep(dir))
        {
            StartStep(dir);
            currentDir = dir;
            lastFacing = currentDir;
            return true;
        }
        return false;
    }

    public override int NextDirectionInput()
    {
        var k = Keyboard.GetState();
        if (k.IsKeyDown(Keys.Up))
        {
            queuedDir = new Vector2(0, -1);
            return 0;
        }
        else if (k.IsKeyDown(Keys.Left))
        {
            queuedDir = new Vector2(-1, 0);
            return 1;
        }
        else if (k.IsKeyDown(Keys.Right))
        {
            queuedDir = new Vector2(1, 0);
            return 2;
        }
        else if (k.IsKeyDown(Keys.Down))
        {
            queuedDir = new Vector2(0, 1);
            return 3;
        }
        return -1;
    }

    //spelarens rörelse
    public override void Update(GameTime gameTime)
    {
        NextDirectionInput();

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (!moving)
        {
            if (queuedDir != Vector2.Zero && CanStep(queuedDir))
            {
                StartStep(queuedDir);
                currentDir = queuedDir;
                lastFacing = currentDir;
            }
            else if (currentDir != Vector2.Zero && CanStep(currentDir))
            {
                StartStep(currentDir);
                lastFacing = currentDir;
            }
        }
        else
        {
            animTimer += deltaTime * 12f;
            movingFrameIndex = ((int)animTimer) % movingFrames.Length;

            pos += direction * speed * deltaTime;
            rec.X = (int)pos.X;
            rec.Y = (int)pos.Y;

            if (Vector2.Distance(pos, destination) < 1f)
            {
                pos = destination;
                rec.X = (int)pos.X;
                rec.Y = (int)pos.Y;
                moving = false;
            }
        }
    }

    //kolla om nästa steg är möjlig
    private bool CanStep(Vector2 dir)
    {
        Vector2 next = pos + dir * Game1.tileSize;
        return !Game1.GetTileAtPosition(next);
    }

    //startar rörelse mot nästa tile
    private void StartStep(Vector2 dir)
    {
        direction = dir;
        destination = pos + dir * Game1.tileSize;
        moving = true;
        animTimer = 0f;
        movingFrameIndex = 0;
    }

    //ritar ut spelaren med rätt riktning
    public override void Draw(SpriteBatch spriteBatch)
    {
        const int srcW = 40, srcH = 40;

        int frame = moving ? movingFrames[movingFrameIndex] : idleFrame;
        var src = new Rectangle(frame * srcW, 0, srcW, srcH);

        float rot = 0f;
        if (lastFacing.Y < 0) //upp
            rot = -MathHelper.PiOver2;
        else if (lastFacing.X < 0) //vänster
            rot = MathHelper.Pi;
        else if (lastFacing.Y > 0) //ner
            rot = MathHelper.PiOver2;

        var dst = new Rectangle((int)pos.X + Game1.tileSize / 2, (int)pos.Y + Game1.tileSize / 2, Game1.tileSize, Game1.tileSize);
        spriteBatch.Draw(TextureManager.playerTex, dst, src, Color.White, rot, new Vector2(srcW / 2f, srcH / 2f), SpriteEffects.None, 0f);
    }

    //tvingar spelaren till en specifik position och stoppa alla rörelse
    public void ForcePosition(Vector2 newPos, bool clearDirection = true)
    {
        float cx = (float)System.Math.Round(newPos.X / Game1.tileSize) * Game1.tileSize;
        float cy = (float)System.Math.Round(newPos.Y / Game1.tileSize) * Game1.tileSize;

        pos = new Vector2(cx, cy);
        rec.X = (int)pos.X;
        rec.Y = (int)pos.Y;

        if (clearDirection)
        {
            moving = false;
            direction = Vector2.Zero;
            destination = pos;
            animTimer = 0f;
            movingFrameIndex = 0;
            currentDir = Vector2.Zero;
            queuedDir = Vector2.Zero;
        }
    }
}