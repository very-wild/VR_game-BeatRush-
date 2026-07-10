using UnityEngine;

public class BeatSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject beatPrefab;

    [Header("Spawn")]
    [SerializeField] private float spawnInterval = 2f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnBeat();
            timer = 0f;
        }
    }

    private void SpawnBeat()
    {
        Vector3 spawnPosition = transform.position;

        int lane = Random.Range(0, 3);

        switch (lane)
        {
            case 0:
                spawnPosition.x = -1f;
                break;

            case 1:
                 spawnPosition.x = 0f;
                 break;

            case 2:
                spawnPosition.x = 1f;
                break;
        }

        Instantiate(beatPrefab, spawnPosition, Quaternion.identity);
    }
}