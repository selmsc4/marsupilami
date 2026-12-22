// Loads and plays the four sounds and the background music.

using System;
using System.IO;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

public static class SoundBank
{
    public static SoundEffect Jump { get; private set; }
    public static SoundEffect Flip { get; private set; }
    public static SoundEffect Crash { get; private set; }
    public static SoundEffect Win { get; private set; }

    static Song music;

    public static void LoadContent()
    {
        try
        {
            Jump = LoadSound("jump.wav");
            Flip = LoadSound("flip.wav");
            Crash = LoadSound("crash.wav");
            Win = LoadSound("win.wav");
            LoadMusic("muzik.ogg");
        }
        catch (NoAudioHardwareException)
        {
            // This computer has no speakers or headphones: the game runs without sound.
        }
    }

    static SoundEffect LoadSound(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", "ses", fileName);
        return SoundEffect.FromFile(path);
    }

    static void LoadMusic(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", "ses", fileName);
        if (File.Exists(path))
        {
            music = Song.FromUri(fileName, new Uri(path));
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Volume = GameConfig.MusicVolume;
        }
    }

    // The music starts with a new run and repeats. CatGame pauses it with the game
    // and stops it after a crash or on the title screen.
    public static void StartMusic()
    {
        if (music != null) MediaPlayer.Play(music);
    }

    // Without speakers no sound is loaded, so there is nothing to play.
    public static void Play(SoundEffect sound)
    {
        if (sound != null) sound.Play();
    }
}
