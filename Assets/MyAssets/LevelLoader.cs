using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The only script that loads a scene. Put one on an ACTIVE object in every scene
// (MainMenu, Level1-5, Credits). It is destroyed and made again on every load.
public class LevelLoader : MonoBehaviour
{
    [Header("Loading screen (optional)")]
    [SerializeField] GameObject loadingScreen;   // panel, shown while loading
    [SerializeField] Image bar;                  // Image Type: Filled, Horizontal

    [Header("Scene list")]
    [SerializeField] float minLoadTime = 1f;     // the bar takes at least this long to fill
    [SerializeField] int menuIndex = 0;
    [SerializeField] int creditsIndex = 6;       // after Credits, LoadNext wraps to the menu
    [SerializeField] float holdAtFull = 0.25f;   // lets the bar be seen reaching 100%

    bool loading;

    void Awake()
    {
        if (loadingScreen) loadingScreen.SetActive(false);
    }

    public void LoadNext()
    {
        int i = gameObject.scene.buildIndex;
        Load(i >= creditsIndex ? menuIndex : i + 1);
    }

    public void Reload() => Load(gameObject.scene.buildIndex);
    public void LoadMenu() => Load(menuIndex);
    public void LoadCredits() => Load(creditsIndex);
    public void Load(int index)
    {
        if (loading) return;
        if (index < 0 || index >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError($"LevelLoader: scene {index} is not in the Scene List " +
                           $"(it has {SceneManager.sceneCountInBuildSettings} scenes).", this);
            return;
        }

        loading = true;
        Time.timeScale = 1f;          // a load from a paused or finished level must not stay frozen
        AudioListener.pause = false;  // same for audio
        StartCoroutine(LoadRoutine(index));
    }

    IEnumerator LoadRoutine(int index)
    {
        if (loadingScreen) loadingScreen.SetActive(true);
        if (bar) bar.fillAmount = 0f;

        AsyncOperation op = SceneManager.LoadSceneAsync(index);
        op.allowSceneActivation = false;          // hold at 90% so the bar can reach 100%

        float shown = 0f;
        while (shown < 1f)
        {
            float target = Mathf.Clamp01(op.progress / 0.9f);          // real progress
            shown = Mathf.MoveTowards(shown, target,
                                      Time.unscaledDeltaTime / minLoadTime); // never faster than minLoadTime
            if (bar) bar.fillAmount = shown;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(holdAtFull);
        op.allowSceneActivation = true;
    }
}
