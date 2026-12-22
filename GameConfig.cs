// All numbers that shape the game are here, so they are easy to find and change.
// The class is static: it is used without creating an object. The values are
// const: they cannot change while the game runs.
public static class GameConfig
{
    public const string GameName = "MARSUPILAMI";    // no J and no Turkish letters

    public const float MaxWindowScale = 2;      // the window is at most 1800 x 1000

    public const int PictureScale = 2;          // a picture pixel is drawn 2 x 2 big

    public const int ScreenWidth = 900;
    public const int ScreenHeight = 500;
    public const float FloorY = 410;        // top edge of the floor
    public const float CeilingY = 90;       // bottom edge of the ceiling
    public const float PlayerX = 100;       // the cat stays here; the obstacles move past

    public const float StartSpeed = 330;       // pixels per second
    public const float Acceleration = 4;       // how much faster every second
    public const float MaxSpeed = 760;

    public const float EndScreenDelay = 0.6f;  // seconds without buttons after a level

    public const float MusicVolume = 0.3f;     // 0 = silent, 1 = full
}
