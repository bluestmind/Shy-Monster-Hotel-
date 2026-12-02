using UnityEngine;
using UnityEngine.SceneManagement;

public class Level2WinManager : MonoBehaviour
{
    public GameObject victoryPanel;

    public int requiredGuests = 13;

    private int savedGuests = 0;
    private bool hasWon = false;

    private HeartManager heartManager;

    void Start()
    {
        heartManager = FindFirstObjectByType<HeartManager>();

        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    public void GuestSaved()
    {
        if (hasWon)
            return;

        savedGuests++;

        Debug.Log("Saved guests: " + savedGuests + " / 13");

        if (savedGuests >= requiredGuests &&
            heartManager != null &&
            heartManager.GetCurrentHearts() > 0)
        {
            ShowVictory();
        }
    }

    private void ShowVictory()
    {
        if (hasWon)
            return;

        hasWon = true;

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("LEVEL 2 COMPLETED!");
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level3");
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}