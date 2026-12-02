using UnityEngine;
using UnityEngine.EventSystems;

// On the Credits scene. A Back button (and an optional timer) leads to the menu.
public class Credits : MonoBehaviour
{
    [SerializeField] LevelLoader loader;
    [SerializeField] GameObject backButton;
    [SerializeField] float autoReturnSeconds = 0f;   // 0 = wait for the button

    void Awake()
    {
        if (loader == null) loader = FindFirstObjectByType<LevelLoader>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (backButton != null) EventSystem.current.SetSelectedGameObject(backButton);
        if (autoReturnSeconds > 0f) Invoke(nameof(Back), autoReturnSeconds);
    }

    public void Back() => loader.LoadMenu();
}
