using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private bool startOnPlay = true;
    [SerializeField] private int maxMisses = 10;
    [SerializeField] private BeatSpawner beatSpawner;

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
        if (beatSpawner == null)
        {
            beatSpawner = FindAnyObjectByType<BeatSpawner>();
        }

        if (startOnPlay)
        {
            StartGame();
        }
    }

    private void Update()
    {
        if (
            IsGameOver &&
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame
        )
        {
            RestartGame();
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

        if (UIManager.Instance != null)
        {
            UIManager.Instance.HideGameOver();
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic();
        }

        Debug.Log("Beat Rush started.");
    }

    public void CheckGameOver(int currentMisses)
    {
        Debug.Log($"CheckGameOver: {currentMisses}/{maxMisses}");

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

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver();
        }

        Debug.Log("GAME OVER - Drücke R für einen Neustart.");
    }

    public void RestartGame()
    {
        Debug.Log("Spiel wird neu gestartet.");

        IsPlaying = false;

        BeatObject[] existingBeats =
            FindObjectsByType<BeatObject>();

        foreach (BeatObject beat in existingBeats)
        {
            Destroy(beat.gameObject);
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }

        if (MissManager.Instance != null)
        {
            MissManager.Instance.ResetMisses();
        }

        if (beatSpawner != null)
        {
            beatSpawner.ResetSpawner();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateUI(0, 0);
        }

        StartGame();
    }
}