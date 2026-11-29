using UnityEngine;

// All PlayerPrefs access lives here, so every read has a default in one place.
public static class Save
{
    const string UnlockedKey = "unlocked";
    const string MusicKey = "MusicVolume";
    const int LastLevel = 5;

    // Highest level the player may play. Level 1 is always open.
    public static int Unlocked => PlayerPrefs.GetInt(UnlockedKey, 1);

    public static void Unlock(int level)
    {
        level = Mathf.Min(level, LastLevel);
        if (level <= Unlocked) return;          // never lock a level again
        PlayerPrefs.SetInt(UnlockedKey, level);
        PlayerPrefs.Save();
    }

    // Slider value 0.0001..1. Missing key means full volume, not silence.
    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat(MusicKey, 1f);
        set => PlayerPrefs.SetFloat(MusicKey, value);
    }

    // True once the player has beaten at least one level.
    public static bool HasProgress => Unlocked > 1;

    // New Game: wipe level progress and best times, keep the volume setting.
    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
        for (int i = 1; i <= LastLevel; i++) PlayerPrefs.DeleteKey("best" + i);
        PlayerPrefs.Save();
    }

    public static float ToDecibels(float v) => Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f;

    // Best time (seconds taken, lower is better) for a level.
    public static bool TryGetBest(int level, out float time)
    {
        string key = "best" + level;
        time = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetFloat(key) : 0f;
        return PlayerPrefs.HasKey(key);
    }

    // Returns true if this run is a new record.
    public static bool SubmitBest(int level, float time)
    {
        if (TryGetBest(level, out float best) && time >= best) return false;
        PlayerPrefs.SetFloat("best" + level, time);
        PlayerPrefs.Save();
        return true;
    }
}
