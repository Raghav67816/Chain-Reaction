using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishMenu : MonoBehaviour
{

    [Header("Sounds")]
    public AudioClip clickSound;
    public AudioClip hoverSound;
    public void OnNextPressed()
    {
        Debug.Log("Next was pressed");
    }

    public void OnMainMenuClicked()
    {
        SceneManager.LoadScene(0);
    }

    public void PlayHoverSound()
    {
        AudioSource.PlayClipAtPoint(hoverSound, Camera.main.transform.position);
    }

    public void PlayClickSound()
    {
        AudioSource.PlayClipAtPoint(clickSound, Camera.main.transform.position);
    }
}
