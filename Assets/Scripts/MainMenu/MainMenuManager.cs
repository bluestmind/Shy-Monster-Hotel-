using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Open Help page
    public void OpenHelp()
    {
        SceneManager.LoadScene("HelpScene");
    }

    // Open Design Team page
    public void OpenDesignTeam()
    {
        SceneManager.LoadScene("DesignTeamScene");
    }

    // Open Scenario page
    public void PlayGame()
    {
        SceneManager.LoadScene("ScenarioScene");
    }

    // Continue from the last saved level
    public void ContinueGame()
    {
        int savedLevel = PlayerPrefs.GetInt("SavedLevel", 1);

        if (savedLevel == 1)
        {
            SceneManager.LoadScene("SampleScene");
        }
        else if (savedLevel == 2)
        {
            SceneManager.LoadScene("Level2");
        }
        else
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    // Start the first level
    public void StartGame()
    {
        PlayerPrefs.SetInt("SavedLevel", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene("SampleScene");
    }

    // Exit the game
    public void ExitGame()
    {
        Application.Quit();
    }

    // Return to Main Menu
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}