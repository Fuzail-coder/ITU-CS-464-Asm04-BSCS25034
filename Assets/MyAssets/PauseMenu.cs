using UnityEngine;
using UnityEngine.EventSystems;

// Put this on an object that stays ACTIVE (the Canvas or the HUD root),
// NOT on the pause panel: a disabled object's Update never runs, so Esc couldn't reopen it.
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] GameObject panel;        // the pause panel (starts hidden)
    [SerializeField] GameObject firstButton;  // the Resume button
    [SerializeField] LevelLoader loader;      // the scene's LevelLoader

    void Awake()
    {
        IsPaused = false;                     // statics survive a load: start clean
        if (panel) panel.SetActive(false);
    }

    void OnDestroy() => IsPaused = false;

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        // No pausing over the win or game-over screen.
        if (GameManager.Instance != null && GameManager.Instance.Finished) return;

        if (IsPaused) Resume(); else Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        panel.SetActive(true);

        // Select a button as the menu opens, so the arrow keys and Enter work at once.
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstButton);
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        panel.SetActive(false);
    }

    public void Restart()
    {
        Resume();              // before every load, or the restart comes back frozen or silent
        loader.Reload();
    }

    public void QuitToMenu()
    {
        Resume();
        loader.LoadMenu();
    }
}