using UnityEngine;

public class RestartTarget : MonoBehaviour
{
    [SerializeField] private float distanceFromPlayer = 1.0f;
    [SerializeField] private float verticalOffset = -0.15f;

    private bool restartTriggered;

    private void OnEnable()
    {
        restartTriggered = false;

        PositionInFrontOfPlayer();
    }

    private void PositionInFrontOfPlayer()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError(
                "RestartTarget: Main Camera wurde nicht gefunden."
            );

            return;
        }

        Vector3 forward = mainCamera.transform.forward;

        forward.y = 0f;
        forward.Normalize();

        transform.position =
            mainCamera.transform.position +
            forward * distanceFromPlayer +
            Vector3.up * verticalOffset;

        transform.rotation =
            Quaternion.LookRotation(forward);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryRestart(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryRestart(other);
    }

    private void TryRestart(Collider other)
    {
        if (restartTriggered)
        {
            return;
        }

        if (
            GameManager.Instance == null ||
            !GameManager.Instance.IsGameOver
        )
        {
            return;
        }

        SwordHit swordHit =
            other.GetComponent<SwordHit>();

        if (swordHit == null)
        {
            swordHit =
                other.GetComponentInParent<SwordHit>();
        }

        if (swordHit == null)
        {
            return;
        }

        restartTriggered = true;

        GameManager.Instance.RestartGame();
    }
}