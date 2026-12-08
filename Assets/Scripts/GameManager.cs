
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[DefaultExecutionOrder(100)]
public class GameManager : MonoBehaviour
{
    [Header("Game References")]
    public PlayerMovement player;
    public SpiralPlatforms rotatingPlatforms;
    public LavaRise lava;

    [Header("UI References")]
    public TMP_Text timerText;
    public TMP_Text gameOverText;

    private float survivalTime = 0f;
    private bool gameOver = false;

    private void Start()
    {
        survivalTime = 0f;
        gameOver = false;

        gameOverText.gameObject.SetActive(false);

        UpdateTimer();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
            return;
        }

        if (gameOver)
        {
            return;
        }

        float dt = Time.deltaTime;

        survivalTime += dt;

        lava.Rise(dt);

        UpdateTimer();

        float playerBottomY =
            player.transform.position.y;

        if (playerBottomY <= lava.SurfaceY)
        {
            EndGame();
        }
    }

    private void UpdateTimer()
    {
        timerText.text =
            "TIME " + FormatTime(survivalTime);
    }

    private string FormatTime(float time)
    {
        int totalHundredths =
            Mathf.FloorToInt(time * 100f);

        int minutes = totalHundredths / 6000;

        int seconds =
            (totalHundredths / 100) % 60;

        int hundredths =
            totalHundredths % 100;

        return string.Format(
            "{0:00}:{1:00}.{2:00}",
            minutes,
            seconds,
            hundredths
        );
    }

    private void EndGame()
    {
        gameOver = true;

        player.enabled = false;

        rotatingPlatforms.enabled = false;

        gameOverText.text =
            "<color=#FF6545>GAME OVER</color>"
            + "\n\nYou survived: "
            + FormatTime(survivalTime)
            + "\n\nPress R to restart";

        gameOverText.gameObject.SetActive(true);

        Debug.Log(
            "Game Over! Survival time: "
            + FormatTime(survivalTime)
        );
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
