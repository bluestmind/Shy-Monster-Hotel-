using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1NextButton : MonoBehaviour
{
    public void GoToLevel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level2");
    }
}