using System;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    [Header("Trigger Boundary")]
    public Collider2D boundary;

    [Header("Game Over Canvas")]
    public GameObject gameOverCanvas;
    public GameObject playerStatsPanel;

    [Header("Cursor")]
    public Texture2D styledCursor;

    [Header("Sounds")]
    public AudioClip gameOverSound;

    private LayerMask playerLayer;

    public static event Action<bool> OnGameOver;

    void Start()
    {
        playerLayer = LayerMask.NameToLayer("Player");
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == playerLayer)
        {
            ShowGameOver();
        }
    }

    private void ShowGameOver(bool dummy = true)
    {
        gameOverCanvas.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.SetCursor(styledCursor, transform.position, CursorMode.Auto);
        Cursor.visible = true;

        playerStatsPanel.SetActive(false);

        OnGameOver.Invoke(true);

        AudioSource.PlayClipAtPoint(gameOverSound, Camera.main.transform.position);
    }

    void OnRestartPressed(int dummy)
    {
        Time.timeScale = 1f;
        gameOverCanvas.SetActive(false);
        playerStatsPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnEnable()
    {
        GameOverFunctions.OnRestartPressed += OnRestartPressed;
        Player.OnPlayerDead += ShowGameOver;
    }

    void OnDisable()
    {
        GameOverFunctions.OnRestartPressed -= OnRestartPressed;
        Player.OnPlayerDead -= ShowGameOver;
    }
}
