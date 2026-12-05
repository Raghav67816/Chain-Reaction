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

    private LayerMask playerLayer;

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
        Time.timeScale = 0f;
        gameOverCanvas.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.SetCursor(styledCursor, transform.position, CursorMode.Auto);
        Cursor.visible = true;

        playerStatsPanel.SetActive(false);
    }

    void OnRestartPressed(int dummy)
    {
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
