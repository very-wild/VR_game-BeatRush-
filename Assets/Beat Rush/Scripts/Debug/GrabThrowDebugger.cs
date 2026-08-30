using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
public class GrabThrowDebugger : MonoBehaviour
{
    [Header("Validation")]
    [SerializeField] private BeatSpawner beatSpawner;
    [SerializeField] private GameObject grabThrowPrefab;
    [SerializeField] private GrabThrowTarget grabThrowTarget;

    private void Start()
    {
        ValidateSetup();
    }

    private void ValidateSetup()
    {
        Debug.Log("========== GRAB THROW VALIDATION ==========");

        // Check BeatSpawner
        if (beatSpawner == null)
        {
            beatSpawner = FindAnyObjectByType<BeatSpawner>();
        }

        if (beatSpawner == null)
        {
            Debug.LogError("BeatSpawner nicht gefunden!");
            return;
        }

        Debug.Log("✓ BeatSpawner gefunden");

        // Check GrabThrowTarget
        if (grabThrowTarget == null)
        {
            grabThrowTarget = FindAnyObjectByType<GrabThrowTarget>();
        }

        if (grabThrowTarget == null)
        {
            Debug.LogError("GrabThrowTarget nicht gefunden!");
        }
        else
        {
            Debug.Log("✓ GrabThrowTarget gefunden");
            ValidateTargetCollider();
        }

        // Check prefab
        if (grabThrowPrefab == null)
        {
            Debug.LogError("GrabThrowOrb-Prefab nicht zugewiesen!");
        }
        else
        {
            Debug.Log("✓ GrabThrowOrb-Prefab zugewiesen");
            ValidateOrbPrefab();
        }

        Debug.Log("========== VALIDATION COMPLETE ==========");
    }

    private void ValidateTargetCollider()
    {
        Collider col = grabThrowTarget.GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogError("GrabThrowTarget: Kein Collider vorhanden!");
            return;
        }

        if (!col.isTrigger)
        {
            Debug.LogError("GrabThrowTarget: Collider ist nicht auf 'Is Trigger' gesetzt!");
        }
        else
        {
            Debug.Log("✓ GrabThrowTarget Collider ist ein Trigger");
        }
    }

    private void ValidateOrbPrefab()
    {
        GameObject tempOrb = Instantiate(grabThrowPrefab);

        // Check for XRGrabInteractable
        XRGrabInteractable grabInteractable =
            tempOrb.GetComponent<XRGrabInteractable>();
        if (grabInteractable == null)
        {
            Debug.LogError("GrabThrowOrb-Prefab: XRGrabInteractable fehlt!");
        }
        else
        {
            Debug.Log("✓ XRGrabInteractable vorhanden");
        }

        // Check for Rigidbody
        Rigidbody rb = tempOrb.GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("GrabThrowOrb-Prefab: Rigidbody fehlt!");
        }
        else
        {
            Debug.Log("✓ Rigidbody vorhanden");

            if (rb.isKinematic)
            {
                Debug.Log("✓ Rigidbody ist Kinematic (initial)");
            }
            else
            {
                Debug.LogError("GrabThrowOrb-Prefab: Rigidbody sollte initial Kinematic sein!");
            }
        }

        // Check for GrabThrowObject
        GrabThrowObject grabObject =
            tempOrb.GetComponent<GrabThrowObject>();
        if (grabObject == null)
        {
            Debug.LogError("GrabThrowOrb-Prefab: GrabThrowObject-Komponente fehlt!");
        }
        else
        {
            Debug.Log("✓ GrabThrowObject-Komponente vorhanden");
        }

        // Check for Renderer
        Renderer renderer = tempOrb.GetComponentInChildren<Renderer>();
        if (renderer == null)
        {
            Debug.LogError("GrabThrowOrb-Prefab: Renderer fehlt!");
        }
        else
        {
            Debug.Log("✓ Renderer vorhanden");
        }

        Destroy(tempOrb);
    }
}