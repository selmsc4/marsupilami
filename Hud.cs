// All texts on the screen and the level bar.

public static class Hud
{
    const float CenterX = GameConfig.ScreenWidth / 2f;

    // ===== TITLE SCREEN =====

    public static void DrawTitleScreen(int bestScore)
    {
        PixelDrawer.TextCentered(GameConfig.GameName, CenterX, 165, 10, Palette.Ink);
        PixelDrawer.TextCentered("FILL THE BAR TO CLEAR THE LEVEL: DO NOT TOUCH ANYTHING!", CenterX, 250, 3, Palette.InkLight);
        PixelDrawer.TextCentered("SPACE / CLICK: LEAP", CenterX, 275, 3, Palette.InkLight);
        PixelDrawer.TextCentered("PRESS AGAIN IN THE AIR: FLIP GRAVITY", CenterX, 295, 3, Palette.InkLight);
        PixelDrawer.TextCentered("PRESS SPACE TO START", CenterX, 330, 4, Palette.Ink);
        PixelDrawer.TextCentered("BEST " + FiveDigits(bestScore), CenterX, 30, 3, Palette.InkLight);
    }

    // ===== PLAYING =====

    public static void DrawPlayingHud(int score, int bestScore, int level, float levelProgress)
    {
        PixelDrawer.TextCentered("LEVEL " + level, CenterX, 12, 3, Palette.Ink);
        PixelDrawer.Rect(CenterX - 120, 34, 240, 10, Palette.BarEmpty);
        PixelDrawer.Rect(CenterX - 120, 34, 240 * levelProgress, 10, Palette.Ink);

        int pointsSinceHundred = score % 100;
        bool isBlinking = score >= 100 && pointsSinceHundred < 30;
        bool isHidden = isBlinking && pointsSinceHundred / 5 % 2 == 1;
        if (isHidden == false)
        {
            PixelDrawer.Text("SCORE " + FiveDigits(score), 20, 22, 4, Palette.Ink);
        }

        string best = "BEST " + FiveDigits(bestScore);
        PixelDrawer.Text(best, GameConfig.ScreenWidth - 20 - PixelDrawer.TextWidth(best, 4), 22, 4, Palette.Ink);
    }

    // ===== PAUSE =====

    public static void DrawPauseText()
    {
        PixelDrawer.Rect(0, 0, GameConfig.ScreenWidth, GameConfig.ScreenHeight, Palette.Overlay);
        PixelDrawer.TextCentered("PAUSED", CenterX, 180, 8, Palette.Ink);
        PixelDrawer.TextCentered("SPACE: CONTINUE", CenterX, 250, 4, Palette.Ink);
        PixelDrawer.TextCentered("ESC: BACK TO TITLE", CenterX, 278, 3, Palette.InkLight);
    }

    // ===== END SCREENS =====

    public static void DrawClearedScreen(int score, int bestScore, int level)
    {
        DrawEndScreen(108, "YOU WIN!", "LEVEL " + level + " CLEARED", "SPACE: NEXT LEVEL", score, bestScore);
    }

    public static void DrawLostScreen(int score, int bestScore, int level)
    {
        DrawEndScreen(160, "YOU CRASHED!", "LEVEL " + level, "SPACE: PLAY AGAIN", score, bestScore);
    }

    static void DrawEndScreen(float top, string title, string levelText, string actionText, int score, int bestScore)
    {
        PixelDrawer.Rect(0, 0, GameConfig.ScreenWidth, GameConfig.ScreenHeight, Palette.Overlay);
        PixelDrawer.TextCentered(title, CenterX, top, 8, Palette.Ink);
        PixelDrawer.TextCentered(levelText, CenterX, top + 55, 4, Palette.Ink);
        PixelDrawer.TextCentered("SCORE " + FiveDigits(score) + "   BEST " + FiveDigits(bestScore), CenterX, top + 85, 4, Palette.Ink);
        PixelDrawer.TextCentered(actionText, CenterX, top + 130, 4, Palette.Ink);
        PixelDrawer.TextCentered("ESC: BACK TO TITLE", CenterX, top + 158, 3, Palette.InkLight);
    }

    // ===== HELPERS =====

    static string FiveDigits(int number)
    {
        return number.ToString("D5");
    }
}
