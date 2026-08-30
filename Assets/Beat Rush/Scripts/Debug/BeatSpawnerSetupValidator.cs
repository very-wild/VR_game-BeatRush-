using UnityEngine;


[RequireComponent(typeof(BeatSpawner))]
public class BeatSpawnerSetupValidator : MonoBehaviour
{
    private BeatSpawner beatSpawner;
    private bool validationPassed = false;

    private void Awake()
    {
        beatSpawner = GetComponent<BeatSpawner>();
    }

    private void Start()
    {
        ValidateSetup();
    }

    private void ValidateSetup()
    {
        Debug.Log("========== BEATSPAWNER SETUP VALIDATION ==========");

        bool hasErrors = false;

        // Check for GrabThrowOrb prefab in inspector
        if (!TryGetFieldValue<GameObject>(beatSpawner, "grabThrowPrefab", out GameObject grabThrowPrefab))
        {
            Debug.LogError(
                "BeatSpawnerSetupValidator: grabThrowPrefab field not found. " +
                "Make sure 'grabThrowPrefab' is serialized in BeatSpawner."
            );
            hasErrors = true;
        }
        else if (grabThrowPrefab == null)
        {
            Debug.LogError(
                "BeatSpawnerSetupValidator: grabThrowPrefab is null. " +
                "Assign 'Assets/Beat Rush/Prefabs/GrabThrow/GrabThrowOrb.prefab' in the Inspector."
            );
            hasErrors = true;
        }
        else
        {
            Debug.Log("✓ GrabThrowOrb prefab assigned");
            ValidateGrabThrowPrefab(grabThrowPrefab);
        }

        // Check for GrabThrowTarget in scene
        if (!TryGetFieldValue<GrabThrowTarget>(beatSpawner, "grabThrowTarget", out GrabThrowTarget grabThrowTarget))
        {
            Debug.LogError(
                "BeatSpawnerSetupValidator: grabThrowTarget field not found. " +
                "Make sure 'grabThrowTarget' is serialized in BeatSpawner."
            );
            hasErrors = true;
        }
        else if (grabThrowTarget == null)
        {
            // Try to find it in the scene
            grabThrowTarget = FindAnyObjectByType<GrabThrowTarget>();

            if (grabThrowTarget == null)
            {
                Debug.LogError(
                    "BeatSpawnerSetupValidator: GrabThrowTarget not found in scene. " +
                    "Create an empty GameObject with GrabThrowTarget component and assign it in BeatSpawner Inspector."
                );
                hasErrors = true;
            }
            else
            {
                Debug.Log("✓ GrabThrowTarget found in scene (but not assigned in Inspector - will use auto-find)");
                ValidateGrabThrowTarget(grabThrowTarget);
            }
        }
        else
        {
            Debug.Log("✓ GrabThrowTarget assigned");
            ValidateGrabThrowTarget(grabThrowTarget);
        }

        // Check for AudioManager
        if (FindAnyObjectByType<AudioManager>() == null)
        {
            Debug.LogWarning(
                "BeatSpawnerSetupValidator: AudioManager not found. " +
                "This will cause issues with sound playback."
            );
        }
        else
        {
            Debug.Log("✓ AudioManager found");
        }

        // Check for ScoreManager
        if (FindAnyObjectByType<ScoreManager>() == null)
        {
            Debug.LogWarning(
                "BeatSpawnerSetupValidator: ScoreManager not found. " +
                "Points won't be tracked."
            );
        }
        else
        {
            Debug.Log("✓ ScoreManager found");
        }

        // Check for MissManager
        if (FindAnyObjectByType<MissManager>() == null)
        {
            Debug.LogWarning(
                "BeatSpawnerSetupValidator: MissManager not found. " +
                "Misses won't be tracked."
            );
        }
        else
        {
            Debug.Log("✓ MissManager found");
        }

        // Check for UIManager
        if (FindAnyObjectByType<UIManager>() == null)
        {
            Debug.LogWarning(
                "BeatSpawnerSetupValidator: UIManager not found. " +
                "UI won't be updated."
            );
        }
        else
        {
            Debug.Log("✓ UIManager found");
        }

        if (hasErrors)
        {
            Debug.LogError(
                "========== VALIDATION FAILED: Setup errors found! Check logs above. =========="
            );
            validationPassed = false;
        }
        else
        {
            Debug.Log("========== VALIDATION PASSED ✓ ==========");
            validationPassed = true;
        }
    }

    private void ValidateGrabThrowPrefab(GameObject prefab)
    {
        GameObject tempInstance = Instantiate(prefab);

        if (tempInstance.GetComponent<GrabThrowObject>() == null)
        {
            Debug.LogError("GrabThrowPrefab: Missing GrabThrowObject component!");
        }
        else
        {
            Debug.Log("  ✓ GrabThrowObject component present");
        }

        if (tempInstance.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>() == null)
        {
            Debug.LogError("GrabThrowPrefab: Missing XRGrabInteractable component!");
        }
        else
        {
            Debug.Log("  ✓ XRGrabInteractable component present");
        }

        if (tempInstance.GetComponent<Rigidbody>() == null)
        {
            Debug.LogError("GrabThrowPrefab: Missing Rigidbody component!");
        }
        else
        {
            Rigidbody rb = tempInstance.GetComponent<Rigidbody>();
            Debug.Log("  ✓ Rigidbody component present");

            if (!rb.isKinematic)
            {
                Debug.LogWarning("    ⚠ Rigidbody should be Kinematic initially!");
            }
        }

        if (tempInstance.GetComponentInChildren<Renderer>() == null)
        {
            Debug.LogWarning("GrabThrowPrefab: No Renderer found (won't be visible)!");
        }
        else
        {
            Debug.Log("  ✓ Renderer component present");
        }

        Destroy(tempInstance);
    }

    private void ValidateGrabThrowTarget(GrabThrowTarget target)
    {
        Collider col = target.GetComponent<Collider>();

        if (col == null)
        {
            Debug.LogError("GrabThrowTarget: Missing Collider component!");
        }
        else if (!col.isTrigger)
        {
            Debug.LogError("GrabThrowTarget: Collider must be set as 'Is Trigger'!");
        }
        else
        {
            Debug.Log("  ✓ Collider is properly configured as trigger");
        }
    }

    private bool TryGetFieldValue<T>(object obj, string fieldName, out T value) where T : class
    {
        value = null;

        var field = obj.GetType().GetField(
            fieldName,
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance
        );

        if (field == null)
        {
            return false;
        }

        value = field.GetValue(obj) as T;
        return true;
    }

    public bool ValidationPassed => validationPassed;
}
