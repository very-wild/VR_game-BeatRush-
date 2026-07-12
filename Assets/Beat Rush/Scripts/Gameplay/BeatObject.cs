using UnityEngine;

public enum CutDirection { Any, Up, Down, Left, Right }
public class BeatObject : MonoBehaviour
{   
    [SerializeField] private float speed = 2f;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Material blueMaterial;
    [SerializeField] private Material redMaterial;

    private Vector3 targetPosition;
    private bool initialized;
    private BeatType beatType;
    public BeatType Type => beatType;
    public float Speed => speed;

    public CutDirection RequiredCut { get; private set; }
    public void SetCut(CutDirection dir) => RequiredCut = dir;
    public void Initialize(Vector3 target)
    {
        targetPosition = target;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (
            Vector3.Distance(
                transform.position,
                targetPosition
            ) <= 0.05f
        )
    {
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
        return;

    meshRenderer.material =
        type == BeatType.Left
        ? redMaterial
        : blueMaterial;
    }

    public void OnHit()
{
    initialized = false;
    Destroy(gameObject);
}

}