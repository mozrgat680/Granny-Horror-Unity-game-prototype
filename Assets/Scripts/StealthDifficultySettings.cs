using UnityEngine;

public enum StealthGameDifficulty
{
    Easy = 0,
    Normal = 1,
    Hard = 2,
    Extreme = 3
}

public static class StealthDifficultySettings
{
    private const string PreferenceKey = "GrannyPrototypeDifficulty";

    public static StealthGameDifficulty Current
    {
        get
        {
            int stored = PlayerPrefs.GetInt(PreferenceKey, (int)StealthGameDifficulty.Normal);
            return (StealthGameDifficulty)Mathf.Clamp(stored, 0, 3);
        }
    }

    public static void Set(StealthGameDifficulty value)
    {
        PlayerPrefs.SetInt(PreferenceKey, (int)value);
        PlayerPrefs.Save();
    }

    public static string DisplayName(StealthGameDifficulty value)
    {
        switch (value)
        {
            case StealthGameDifficulty.Easy: return "ЛЁГКАЯ";
            case StealthGameDifficulty.Hard: return "СЛОЖНАЯ";
            case StealthGameDifficulty.Extreme: return "ЭКСТРИМ";
            default: return "НОРМАЛЬНАЯ";
        }
    }
}