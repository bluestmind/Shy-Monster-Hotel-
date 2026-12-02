using UnityEngine;
using UnityEngine.UI;

public class Level3GameTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float totalTime = 120f;
    public Image timerFill;

    [Header("Game Managers")]
    public GameObject gameOverImage;
    public Level3WinManager winManager;
    public GameOverManager gameOverManager;

    private float currentTime;
    private bool isRunning = true;

    void Start()
    {
        currentTime = totalTime;
        isRunning = true;

        Time.timeScale = 1f;

        if (gameOverImage != null)
            gameOverImage.SetActive(false);
    }

    void Update()
    {
        if (!isRunning)
            return;

        currentTime -= Time.deltaTime;

        if (timerFill != null)
            timerFill.fillAmount = Mathf.Clamp01(currentTime / totalTime);

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            isRunning = false;

            if (winManager != null &&
                winManager.GetResolvedGuests() >= winManager.totalGuests)
            {
                return;
            }

            if (gameOverManager != null)
                gameOverManager.ShowGameOver();
            else
                Debug.LogError("GameOverManager is not connected!");
        }
    }

    public void StopTimer()
    {
        isRunning = false;
    }
}