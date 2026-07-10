using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text missText;
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private TMP_Text restartText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        HideGameOver();
    }

    public void UpdateUI(int score, int misses)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }

        if (missText != null)
        {
            missText.text = $"Misses: {misses}";
        }
    }

    public void ShowGameOver()
    {
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
        }

        if (restartText != null)
        {
            restartText.gameObject.SetActive(true);
        }
    }

    public void HideGameOver()
    {
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }

        if (restartText != null)
        {
            restartText.gameObject.SetActive(false);
        }
    }
}