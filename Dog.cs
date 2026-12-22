// A dog is an obstacle too, so it inherits from Obstacle. The place, the movement,
// the drawing and the hit area come ready. The dog only adds its animation.
public class Dog : Obstacle
{
    public const float BarkEvery = 1.5f;       // seconds from one bark to the next
    const float FrameTime = 0.15f;      // seconds each drawing is shown
    const int BarkFrameCount = 3;

    float timer;                        // drives the animation

    public Dog(ObstacleKind kind, float x, float startTime) : base(kind, x)
    {
        timer = startTime;
    }

    // override replaces the virtual Update of Obstacle. base.Update still runs the
    // original, so the dog moves like every obstacle and then counts its own time.
    public override void Update(float deltaTime, float speed)
    {
        base.Update(deltaTime, speed);
        timer = timer + deltaTime;
    }

    // Blinks, moves its ear and barks (drawings 1, 2, 3), then stands still (drawing 0).
    protected override int GetFrame()
    {
        float time = timer % BarkEvery;
        if (time < FrameTime * BarkFrameCount)
        {
            return 1 + (int)(time / FrameTime);
        }
        return 0;
    }
}
