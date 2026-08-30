using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GrabThrowQuickStart : MonoBehaviour
{
    [Header("Quick Setup")]
    [SerializeField] private bool validateOnStart = true;
    [SerializeField] private bool autoFixIssues = false;

    private void Start()
    {
        if (!validateOnStart)
            return;

        Debug.Log("========== GRABTHROW QUICK START ==========");
        ValidateAndReport();
    }

    private void ValidateAndReport()
    {
        bool allGood = true;

        // 1. Check BeatSpawner
        BeatSpawner beatSpawner = FindAnyObjectByType<BeatSpawner>();
        if (beatSpawner == null)
        {
            Debug.LogError("❌ BeatSpawner nicht gefunden in der Szene!");
            allGood = false;
        }
        else
        {
            Debug.Log("✓ BeatSpawner gefunden");
        }

        // 2. Check GrabThrowTarget
        GrabThrowTarget target = FindAnyObjectByType<GrabThrowTarget>();
        if (target == null)
        {
            Debug.LogError("❌ GrabThrowTarget nicht in der Szene!");
            allGood = false;
        }
        else
        {
            Debug.Log("✓ GrabThrowTarget gefunden");

            // Validate collider
            Collider col = target.GetComponent<Collider>();
            if (col == null)
            {
                Debug.LogError("  ❌ GrabThrowTarget hat keinen Collider!");
                allGood = false;
            }
            else if (!col.isTrigger)
            {
                Debug.LogError("  ❌ GrabThrowTarget Collider ist nicht auf 'Is Trigger' gesetzt!");
                if (autoFixIssues)
                {
                    col.isTrigger = true;
                    Debug.Log("  ✓ Auto-Fixed: Collider zu Trigger");
                }
                allGood = false;
            }
            else
            {
                Debug.Log("  ✓ Collider ist ein Trigger");
            }
        }

        // 3. Check for necessary managers
        AudioManager audioMgr = FindAnyObjectByType<AudioManager>();
        if (audioMgr == null)
        {
            Debug.LogWarning("⚠ AudioManager nicht gefunden - Sounds werden nicht gespielt");
        }
        else
        {
            Debug.Log("✓ AudioManager gefunden");
        }

        ScoreManager scoreMgr = FindAnyObjectByType<ScoreManager>();
        if (scoreMgr == null)
        {
            Debug.LogWarning("⚠ ScoreManager nicht gefunden - Punkte werden nicht gezählt");
        }
        else
        {
            Debug.Log("✓ ScoreManager gefunden");
        }

        MissManager missMgr = FindAnyObjectByType<MissManager>();
        if (missMgr == null)
        {
            Debug.LogWarning("⚠ MissManager nicht gefunden - Misses werden nicht gezählt");
        }
        else
        {
            Debug.Log("✓ MissManager gefunden");
        }

        UIManager uiMgr = FindAnyObjectByType<UIManager>();
        if (uiMgr == null)
        {
            Debug.LogWarning("⚠ UIManager nicht gefunden - UI wird nicht aktualisiert");
        }
        else
        {
            Debug.Log("✓ UIManager gefunden");
        }

        // 4. Test spawn
        if (beatSpawner != null)
        {
            Debug.Log("\n📊 Beatmap Information:");

            // We can't directly access private fields, but we can at least verify it's working
            Debug.Log("  Beatmap wird geladen... (check Logs für Details)");
        }

        // Final report
        Debug.Log("\n========== SETUP REPORT ==========");
        if (allGood)
        {
            Debug.Log("✓ ALLES KONFIGURIERT! Die Grab-Throw-Mechanik sollte funktionieren.");
            Debug.Log("  Starte das Spiel und es sollte GrabThrow-Events ausführen.");
        }
        else
        {
            Debug.LogError("❌ KONFIGURATIONSFEHLER! Siehe Logs oben und behebe die Probleme.");
        }
        Debug.Log("========== END REPORT ==========\n");
    }

    [ContextMenu("Show GrabThrow Setup Guide")]
    private void ShowSetupGuide()
    {
        Debug.Log(@"
GRAB THROW SETUP QUICK REFERENCE:

1. PREFAB CHECK:
   - Asset: Assets/Beat Rush/Prefabs/GrabThrow/GrabThrowOrb.prefab
   - Components: GrabThrowObject, XRGrabInteractable, Rigidbody, Collider, Renderer
   
2. SCENE SETUP:
   - Create GameObject 'GrabThrowTarget'
   - Add GrabThrowTarget component
   - Add Collider component with 'Is Trigger' enabled
   - Assign to BeatSpawner.grabThrowTarget
   
3. BEATSPAWNER CONFIG:
   - grabThrowPrefab = GrabThrowOrb.prefab
   - grabThrowTarget = GrabThrowTarget GameObject
   - grabDistance = 0.75
   - defaultGrabWindowBeats = 2
   - defaultThrowWindowBeats = 4
   
4. BEATMAP SETUP:
   - Beatmap muss ""grabThrow"" action enthalten
   - Beispiel:
     {
       ""action"": ""grabThrow"",
       ""hand"": ""any"",
       ""col"": 2, ""row"": 1
     }

5. TEST STARTEN:
   - Play im Editor
   - Konsole sollte GrabThrow-Spawn-Meldungen zeigen
   - Beim Greifen sollten Debug-Logs erscheinen
");
    }
}
