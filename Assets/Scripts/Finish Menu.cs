using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishMenu : MonoBehaviour
{
    public void OnNextPressed()
    {
        Debug.Log("Next was pressed");
    }

    public void OnMainMenuClicked()
    {
        SceneManager.LoadScene(0);
    }
}
