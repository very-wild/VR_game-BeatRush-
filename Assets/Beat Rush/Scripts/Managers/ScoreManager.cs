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

    Debug.Log($"Score: {score}");

    if (UIManager.Instance != null)
    {
        UIManager.Instance.UpdateUI(score, MissManager.Instance.Misses);
    }
    }
}