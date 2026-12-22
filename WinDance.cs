// Three cats dancing on the win screen.

using Microsoft.Xna.Framework.Graphics;

public class WinDance
{
    const int FrameWidth = 60;
    const int FrameCount = 8;
    const float FrameTime = 0.05f;       // seconds each drawing is shown
    const float CatSpacing = 160;        // from the middle of one cat to the middle of the next

    Texture2D picture;

    public void LoadContent()
    {
        picture = PixelDrawer.LoadPicture("kazanma/kedi-dans.png");
    }

    // The picture holds 8 drawings side by side. The time picks one, and % starts
    // again after the last. The side cats are one drawing ahead and one behind.
    public void Draw(float time)
    {
        int frame = (int)(time / FrameTime);
        float middle = GameConfig.ScreenWidth / 2f;

        DrawCat(middle - CatSpacing, frame + 1);
        DrawCat(middle, frame);
        DrawCat(middle + CatSpacing, frame + FrameCount - 1);
    }

    void DrawCat(float centerX, int frame)
    {
        int scale = GameConfig.PictureScale;
        float x = centerX - FrameWidth * scale / 2;
        float y = GameConfig.FloorY - 56 * scale;     // the feet are in row 56 of the picture
        PixelDrawer.Picture(picture, frame % FrameCount, FrameWidth, x, y, false);
    }
}
