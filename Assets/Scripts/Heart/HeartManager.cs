using UnityEngine;
using UnityEngine.UI;

public class HeartManager : MonoBehaviour
{
    public Image[] hearts;
    public GameOverManager gameOverManager;

    private int currentHearts = 3;

    public void LoseHeart()
    {
        if (currentHearts <= 0)
            return;

        currentHearts--;

        hearts[currentHearts].enabled = false;

        Debug.Log("Remaining hearts: " + currentHearts);

        if (currentHearts <= 0)
        {
            Debug.Log("All hearts lost!");

            if (gameOverManager != null)
            {
                gameOverManager.ShowGameOver();
            }
            else
            {
                Debug.LogError("Game Over Manager is NOT connected!");
            }
        }
    }

    public int GetCurrentHearts()
    {
        return currentHearts;
    }
}