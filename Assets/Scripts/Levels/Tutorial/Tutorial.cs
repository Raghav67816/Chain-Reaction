using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public LayerMask playerLayer;
    public GameObject inventoryHotbar;
    public AudioSource bgAudioSource;

    void OnEnable()
    {
        HRCCollider.OnPlayerInHRC += OnPlayerInHRC;
        GameOver.OnGameOver += OnGameOver;
    }

    void Start()
    {
        inventoryHotbar.SetActive(false);
    }

    void OnPlayerInHRC(int a)
    {
        inventoryHotbar.SetActive(true);
    }

    void OnGameOver(bool dummy)
    {
        bgAudioSource.Stop();
    }

    void OnDisable()
    {
        HRCCollider.OnPlayerInHRC -= OnPlayerInHRC;
        GameOver.OnGameOver -= OnGameOver;
    }
}
