using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

// The game is always on exactly one of these screens. One variable holds it,
// so two screens can never be on at the same time.
public enum GameState
{
    Title,
    Playing,
    Paused,
    LevelCleared,
    Lost
}

// MonoGame calls Update about 60 times per second to move and check things, then
// Draw to show them. On a slow computer Update can run a few times before one Draw.
public class CatGame : Game
{
    // ===== STATE =====

    GraphicsDeviceManager graphics;
    GameState state = GameState.Title;

    // Each part of the game has its own class. CatGame only tells it when to work.
    Player player = new Player();
    ObstacleManager obstacles = new ObstacleManager();
    Street street = new Street();
    WinDance winDance = new WinDance();
    LevelManager levels = new LevelManager();
    InputHandler input = new InputHandler();
    BestScore best = new BestScore();

    float windowScale;  // how many times bigger the window is than the drawing size
    float speed;        // how fast the street moves, in pixels per second
    float score;
    float endTimer;     // seconds since the level was cleared or lost

    // ===== SETUP =====

    public CatGame()
    {
        graphics = new GraphicsDeviceManager(this);
        windowScale = FindWindowScale();
        graphics.PreferredBackBufferWidth = (int)(GameConfig.ScreenWidth * windowScale);
        graphics.PreferredBackBufferHeight = (int)(GameConfig.ScreenHeight * windowScale);
        Window.Title = GameConfig.GameName;
        IsMouseVisible = true;

        // After a freeze MonoGame runs many updates to catch up. This limits it to 3.
        MaxElapsedTime = TimeSpan.FromSeconds(0.05);
    }

    float FindWindowScale()
    {
        DisplayMode monitor = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
        float scale = GameConfig.MaxWindowScale;
        scale = Math.Min(scale, (float)monitor.Width / GameConfig.ScreenWidth);
        scale = Math.Min(scale, (float)(monitor.Height - 100) / GameConfig.ScreenHeight);   // 100: title bar and taskbar
        scale = (int)(scale * 2) / 2f;      // rounds down to a half: 1, 1.5 or 2
        return Math.Max(scale, 1);
    }

    // Pictures and sounds are loaded once, when the game opens.
    protected override void LoadContent()
    {
        PixelDrawer.Initialize(GraphicsDevice);
        player.LoadContent();
        obstacles.LoadContent();
        street.LoadContent();
        winDance.LoadContent();
        SoundBank.LoadContent();
        best.Load();
    }

    // ===== SCREEN CHANGES =====

    void StartNewRun()
    {
        levels.Reset();
        score = 0;
        speed = GameConfig.StartSpeed;
        SoundBank.StartMusic();
        StartLevel();
    }

    void StartLevel()
    {
        state = GameState.Playing;
        player.Reset();
        obstacles.Reset(levels.GetDogChance());
    }

    void GoToTitle()
    {
        state = GameState.Title;
        MediaPlayer.Stop();
        player.Reset();
        obstacles.Reset(0);
        best.Save();
    }

    void EndLevel(GameState result)
    {
        state = result;
        endTimer = 0;
        best.Save();
    }

    protected override void OnExiting(object sender, ExitingEventArgs args)
    {
        best.Save();
        base.OnExiting(sender, args);
    }

    // ===== UPDATE =====

    protected override void Update(GameTime gameTime)
    {
        // The seconds one update takes: here always 1/60. Every speed is multiplied
        // by it, so a speed means pixels per second and not pixels per update.
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        input.Update(IsActive, GraphicsDevice.Viewport.Bounds);
        endTimer = endTimer + deltaTime;

        // Another window is in front: the game and the music stop until the button is pressed.
        if (state == GameState.Playing && IsActive == false)
        {
            state = GameState.Paused;
            MediaPlayer.Pause();
        }

        // The buttons do different things on each screen: start, continue, next level or
        // back to the title. After a level ends they wait 0.6 seconds, so nobody skips it.
        if (state == GameState.Playing)
        {
            UpdatePlaying(deltaTime);
        }
        else if (state == GameState.Paused && input.ActionPressed)
        {
            state = GameState.Playing;
            MediaPlayer.Resume();
        }
        else if ((state == GameState.LevelCleared || state == GameState.Lost) && endTimer < GameConfig.EndScreenDelay)
        {
            return;             // too early
        }
        else if (input.ActionPressed && state == GameState.LevelCleared)
        {
            levels.GoToNextLevel((int)score);
            StartLevel();
        }
        else if (input.ActionPressed)
        {
            StartNewRun();      // on the title and lose screens
        }
        else if (input.BackPressed)
        {
            GoToTitle();        // Esc
        }
    }

    void UpdatePlaying(float deltaTime)
    {
        if (input.BackPressed)
        {
            GoToTitle();
            return;
        }

        player.Update(deltaTime, input.ActionPressed);
        obstacles.Update(deltaTime, speed);
        street.Update(deltaTime, speed);

        // The game gets faster every second, up to MaxSpeed. A new level keeps the
        // speed of the last one, so the game never slows down.
        speed = speed + GameConfig.Acceleration * deltaTime;
        if (speed > GameConfig.MaxSpeed) speed = GameConfig.MaxSpeed;

        // The score grows with the distance the cat has run.
        score = score + speed * deltaTime / 10;
        best.Update((int)score);

        // Hitting an obstacle loses the run, reaching the goal score clears the level.
        // The crash is checked first, so it counts if both happen together.
        if (obstacles.IsTouching(player.GetHitbox()))
        {
            player.Crash();
            MediaPlayer.Stop();
            SoundBank.Play(SoundBank.Crash);
            EndLevel(GameState.Lost);
        }
        else if (levels.IsCleared((int)score))
        {
            SoundBank.Play(SoundBank.Win);
            EndLevel(GameState.LevelCleared);
        }
    }

    // ===== DRAW =====

    protected override void Draw(GameTime gameTime)
    {
        // Drawn from back to front: later things cover earlier ones.
        GraphicsDevice.Clear(Palette.Paper);

        // Everything is placed on 900 x 500 and made bigger here. PointClamp keeps it sharp.
        Matrix zoom = Matrix.CreateScale(windowScale, windowScale, 1);
        PixelDrawer.Batch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: zoom);

        street.Draw(obstacles, state == GameState.Title);
        if (state != GameState.LevelCleared)
        {
            obstacles.Draw();
            player.Draw();
        }

        if (state == GameState.Title) Hud.DrawTitleScreen(best.Value);
        if (state == GameState.Playing || state == GameState.Paused)
        {
            Hud.DrawPlayingHud((int)score, best.Value, levels.Level, levels.GetProgress((int)score));
        }
        if (state == GameState.Paused) Hud.DrawPauseText();
        if (state == GameState.Lost) Hud.DrawLostScreen((int)score, best.Value, levels.Level);
        if (state == GameState.LevelCleared)
        {
            Hud.DrawClearedScreen((int)score, best.Value, levels.Level);
            winDance.Draw(endTimer);
        }

        PixelDrawer.Batch.End();
    }
}
