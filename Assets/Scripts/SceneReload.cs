using UnityEngine;
using UnityEngine.SceneManagement;

public class SceanRelod : MonoBehaviour
{
    public void RelaodScene()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

