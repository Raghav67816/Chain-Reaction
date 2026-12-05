using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverFunctions : MonoBehaviour
{
    public static event Action<int> OnRestartPressed;

    public void OnMainMenuClicked()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void OnReplayClicked()
    {
        // OnRestartPressed.Invoke(0);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
