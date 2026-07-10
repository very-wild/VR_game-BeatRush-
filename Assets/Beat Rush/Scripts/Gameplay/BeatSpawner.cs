using UnityEngine;

public class BeatSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject beatPrefab;
    [SerializeField] private Transform playerCamera;

    [Header("Beat Synchronisation")]
    [SerializeField] private float bpm = 120f;
    [SerializeField] private int beatsPerSpawn = 2;

    [Tooltip("Verschiebt das Beat-Raster innerhalb der Musik.")]
    [SerializeField] private float beatOffsetSeconds = 0f;

    [Header("Spawn")]
    [SerializeField] private float spawnDistance = 5f;
    [SerializeField] private float targetDistance = 0.4f;
    [SerializeField] private float laneDistance = 1f;
    [SerializeField] private float verticalOffset = -0.15f;

    private double nextSpawnDspTime;
    private double synchronizedMusicStart = -1;
    private double spawnInterval;
    private float travelTime;

    private void Start()
    {
        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        CalculateTiming();
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (AudioManager.Instance == null)
        {
            return;
        }

        double musicStart =
            AudioManager.Instance.MusicStartDspTime;

        // Wird beim ersten Start und nach jedem Restart neu ausgeführt
        if (musicStart != synchronizedMusicStart)
        {
            synchronizedMusicStart = musicStart;
            ScheduleFirstBeat();
        }

        while (AudioSettings.dspTime >= nextSpawnDspTime)
        {
            SpawnBeat();
            nextSpawnDspTime += spawnInterval;
        }
    }

    private void CalculateTiming()
    {
        if (bpm <= 0f)
        {
            bpm = 120f;
        }

        beatsPerSpawn = Mathf.Max(1, beatsPerSpawn);
        spawnInterval = (60.0 / bpm) * beatsPerSpawn;

        if (beatPrefab == null)
        {
            return;
        }

        BeatObject prefabBeat =
            beatPrefab.GetComponent<BeatObject>();

        if (prefabBeat == null || prefabBeat.Speed <= 0f)
        {
            Debug.LogError(
                "BeatSpawner: BeatObject oder gültige Geschwindigkeit fehlt."
            );
            return;
        }

        float travelDistance =
            Mathf.Abs(spawnDistance - targetDistance);

        travelTime = travelDistance / prefabBeat.Speed;

        Debug.Log(
            $"Cube-Flugzeit: {travelTime:F2}s, " +
            $"Spawn-Intervall: {spawnInterval:F2}s"
        );
    }

    private void ScheduleFirstBeat()
    {
        double secondsPerBeat = 60.0 / bpm;

        // Erster Beat, der weit genug in der Zukunft liegt,
        // damit der Cube seine vollständige Flugzeit erhält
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

        // Falls der berechnete Zeitpunkt bereits vorbei ist
        while (nextSpawnDspTime < AudioSettings.dspTime)
        {
            nextSpawnDspTime += spawnInterval;
        }
    }

    private void SpawnBeat()
    {
        if (beatPrefab == null || playerCamera == null)
        {
            Debug.LogError(
                "BeatSpawner: Beat Prefab oder Player Camera fehlt."
            );
            return;
        }

        int lane = Random.Range(-1, 2);

        Vector3 flatForward = playerCamera.forward;
        flatForward.y = 0f;
        flatForward.Normalize();

        Vector3 flatRight =
            Vector3.Cross(Vector3.up, flatForward).normalized;

        float beatHeight =
            playerCamera.position.y + verticalOffset;

        Vector3 spawnPosition =
            playerCamera.position
            + flatForward * spawnDistance
            + flatRight * lane * laneDistance;

        spawnPosition.y = beatHeight;

        Vector3 targetPosition =
            playerCamera.position
            + flatForward * targetDistance
            + flatRight * lane * laneDistance;

        targetPosition.y = beatHeight;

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
                "Das Beat-Prefab besitzt keine BeatObject-Komponente."
            );

            Destroy(spawnedBeat);
            return;
        }

        beatObject.Initialize(targetPosition);

        BeatType type =
            Random.value < 0.5f
                ? BeatType.Left
                : BeatType.Right;

        beatObject.SetBeatType(type);
    }

    public void ResetSpawner()
    {
        synchronizedMusicStart = -1;
    }
}