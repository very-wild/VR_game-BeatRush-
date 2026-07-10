using UnityEngine;

public class BeatSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject beatPrefab;
    [SerializeField] private Transform playerCamera;

    [Header("Spawn")]
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnDistance = 5f;
    [SerializeField] private float laneDistance = 1f;
    [SerializeField] private float verticalOffset = -0.15f;

    private float timer;

    private void Start()
    {
        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
        !GameManager.Instance.IsPlaying)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnBeat();
            timer = 0f;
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
            + flatForward * 0.4f
            + flatRight * lane * laneDistance;

        targetPosition.y = beatHeight;

        Debug.Log("Camera Position: " + playerCamera.position);
        Debug.Log("Spawn Position: " + spawnPosition);
        Debug.Log("Target Position: " + targetPosition);

        GameObject spawnedBeat = Instantiate(
            beatPrefab,
            spawnPosition,
            Quaternion.identity
        );

        BeatObject beatObject =
            spawnedBeat.GetComponent<BeatObject>();

        if (beatObject != null)
        {
            beatObject.Initialize(targetPosition);
        }
        else
        {
            Debug.LogError(
                "Das Beat-Prefab besitzt keine BeatObject-Komponente."
            );
        }

        BeatType type =
            Random.value < 0.5f
            ? BeatType.Left
            : BeatType.Right;

        beatObject.SetBeatType(type);

    }

    public void ResetSpawner()
    {
        timer = 0f;
    }

}