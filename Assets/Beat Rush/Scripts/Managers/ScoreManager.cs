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
        AddPoints(1);
    }

    public void AddPoints(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
        {
            return;
        }

        score += amount;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayHit();
        }

        Debug.Log($"Score: {score}");

        if (UIManager.Instance != null)
        {
            int misses = MissManager.Instance != null
                ? MissManager.Instance.Misses
                : 0;

            UIManager.Instance.UpdateUI(score, misses);
        }
    }

    public void ResetScore()
    {
        score = 0;
        Debug.Log("Score zurückgesetzt.");

        if (UIManager.Instance != null)
        {
            int misses = MissManager.Instance != null
                ? MissManager.Instance.Misses
                : 0;

            UIManager.Instance.UpdateUI(score, misses);
        }
    }
}
