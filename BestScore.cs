// Keeps the best score, also after the game is closed.

using System;
using System.IO;

public class BestScore
{
    public int Value { get; private set; }

    string folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Marsupilami");

    // The best score is in a small text file. If the file is missing or does not hold
    // a number, the score is 0 and the game does not crash.
    public void Load()
    {
        try
        {
            Value = int.Parse(File.ReadAllText(GetFilePath()));
        }
        catch (Exception)
        {
            Value = 0;
        }
    }

    public void Update(int score)
    {
        if (score > Value) Value = score;
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(GetFilePath(), Value.ToString());
        }
        catch (Exception)
        {
            // nothing to do: only the best score is not kept
        }
    }

    string GetFilePath()
    {
        return Path.Combine(folder, "best.txt");
    }
}
