using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Put this on an object in the main menu scene and wire the buttons' OnClick events.
public class MainMenu : MonoBehaviour
{
    [SerializeField] Button continueButton;

    void Start()
    {
        Time.timeScale = 1f;
        // Hide the option when there is nothing to continue.
        continueButton.interactable = Save.HasProgress;
    }

    public void NewGame()
    {
        Save.ResetProgress();
        SceneManager.LoadScene(1);          // Level1
    }

    public void Continue()
    {
        SceneManager.LoadScene(Save.Unlocked);
    }

    public void Quit()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }
}
