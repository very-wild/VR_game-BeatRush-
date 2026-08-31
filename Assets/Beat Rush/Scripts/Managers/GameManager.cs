using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private bool startOnPlay = true;
    [SerializeField] private int maxMisses = 10;
    [SerializeField] private BeatSpawner beatSpawner;
    [SerializeField] private GameObject restartTarget;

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

        if (restartTarget != null)
        {
            restartTarget.SetActive(false);
        }

        if (startOnPlay)
        {
            StartGame();
        }
    }

    private void Update()
    {
        // Editor-Fallback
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

        if (restartTarget != null)
        {
            restartTarget.SetActive(false);
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.HideGameOver();
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic();
        }

        Debug.Log("Beat Rush started.");

        if (MenuManager.Instance != null)
        {
            MenuManager.Instance.HideAllPanels();
        }

        CancelInvoke(nameof(ShowRestartTarget));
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

        ClearActiveGameplayObjects();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOver();
        }

        if (restartTarget != null)
        {
            Invoke(nameof(ShowRestartTarget), 1.5f);
        }

        Debug.Log("GAME OVER - Slice the restart target.");
    }

    public void RestartGame()
    {
        if (!IsGameOver)
        {
            return;
        }

        Debug.Log("Spiel wird neu gestartet.");

        IsPlaying = false;
        IsGameOver = false;

        if (restartTarget != null)
        {
            restartTarget.SetActive(false);
        }

        ClearActiveGameplayObjects();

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

    private void ShowRestartTarget()
    {
        if (IsGameOver && restartTarget != null)
        {
            restartTarget.SetActive(true);
        }
    }
    private void ClearActiveGameplayObjects()
    {
        BeatObject[] existingBeats =
            FindObjectsByType<BeatObject>(FindObjectsSortMode.None);

        foreach (BeatObject beat in existingBeats)
        {
            Destroy(beat.gameObject);
        }

        GrabThrowObject[] existingGrabObjects =
            FindObjectsByType<GrabThrowObject>(FindObjectsSortMode.None);

        foreach (GrabThrowObject grabObject in existingGrabObjects)
        {
            grabObject.CancelWithoutPenalty();
        }
    }

}