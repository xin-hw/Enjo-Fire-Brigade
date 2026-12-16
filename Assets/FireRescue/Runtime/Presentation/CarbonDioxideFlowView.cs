using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FireRescue
{
    // Draw strokes from in-flight gas packets, including after trigger release.
    public sealed class CarbonDioxideFlowView : MonoBehaviour
    {
        const int Rows = 13;
        const int VerticesPerLine = Rows * 4;
        const float StrokeTravelRate = .84f;
        const float CurlWidthScale = .66f;
        static readonly Color32 Ink = new(21, 81, 113, 245);
        static readonly Color32 LightInk = new(40, 118, 151, 231);
        [SerializeField] SprayEmitter emitter;
        [SerializeField] Camera view;
        readonly List<Vector3> vertices = new(SprayEmitter.ParticleCapacity * VerticesPerLine);
        readonly List<Color32> colours = new(SprayEmitter.ParticleCapacity * VerticesPerLine);
        readonly List<int> indices = new(SprayEmitter.ParticleCapacity * (Rows - 1) * 12);
        Mesh mesh;
        Material material;
        MeshRenderer meshView;

        public int VisibleLines { get; private set; }
        public void Initialize(SprayEmitter spray, Camera camera) { emitter = spray; view = camera; }

        void Awake()
        {
            mesh = new Mesh { name = "Carbon dioxide streamlines" };
            mesh.MarkDynamic();
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            meshView = gameObject.AddComponent<MeshRenderer>();
            material = new Material(Shader.Find("Sprites/Default")) { name = "Pressurized gas line", renderQueue = 3024 };
            meshView.sharedMaterial = material;
            meshView.shadowCastingMode = ShadowCastingMode.Off;
            meshView.receiveShadows = false;
            meshView.enabled = false;
        }

        void LateUpdate()
        {
            vertices.Clear(); colours.Clear(); indices.Clear();
            Vector3 viewForward = view.transform.forward;
            Matrix4x4 local = transform.worldToLocalMatrix;
            for (int i = 0; i < emitter.ActiveParticleCount; i++)
            {
                var flight = emitter.GetParticle(i, StrokeTravelRate, ElementKind.CarbonDioxide);
                if (flight.Element != ElementKind.CarbonDioxide) continue;
                float density = Sample(flight, 71);
                if (density < .30f) continue;
                Vector3 path = flight.Position - flight.TrailStart;
                float travel = path.magnitude;
                if (travel < .065f) continue;
                Vector3 along = path / travel;
                Vector3 outward = Vector3.Cross(along, viewForward).normalized * (Sample(flight, 83) < .5f ? -1f : 1f);
                float style = Sample(flight, 97);
                float curl = style < .35f ? 0f : SmoothRange(flight.AgeSeconds, .09f, .23f);
                float turn = curl * Mathf.Lerp(1.70f, 3.35f, Sample(flight, 109));
                float startAngle = turn * Mathf.Lerp(0f, .18f, Sample(flight, 127));
                float length = Mathf.Min(travel * .88f, Mathf.Lerp(.33f, .78f, Sample(flight, 139)) * (1f + .22f * curl));
                float radius = turn > .001f ? length / turn : 0f;
                float startSin = Mathf.Sin(startAngle);
                float startCos = Mathf.Cos(startAngle);
                float peakAngle = Mathf.Min(startAngle + turn, Mathf.PI * .5f);
                float ahead = radius > 0f ? radius * (Mathf.Sin(peakAngle) - startSin) : length;
                Vector3 anchor = flight.Position - along * ahead;
                float spacing = Mathf.Lerp(.012f, .068f, Sample(flight, 151)) * Mathf.Min(1f, travel * 3f) + .035f * curl;
                Vector3 origin = anchor + outward * spacing;
                Vector3 curlSide = outward * CurlWidthScale;
                // Keep the outer arc on its side of furniture and cutaway walls.
                float widest = spacing + radius * CurlWidthScale * (startCos - Mathf.Cos(Mathf.Min(startAngle + turn, Mathf.PI)));
                if (widest > .12f && emitter.TryClipWaterSpan(anchor, anchor + outward * widest, .018f, out _)) continue;
                float width = Mathf.Lerp(.032f, .044f, Sample(flight, 163));
                float fade = SmoothRange(flight.AgeSeconds, .010f, .040f) *
                    (1f - SmoothRange(flight.NormalizedAge / StrokeTravelRate, .66f, .98f));
                Color32 ink = Color32.Lerp(Ink, LightInk, style * .68f);
                int start = vertices.Count;
                for (int row = 0; row < Rows; row++)
                {
                    float t = row / (float)(Rows - 1);
                    float angle = startAngle + turn * t;
                    float sin = Mathf.Sin(angle), cos = Mathf.Cos(angle);
                    Vector3 center = radius > 0f
                        ? origin + radius * (along * (sin - startSin) + curlSide * (startCos - cos))
                        : origin + along * (length * t);
                    Vector3 tangent = along * cos + curlSide * sin;
                    float endFade = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(t, 1f - t) * 7f));
                    Vector3 offset = Vector3.Cross(tangent, viewForward).normalized * (width * Mathf.Lerp(.5f, 1f, endFade));
                    Color32 tint = ink;
                    tint.a = (byte)(ink.a * fade * endFade);
                    vertices.Add(local.MultiplyPoint3x4(center - offset));
                    vertices.Add(local.MultiplyPoint3x4(center + offset));
                    colours.Add(tint); colours.Add(tint);
                    // Thin ice-white centre inside the darker ribbon stays visible on wood and ash.
                    offset *= .48f;
                    vertices.Add(local.MultiplyPoint3x4(center - offset));
                    vertices.Add(local.MultiplyPoint3x4(center + offset));
                    Color32 glint = new(226, 252, 255, tint.a);
                    colours.Add(glint); colours.Add(glint);
                    if (row == Rows - 1) continue;
                    for (int layer = 0; layer < 2; layer++)
                    {
                        int edge = start + row * 4 + layer * 2;
                        indices.Add(edge); indices.Add(edge + 1); indices.Add(edge + 4);
                        indices.Add(edge + 1); indices.Add(edge + 5); indices.Add(edge + 4);
                    }
                }
            }
            VisibleLines = vertices.Count / VerticesPerLine;
            meshView.enabled = VisibleLines != 0;
            if (!meshView.enabled) return;
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colours);
            mesh.SetTriangles(indices, 0);
        }

        static float Sample(SprayEmitter.ParticleSample flight, uint channel) => SprayEmitter.SampleVariation(flight.Seed, channel);

        static float SmoothRange(float value, float start, float end) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, value));

        void OnDestroy()
        {
            if (mesh) Destroy(mesh);
            if (material) Destroy(material);
        }
    }
}
