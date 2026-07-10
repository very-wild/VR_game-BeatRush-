using UnityEngine;

public class SwordHit : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Beat"))
            return;

        Debug.Log("SWORD HIT!");

        ScoreManager.Instance.AddPoint();

        Destroy(other.gameObject);
    }
}