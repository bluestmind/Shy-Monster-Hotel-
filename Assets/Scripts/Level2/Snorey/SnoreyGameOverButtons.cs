using UnityEngine;
using UnityEngine.SceneManagement;

public class SnoreyGameOverButtons : MonoBehaviour
{
    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level2");
    }
}