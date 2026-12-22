using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// One kind of obstacle: its picture and its sizes. All boxes share one ObstacleKind.
public class ObstacleKind
{
    public Texture2D Picture { get; private set; }
    public int FrameWidth { get; private set; }         // width of one drawing inside the picture file
    public float Y { get; private set; }                // top edge of the picture on screen
    public Rectangle HurtArea { get; private set; }     // the part that counts as a hit, in picture pixels
    public bool IsWater { get; private set; }           // no grass grows on water

    public float Width
    {
        get { return FrameWidth * GameConfig.PictureScale; }
    }

    public ObstacleKind(Texture2D picture, int frameWidth, float y, Rectangle hurtArea, bool isWater)
    {
        Picture = picture;
        FrameWidth = frameWidth;
        Y = y;
        HurtArea = hurtArea;
        IsWater = isWater;
    }
}
