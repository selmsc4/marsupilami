// The cat: jumping, flipping gravity, its hit area and its animations.

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class Player
{
    // ===== SETTINGS =====

    const float Height = 62;             // from the top of the picture to the feet
    const float Gravity = 2200;          // how fast the falling speed grows
    const float JumpSpeed = 700;         // how fast a jump starts
    const float DustDuration = 0.25f;    // seconds the landing dust is visible

    const int FrameWidth = 40;
    const int RunFrameCount = 4;
    const int JumpFrame = 4;
    const int FallFrame = 5;
    const int CrashFrame = 6;
    const float RunFrameTime = 0.09f;    // seconds each running drawing is shown

    // ===== STATE =====

    float y;                             // top edge of the cat
    bool isDead;
    float velocityY;                     // + moves down, - moves up
    int gravityDirection;                // 1 = pulled to the floor, -1 = pulled to the ceiling
    bool isOnGround;                     // standing on the floor or the ceiling
    bool hasFlippedInAir;                // only one flip per jump
    float runTimer;                      // drives the leg animation
    float dustTimer;                     // dust is drawn while this is above 0

    Texture2D picture;

    // ===== SETUP =====

    public Player()
    {
        Reset();
    }

    public void LoadContent()
    {
        picture = PixelDrawer.LoadPicture("kedi/kedi.png");
    }

    public void Reset()
    {
        y = GameConfig.FloorY - Height;
        velocityY = 0;
        gravityDirection = 1;
        isOnGround = true;
        hasFlippedInAir = false;
        isDead = false;
        runTimer = 0;
        dustTimer = 0;
    }

    // ===== UPDATE =====

    public void Update(float deltaTime, bool actionPressed)
    {
        // A jump gives the cat its full speed at once. On the screen y grows downwards,
        // so going up is a negative speed. It is multiplied by gravityDirection, so a
        // jump from the ceiling goes down.
        if (actionPressed && isOnGround)
        {
            velocityY = -JumpSpeed * gravityDirection;
            isOnGround = false;
            SoundBank.Play(SoundBank.Jump);
        }
        else if (actionPressed && hasFlippedInAir == false)
        {
            // Gravity turns around and the cat falls to the other side. hasFlippedInAir
            // allows this once per jump, and landing resets it.
            gravityDirection = -gravityDirection;
            velocityY = 0;
            hasFlippedInAir = true;
            SoundBank.Play(SoundBank.Flip);
        }

        // Gravity changes the speed and the speed changes the position, in every update.
        // So the cat gets slower on the way up and faster on the way down.
        velocityY = velocityY + Gravity * gravityDirection * deltaTime;
        y = y + velocityY * deltaTime;

        bool wasOnGround = isOnGround;
        isOnGround = false;

        // At the floor or the ceiling the cat is put exactly on the line and its speed is 0.
        if (gravityDirection == 1 && y + Height >= GameConfig.FloorY)
        {
            y = GameConfig.FloorY - Height;
            isOnGround = true;
        }
        if (gravityDirection == -1 && y <= GameConfig.CeilingY)
        {
            y = GameConfig.CeilingY;
            isOnGround = true;
        }
        if (isOnGround)
        {
            velocityY = 0;
            hasFlippedInAir = false;
        }

        if (isOnGround && wasOnGround == false) dustTimer = DustDuration;

        runTimer = runTimer + deltaTime;
        dustTimer = dustTimer - deltaTime;
    }

    public void Crash()
    {
        isDead = true;
    }

    // ===== COLLISION =====

    // Only the body counts, not the ears, the tail or the paws, so near misses are
    // fair. Upside down the ears are at the bottom, so the box moves up.
    public Rectangle GetHitbox()
    {
        int top = 20;                    // the ears are above this
        if (gravityDirection == -1)
        {
            top = 2;                     // upside down: the ears are at the bottom
        }
        return new Rectangle((int)GameConfig.PlayerX + 18, (int)y + top, 46, 40);
    }

    // ===== DRAW =====

    // The picture holds 7 drawings side by side. While running, the timer picks one
    // of the first 4, and % starts again after the last one.
    int GetFrame()
    {
        if (isDead) return CrashFrame;
        if (isOnGround)
        {
            return (int)(runTimer / RunFrameTime) % RunFrameCount;
        }

        // While the cat rises, its speed and gravity point in opposite directions.
        bool isRising = velocityY * gravityDirection < 0;
        if (isRising) return JumpFrame;
        return FallFrame;
    }

    public void Draw()
    {
        bool upsideDown = gravityDirection == -1;
        float pictureY = y;
        if (upsideDown) pictureY = y - GameConfig.PictureScale;
        PixelDrawer.Picture(picture, GetFrame(), FrameWidth, GameConfig.PlayerX, pictureY, upsideDown);

        if (dustTimer > 0)
        {
            float progress = 1 - dustTimer / DustDuration;    // 0 at the start, 1 at the end
            float size = 6 - progress * 4;
            DrawDust(28 - progress * 24, 56, size);
            DrawDust(38, 56 - progress * 8, size);
            DrawDust(48 + progress * 24, 56, size);
        }
    }

    void DrawDust(float offsetX, float offsetY, float size)
    {
        float dustY = y + offsetY;
        if (gravityDirection == -1) dustY = y + Height - offsetY - size;
        PixelDrawer.Rect(GameConfig.PlayerX + offsetX, dustY, size, size, Palette.InkLight);
    }
}
