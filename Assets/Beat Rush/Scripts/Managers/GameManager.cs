using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private bool startOnPlay = true;
    [SerializeField] private int maxMisses = 10;

    public bool IsPlaying { get; private set; }
    public bool IsGameOver { get; private set; }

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
        if (startOnPlay)
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        if (IsPlaying)
        {
            return;
        }

        IsPlaying = true;
        IsGameOver = false;

        Debug.Log("Beat Rush started.");
    }

    public void CheckGameOver(int currentMisses)
    {
        Debug.Log(
            $"CheckGameOver: {currentMisses}/{maxMisses}"
        );

        if (!IsPlaying)
        {
            Debug.LogWarning("Spiel läuft nicht.");
            return;
        }

        if (currentMisses < maxMisses)
        {
            return;
        }

        EndGame();
    }

    public void EndGame()
    {
        if (!IsPlaying)
        {
            return;
        }

        IsPlaying = false;
        IsGameOver = true;

        Debug.Log("GAME OVER");
    }
}