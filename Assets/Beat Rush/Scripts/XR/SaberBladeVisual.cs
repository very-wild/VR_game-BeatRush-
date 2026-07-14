using UnityEngine;

public class SaberBladeVisual : MonoBehaviour
{
    [Header("Blade Points")]
    [SerializeField] private Transform bladeBase;
    [SerializeField] private Transform bladeTip;

    [Header("Blade Materials")]
    [SerializeField] private Material bladeMaterial;
    [SerializeField] private Material coreMaterial;
    [SerializeField] private Material softGlowMaterial;
    [SerializeField] private Material trailMaterial;

    [Header("Blade Size")]
    [SerializeField] private float bladeWidth = 0.018f;
    [SerializeField] private float coreWidth = 0.006f;
    [SerializeField] private float softGlowWidth = 0.024f;

    [Header("Trail")]
    [SerializeField] private float trailTime = 0.12f;
    [SerializeField] private float trailWidthMultiplier = 1.5f;

    [Header("Hilt Materials")]
    [SerializeField] private Material hiltMaterial;
    [SerializeField] private Material emitterMaterial;

    [Header("Hilt Size")]
    [SerializeField] private float hiltLength = 0.22f;
    [SerializeField] private float hiltWidth = 0.035f;
    [SerializeField] private float emitterWidth = 0.045f;
    [SerializeField] private float emitterLength = 0.03f;
    [SerializeField] private float endCapLength = 0.025f;

    private GameObject outerBlade;
    private GameObject bladeCore;
    private GameObject softGlowBlade;

    private GameObject hiltBody;
    private GameObject emitterRing;
    private GameObject endCap;

    private GameObject trailObject;
    private TrailRenderer trailRenderer;

    private void Start()
    {
        outerBlade = CreateCylinderPart(
            $"{gameObject.name}_OuterBlade",
            bladeMaterial
        );

        bladeCore = CreateCylinderPart(
            $"{gameObject.name}_BladeCore",
            coreMaterial
        );

        softGlowBlade = CreateCylinderPart(
            $"{gameObject.name}_SoftGlow",
            softGlowMaterial
        );

        CreateHilt();
        CreateTrail();
    }

    private GameObject CreateCylinderPart(
        string objectName,
        Material material
    )
    {
        GameObject part =
            GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        part.name = objectName;

        // Absichtlich kein Parent:
        // So übernimmt das Visual keine problematische,
        // ungleichmäßige Skalierung aus der XR-Hierarchie.
        part.transform.SetParent(null);

        Collider partCollider =
            part.GetComponent<Collider>();

        if (partCollider != null)
        {
            Destroy(partCollider);
        }

        MeshRenderer meshRenderer =
            part.GetComponent<MeshRenderer>();

        if (meshRenderer != null)
        {
            meshRenderer.shadowCastingMode =
                UnityEngine.Rendering.ShadowCastingMode.Off;

            meshRenderer.receiveShadows = false;

            if (material != null)
            {
                meshRenderer.material = material;
            }
        }

        return part;
    }

    private void CreateHilt()
    {
        hiltBody = CreateCylinderPart(
            $"{gameObject.name}_HiltBody",
            hiltMaterial
        );

        emitterRing = CreateCylinderPart(
            $"{gameObject.name}_EmitterRing",
            emitterMaterial
        );

        endCap = CreateCylinderPart(
            $"{gameObject.name}_EndCap",
            hiltMaterial
        );
    }

    private void CreateTrail()
    {
        trailObject = new GameObject(
            $"{gameObject.name}_Trail"
        );

        trailObject.transform.SetParent(null);

        trailRenderer =
            trailObject.AddComponent<TrailRenderer>();

        trailRenderer.time = trailTime;
        trailRenderer.minVertexDistance = 0.01f;

        trailRenderer.startWidth =
            bladeWidth * trailWidthMultiplier;

        trailRenderer.endWidth = 0f;

        trailRenderer.numCapVertices = 4;
        trailRenderer.numCornerVertices = 4;

        trailRenderer.alignment =
            LineAlignment.View;

        trailRenderer.textureMode =
            LineTextureMode.Stretch;

        trailRenderer.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        trailRenderer.receiveShadows = false;
        trailRenderer.autodestruct = false;
        trailRenderer.emitting = true;

        if (trailMaterial != null)
        {
            trailRenderer.material = trailMaterial;
        }
    }

