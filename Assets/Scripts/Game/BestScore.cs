using UnityEngine;

public static class BestScore
{
    public const string Key = "StandDeTir.BestScore";

    public static int Get()
    {
        return PlayerPrefs.GetInt(Key, 0);
    }

    public static bool Submit(int score)
    {
        if (score <= Get())
        {
            return false;
        }
        PlayerPrefs.SetInt(Key, score);
        PlayerPrefs.Save();
        return true;
    }
}
