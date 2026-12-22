// One obstacle on the screen: it moves, draws itself and knows where it hurts.

using Microsoft.Xna.Framework;

public class Obstacle
{
    // Everyone can read the place, only the obstacle itself changes it.
    public float X { get; private set; }                // left edge on screen
    public ObstacleKind Kind { get; private set; }

    public float Right
    {
        get { return X + Kind.Width; }
    }

    public Obstacle(ObstacleKind kind, float x)
    {
        Kind = kind;
        X = x;
    }

    // virtual lets a child class change this method, and Dog does.
    public virtual void Update(float deltaTime, float speed)
    {
        X = X - speed * deltaTime;
    }

    protected virtual int GetFrame()
    {
        return 0;
    }

    public void Draw()
    {
        PixelDrawer.Picture(Kind.Picture, GetFrame(), Kind.FrameWidth, X, Kind.Y, false);
    }

    public Rectangle GetHitbox()
    {
        int scale = GameConfig.PictureScale;
        Rectangle hurt = Kind.HurtArea;
        return new Rectangle((int)X + hurt.X * scale, (int)Kind.Y + hurt.Y * scale,
                             hurt.Width * scale, hurt.Height * scale);
    }
}
