using UnityEngine;

public class SwordHit : MonoBehaviour
{
    [SerializeField] private BeatType saberHand = BeatType.Left;
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private CubeBreakEffect cubeBreakEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
        {
            return;
        }

        if (!other.CompareTag("Beat"))
            return;

        BeatObject beat = other.GetComponent<BeatObject>();
        if (beat == null)
            return;

        // Wrong hand: ignore completely, let the correct saber handle it
        if (beat.Type != saberHand)
            return;

        Debug.Log($"SWORD HIT! ({saberHand})");

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddPoint();

        Vector3 hitPosition = other.transform.position;

        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, hitPosition, Quaternion.identity);

        MeshRenderer cubeRenderer = other.GetComponent<MeshRenderer>();
        Material cubeMaterial = cubeRenderer != null ? cubeRenderer.material : null;

        if (cubeBreakEffect != null)
            cubeBreakEffect.BreakCube(hitPosition, cubeMaterial);

        Destroy(other.gameObject);
    }
}
