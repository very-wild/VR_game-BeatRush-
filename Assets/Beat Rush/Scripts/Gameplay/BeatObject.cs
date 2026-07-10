using UnityEngine;

public class BeatObject : MonoBehaviour
{
    [SerializeField]
    private float speed = 3f;

    private void Update()
    {
        transform.Translate(Vector3.back * speed * Time.deltaTime);
    }
}