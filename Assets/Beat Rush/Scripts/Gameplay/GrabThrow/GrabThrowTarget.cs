using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GrabThrowTarget : MonoBehaviour
{
    [Header("Presentation")]
    [Tooltip("Assign a child object containing the visible target mesh.")]
    [SerializeField] private GameObject visualRoot;
    [SerializeField] private bool hideWhenInactive = true;

    private readonly HashSet<GrabThrowObject> activeObjects =
        new HashSet<GrabThrowObject>();

    private void Awake()
    {
        Collider targetCollider = GetComponent<Collider>();

        if (!targetCollider.isTrigger)
        {
            targetCollider.isTrigger = true;
            Debug.LogWarning(
                "GrabThrowTarget: Der Collider wurde automatisch " +
                "auf 'Is Trigger' gesetzt.",
                this
            );
        }

        if (visualRoot == gameObject)
        {
            Debug.LogWarning(
                "GrabThrowTarget: Visual Root muss ein Kindobjekt sein. " +
                "Sonst würden Script und Trigger mit deaktiviert.",
                this
            );

            visualRoot = null;
        }

        RefreshVisibility();
    }

    public void Register(GrabThrowObject grabObject)
    {
        if (ReferenceEquals(grabObject, null))
        {
            return;
        }

        activeObjects.Add(grabObject);
        RefreshVisibility();
    }

    public void Unregister(GrabThrowObject grabObject)
    {
        if (ReferenceEquals(grabObject, null))
        {
            return;
        }

        activeObjects.Remove(grabObject);
        RefreshVisibility();
    }

    public bool IsRegistered(GrabThrowObject grabObject)
    {
        return !ReferenceEquals(grabObject, null) &&
            activeObjects.Contains(grabObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryAccept(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // OnTriggerStay also handles an object released while already
        // overlapping the target volume.
        TryAccept(other);
    }

    private void TryAccept(Collider other)
    {
        Rigidbody attachedBody = other.attachedRigidbody;

        GrabThrowObject grabObject = attachedBody != null
            ? attachedBody.GetComponent<GrabThrowObject>()
            : other.GetComponentInParent<GrabThrowObject>();

        if (grabObject == null)
        {
            return;
        }

        if (!IsRegistered(grabObject))
        {
            Debug.LogWarning(
                "GrabThrowTarget: GrabThrowObject is not registered (not in Held state)",
                this
            );
            return;
        }

        if (grabObject.TryCompleteThrow(this))
        {
            Debug.Log(
                "GrabThrowTarget: Successfully caught and registered throw!",
                this
            );
        }
        else
        {
            Debug.Log(
                "GrabThrowTarget: Throw was rejected (velocity too low or wrong state)",
                this
            );
        }
    }

    private void RefreshVisibility()
    {
        activeObjects.RemoveWhere(item => item == null);

        if (!hideWhenInactive || visualRoot == null)
        {
            return;
        }

        visualRoot.SetActive(activeObjects.Count > 0);
    }
}
