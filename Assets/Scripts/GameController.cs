using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

public class GameController : MonoBehaviour
{
    [Header("Timer UI")]
    [SerializeField] private TMP_Text timerText;

    [Header("Win Screen UI")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text finalTimeText;
    [SerializeField] private TMP_Text levelCoinsText;
    [SerializeField] private TMP_Text totalCoinsText;

    [Header("Level Management")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int totalLevels = 4;

    private float elapsedTime = 0f;

    private bool timerStarted = false;
    private bool gameFinished = false;

    void Start()
    {
        // Hide win screen at the beginning
        winPanel.SetActive(false);

        // Display initial timer
        timerText.text = "Time: 00:00.00";
    }

    void Update()
    {
        // Only count time after touching Start
        if (timerStarted && !gameFinished)
        {
            elapsedTime += Time.deltaTime;

            timerText.text = "Time: " + FormatTime(elapsedTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Start the timer
        if (other.CompareTag("Start") && !timerStarted)
        {
            timerStarted = true;

            Debug.Log("Timer Started!");
        }

        // Finish the level
        if (other.CompareTag("Finish") && timerStarted && !gameFinished)
        {
            FinishGame();
        }
    }

    private void UnlockNextLevel()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (currentLevel >= unlockedLevel)
        {
            PlayerPrefs.SetInt("UnlockedLevel", currentLevel + 1);
            PlayerPrefs.Save();
        }
    }

    private void FinishGame()
    {
        gameFinished = true;
        timerStarted = false;

        UnlockNextLevel();

        // Display final time
        string finalTime = FormatTime(elapsedTime);

        finalTimeText.text = "Your Time: " + finalTime;

        // Bank collected coins
        CoinManager.Instance.BankCoins();

        // Display coin rewards
        levelCoinsText.text =
            "Coins Collected: " +
            CoinManager.Instance.GetCurrentCoins();

        totalCoinsText.text =
            "Total Coins: " +
            CoinManager.Instance.GetTotalCoins();

        // Show win screen
        winPanel.SetActive(true);

        // Unlock cursor
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Time.timeScale = 0f;

        Debug.Log("You Win! Final Time: " + finalTime);
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int milliseconds = Mathf.FloorToInt((time * 1000f) % 1000f);

        return string.Format(
            "{0:00}:{1:00}.{2:000}",
            minutes,
            seconds,
            milliseconds
        );
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;

        if (currentLevel < totalLevels)
        {
            currentLevel++;

            SceneManager.LoadScene("Level" + currentLevel);
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif

        Debug.Log("Game Quit");
    }
}
