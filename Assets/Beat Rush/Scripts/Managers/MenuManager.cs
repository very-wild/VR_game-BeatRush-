using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject playTarget;

    [Header("Song Selection")]
    [SerializeField] private GameObject songSelectPanel;
    [SerializeField] private GameObject songATarget;
    [SerializeField] private GameObject songBTarget;
    [SerializeField] private SongDefinition songA;
    [SerializeField] private SongDefinition songB;

    [Header("Difficulty Selection")]
    [SerializeField] private GameObject difficultySelectPanel;
    [SerializeField] private GameObject easyTarget;
    [SerializeField] private GameObject mediumTarget;
    [SerializeField] private GameObject hardTarget;

    [Header("References")]
    [SerializeField] private BeatSpawner beatSpawner;

    private SongDefinition selectedSong;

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

        if (beatSpawner == null)
        {
            beatSpawner = FindAnyObjectByType<BeatSpawner>();
        }
    }

    private void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        SetActive(mainMenuPanel, true);
        SetActive(playTarget, true);

        SetActive(songSelectPanel, false);
        SetActive(songATarget, false);
        SetActive(songBTarget, false);

        SetActive(difficultySelectPanel, false);
        SetActive(easyTarget, false);
        SetActive(mediumTarget, false);
        SetActive(hardTarget, false);
    }

    public void HideAllPanels()
    {
        SetActive(mainMenuPanel, false);
        SetActive(playTarget, false);

        SetActive(songSelectPanel, false);
        SetActive(songATarget, false);
        SetActive(songBTarget, false);

        SetActive(difficultySelectPanel, false);
        SetActive(easyTarget, false);
        SetActive(mediumTarget, false);
        SetActive(hardTarget, false);
    }


    public void OnPlaySliced()
    {
        Debug.Log("MenuManager: Play ausgewählt, zeige Song-Auswahl.");

        SetActive(mainMenuPanel, false);
        SetActive(playTarget, false);

        SetActive(songSelectPanel, true);
        SetActive(songATarget, true);
        SetActive(songBTarget, true);
    }

    public void OnSongASelected()
    {
        Debug.Log("MenuManager: Song A ausgewählt.");
        SelectSong(songA);
    }

    public void OnSongBSelected()
    {
        Debug.Log("MenuManager: Song B ausgewählt.");
        SelectSong(songB);
    }

    private void SelectSong(SongDefinition song)
    {
        if (song == null)
        {
            Debug.LogError("MenuManager: Song ist nicht konfiguriert.");
            return;
        }

        Debug.Log($"MenuManager: '{song.songName}' gewählt, zeige Schwierigkeits-Auswahl.");

        selectedSong = song;

        SetActive(songSelectPanel, false);
        SetActive(songATarget, false);
        SetActive(songBTarget, false);

        SetActive(difficultySelectPanel, true);
        SetActive(easyTarget, true);
        SetActive(mediumTarget, true);
        SetActive(hardTarget, true);
    }

    public void OnEasySelected()
    {
        Debug.Log("MenuManager: Easy ausgewählt.");
        StartWithDifficulty(selectedSong.beatmapEasy);
    }

    public void OnMediumSelected()
    {
        Debug.Log("MenuManager: Medium ausgewählt.");
        StartWithDifficulty(selectedSong.beatmapMedium);
    }

    public void OnHardSelected()
    {
        Debug.Log("MenuManager: Hard ausgewählt.");
        StartWithDifficulty(selectedSong.beatmapHard);
    }

    private void StartWithDifficulty(string beatmapFile)
    {
        if (selectedSong == null)
        {
            Debug.LogError("MenuManager: Kein Song ausgewählt.");
            return;
        }

        string clipName = selectedSong.audioClip != null
            ? selectedSong.audioClip.name
            : "NULL";

        Debug.Log(
            $"MenuManager: Starte Spiel — Song '{selectedSong.songName}', " +
            $"BPM {selectedSong.bpm}, Beatmap '{beatmapFile}', Clip '{clipName}'."
        );

        SetActive(difficultySelectPanel, false);
        SetActive(easyTarget, false);
        SetActive(mediumTarget, false);
        SetActive(hardTarget, false);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetActiveSong(selectedSong.audioClip);
        }

        if (beatSpawner != null)
        {
            beatSpawner.ConfigureSong(beatmapFile, selectedSong.bpm);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }

    private void SetActive(GameObject obj, bool active)
    {
        if (obj != null)
        {
            obj.SetActive(active);
        }
    }
}