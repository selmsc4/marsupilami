// Creates, moves and removes the obstacles, and checks if the cat hits one.

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class ObstacleManager
{
    // ===== SETTINGS =====

    const float WidePitSpeed = 450;            // slower than this, the widest pit is too hard

    // ===== STATE =====

    // All obstacles are in one list, and a Dog goes in too because it is an Obstacle.
    // When Update is called, a dog runs its own version by itself.
    List<Obstacle> obstacles = new List<Obstacle>();

    // The number of kinds never changes, so arrays are enough here.
    ObstacleKind[] dogs;
    ObstacleKind[] streetThings;                  // the widest water pit is the last one
    ObstacleKind[] ceilingThings;
    ObstacleKind longPit;
    ObstacleKind clothesLine;

    ObstacleKind lastKind;
    ObstacleKind kindBeforeLast;
    bool wasOnCeiling;                            // the side of the last obstacle
    int sameSideCount;                            // how many in a row were on that side
    int singlesUntilLongRow;

    float distanceUntilNextSpawn;
    int dogChance;                                // 0 to 100
    Random random = new Random();

    // ===== SETUP =====

    public void LoadContent()
    {
        int scale = GameConfig.PictureScale;
        float streetY = GameConfig.FloorY - 31 * scale;     // the feet are in row 31 of the pictures
        float waterY = GameConfig.FloorY - 3 * scale;       // the street level is in row 3
        float ceilingY = GameConfig.CeilingY - 2 * scale;

        dogs = new ObstacleKind[]
        {
            LoadDog("labrador", streetY),
            LoadDog("malinois", streetY),
            LoadDog("newfoundland", streetY),
            LoadDog("shiba", streetY)
        };

        streetThings = new ObstacleKind[]
        {
            LoadThing("yer/koli.png", streetY, new Rectangle(4, 6, 23, 25)),
            LoadThing("yer/cop-kutusu.png", streetY, new Rectangle(6, 6, 19, 25)),
            LoadThing("yer/tas-1.png", streetY, new Rectangle(5, 16, 22, 15)),
            LoadThing("yer/tas-2.png", streetY, new Rectangle(4, 21, 24, 10)),
            LoadWaterPit("su-kucuk", waterY),
            LoadWaterPit("su-orta", waterY),
            LoadWaterPit("su-buyuk", waterY)
        };

        longPit = LoadWaterPit("su-uzun", waterY);
        clothesLine = LoadThing("tavan/camasir-ipi.png", ceilingY, new Rectangle(24, 2, 42, 28));

        ceilingThings = new ObstacleKind[]
        {
            clothesLine,
            LoadThing("tavan/coraplar.png", ceilingY, new Rectangle(5, 2, 20, 18)),
            LoadThing("tavan/havlu.png", ceilingY, new Rectangle(4, 2, 22, 24))
        };
    }

    ObstacleKind LoadThing(string fileName, float y, Rectangle hurtArea)
    {
        Texture2D picture = PixelDrawer.LoadPicture(fileName);
        return new ObstacleKind(picture, picture.Width, y, hurtArea, false);
    }

    ObstacleKind LoadDog(string name, float y)
    {
        Texture2D picture = PixelDrawer.LoadPicture("kopekler/kopek-" + name + ".png");
        return new ObstacleKind(picture, 32, y, new Rectangle(5, 8, 22, 23), false);
    }

    // Only the water hurts. The hit area leaves out the edges of the pit.
    ObstacleKind LoadWaterPit(string name, float y)
    {
        Texture2D picture = PixelDrawer.LoadPicture("yer/" + name + ".png");
        Rectangle hurtArea = new Rectangle(16, 0, picture.Width - 26, 8);
        return new ObstacleKind(picture, picture.Width, y, hurtArea, true);
    }

    public void Reset(int newDogChance)
    {
        obstacles.Clear();
        dogChance = newDogChance;
        distanceUntilNextSpawn = 300;
        lastKind = null;
        kindBeforeLast = null;
        sameSideCount = 0;
        singlesUntilLongRow = random.Next(3, 8);
    }

    // ===== UPDATE =====

    public void Update(float deltaTime, float speed)
    {
        // First every obstacle moves, then RemoveAll takes out the ones that left the screen.
        // A list must not change while foreach goes through it, so these are two steps.
        // The part with => is a small function without a name: it takes one obstacle and
        // answers true or false. The ones that get true are removed.
        foreach (Obstacle obstacle in obstacles) obstacle.Update(deltaTime, speed);
        obstacles.RemoveAll(obstacle => obstacle.Right <= 0);

        distanceUntilNextSpawn = distanceUntilNextSpawn - speed * deltaTime;
        if (distanceUntilNextSpawn <= 0) SpawnNext(speed);
    }

    // ===== SPAWNING =====

    // A long row usually comes after 3 to 7 single obstacles. It is too long to
    // jump over, so the player has to flip gravity.
    void SpawnNext(float speed)
    {
        bool onCeiling = PickSide();
        bool mustWait = onCeiling && CameRecently(clothesLine);
        if (singlesUntilLongRow <= 0 && mustWait == false)
        {
            SpawnLongRow(speed, onCeiling);
            singlesUntilLongRow = random.Next(3, 8);     // 3 to 7
        }
        else
        {
            SpawnSingle(speed, onCeiling);
            singlesUntilLongRow = singlesUntilLongRow - 1;
        }
    }

    // Street or ceiling, like a coin flip. After two on the same side it changes.
    bool PickSide()
    {
        bool onCeiling = random.Next(2) == 0;
        if (sameSideCount >= 2) onCeiling = !wasOnCeiling;

        if (onCeiling == wasOnCeiling) sameSideCount = sameSideCount + 1;
        else sameSideCount = 1;
        wasOnCeiling = onCeiling;
        return onCeiling;
    }

    void SpawnSingle(float speed, bool onCeiling)
    {
        Obstacle obstacle;
        if (onCeiling)
        {
            obstacle = new Obstacle(PickNewKind(ceilingThings, ceilingThings.Length), GameConfig.ScreenWidth);
        }
        else if (random.Next(100) < dogChance)
        {
            // dogChance is out of 100 and counts only for single obstacles on the street.
            float startTime = (float)random.NextDouble() * Dog.BarkEvery;
            obstacle = new Dog(PickNewKind(dogs, dogs.Length), GameConfig.ScreenWidth, startTime);
        }
        else
        {
            int count = streetThings.Length;
            if (speed < WidePitSpeed)
            {
                count = count - 1;      // leaves out the widest water pit
            }
            obstacle = new Obstacle(PickNewKind(streetThings, count), GameConfig.ScreenWidth);
        }

        obstacles.Add(obstacle);
        distanceUntilNextSpawn = obstacle.Kind.Width + PickGap(speed);
    }

    // A faster cat jumps farther, so the row gets longer with the speed.
    void SpawnLongRow(float speed, bool onCeiling)
    {
        ObstacleKind kind = longPit;
        int count = (int)(speed * 0.7f / longPit.Width) + 1;
        if (onCeiling)
        {
            kind = clothesLine;
            count = (int)(speed * 0.9f / clothesLine.Width) + 2;
        }

        for (int i = 0; i < count; i++)
        {
            obstacles.Add(new Obstacle(kind, GameConfig.ScreenWidth + i * kind.Width));
        }
        Remember(kind);
        distanceUntilNextSpawn = count * kind.Width + speed * 1.1f;
    }

    // Picks a random kind. If it is one of the last two that came, it picks again,
    // so the same obstacle does not come over and over.
    ObstacleKind PickNewKind(ObstacleKind[] kinds, int count)
    {
        ObstacleKind kind = kinds[random.Next(count)];
        while (CameRecently(kind)) kind = kinds[random.Next(count)];
        Remember(kind);
        return kind;
    }

    bool CameRecently(ObstacleKind kind)
    {
        return kind == lastKind || kind == kindBeforeLast;
    }

    void Remember(ObstacleKind kind)
    {
        kindBeforeLast = lastKind;
        lastKind = kind;
    }

    // The gap grows with the speed, so there is time to react. A random part is added.
    float PickGap(float speed)
    {
        float shortest = 120 + speed * 0.75f;
        float extra = (float)random.NextDouble() * speed * 0.9f;
        return shortest + extra;
    }

    // ===== COLLISION =====

    // The cat and every obstacle have a rectangle, and Intersects checks if two of
    // them overlap. Any does this for each obstacle in the list and returns true
    // if at least one overlaps. The part after => is the check.
    public bool IsTouching(Rectangle playerHitbox)
    {
        return obstacles.Any(obstacle => obstacle.GetHitbox().Intersects(playerHitbox));
    }

    public bool HasWaterBetween(float left, float right)
    {
        return obstacles.Any(obstacle => obstacle.Kind.IsWater && obstacle.X < right && obstacle.Right > left);
    }

    // ===== DRAW =====

    public void Draw()
    {
        foreach (Obstacle obstacle in obstacles) obstacle.Draw();
    }
}
