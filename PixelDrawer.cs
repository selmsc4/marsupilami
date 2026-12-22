// Draws rectangles, pictures and the block letters.

using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public static class PixelDrawer
{
    public static SpriteBatch Batch { get; private set; }

    // One white pixel, stretched and colored to draw every rectangle.
    static Texture2D whitePixel;

    // The font is one picture with all letters side by side, in this order.
    const string Letters = "ABCDEFGHIKLMNOPQRSTUVWXYZ0123456789:/!";
    static Texture2D letterPicture;

    // ===== SETUP =====

    public static void Initialize(GraphicsDevice device)
    {
        Batch = new SpriteBatch(device);
        whitePixel = new Texture2D(device, 1, 1);
        whitePixel.SetData(new Color[] { Color.White });
        letterPicture = LoadPicture("yazi/harfler.png");
    }

    public static Texture2D LoadPicture(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", fileName);
        return Texture2D.FromFile(Batch.GraphicsDevice, path);
    }

    // ===== SHAPES AND PICTURES =====

    public static void Rect(float x, float y, float width, float height, Color color)
    {
        Batch.Draw(whitePixel, new Rectangle((int)x, (int)y, (int)width, (int)height), color);
    }

    public static void Picture(Texture2D picture, float x, float y)
    {
        Picture(picture, 0, picture.Width, x, y, false);
    }

    // Cuts one drawing out of a picture that holds several side by side.
    public static void Picture(Texture2D picture, int frame, int frameWidth, float x, float y, bool upsideDown)
    {
        SpriteEffects flip = SpriteEffects.None;
        if (upsideDown) flip = SpriteEffects.FlipVertically;
        Vector2 position = new Vector2((int)x, (int)y);
        Rectangle framePart = new Rectangle(frame * frameWidth, 0, frameWidth, picture.Height);
        Batch.Draw(picture, position, framePart, Color.White, 0, Vector2.Zero, GameConfig.PictureScale, flip, 0);
    }

    // ===== TEXT =====

    // Finds the place of each letter in the font picture, cuts it out and draws it bigger.
    // Each letter has a 6 x 5 pixel box there. A space is not in the picture, so nothing is drawn.
    public static void Text(string text, float x, float y, int pixelSize, Color color)
    {
        foreach (char letter in text)
        {
            int index = Letters.IndexOf(letter);
            int width = LetterWidth(letter);
            if (index >= 0)
            {
                Rectangle place = new Rectangle((int)x, (int)y, width * pixelSize, 5 * pixelSize);
                Batch.Draw(letterPicture, place, new Rectangle(index * 6, 0, width, 5), color);
            }
            x = x + (width + 1) * pixelSize;
        }
    }

    public static void TextCentered(string text, float centerX, float y, int pixelSize, Color color)
    {
        Text(text, centerX - TextWidth(text, pixelSize) / 2, y, pixelSize, color);
    }

    public static float TextWidth(string text, int pixelSize)
    {
        int squares = 0;
        foreach (char letter in text) squares = squares + LetterWidth(letter) + 1;
        return (squares - 1) * pixelSize;
    }

    static int LetterWidth(char letter)
    {
        if (letter == 'M' || letter == 'W') return 5;
        if (letter == 'N') return 4;
        return 3;
    }
}
