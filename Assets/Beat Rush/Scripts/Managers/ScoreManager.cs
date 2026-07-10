using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    private int score = 0;

    public int Score => score;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

   public void AddPoint()
    {
        score++;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayHit();
        }

        Debug.Log($"Score: {score}");

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateUI(score, MissManager.Instance.Misses);
        }
    }

    public void ResetScore()
    {
        score = 0;
        Debug.Log("Score zurückgesetzt.");

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateUI(score, MissManager.Instance.Misses);
        }
    }
}