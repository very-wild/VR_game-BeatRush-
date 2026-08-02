using System.Collections.Generic;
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
    [SerializeField] private float trailBladeCoverage = 1f;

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
    private Mesh trailMesh;
    private MeshRenderer trailMeshRenderer;
    private readonly List<TrailSample> trailSamples =
        new List<TrailSample>();

    private struct TrailSample
    {
        public readonly Vector3 BasePosition;
        public readonly Vector3 TipPosition;
        public readonly float Time;

        public TrailSample(
            Vector3 basePosition,
            Vector3 tipPosition,
            float time
        )
        {
            BasePosition = basePosition;
            TipPosition = tipPosition;
            Time = time;
        }
    }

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
        trailObject.transform.SetPositionAndRotation(
            Vector3.zero,
            Quaternion.identity
        );

        trailMesh = new Mesh
        {
            name = $"{gameObject.name}_TrailMesh"
        };

        trailMesh.MarkDynamic();

        MeshFilter trailMeshFilter =
            trailObject.AddComponent<MeshFilter>();

        trailMeshFilter.sharedMesh = trailMesh;

        trailMeshRenderer =
            trailObject.AddComponent<MeshRenderer>();

        trailMeshRenderer.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        trailMeshRenderer.receiveShadows = false;

        if (trailMaterial != null)
        {
            trailMeshRenderer.material = trailMaterial;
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
            SetTrailEmitting(false);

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

        UpdateTrail(
            basePosition,
            tipPosition,
            forward,
            bladeLength
        );
    }

    private void UpdateTrail(
        Vector3 basePosition,
        Vector3 tipPosition,
        Vector3 forward,
        float bladeLength
    )
    {
        if (trailMesh == null)
        {
            return;
        }

        float now = Time.time;
        float coverage = Mathf.Clamp01(trailBladeCoverage);

        Vector3 bladeCenter =
            (basePosition + tipPosition) * 0.5f;

        Vector3 coveredBase =
            bladeCenter - forward * (bladeLength * coverage * 0.5f);

        Vector3 coveredTip =
            bladeCenter + forward * (bladeLength * coverage * 0.5f);

        trailSamples.Add(
            new TrailSample(
                coveredBase,
                coveredTip,
                now
            )
        );

        float safeTrailTime =
            Mathf.Max(0.001f, trailTime);

        while (
            trailSamples.Count > 0 &&
            now - trailSamples[0].Time > safeTrailTime
        )
        {
            trailSamples.RemoveAt(0);
        }

        if (trailMeshRenderer != null)
        {
            trailMeshRenderer.enabled = true;
        }

        RebuildTrailMesh(now);
    }

    private void SetTrailEmitting(bool emitting)
    {
        if (trailMeshRenderer != null)
        {
            trailMeshRenderer.enabled = emitting;
        }

        if (!emitting)
        {
            ClearTrail();
        }
    }

    private void RebuildTrailMesh(float now)
    {
        if (trailMesh == null)
        {
            return;
        }

        int sampleCount = trailSamples.Count;

        if (sampleCount < 2)
        {
            trailMesh.Clear();
            return;
        }

        Vector3[] vertices =
            new Vector3[sampleCount * 2];

        Vector2[] uvs =
            new Vector2[sampleCount * 2];

        Color[] colors =
            new Color[sampleCount * 2];

        int[] triangles =
            new int[(sampleCount - 1) * 12];

        for (int i = 0; i < sampleCount; i++)
        {
            TrailSample sample = trailSamples[i];
            float trailT = (float)i / (sampleCount - 1);
            float safeTrailTime =
                Mathf.Max(0.001f, trailTime);

            float age =
                Mathf.Clamp01((now - sample.Time) / safeTrailTime);
            float alpha = 1f - age;

            int vertexIndex = i * 2;

            vertices[vertexIndex] = sample.BasePosition;
            vertices[vertexIndex + 1] = sample.TipPosition;

            uvs[vertexIndex] = new Vector2(trailT, 0f);
            uvs[vertexIndex + 1] = new Vector2(trailT, 1f);

            Color color = new Color(1f, 1f, 1f, alpha);

            colors[vertexIndex] = color;
            colors[vertexIndex + 1] = color;
        }

        int triangleIndex = 0;

        for (int i = 0; i < sampleCount - 1; i++)
        {
            int a = i * 2;
            int b = a + 1;
            int c = a + 2;
            int d = a + 3;

            triangles[triangleIndex++] = a;
            triangles[triangleIndex++] = c;
            triangles[triangleIndex++] = b;

            triangles[triangleIndex++] = b;
            triangles[triangleIndex++] = c;
            triangles[triangleIndex++] = d;

            triangles[triangleIndex++] = a;
            triangles[triangleIndex++] = b;
            triangles[triangleIndex++] = c;

            triangles[triangleIndex++] = b;
            triangles[triangleIndex++] = d;
            triangles[triangleIndex++] = c;
        }

        trailMesh.Clear();
        trailMesh.vertices = vertices;
        trailMesh.uv = uvs;
        trailMesh.colors = colors;
        trailMesh.triangles = triangles;
        trailMesh.RecalculateBounds();
    }

    private void ClearTrail()
    {
        trailSamples.Clear();

        if (trailMesh != null)
        {
            trailMesh.Clear();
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
        ClearTrail();
        SetTrailEmitting(false);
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

        if (trailMesh != null)
        {
            Destroy(trailMesh);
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
