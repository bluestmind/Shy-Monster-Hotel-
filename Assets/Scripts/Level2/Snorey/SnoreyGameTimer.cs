using UnityEngine;
using UnityEngine.UI;

public class SnoreyGameTimer : MonoBehaviour
{
    [Header("Game Settings")]
    public float totalTime = 90f;
    public int requiredGuests = 13;

    [Header("UI")]
    public Image timerFill;

    [Header("Managers")]
    public GameOverManager gameOverManager;
    public Level2WinManager winManager;

    private float currentTime;
    private int rescuedGuests = 0;
    private bool isRunning = true;
    private bool gameFinished = false;

    void Start()
    {
        currentTime = totalTime;

        if (timerFill != null)
            timerFill.fillAmount = 1f;

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!isRunning || gameFinished)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0f)
        {
            currentTime = 0f;
            isRunning = false;
            gameFinished = true;

            if (rescuedGuests < requiredGuests)
            {
                Debug.Log("TIME OVER! GAME OVER!");

                if (gameOverManager != null)
                    gameOverManager.ShowGameOver();
            }
        }

        if (timerFill != null)
            timerFill.fillAmount = currentTime / totalTime;
    }

    public void GuestSaved()
    {
        if (gameFinished)
            return;

        rescuedGuests++;

        Debug.Log("Rescued guests: " +
            rescuedGuests + " / " + requiredGuests);

        if (winManager != null)
            winManager.GuestSaved();

        if (rescuedGuests >= requiredGuests)
        {
            gameFinished = true;
            isRunning = false;

            Debug.Log("13 GUESTS SAVED! YOU WIN!");
        }
    }
}