using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class BeatSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject beatPrefab;
    [SerializeField] private Transform playerCamera;

    [Header("Beat Synchronisation")]
    [SerializeField] private float bpm = 120f;
    [SerializeField] private int beatsPerSpawn = 2;
    [SerializeField] private float beatOffsetSeconds = 0f;

    [Header("Spawn")]
    [SerializeField] private float spawnDistance = 5f;
    [SerializeField] private float targetDistance = 0.4f;

    [Header("Grid")]
    [SerializeField] private int columns = 4;
    [SerializeField] private int rows = 4;
    [SerializeField] private float cellWidth = 1f;
    [SerializeField] private float cellHeight = 0.4f;
    [SerializeField] private float gridBaseHeight = -0.15f;

    [Header("Beatmap")]
    [SerializeField]
    private string beatmapFile = "LevelInstructions/beatmap.json";

    private Beatmap beatmap;
    private int noteIndex;

    private double nextSpawnDspTime;
    private double synchronizedMusicStart = -1;
    private double spawnInterval;
    private float travelTime;

    private Vector3 fixedOrigin;
    private Vector3 fixedForward;
    private Vector3 fixedRight;
    private bool playfieldInitialized;

    private void Start()
    {
        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        InitializeFixedPlayfield();
        CalculateTiming();
        StartCoroutine(LoadBeatmap());
    }

    private void InitializeFixedPlayfield()
    {
        if (playerCamera == null)
        {
            Debug.LogError(
                "BeatSpawner: Player Camera für die initiale Ausrichtung fehlt."
            );

            playfieldInitialized = false;
            return;
        }

        /*
         * Position und Blickrichtung werden beim Spielstart einmalig
         * gespeichert. Spätere Kopfbewegungen verändern die Beat-Bahn
         * dadurch nicht mehr.
         */
        fixedOrigin = playerCamera.position;

        fixedForward = playerCamera.forward;
        fixedForward.y = 0f;

        if (fixedForward.sqrMagnitude < 0.001f)
        {
            fixedForward = Vector3.forward;
        }

        fixedForward.Normalize();

        fixedRight =
            Vector3.Cross(Vector3.up, fixedForward).normalized;

        playfieldInitialized = true;
    }

    private IEnumerator LoadBeatmap()
    {
        string path =
            Application.streamingAssetsPath + "/" + beatmapFile;

        if (!path.Contains("://"))
        {
            path = "file://" + path;
        }

        using (UnityWebRequest request = UnityWebRequest.Get(path))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(
                    $"Beatmap konnte nicht geladen werden: " +
                    $"{path} — {request.error}"
                );

                yield break;
            }

            beatmap =
                JsonUtility.FromJson<Beatmap>(
                    request.downloadHandler.text
                );
        }

        if (beatmap?.notes == null || beatmap.notes.Length == 0)
        {
            Debug.LogError("Beatmap enthält keine Notes.");
        }
    }

    private void Update()
    {
        if (beatmap?.notes == null || beatmap.notes.Length == 0)
        {
            return;
        }

        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (AudioManager.Instance == null)
        {
            return;
        }

        if (!playfieldInitialized)
        {
            return;
        }

        double musicStart =
            AudioManager.Instance.MusicStartDspTime;

        if (musicStart != synchronizedMusicStart)
        {
            synchronizedMusicStart = musicStart;
            noteIndex = 0;
            ScheduleFirstBeat();
        }

        while (AudioSettings.dspTime >= nextSpawnDspTime)
        {
            if (noteIndex >= beatmap.notes.Length)
            {
                if (!beatmap.loop)
                {
                    return;
                }

                noteIndex = 0;
            }

            SpawnNote(beatmap.notes[noteIndex]);

            noteIndex++;
            nextSpawnDspTime += spawnInterval;
        }
    }

    private void SpawnNote(Note note)
    {
        if (note.beats == null)
        {
            return;
        }

        foreach (BeatCell cell in note.beats)
        {
            if (cell.col < 0 ||
                cell.col >= columns ||
                cell.row < 0 ||
                cell.row >= rows)
            {
                Debug.LogWarning(
                    $"Zelle ({cell.col},{cell.row}) " +
                    "liegt außerhalb des Rasters."
                );

                continue;
            }

            SpawnBeat(cell);
        }
    }

    private void SpawnBeat(BeatCell cell)
    {
        if (beatPrefab == null)
        {
            Debug.LogError(
                "BeatmapSpawner: Beat Prefab fehlt."
            );

            return;
        }

        if (!playfieldInitialized)
        {
            Debug.LogError(
                "BeatSpawner: Das feste Spielfeld wurde nicht initialisiert."
            );

            return;
        }

        float lateral =
            (cell.col - (columns - 1) / 2f) * cellWidth;

        float height =
            fixedOrigin.y
            + gridBaseHeight
            + (cell.row - (rows - 1) / 2f) * cellHeight;

        Vector3 spawnPosition =
            fixedOrigin
            + fixedForward * spawnDistance
            + fixedRight * lateral;

        spawnPosition.y = height;

        Vector3 targetPosition =
            fixedOrigin
            + fixedForward * targetDistance
            + fixedRight * lateral;

        targetPosition.y = height;

        GameObject spawnedBeat = Instantiate(
            beatPrefab,
            spawnPosition,
            Quaternion.identity
        );

        BeatObject beatObject =
            spawnedBeat.GetComponent<BeatObject>();

        if (beatObject == null)
        {
            Debug.LogError(
                "Das Beat-Prefab besitzt keine " +
                "BeatObject-Komponente."
            );

            Destroy(spawnedBeat);
            return;
        }

        beatObject.Initialize(targetPosition);
        beatObject.SetBeatType(
            ParseBeatType(cell.type)
        );
    }

    private BeatType ParseBeatType(string type)
    {
        /*
         * JsonUtility serialisiert Enums als Zahlen.
         * Deshalb werden in der JSON-Datei Strings verwendet.
         */
        if (string.Equals(
                type,
                "right",
                System.StringComparison.OrdinalIgnoreCase
            ))
        {
            return BeatType.Right;
        }

        if (!string.Equals(
                type,
                "left",
                System.StringComparison.OrdinalIgnoreCase
            ))
        {
            Debug.LogWarning(
                $"Unbekannter Beat-Typ '{type}' — verwende Left."
            );
        }

        return BeatType.Left;
    }

    private void CalculateTiming()
    {
        if (bpm <= 0f)
        {
            bpm = 120f;
        }

        beatsPerSpawn = Mathf.Max(1, beatsPerSpawn);

        spawnInterval =
            (60.0 / bpm) * beatsPerSpawn;

        if (beatPrefab == null)
        {
            return;
        }

        BeatObject prefabBeat =
            beatPrefab.GetComponent<BeatObject>();

        if (prefabBeat == null ||
            prefabBeat.Speed <= 0f)
        {
            Debug.LogError(
                "BeatmapSpawner: BeatObject oder " +
                "gültige Geschwindigkeit fehlt."
            );

            return;
        }

        travelTime =
            Mathf.Abs(spawnDistance - targetDistance)
            / prefabBeat.Speed;
    }

    private void ScheduleFirstBeat()
    {
        double secondsPerBeat = 60.0 / bpm;

        int firstBeatIndex =
            Mathf.CeilToInt(
                travelTime / (float)secondsPerBeat
            );

        double firstHitTime =
            synchronizedMusicStart
            + beatOffsetSeconds
            + firstBeatIndex * secondsPerBeat;

        nextSpawnDspTime =
            firstHitTime - travelTime;

        while (nextSpawnDspTime < AudioSettings.dspTime)
        {
            nextSpawnDspTime += spawnInterval;
        }
    }

    public void ResetSpawner()
    {
        synchronizedMusicStart = -1;
    }

    private void OnDrawGizmos()
    {
        /*
         * Im Edit Mode ist die einmalig gespeicherte
         * Laufzeit-Ausrichtung noch nicht verfügbar.
         * Deshalb zeigt die Vorschau entweder die Kamera-
         * oder ersatzweise die Spawner-Ausrichtung.
         */
        Vector3 previewOrigin;
        Vector3 previewForward;

        if (playerCamera != null)
        {
            previewOrigin = playerCamera.position;
            previewForward = playerCamera.forward;
        }
        else
        {
            previewOrigin = transform.position;
            previewForward = transform.forward;
        }

        previewForward.y = 0f;

        if (previewForward.sqrMagnitude < 0.001f)
        {
            previewForward = Vector3.forward;
        }

        previewForward.Normalize();

        Vector3 previewRight =
            Vector3.Cross(
                Vector3.up,
                previewForward
            ).normalized;

        for (int col = 0; col < columns; col++)
        {
            for (int row = 0; row < rows; row++)
            {
                float lateral =
                    (col - (columns - 1) / 2f)
                    * cellWidth;

                float height =
                    previewOrigin.y
                    + gridBaseHeight
                    + (row - (rows - 1) / 2f)
                    * cellHeight;

                Vector3 target =
                    previewOrigin
                    + previewForward * targetDistance
                    + previewRight * lateral;

                target.y = height;

                Vector3 spawn =
                    previewOrigin
                    + previewForward * spawnDistance
                    + previewRight * lateral;

                spawn.y = height;

                Gizmos.color = Color.cyan;

                Gizmos.DrawWireCube(
                    target,
                    new Vector3(
                        cellWidth * 0.9f,
                        cellHeight * 0.9f,
                        0.05f
                    )
                );

                Gizmos.color =
                    new Color(1f, 1f, 0f, 0.3f);

                Gizmos.DrawWireCube(
                    spawn,
                    new Vector3(
                        cellWidth * 0.9f,
                        cellHeight * 0.9f,
                        0.05f
                    )
                );
            }
        }
    }
}
