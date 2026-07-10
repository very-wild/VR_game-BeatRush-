using UnityEngine;

public class SwordHit : MonoBehaviour
{
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private CubeBreakEffect cubeBreakEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Beat"))
        {
            return;
        }

        Debug.Log("SWORD HIT!");

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddPoint();
        }

        Vector3 hitPosition = other.transform.position;

        if (hitEffectPrefab != null)
        {
            Instantiate(
                hitEffectPrefab,
                hitPosition,
                Quaternion.identity
            );
        }

        MeshRenderer cubeRenderer =
            other.GetComponent<MeshRenderer>();

        Material cubeMaterial =
            cubeRenderer != null
                ? cubeRenderer.material
                : null;

        if (cubeBreakEffect != null)
        {
            cubeBreakEffect.BreakCube(
                hitPosition,
                cubeMaterial
            );
        }

        Destroy(other.gameObject);
    }
}