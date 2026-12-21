using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>Formations understood by NVVectorField.shader. Order matters.</summary>
    public enum FieldShape { Ring, Route, Gate, Lattice, Chart, Adrift }

    /// <summary>
    /// The swarm from the logo. It orbits the planet as a ring and re-forms
    /// whenever a different menu entry is selected.
    /// </summary>
    [ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class VectorField : MonoBehaviour
    {
        [SerializeField, Range(1000, 120000)] int points = 52000;
        [SerializeField] FieldShape restShape = FieldShape.Ring;
        [SerializeField] float morphSeconds = 1.9f;

        static readonly int ShapeA = Shader.PropertyToID("_ShapeA");
        static readonly int ShapeB = Shader.PropertyToID("_ShapeB");
        static readonly int Blend = Shader.PropertyToID("_Blend");
        static readonly int BurstId = Shader.PropertyToID("_Burst");
        static readonly int Clock = Shader.PropertyToID("_Clock");
        static readonly int Brightness = Shader.PropertyToID("_Brightness");

        MeshRenderer view;
        MaterialPropertyBlock block;
        Mesh mesh;
        FieldShape from, to, queued;
        float blend = 1f, clock, reveal = 1f;

        public float Burst { get; set; }
        public float Speed { get; set; } = 1f;
        public float Reveal { get => reveal; set => reveal = Mathf.Clamp01(value); }

        void OnEnable()
        {
            view = GetComponent<MeshRenderer>();
            block = new MaterialPropertyBlock();
            from = to = queued = restShape;
            Build();
            Push();
        }

        void OnDisable()
        {
            if (mesh == null) return;
            if (Application.isPlaying) Destroy(mesh); else DestroyImmediate(mesh);
        }

        public void Form(FieldShape shape) => queued = shape;

        void Update()
        {
            float dt = Application.isPlaying ? Time.unscaledDeltaTime : 0f;
            clock += dt * Speed;
            if (blend < 1f) blend = Mathf.Min(1f, blend + dt / morphSeconds * (queued != to ? 2.2f : 1f));
            else if (queued != to) { from = to; to = queued; blend = 0f; }
            Push();
        }

        void Push()
        {
            if (view == null) return;
            view.GetPropertyBlock(block);
            block.SetFloat(ShapeA, (int)from);
            block.SetFloat(ShapeB, (int)to);
            block.SetFloat(Blend, blend);
            block.SetFloat(BurstId, Burst);
            block.SetFloat(Clock, clock);
            block.SetFloat(Brightness, reveal);
            view.SetPropertyBlock(block);
        }

        void Build()
        {
            var random = new System.Random(4711);
            var corners = new Vector3[points * 4];
            var seeds = new Vector4[points * 4];
            var indices = new int[points * 6];
            for (int i = 0; i < points; i++)
            {
                var seed = new Vector4((float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble(), (float)random.NextDouble());
                int v = i * 4, t = i * 6;
                corners[v] = new Vector3(-1, -1); corners[v + 1] = new Vector3(-1, 1);
                corners[v + 2] = new Vector3(1, 1); corners[v + 3] = new Vector3(1, -1);
                for (int k = 0; k < 4; k++) seeds[v + k] = seed;
                indices[t] = v; indices[t + 1] = v + 1; indices[t + 2] = v + 2;
                indices[t + 3] = v; indices[t + 4] = v + 2; indices[t + 5] = v + 3;
            }
            mesh = new Mesh { name = "Vector Field", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.HideAndDontSave };
            mesh.vertices = corners;
            mesh.SetUVs(0, seeds);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, false);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 12f);
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }
    }
}
