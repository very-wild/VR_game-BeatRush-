using UnityEngine;

public enum CutDirection { Any, Up, Down, Left, Right }

public class BeatObject : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Material blueMaterial;
    [SerializeField] private Material redMaterial;

    private Vector3 spawnPosition;
    private Vector3 targetPosition;
    private double spawnDspTime;
    private double hitDspTime;
    private bool initialized;
    private bool resolved;
    private BeatType beatType;

    public BeatType Type => beatType;
    public float Speed => speed;

    public CutDirection RequiredCut { get; private set; }
    public void SetCut(CutDirection dir) => RequiredCut = dir;

    public void Initialize(
        Vector3 target,
        double scheduledSpawnDspTime,
        double scheduledHitDspTime
    )
    {
        spawnPosition = transform.position;
        targetPosition = target;
        spawnDspTime = scheduledSpawnDspTime;
        hitDspTime = scheduledHitDspTime;
        initialized = true;
        resolved = false;
    }

    private void Update()
    {
        if (!initialized || resolved)
        {
            return;
        }

        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            return;
        }

        double currentDspTime = AudioSettings.dspTime;
        double travelDuration = hitDspTime - spawnDspTime;

        float progress = travelDuration <= 0.0001
            ? 1f
            : Mathf.Clamp01((float)((currentDspTime - spawnDspTime) / travelDuration));

        transform.position = Vector3.Lerp(spawnPosition, targetPosition, progress);

        if (progress >= 1f)
        {
            resolved = true;

            if (MissManager.Instance != null)
            {
                MissManager.Instance.AddMiss();
            }

            Destroy(gameObject);
        }
    }

    public void SetBeatType(BeatType type)
    {
        beatType = type;

        if (meshRenderer == null)
        {
            return;
        }

        meshRenderer.material = type == BeatType.Left ? redMaterial : blueMaterial;
    }

    public void OnHit()
    {
        resolved = true;
        initialized = false;
        Destroy(gameObject);
    }
}