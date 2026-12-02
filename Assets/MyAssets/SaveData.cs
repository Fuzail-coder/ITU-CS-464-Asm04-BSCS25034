using UnityEngine;

// The only script that spells a PlayerPrefs key. Every read has a default.
// Replaces Save.cs: delete Save.cs (and Save.cs.meta) once this is in.
public static class SaveData
{
    public const int FirstLevel = 1;
    public const int LastLevel = 5;

    const string UnlockedKey = "unlocked";
    const string MusicKey = "MusicVolume";
    static string BestKey(int level) => "best" + level;

    // Highest level the player may play. Level 1 is always open (default 1).
    public static int Unlocked =>
        Mathf.Clamp(PlayerPrefs.GetInt(UnlockedKey, 1), FirstLevel, LastLevel);

    public static bool IsUnlocked(int level) => level <= Unlocked;

    // True once the player has beaten at least one level.
    public static bool HasProgress => Unlocked > FirstLevel;

    // Never locks a level again, and never goes past the last level.
    public static void Unlock(int level)
    {
        level = Mathf.Min(level, LastLevel);
        if (level <= Unlocked) return;
        PlayerPrefs.SetInt(UnlockedKey, level);
        PlayerPrefs.Save();
    }

    // Best (lowest) time for a level. HasKey first: 0 is a valid-looking time.
    public static bool TryGetBest(int level, out float time)
    {
        string key = BestKey(level);
        bool has = PlayerPrefs.HasKey(key);
        time = has ? PlayerPrefs.GetFloat(key) : 0f;
        return has;
    }

    // Saves the time only if it beats the old one. True means a new record.
    public static bool Record(int level, float time)
    {
        if (level < FirstLevel || level > LastLevel) return false;
        if (TryGetBest(level, out float best) && time >= best) return false;
        PlayerPrefs.SetFloat(BestKey(level), time);
        PlayerPrefs.Save();
        return true;
    }

    // Slider value 0.0001..1. A missing key means full volume, not silence.
    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat(MusicKey, 1f);
        set => PlayerPrefs.SetFloat(MusicKey, value);
    }

    public static float ToDecibels(float v) => Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f;

    // New Game: wipe level progress and best times, keep the volume setting.
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
        for (int i = FirstLevel; i <= LastLevel; i++) PlayerPrefs.DeleteKey(BestKey(i));
        PlayerPrefs.Save();
    }
}
