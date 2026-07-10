using UnityEngine;

public class CubeBreakEffect : MonoBehaviour
{
    [SerializeField] private GameObject fragmentPrefab;
    [SerializeField] private int fragmentCount = 8;
    [SerializeField] private float explosionForce = 3f;
    [SerializeField] private float fragmentLifetime = 1.2f;
    [SerializeField] private float spawnRadius = 0.15f;

    public void BreakCube(Vector3 position, Material cubeMaterial)
    {
        if (fragmentPrefab == null)
        {
            Debug.LogError("CubeBreakEffect: Fragment Prefab fehlt.");
            return;
        }

        for (int i = 0; i < fragmentCount; i++)
        {
            Vector3 randomOffset =
                Random.insideUnitSphere * spawnRadius;

            GameObject fragment = Instantiate(
                fragmentPrefab,
                position + randomOffset,
                Random.rotation
            );

            MeshRenderer renderer =
                fragment.GetComponent<MeshRenderer>();

            if (renderer != null && cubeMaterial != null)
            {
                renderer.material = cubeMaterial;
            }

            Rigidbody rigidbody =
                fragment.GetComponent<Rigidbody>();

            if (rigidbody != null)
            {
                Vector3 explosionDirection =
                    (randomOffset.normalized +
                     Random.insideUnitSphere * 0.4f).normalized;

                rigidbody.AddForce(
                    explosionDirection * explosionForce,
                    ForceMode.Impulse
                );

                rigidbody.AddTorque(
                    Random.insideUnitSphere * explosionForce,
                    ForceMode.Impulse
                );
            }

            Destroy(fragment, fragmentLifetime);
        }
    }
}