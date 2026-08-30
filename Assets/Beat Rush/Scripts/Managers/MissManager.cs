using UnityEngine;

public class MissManager : MonoBehaviour
{
    public static MissManager Instance;

    private int misses = 0;

    public int Misses => misses;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

   public void AddMiss()
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMiss();
        } 

        misses++;

        Debug.Log($"Misses: {misses}");

        if (UIManager.Instance != null)
        {
            int score = ScoreManager.Instance != null
                ? ScoreManager.Instance.Score
                : 0;

            UIManager.Instance.UpdateUI(score, misses);
        }

        if (GameManager.Instance != null)
        {
        Debug.Log("Checking Game Over at misses: " + misses);
        GameManager.Instance.CheckGameOver(misses);
        }
        else
        {
            Debug.LogError("GameManager.Instance ist null!");
        }

    }

    public void ResetMisses()
    {
    misses = 0;
    Debug.Log("Misses zurückgesetzt.");
    }
}
