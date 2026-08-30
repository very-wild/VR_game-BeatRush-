using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(XRGrabInteractable))]
public class GrabThrowObject : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private Rigidbody objectRigidbody;
    [SerializeField] private Renderer objectRenderer;

    [Header("Throw Validation")]
    [SerializeField, Min(0f)] private float minimumThrowSpeed = 1.5f;
    [SerializeField] private float failHeight = -2f;

    [Header("State Colours")]
    [SerializeField]
    private Color approachingColor =
        new Color(0.1f, 0.65f, 1f, 1f);
    [SerializeField]
    private Color grabbableColor =
        new Color(1f, 0.85f, 0.1f, 1f);
    [SerializeField]
    private Color heldColor =
        new Color(1f, 0.45f, 0.05f, 1f);
    [SerializeField]
    private Color thrownColor =
        new Color(0.25f, 1f, 0.35f, 1f);

    private MaterialPropertyBlock materialProperties;
    private GrabThrowTarget target;
    private GrabThrowHand requiredHand;
    private GrabThrowState state = GrabThrowState.Approaching;

    private Vector3 approachStartPosition;
    private Vector3 grabPosition;

    private double spawnDspTime;
    private double catchDspTime;
    private double catchWindowOpensDspTime;
    private double catchWindowClosesDspTime;
    private double throwDeadlineDspTime;
    private float throwWindowSeconds;
    private int scoreValue;

    private bool initialized;
    private bool resolved;

    public GrabThrowState State => state;
    public GrabThrowHand RequiredHand => requiredHand;
    public bool IsThrown => state == GrabThrowState.Thrown;

    private void Awake()
    {

        materialProperties = new MaterialPropertyBlock();

        if (grabInteractable == null)
        {
            grabInteractable = GetComponent<XRGrabInteractable>();
        }

        if (objectRigidbody == null)
        {
            objectRigidbody = GetComponent<Rigidbody>();
        }

        if (objectRenderer == null)
        {
            objectRenderer = GetComponentInChildren<Renderer>();
        }

        objectRigidbody.linearVelocity = Vector3.zero;
        objectRigidbody.angularVelocity = Vector3.zero;
        objectRigidbody.isKinematic = true;
        objectRigidbody.useGravity = false;

        // The object must not be grabbed from the spawn point. It is enabled
        // only during the rhythmically defined catch window.
        grabInteractable.enabled = false;
        ApplyStateColour(approachingColor);
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnSelectEntered);
        grabInteractable.selectExited.AddListener(OnSelectExited);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
        grabInteractable.selectExited.RemoveListener(OnSelectExited);
    }

    public void Initialize(
        Vector3 catchPosition,
        double scheduledSpawnDspTime,
        double scheduledCatchDspTime,
        float catchWindowSeconds,
        float allowedThrowWindowSeconds,
        GrabThrowHand hand,
        int points,
        GrabThrowTarget throwTarget
    )
    {
        approachStartPosition = transform.position;
        grabPosition = catchPosition;
        spawnDspTime = scheduledSpawnDspTime;
        catchDspTime = scheduledCatchDspTime;

        float safeCatchWindow = Mathf.Max(0.1f, catchWindowSeconds);
        catchWindowOpensDspTime = catchDspTime - safeCatchWindow * 0.5f;
        catchWindowClosesDspTime = catchDspTime + safeCatchWindow * 0.5f;

        throwWindowSeconds = Mathf.Max(0.1f, allowedThrowWindowSeconds);
        requiredHand = hand;
        scoreValue = Mathf.Max(1, points);
        target = throwTarget;

        state = GrabThrowState.Approaching;
        initialized = true;
        resolved = false;

        ApplyStateColour(approachingColor);
    }

    private void Update()
    {
        if (!initialized || resolved)
        {
            return;
        }

        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
        {
            return;
        }

        double currentDspTime = AudioSettings.dspTime;

        switch (state)
        {
            case GrabThrowState.Approaching:
            case GrabThrowState.Grabbable:
                UpdateApproach(currentDspTime);
                break;

            case GrabThrowState.Held:
            case GrabThrowState.Thrown:
                // Check throw deadline
                if (currentDspTime > throwDeadlineDspTime)
                {
                    Debug.Log(
                        $"GrabThrowObject: Throw deadline exceeded (deadline: {throwDeadlineDspTime:F3}, current: {currentDspTime:F3})",
                        this
                    );
                    ResolveMiss();
                    break;
                }

                // Check if fell too low
                if (transform.position.y < failHeight)
                {
                    Debug.Log(
                        $"GrabThrowObject: Fell below fail height ({transform.position.y:F2} < {failHeight:F2})",
                        this
                    );
                    ResolveMiss();
                }
                break;
        }
    }

    private void UpdateApproach(double currentDspTime)
    {
        double approachDuration = catchDspTime - spawnDspTime;
        float progress = approachDuration <= 0.0001
            ? 1f
            : Mathf.Clamp01(
                (float)((currentDspTime - spawnDspTime) / approachDuration)
            );

        transform.position = Vector3.Lerp(
            approachStartPosition,
            grabPosition,
            progress
        );

        // Check if it's time to transition to Grabbable
        if (state == GrabThrowState.Approaching &&
            currentDspTime >= catchWindowOpensDspTime)
        {
            state = GrabThrowState.Grabbable;
            grabInteractable.enabled = true;
            ApplyStateColour(grabbableColor);

            Debug.Log(
                $"GrabThrowObject: Now grabbable! Catch window open until {catchWindowClosesDspTime:F3}",
                this
            );
        }

        // Check if catch window has closed
        if (state == GrabThrowState.Grabbable &&
            currentDspTime > catchWindowClosesDspTime)
        {
            Debug.Log(
                $"GrabThrowObject: Catch window closed! Current time: {currentDspTime:F3}, deadline was: {catchWindowClosesDspTime:F3}",
                this
            );
            ResolveMiss();
        }
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (state != GrabThrowState.Grabbable)
        {
            Debug.LogWarning(
                $"GrabThrowObject: Tried to grab in state {state}, expected Grabbable",
                this
            );

            args.manager.SelectCancel(
                args.interactorObject,
                grabInteractable
            );
            return;
        }

        if (args?.interactorObject == null)
        {
            Debug.LogError(
                "GrabThrowObject: Interactor ist null!",
                this
            );
            return;
        }

        InteractorHandedness interactorHand =
            args.interactorObject.handedness;

        if (!IsAllowedHand(interactorHand))
        {
            Debug.Log(
                $"GrabThrowObject: {interactorHand} ist nicht erlaubt. " +
                $"Benötigt: {requiredHand}.",
                this
            );

            args.manager.SelectCancel(
                args.interactorObject,
                grabInteractable
            );
            return;
        }

        state = GrabThrowState.Held;
        throwDeadlineDspTime =
            AudioSettings.dspTime + throwWindowSeconds;

        if (target == null)
        {
            Debug.LogError(
                "GrabThrowObject: Es wurde kein Ziel zugewiesen.",
                this
            );
            ResolveMiss();
            return;
        }

        target.Register(this);
        ApplyStateColour(heldColor);

        Debug.Log(
            $"GrabThrowObject: Successfully grabbed with {interactorHand} hand",
            this
        );
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        if (args.isCanceled)
        {
            Debug.Log(
                "GrabThrowObject: Selection was canceled",
                this
            );
            return;
        }

        if (state != GrabThrowState.Held)
        {
            Debug.LogWarning(
                $"GrabThrowObject: SelectExited called in state {state}, expected Held",
                this
            );
            return;
        }

        if (resolved)
        {
            Debug.LogWarning(
                "GrabThrowObject: Already resolved, ignoring SelectExited",
                this
            );
            return;
        }

        state = GrabThrowState.Thrown;

        // XRGrabInteractable has already calculated the release velocity.
        // Disabling it prevents re-grabbing the same rhythm object.
        grabInteractable.enabled = false;
        objectRigidbody.isKinematic = false;
        objectRigidbody.useGravity = true;

        float throwVelocity = objectRigidbody.linearVelocity.magnitude;
        Debug.Log(
            $"GrabThrowObject: Thrown with velocity {throwVelocity:F2} m/s " +
            $"(minimum required: {minimumThrowSpeed:F2})",
            this
        );

        ApplyStateColour(thrownColor);
    }

    private bool IsAllowedHand(InteractorHandedness interactorHand)
    {
        return requiredHand == GrabThrowHand.Any ||
            (requiredHand == GrabThrowHand.Left &&
             interactorHand == InteractorHandedness.Left) ||
            (requiredHand == GrabThrowHand.Right &&
             interactorHand == InteractorHandedness.Right);
    }

    public bool TryCompleteThrow(GrabThrowTarget hitTarget)
    {
        if (resolved)
        {
            return false;
        }

        if (state != GrabThrowState.Thrown)
        {
            Debug.LogWarning(
                $"GrabThrowObject: TryCompleteThrow called in state {state}, expected Thrown",
                this
            );
            return false;
        }

        if (hitTarget != target)
        {
            Debug.LogWarning(
                "GrabThrowObject: Thrown at wrong target",
                this
            );
            return false;
        }

        float throwVelocity = objectRigidbody.linearVelocity.magnitude;
        if (throwVelocity < minimumThrowSpeed)
        {
            Debug.Log(
                $"GrabThrowObject: Throw velocity too low: {throwVelocity:F2} < {minimumThrowSpeed:F2}",
                this
            );
            return false;
        }

        resolved = true;
        state = GrabThrowState.Resolved;

        if (target != null)
        {
            target.Unregister(this);
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddPoints(scoreValue);
            Debug.Log(
                $"GrabThrowObject: Successfully completed! +{scoreValue} points",
                this
            );
        }
        else
        {
            Debug.LogError(
                "GrabThrowObject: ScoreManager.Instance is null!",
                this
            );
        }

        Destroy(gameObject);
        return true;
    }

    private void ResolveMiss()
    {
        if (resolved)
        {
            return;
        }

        resolved = true;
        state = GrabThrowState.Resolved;
        grabInteractable.enabled = false;

        if (target != null)
        {
            target.Unregister(this);
        }

        if (MissManager.Instance != null)
        {
            MissManager.Instance.AddMiss();
        }

        Destroy(gameObject);
    }

    public void CancelWithoutPenalty()
    {
        resolved = true;
        state = GrabThrowState.Resolved;
        grabInteractable.enabled = false;

        if (target != null)
        {
            target.Unregister(this);
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (target != null)
        {
            target.Unregister(this);
        }
    }

    private void ApplyStateColour(Color colour)
    {
        if (objectRenderer == null)
        {
            return;
        }

        objectRenderer.GetPropertyBlock(materialProperties);
        materialProperties.SetColor("_BaseColor", colour);
        materialProperties.SetColor("_Color", colour);
        objectRenderer.SetPropertyBlock(materialProperties);
    }
}