    private void LateUpdate()
    {
        if (
            outerBlade == null ||
            bladeCore == null ||
            softGlowBlade == null ||
            hiltBody == null ||
            emitterRing == null ||
            endCap == null ||
            bladeBase == null ||
            bladeTip == null
        )
        {
            return;
        }

        Vector3 basePosition = bladeBase.position;
        Vector3 tipPosition = bladeTip.position;
        Vector3 direction = tipPosition - basePosition;

        float bladeLength = direction.magnitude;

        if (bladeLength <= Mathf.Epsilon)
        {
            SetVisualVisibility(false);

            if (trailRenderer != null)
            {
                trailRenderer.emitting = false;
            }

            return;
        }

        SetVisualVisibility(true);

        Vector3 forward = direction.normalized;
        Vector3 backward = -forward;

        Quaternion rotation =
            Quaternion.FromToRotation(
                Vector3.up,
                forward
            );

        Vector3 bladeCenter =
            basePosition + forward * (bladeLength * 0.5f);

        UpdateCylinderPart(
            softGlowBlade,
            bladeCenter,
            rotation,
            softGlowWidth,
            bladeLength
        );

        UpdateCylinderPart(
            outerBlade,
            bladeCenter,
            rotation,
            bladeWidth,
            bladeLength
        );

        UpdateCylinderPart(
            bladeCore,
            bladeCenter,
            rotation,
            coreWidth,
            bladeLength + 0.005f
        );

        Vector3 hiltCenter =
            basePosition + backward * (hiltLength * 0.5f);

        UpdateCylinderPart(
            hiltBody,
            hiltCenter,
            rotation,
            hiltWidth,
            hiltLength
        );

        Vector3 emitterCenter =
            basePosition + backward * (emitterLength * 0.5f);

        UpdateCylinderPart(
            emitterRing,
            emitterCenter,
            rotation,
            emitterWidth,
            emitterLength
        );

        Vector3 endCapCenter =
            basePosition +
            backward * (hiltLength + endCapLength * 0.5f);

        UpdateCylinderPart(
            endCap,
            endCapCenter,
            rotation,
            hiltWidth * 1.1f,
            endCapLength
        );

        if (trailObject != null && trailRenderer != null)
        {
            trailObject.transform.position = tipPosition;
            trailRenderer.emitting = true;
        }
    }

    private void SetVisualVisibility(bool visible)
    {
        outerBlade.SetActive(visible);
        bladeCore.SetActive(visible);
        softGlowBlade.SetActive(visible);

        hiltBody.SetActive(visible);
        emitterRing.SetActive(visible);
        endCap.SetActive(visible);
    }

    private void UpdateCylinderPart(
        GameObject part,
        Vector3 position,
        Quaternion rotation,
        float width,
        float length
    )
    {
        part.transform.position = position;
        part.transform.rotation = rotation;

        // Unity-Cylinder hat standardmäßig Höhe 2
        // und verläuft entlang seiner lokalen Y-Achse.
        part.transform.localScale =
            new Vector3(
                width,
                length * 0.5f,
                width
            );
    }

    private void OnDisable()
    {
        if (trailRenderer != null)
        {
            trailRenderer.Clear();
            trailRenderer.emitting = false;
        }
    }

    private void OnDestroy()
    {
        DestroyVisualPart(outerBlade);
        DestroyVisualPart(bladeCore);
        DestroyVisualPart(softGlowBlade);

        DestroyVisualPart(hiltBody);
        DestroyVisualPart(emitterRing);
        DestroyVisualPart(endCap);

        if (trailObject != null)
        {
            Destroy(trailObject);
        }
    }

    private void DestroyVisualPart(GameObject part)
    {
        if (part != null)
        {
            Destroy(part);
        }
    }
}