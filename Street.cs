// The background: street, ceiling, grass, power lines, trees and moon.

using Microsoft.Xna.Framework.Graphics;

public class Street
{
    // Far things move slower, and that makes them look far away.
    const float FarSpeed = 0.3f;        // 30% of the running speed
    const float TreeSpacing = 1300;
    const float GrassSpacing = 310;

    float scrollOffset;                 // how far the cat has run

    Texture2D ground;
    Texture2D ceiling;
    Texture2D powerLines;
    Texture2D tree;
    Texture2D moon;
    Texture2D grass1;
    Texture2D grass2;

    public void LoadContent()
    {
        ground = PixelDrawer.LoadPicture("yer/zemin.png");
        ceiling = PixelDrawer.LoadPicture("tavan/tavan.png");
        powerLines = PixelDrawer.LoadPicture("arka-plan/teller.png");
        tree = PixelDrawer.LoadPicture("arka-plan/agac.png");
        moon = PixelDrawer.LoadPicture("arka-plan/ay.png");
        grass1 = PixelDrawer.LoadPicture("yer/cimen-1.png");
        grass2 = PixelDrawer.LoadPicture("yer/cimen-2.png");
    }

    public void Update(float deltaTime, float speed)
    {
        scrollOffset = scrollOffset + speed * deltaTime;
    }

    public void Draw(ObstacleManager obstacles, bool isTitleScreen)
    {
        int scale = GameConfig.PictureScale;
        float floorY = GameConfig.FloorY;
        float farOffset = scrollOffset * FarSpeed;

        if (isTitleScreen == false) PixelDrawer.Picture(moon, 745, GameConfig.CeilingY + 34);
        DrawRepeating(powerLines, farOffset, powerLines.Width * scale, floorY - 78 * scale);
        DrawRepeating(tree, farOffset, TreeSpacing, floorY - tree.Height * scale);
        if (isTitleScreen)
        {
            PixelDrawer.Rect(0, 0, GameConfig.ScreenWidth, GameConfig.ScreenHeight, Palette.Overlay);
        }

        DrawRepeating(ground, scrollOffset, ground.Width * scale, floorY - 1 * scale);
        DrawRepeating(ceiling, scrollOffset, ceiling.Width * scale, GameConfig.CeilingY - 9 * scale);

        DrawGrass(obstacles, grass1, scrollOffset);
        DrawGrass(obstacles, grass2, scrollOffset + GrassSpacing * 0.6f);
    }

    // The same picture is drawn side by side until the screen is full. After moving one
    // full picture to the left, % starts again at 0, so the street looks endless.
    void DrawRepeating(Texture2D picture, float offset, float spacing, float y)
    {
        for (float x = -(offset % spacing); x < GameConfig.ScreenWidth; x = x + spacing)
        {
            PixelDrawer.Picture(picture, x, y);
        }
    }

    void DrawGrass(ObstacleManager obstacles, Texture2D grass, float offset)
    {
        float width = grass.Width * GameConfig.PictureScale;
        float y = GameConfig.FloorY - grass.Height * GameConfig.PictureScale;
        for (float x = -(offset % GrassSpacing); x < GameConfig.ScreenWidth; x = x + GrassSpacing)
        {
            if (obstacles.HasWaterBetween(x, x + width) == false) PixelDrawer.Picture(grass, x, y);
        }
    }
}
