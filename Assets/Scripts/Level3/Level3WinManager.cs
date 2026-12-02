using UnityEngine;

public class Level3WinManager : MonoBehaviour
{
    [Header("Win Settings")]
    public GameObject youWinImage;
    public int totalGuests = 24;

    private int resolvedGuests = 0;
    private bool hasWon = false;

    private HeartManager heartManager;

    void Start()
    {
        heartManager = FindObjectOfType<HeartManager>();

        if (youWinImage != null)
            youWinImage.SetActive(false);
    }

    public void GuestResolved()
    {
        if (hasWon)
            return;

        resolvedGuests++;

        Debug.Log("Resolved guests: " + resolvedGuests);

        if (resolvedGuests >= totalGuests &&
            heartManager != null &&
            heartManager.GetCurrentHearts() > 0)
        {
            ShowWin();
        }
    }

    public int GetResolvedGuests()
    {
        return resolvedGuests;
    }

    private void ShowWin()
    {
        if (hasWon)
            return;

        hasWon = true;

        if (youWinImage != null)
            youWinImage.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("YOU WIN!");
    }
}