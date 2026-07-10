using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text gameOverText;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
            
        gameOverText.gameObject.SetActive(false);
    }

    public void UpdateUI(int score, int misses)
    {
        scoreText.text =
            $"Score: {score}\nMisses: {misses}";
    }

    public void ShowGameOver()
    {
        gameOverText.gameObject.SetActive(true);
    }

    public void HideGameOver()
    {
        gameOverText.gameObject.SetActive(false);
    }

}