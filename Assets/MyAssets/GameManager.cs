using System.Collections;
using TMPro;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Menus")]
    [SerializeField] GameObject winFirstButton;
    [SerializeField] GameObject loseFirstButton;
    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject losePanel;
    [SerializeField] TMP_Text winTitle;

    [Header("Scene loading")]
    [SerializeField] LevelLoader loader;

    [Header("Game")]
    [SerializeField] int maxLives = 5;
    [SerializeField] int targetScore = 10;
    [SerializeField] int lives = 3;
    [SerializeField] float respawnDelay = 0.6f;
    [SerializeField] float spawnProtection = 1.5f;
    [SerializeField] Health player;
    [SerializeField] Transform respawnPoint;
    [SerializeField] TMP_Text scoreText;


    [Header("Timer")]
    [SerializeField] float timeLimit = 60f;
    [SerializeField] TMP_Text timerText;

    [Header("Heart")]
    [SerializeField] GameObject heartPrefab;
    [SerializeField] Transform[] heartSpawnPoints;

    GameObject heart;
    int score;
    float timeLeft;
    bool finished;

    public bool Finished => finished;

    void Awake()
    {
        Instance = this;
        if (loader == null) loader = FindFirstObjectByType<LevelLoader>();
    }

    void Start()
    {
        if (winPanel) winPanel.SetActive(false);
        if (losePanel) losePanel.SetActive(false);

        timeLeft = timeLimit;
        UpdateUI();
        UpdateTimerUI();
    }

    void Update()
    {
        if (finished || timeLimit <= 0f) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            UpdateTimerUI();
            Lose();
            return;
        }
        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        if (timerText == null) return;

        if (timeLimit <= 0f)
        {
            timerText.text = "";
            return;
        }

        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        timerText.text = $"Time: {minutes:00}:{seconds:00}";
        timerText.color = timeLeft <= 10f ? Color.red : Color.white;
    }

    public void AddScore(int amount)
    {
        if (finished) return;

        score += amount;
        UpdateUI();
        if (score >= targetScore) Win();
    }

    public void UpdateUI()
    {
        scoreText.text = $"Score: {score} / {targetScore}";
    }

    void CheckHeart()
    {
        if (lives != 1 || heart != null) return;
        if (heartPrefab == null || heartSpawnPoints.Length == 0) return;

        Transform p = heartSpawnPoints[Random.Range(0, heartSpawnPoints.Length)];
        heart = Instantiate(heartPrefab, p.position, Quaternion.identity);
    }

    public bool AddLife(int amount)
    {
        if (finished || lives >= maxLives) return false;

        lives = Mathf.Min(lives + amount, maxLives);
        UpdateUI();
        return true;
    }

    public void PlayerDied()
    {
        if (finished) return;

        lives--;
        UpdateUI();
        if (lives <= 0) Lose();
        else StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnDelay);
        Rigidbody body = player.GetComponent<Rigidbody>();
        body.position = respawnPoint.position;
        body.linearVelocity = Vector3.zero;
        player.Restore(spawnProtection);
    }

    void Win()
    {
        if (finished) return;
        finished = true;

        int level = gameObject.scene.buildIndex;
        float time = timeLimit > 0f ? timeLimit - timeLeft : Time.timeSinceLevelLoad;
        SaveData.Record(level, time);
        SaveData.Unlock(level + 1);

        bool lastLevel = level >= SaveData.LastLevel;
        if (winTitle != null) winTitle.text = lastLevel ? "You finished the game!" : "You Win";

        winPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(winFirstButton);
        Time.timeScale = 0f;
    }

    void Lose()
    {
        if (finished) return;
        finished = true;

        losePanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(loseFirstButton);
        Time.timeScale = 0f;
    }

    // ---- Buttons: kept so the existing OnClick wiring still works. All loading is LevelLoader's. ----

    public void Restart() => loader.Reload();
    public void MainMenu() => loader.LoadMenu();
    public void NextLevel() => loader.LoadNext();   // after Level 5 this leads to Credits

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}