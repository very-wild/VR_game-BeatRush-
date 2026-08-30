using UnityEngine;
using UnityEngine.Events;

public class SliceMenuTarget : MonoBehaviour
{
    [SerializeField] private UnityEvent onSliced;

    [Header("Positioning")]
    [SerializeField] private bool positionInFrontOfPlayer = true;
    [SerializeField] private float distanceFromPlayer = 1.0f;
    [SerializeField] private float verticalOffset = -0.15f;
    [SerializeField] private float lateralOffset = 0f;

    [Header("Safety")]
    [Tooltip("Kurze Sperrzeit nach Aktivierung, damit ein durchgehender Schwertschwung nicht sofort auch das neue Ziel trifft.")]
    [SerializeField] private float armDelay = 0.3f;

    private bool triggered;
    private float armedAtTime;

    private void OnEnable()
    {
        triggered = false;
        armedAtTime = Time.time + armDelay;

        if (positionInFrontOfPlayer)
        {
            PositionInFrontOfPlayer();
        }
    }

    private void PositionInFrontOfPlayer()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("SliceMenuTarget: Main Camera wurde nicht gefunden.");
            return;
        }

        Vector3 forward = mainCamera.transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        transform.position =
            mainCamera.transform.position +
            forward * distanceFromPlayer +
            Vector3.up * verticalOffset +
            right * lateralOffset;

        transform.rotation = Quaternion.LookRotation(forward);
    }

    private void OnTriggerEnter(Collider other)
    {
        TrySlice(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TrySlice(other);
    }

    private void TrySlice(Collider other)
    {
        if (triggered)
        {
            return;
        }

        if (Time.time < armedAtTime)
        {
            return;
        }

        SwordHit swordHit = other.GetComponent<SwordHit>();

        if (swordHit == null)
        {
            swordHit = other.GetComponentInParent<SwordHit>();
        }

        if (swordHit == null)
        {
            return;
        }

        triggered = true;

        onSliced.Invoke();
    }
}