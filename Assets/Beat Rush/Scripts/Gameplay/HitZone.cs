using UnityEngine;

public class HitZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Trigger berührt: {other.gameObject.name}, Tag: {other.tag}");

        if (other.CompareTag("Beat"))
        {
            Debug.Log("Hit!");
            Destroy(other.gameObject);
        }
    }
}