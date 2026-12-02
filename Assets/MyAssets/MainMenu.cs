using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Put this on an object in the main menu scene and wire the buttons' OnClick events.
public class MainMenu : MonoBehaviour
{
    [SerializeField] Button continueButton;
    [SerializeField] GameObject newGameButton;
    [SerializeField] LevelLoader loader;

    void Awake()
    {
        if (loader == null) loader = FindFirstObjectByType<LevelLoader>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        continueButton.interactable = SaveData.HasProgress;

        // A button is selected as the menu opens, so the arrow keys and Enter work.
        GameObject first = continueButton.interactable ? continueButton.gameObject : newGameButton;
        if (first != null) EventSystem.current.SetSelectedGameObject(first);
    }

    public void NewGame()
    {
        SaveData.ResetProgress();
        loader.Load(SaveData.FirstLevel);
    }

    public void Continue() => loader.Load(SaveData.Unlocked);

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}