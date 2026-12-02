using UnityEngine;

public class Level1WinManager : MonoBehaviour
{
    public GameObject youWinPanel;
    public int totalGuests = 9;

    private int savedGuests = 0;
    private bool hasWon = false;

    void Start()
    {
        if (youWinPanel != null)
            youWinPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void GuestSaved()
    {
        if (hasWon)
            return;

        savedGuests++;

        Debug.Log("Saved Poofs: " + savedGuests);

        if (savedGuests >= totalGuests)
        {
            ShowWin();
        }
    }

    void ShowWin()
    {
        if (hasWon)
            return;

        hasWon = true;

        if (youWinPanel != null)
            youWinPanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("LEVEL 1 COMPLETED!");
    }
}