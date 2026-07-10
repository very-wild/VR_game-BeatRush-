using UnityEngine;

public class BeatObject : MonoBehaviour
{
    [SerializeField] private float speed = 2f;

    private Vector3 targetPosition;
    private bool initialized;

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
            Destroy(gameObject);
        }
    }
}