using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MyGame;

public class Enemy : MovingGameObject
{
    private bool isHit = false;
    private float respawnTimer = 0f;
    private readonly float respawnDelay = 3f;
    private readonly Random rng = new();

    private float animTimer = 0f;
    private int animFrame = 0;
    public Rectangle Rec => rec;

    //står stilla när spelet börjar
    public Enemy(Vector2 pos, Texture2D tex) : base(pos, TextureManager.enemyTex)
    {
        speed = 160f;
        direction = Vector2.Zero;
        destination = pos;
        moving = false;
    }

    //vad händer när enemy och spelare träffas
    public void ChangeIsHit()
    {
        isHit = true;
        respawnTimer = 0f;
    }

    public override int NextDirectionInput() => 1;

    //Respawn, animation, rörelse, val av riktning
    public override void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        //respawn
        if (isHit)
        {
            respawnTimer += deltaTime;
            if (respawnTimer >= respawnDelay)
            {
                Respawn();
                isHit = false;
            }
            return;
        }

        animTimer += deltaTime * 8f;
        animFrame = ((int)animTimer) % 2;

        if (!moving)
        {
            var options = GetAvailableDirs();

            if (options.Count == 0)
            {

            }
            else
            {
                Vector2 opposite = new Vector2(-direction.X, -direction.Y);
                if (options.Count > 1 && direction != Vector2.Zero) //undvika motsatt riktning
                {
                    options.RemoveAll(d => d == opposite);
                }

                var choice = options[rng.Next(options.Count)];
                StartStep(choice);
            }
        }
        else
        {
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

    //vilket håll kan fienden gå åt
    private List<Vector2> GetAvailableDirs()
    {
        var dirs = new List<Vector2>(3);

        TryAddDir(new Vector2(1, 0), dirs);
        TryAddDir(new Vector2(-1, 0), dirs);
        TryAddDir(new Vector2(0, 1), dirs);
        TryAddDir(new Vector2(0, -1), dirs);

        return dirs;
    }

    //lägg till en riktning om den är walkable
    private void TryAddDir(Vector2 dir, List<Vector2> list)
    {
        if (CanStep(dir))
        {
            list.Add(dir);
        }
    }

    //kollar om enemy kan till nästa tile
    private bool CanStep(Vector2 dir)
    {
        Vector2 newt = pos + dir * Game1.tileSize;
        return !Game1.GetTileAtPosition(newt);
    }

    //startar rörelse
    private void StartStep(Vector2 dir)
    {
        direction = dir;
        destination = pos + dir * Game1.tileSize;
        moving = true;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (isHit) return;

        const int srcW = 16, srcH = 16;

        int ghostRow = 1;
        var src = new Rectangle(animFrame * srcW, ghostRow * srcH, srcW, srcH);

        var dst = new Rectangle((int)pos.X, (int)pos.Y, Game1.tileSize, Game1.tileSize);
        spriteBatch.Draw(TextureManager.enemyTex, dst, src, Color.White);
    }

    //flyttar enemy till en random pos vid respawn
    private void Respawn()
    {
        int maxX = Game1.tileArray.GetLength(0);
        int maxY = Game1.tileArray.GetLength(1);

        for (int tries = 0; tries < 500; tries++)
        {
            int x = rng.Next(0, maxX);
            int y = rng.Next(0, maxY);

            if (!Game1.tileArray[x, y].notWalkable)
            {
                pos = new Vector2(x * Game1.tileSize, y * Game1.tileSize);
                rec.X = (int)pos.X;
                rec.Y = (int)pos.Y;
                direction = Vector2.Zero;
                destination = pos;
                moving = false;
                return;
            }
        }
    }
}