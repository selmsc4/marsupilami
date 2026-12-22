// Knows the level, the goal score and how many dogs come.

using System;

public class LevelManager
{
    const int FirstGoal = 2000;           // the score that clears level 1

    // Everyone can read the level, but private set lets only this class change it.
    // So no other class can break it by mistake.
    public int Level { get; private set; }
    int goalScore;                        // reaching this score clears the level
    int startScore;                       // the score when this level began

    public void Reset()
    {
        Level = 1;
        goalScore = FirstGoal;
        startScore = 0;
    }

    // The goal doubles every level: 2000, 4000, 8000. The score is kept.
    public void GoToNextLevel(int score)
    {
        Level = Level + 1;
        goalScore = goalScore * 2;
        startScore = score;
    }

    public bool IsCleared(int score)
    {
        return score >= goalScore;
    }

    // How full the level bar is, from 0 to 1. Points from earlier levels are taken away,
    // so the bar starts empty. (float) keeps the decimals.
    public float GetProgress(int score)
    {
        return (float)(score - startScore) / (goalScore - startScore);
    }

    // No dogs in level 1, then 30, 40, 50 and at most 60 out of 100.
    public int GetDogChance()
    {
        if (Level == 1) return 0;
        return Math.Min(10 + Level * 10, 60);
    }
}
