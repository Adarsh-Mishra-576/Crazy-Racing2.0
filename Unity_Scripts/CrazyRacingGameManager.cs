using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CrazyRacingGameManager : MonoBehaviour
{
    public H4XCarController playerCar;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI nitroText;
    public TextMeshProUGUI scoreText;

    private float score = 0f;

    void Update()
    {
        if (playerCar == null) return;

        float speed = playerCar.GetSpeedKmh();
        if (speedText != null)
            speedText.text = $"{Mathf.RoundToInt(speed)} KM/H";

        if (nitroText != null)
            nitroText.text = $"NITRO: {Mathf.RoundToInt(playerCar.GetNitroPercent() * 100f)}%";

        if (speed > 60f)
        {
            score += speed * Time.deltaTime * 0.1f;
        }
        if (scoreText != null)
            scoreText.text = $"SCORE: {Mathf.RoundToInt(score)}";

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
