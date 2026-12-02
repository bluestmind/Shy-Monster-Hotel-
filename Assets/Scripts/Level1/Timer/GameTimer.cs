using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public float totalTime = 30f;
    public int totalGuests = 9;

    public Image timerFill;
    public GameObject gameOverScreen;

    private float currentTime;
    private bool isRunning = true;

    void Start()
    {
        currentTime = totalTime;

        // Reset completed guests at the beginning
        PuzzleChecker.completedGuests = 0;

        // Hide Game Over screen
        gameOverScreen.SetActive(false);

        // Make sure time is running
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!isRunning)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            isRunning = false;

            // Check remaining guests
            if (PuzzleChecker.completedGuests < totalGuests)
            {
                gameOverScreen.SetActive(true);

                Time.timeScale = 0f;
            }
        }

        timerFill.fillAmount = currentTime / totalTime;
    }
}