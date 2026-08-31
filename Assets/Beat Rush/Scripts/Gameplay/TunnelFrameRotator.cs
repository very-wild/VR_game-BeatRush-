using UnityEngine;

public class TunnelFrameRotator : MonoBehaviour
{
    [SerializeField] private Transform[] tunnelFrames;
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;
    [SerializeField] private float rotationSpeed = 25f;
    [SerializeField] private float speedOffsetPerFrame = 8f;
    [SerializeField] private float rotationOffsetDegrees = 20f;
    [SerializeField] private bool useLocalRotation = true;
    [SerializeField] private bool useUnscaledTime;

    private Quaternion[] initialLocalRotations;
    private Quaternion[] initialWorldRotations;
    private float elapsedTime;

    private void Awake()
    {
        CollectFramesIfNeeded();
        CacheInitialRotations();
    }

    private void OnEnable()
    {
        elapsedTime = 0f;
    }

    private void Update()
    {
        if (tunnelFrames == null || tunnelFrames.Length == 0)
        {
            return;
        }

        float deltaTime =
            useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

        elapsedTime += deltaTime;

        Vector3 normalizedAxis =
            rotationAxis.sqrMagnitude > Mathf.Epsilon
                ? rotationAxis.normalized
                : Vector3.forward;

        for (int i = 0; i < tunnelFrames.Length; i++)
        {
            Transform tunnelFrame = tunnelFrames[i];

            if (tunnelFrame == null)
            {
                continue;
            }

            float frameSpeed =
                rotationSpeed + speedOffsetPerFrame * i;

            Quaternion offsetRotation =
                Quaternion.AngleAxis(
                    elapsedTime * frameSpeed +
                    rotationOffsetDegrees * i,
                    normalizedAxis
                );

            if (useLocalRotation)
            {
                tunnelFrame.localRotation =
                    initialLocalRotations[i] * offsetRotation;
            }
            else
            {
                tunnelFrame.rotation =
                    initialWorldRotations[i] * offsetRotation;
            }
        }
    }

    private void Reset()
    {
        CollectChildFrames();
    }

    private void OnValidate()
    {
        if (rotationAxis.sqrMagnitude <= Mathf.Epsilon)
        {
            rotationAxis = Vector3.forward;
        }
    }

    private void CollectFramesIfNeeded()
    {
        if (tunnelFrames != null && tunnelFrames.Length > 0)
        {
            return;
        }

        CollectChildFrames();
    }

    private void CollectChildFrames()
    {
        tunnelFrames = new Transform[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            tunnelFrames[i] = transform.GetChild(i);
        }
    }

    private void CacheInitialRotations()
    {
        initialLocalRotations = new Quaternion[tunnelFrames.Length];
        initialWorldRotations = new Quaternion[tunnelFrames.Length];

        for (int i = 0; i < tunnelFrames.Length; i++)
        {
            Transform tunnelFrame = tunnelFrames[i];

            if (tunnelFrame == null)
            {
                initialLocalRotations[i] = Quaternion.identity;
                initialWorldRotations[i] = Quaternion.identity;
                continue;
            }

            initialLocalRotations[i] = tunnelFrame.localRotation;
            initialWorldRotations[i] = tunnelFrame.rotation;
        }
    }
}
