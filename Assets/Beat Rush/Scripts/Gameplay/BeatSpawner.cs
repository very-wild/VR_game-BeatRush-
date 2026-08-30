using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class BeatSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject beatPrefab;
    [SerializeField] private Transform playerCamera;

    [Header("Grab & Throw References")]
    [SerializeField] private GameObject grabThrowPrefab;
    [SerializeField] private GrabThrowTarget grabThrowTarget;

    [Header("Beat Synchronisation")]
    [SerializeField] private float bpm = 120f;
    [SerializeField] private int beatsPerSpawn = 2;
    [SerializeField] private float beatOffsetSeconds = 0f;

    [Header("Spawn")]
    [SerializeField] private float spawnDistance = 5f;
    [SerializeField] private float targetDistance = 0.4f;

    [Header("Grab & Throw Timing")]
    [Tooltip("Distance in front of the initial headset position where the object can be caught.")]
    [SerializeField] private float grabDistance = 0.75f;
    [SerializeField, Min(1)] private int defaultGrabWindowBeats = 2;
    [SerializeField, Min(1)] private int defaultThrowWindowBeats = 4;
    [SerializeField, Min(1)] private int defaultGrabThrowScore = 2;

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
            Debug.Log($"BeatSpawner: Beatmap geladen — Datei '{beatmapFile}', {beatmap?.notes?.Length ?? 0} Notes.");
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

            double scheduledSpawnDspTime = nextSpawnDspTime;
            double scheduledHitDspTime =
                scheduledSpawnDspTime + travelTime;

            SpawnNote(
                beatmap.notes[noteIndex],
                scheduledSpawnDspTime,
                scheduledHitDspTime
            );

            noteIndex++;
            nextSpawnDspTime += spawnInterval;
        }
    }

    private void SpawnNote(
        Note note,
        double scheduledSpawnDspTime,
        double scheduledHitDspTime
    )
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

            if (IsGrabThrowAction(cell.action))
            {
                SpawnGrabThrow(
                    cell,
                    scheduledSpawnDspTime,
                    scheduledHitDspTime
                );
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(cell.action) &&
                    !string.Equals(
                        cell.action,
                        "slice",
                        System.StringComparison.OrdinalIgnoreCase
                    ))
                {
                    Debug.LogWarning(
                        $"Unbekannte Beat-Aktion '{cell.action}' — " +
                        "verwende Slice."
                    );
                }

                SpawnBeat(
                    cell,
                    scheduledSpawnDspTime,
                    scheduledHitDspTime
                );
            }
        }
    }

    private void SpawnBeat(
        BeatCell cell,
        double scheduledSpawnDspTime,
        double scheduledHitDspTime
    )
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

        GetGridPositions(
            cell,
            targetDistance,
            out Vector3 spawnPosition,
            out Vector3 targetPosition
        );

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

        beatObject.Initialize(
            targetPosition,
            scheduledSpawnDspTime,
            scheduledHitDspTime
        );

        beatObject.SetBeatType(
            ParseBeatType(cell.type)
        );
    }

    private void SpawnGrabThrow(
        BeatCell cell,
        double scheduledSpawnDspTime,
        double scheduledHitDspTime
    )
    {
        if (grabThrowPrefab == null)
        {
            Debug.LogError(
                "BeatSpawner: Grab Throw Prefab fehlt. " +
                "Bitte das GrabThrowOrb-Prefab in der Inspector zuweisen!"
            );
            return;
        }

        if (grabThrowTarget == null)
        {
            Debug.LogError(
                "BeatSpawner: Grab Throw Target fehlt. " +
                "Bitte das GrabThrowTarget in der Szene platzieren und zuweisen!"
            );
            return;
        }

        GetGridPositions(
            cell,
            grabDistance,
            out Vector3 spawnPosition,
            out Vector3 catchPosition
        );

        GameObject spawnedObject = Instantiate(
            grabThrowPrefab,
            spawnPosition,
            Quaternion.identity
        );

        GrabThrowObject grabObject =
            spawnedObject.GetComponent<GrabThrowObject>();

        if (grabObject == null)
        {
            Debug.LogError(
                "Das Grab-Throw-Prefab besitzt keine " +
                "GrabThrowObject-Komponente."
            );

            Destroy(spawnedObject);
            return;
        }

        float secondsPerBeat = 60f / Mathf.Max(1f, bpm);

        int grabWindowBeats = cell.grabWindowBeats > 0
            ? cell.grabWindowBeats
            : defaultGrabWindowBeats;

        int throwWindowBeats = cell.throwWindowBeats > 0
            ? cell.throwWindowBeats
            : defaultThrowWindowBeats;

        int points = cell.scoreValue > 0
            ? cell.scoreValue
            : defaultGrabThrowScore;

        grabObject.Initialize(
            catchPosition,
            scheduledSpawnDspTime,
            scheduledHitDspTime,
            grabWindowBeats * secondsPerBeat,
            throwWindowBeats * secondsPerBeat,
            ParseGrabThrowHand(cell),
            points,
            grabThrowTarget
        );

        Debug.Log(
            $"BeatSpawner: Spawned GrabThrow object at position {spawnPosition}, " +
            $"catch at {catchPosition}, hand: {ParseGrabThrowHand(cell)}, points: {points}",
            this
        );
    }

    private void GetGridPositions(
        BeatCell cell,
        float destinationDistance,
        out Vector3 spawnPosition,
        out Vector3 destinationPosition
    )
    {
        float lateral =
            (cell.col - (columns - 1) / 2f) * cellWidth;

        float height =
            fixedOrigin.y
            + gridBaseHeight
            + (cell.row - (rows - 1) / 2f) * cellHeight;

        spawnPosition =
            fixedOrigin
            + fixedForward * spawnDistance
            + fixedRight * lateral;

        spawnPosition.y = height;

        destinationPosition =
            fixedOrigin
            + fixedForward * destinationDistance
            + fixedRight * lateral;

        destinationPosition.y = height;
    }

    private static bool IsGrabThrowAction(string action)
    {
        return string.Equals(
            action,
            "grabThrow",
            System.StringComparison.OrdinalIgnoreCase
        );
    }

    private GrabThrowHand ParseGrabThrowHand(BeatCell cell)
    {
        string configuredHand = !string.IsNullOrWhiteSpace(cell.hand)
            ? cell.hand
            : cell.type;

        if (string.Equals(
                configuredHand,
                "left",
                System.StringComparison.OrdinalIgnoreCase
            ))
        {
            return GrabThrowHand.Left;
        }

        if (string.Equals(
                configuredHand,
                "right",
                System.StringComparison.OrdinalIgnoreCase
            ))
        {
            return GrabThrowHand.Right;
        }

        if (!string.IsNullOrWhiteSpace(configuredHand) &&
            !string.Equals(
                configuredHand,
                "any",
                System.StringComparison.OrdinalIgnoreCase
            ))
        {
            Debug.LogWarning(
                $"Unbekannte Grab-Hand '{configuredHand}' — " +
                "verwende Any."
            );
        }

        return GrabThrowHand.Any;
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

    public void ConfigureSong(string newBeatmapFile, float newBpm)
    {
        beatmapFile = newBeatmapFile;
        bpm = newBpm;

        beatmap = null;
        noteIndex = 0;

        StopAllCoroutines();
        CalculateTiming();
        StartCoroutine(LoadBeatmap());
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

                Vector3 grabPoint =
                    previewOrigin
                    + previewForward * grabDistance
                    + previewRight * lateral;

                grabPoint.y = height;

                Gizmos.color =
                    new Color(0f, 1f, 0.4f, 0.6f);

                Gizmos.DrawWireSphere(
                    grabPoint,
                    Mathf.Min(cellWidth, cellHeight) * 0.3f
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