using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Steca, as the Conqrix dream of it: blue plains, red rivers, what is left of a citadel, and on a rock above them the cell in
    /// which Obsidnia is kept. All of it was lit beforehand, in Resources/Dreams, so here it is only pictures on shapes. He himself
    /// stands in real light, and his chains follow his wrists.
    /// </summary>
    public class Steca : MonoBehaviour
    {
        /// <summary>How far the camera sees, and how many seconds it takes from the plains to the bars.</summary>
        public const float Far = 1800f, Flight = 9f;

        class Chain
        {
            public Transform from;
            public Vector3 to;              // in the cell
            public float sag;
            public Transform[] links;
        }

        static readonly int BaseMap = Shader.PropertyToID("_BaseMap"), BaseColor = Shader.PropertyToID("_BaseColor");
        readonly List<Chain> chains = new List<Chain>();
        readonly List<Object> made = new List<Object>();
        Material river, iron;
        Mesh link;

        /// <param name="glow">A material that shines by itself.</param>
        /// <param name="metal">One that needs light.</param>
        /// <param name="dust">What drifts through every dream.</param>
        public static Steca Raise(Material glow, Material metal, Transform dust)
        {
            var model = Resources.Load<GameObject>("Dreams/Steca");
            if (model == null) return null;     // then he comes to them in the dark, like the others
            var steca = new GameObject("Steca").AddComponent<Steca>();
            steca.transform.position = new Vector3(0f, -900f, 0f);
            var land = Instantiate(model, steca.transform);
            foreach (var part in land.GetComponentsInChildren<MeshRenderer>())
            {
                var paint = steca.Own(new Material(glow));
                paint.SetTexture(BaseMap, Resources.Load<Texture2D>("Dreams/Steca_" + part.name));
                paint.SetColor(BaseColor, Color.white * (part.name == "River" ? 2.4f : 1f));
                part.sharedMaterials = new[] { paint };
                part.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                if (part.name == "River") steca.river = paint;
            }
            steca.iron = steca.Own(new Material(metal));
            steca.iron.SetColor(BaseColor, new Color(0.17f, 0.15f, 0.19f));
            steca.link = steca.Own(Loop(0.034f, 0.0105f, 1.75f));

            void Lamp(LightType type, Vector3 at, Color colour, float strength, float range, bool shadows = false)
            {
                var light = new GameObject("Lamp").AddComponent<Light>();
                light.transform.SetParent(steca.transform, false);
                light.transform.localPosition = at;
                light.transform.localRotation = Quaternion.LookRotation(new Vector3(0f, 1.9f, 0f) - at);
                light.type = type;
                light.spotAngle = 52f;
                light.innerSpotAngle = 22f;
                light.color = colour;
                light.intensity = strength;
                light.range = range;
                light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            }
            Lamp(LightType.Spot, new Vector3(1.6f, 4.2f, 3.6f), new Color(0.82f, 0.80f, 1f), 46f, 11f, true);
            Lamp(LightType.Spot, new Vector3(-1.5f, 3.4f, -4.2f), new Color(1f, 0.26f, 0.16f), 62f, 10f);     // the river, through the window
            Lamp(LightType.Spot, new Vector3(2.4f, 3.9f, -2.6f), new Color(0.66f, 0.40f, 1f), 46f, 9f);
            Lamp(LightType.Point, new Vector3(-3.1f, 2.95f, 1.35f), new Color(0.64f, 0.36f, 1f), 7f, 6f);
            Lamp(LightType.Point, new Vector3(3.1f, 2.95f, 1.35f), new Color(0.64f, 0.36f, 1f), 7f, 6f);
            if (dust != null) Instantiate(dust.gameObject, steca.transform).transform.localPosition = dust.localPosition;
            return steca;
        }

        /// <summary>Puts him in irons, by the wrists to the walls and by the ankles to the floor.</summary>
        public void Hold(WandererBody who)
        {
            if (who == null) return;
            float size = who.Height / 2.3f;
            foreach (var bone in who.GetComponentsInChildren<Transform>())
            {
                bool hand = bone.name.StartsWith("Hand_"), foot = bone.name.StartsWith("Foot_");
                if (!hand && !foot) continue;
                // Whichever side of the cell he is on, that is the wall he is chained to.
                float side = Mathf.Sign(transform.InverseTransformPoint(bone.position).x);
                var limb = bone.position - bone.parent.position;
                var cuff = new GameObject("Cuff", typeof(MeshFilter), typeof(MeshRenderer)).transform;
                cuff.GetComponent<MeshFilter>().sharedMesh = Own(Loop((hand ? 0.100f : 0.128f) * size, 0.024f * size, 1f, 28));
                cuff.GetComponent<MeshRenderer>().sharedMaterial = iron;
                cuff.SetPositionAndRotation(bone.position - limb.normalized * (hand ? 0.02f : 0.05f), Quaternion.FromToRotation(Vector3.forward, limb));
                cuff.SetParent(bone, true);
                Hang(cuff, hand ? new Vector3(side * 3.5f, 3.26f, -0.9f) : new Vector3(side * 2.7f, 0.1f, -0.9f), hand ? 0.62f : 0.28f);
            }
        }

        void Hang(Transform from, Vector3 to, float sag)
        {
            float length = Vector3.Distance(transform.InverseTransformPoint(from.position), to);
            var links = new Transform[Mathf.CeilToInt((length + sag * 1.1f) / 0.083f)];
            for (int i = 0; i < links.Length; i++)
            {
                var one = new GameObject("Link", typeof(MeshFilter), typeof(MeshRenderer)).transform;
                one.GetComponent<MeshFilter>().sharedMesh = link;
                one.GetComponent<MeshRenderer>().sharedMaterial = iron;
                one.SetParent(transform, false);
                links[i] = one;
            }
            chains.Add(new Chain { from = from, to = to, sag = sag, links = links });
        }

        void LateUpdate()
        {
            if (river != null) river.SetTextureOffset(BaseMap, new Vector2(0f, Time.time * -0.012f));
            foreach (var c in chains)
            {
                if (c.from == null) continue;
                var a = transform.InverseTransformPoint(c.from.position);
                Vector3 At(float t)
                {
                    var p = Vector3.Lerp(a, c.to, t);
                    p.y = Mathf.Max(0.045f, p.y - c.sag * 4f * t * (1f - t));
                    return p;
                }
                for (int i = 0; i < c.links.Length; i++)
                {
                    float t = (i + 0.5f) / c.links.Length;
                    var way = At(t + 0.01f) - At(t - 0.01f);
                    c.links[i].localPosition = At(t);
                    c.links[i].localRotation = Quaternion.LookRotation(way) * Quaternion.Euler(0f, 0f, i % 2 * 90f) * Quaternion.Euler(0f, 90f, 0f);
                }
            }
        }

        /// <summary>From high over the plains down to the bars, and then slowly closer while he talks.</summary>
        public void Film(Camera view, float t, float height)
        {
            // It is black for the first seconds, and the last stretch is the slowest.
            float left = 1f - Mathf.Clamp01((t - 2.2f) / Flight);
            left = left * left * (1.6f - 0.6f * left);
            float near = Mathf.Lerp(4.95f, 4.1f, Mathf.SmoothStep(0f, 1f, (t - 2.2f - Flight) / 24f)) * Mathf.Max(1f, height / 2.95f);
            var stand = new Vector3(Mathf.Sin(t * 0.13f) * 0.10f, 1.95f + Mathf.Sin(t * 0.3f) * 0.03f, near);
            var from = stand + new Vector3(-13f * left, 13.5f * left * (0.35f + 0.65f * left), 48f * left);
            var at = new Vector3(0f, Mathf.Lerp(height * 0.73f, 1.2f, left), 0f);
            view.transform.SetPositionAndRotation(transform.TransformPoint(from), Quaternion.LookRotation(at - from, Vector3.up));
            view.fieldOfView = 42f;
        }

        T Own<T>(T thing) where T : Object { made.Add(thing); return thing; }

        void OnDestroy() { foreach (var thing in made) Destroy(thing); }

        /// <summary>A ring around z, or a link of a chain when it is longer than wide.</summary>
        static Mesh Loop(float radius, float thick, float stretch, int around = 14)
        {
            const int Side = 7;
            var points = new Vector3[around * Side];
            var normals = new Vector3[around * Side];
            var corners = new int[around * Side * 6];
            for (int i = 0, k = 0; i < around; i++)
            {
                float a = i * Mathf.PI * 2f / around;
                var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                for (int j = 0; j < Side; j++)
                {
                    float b = j * Mathf.PI * 2f / Side;
                    int n = i * Side + j, next = (i + 1) % around * Side, up = (j + 1) % Side;
                    normals[n] = way * Mathf.Cos(b) + Vector3.forward * Mathf.Sin(b);
                    points[n] = new Vector3(way.x * radius * stretch, way.y * radius, 0f) + normals[n] * thick;
                    foreach (int corner in new[] { n, next + j, i * Side + up, i * Side + up, next + j, next + up }) corners[k++] = corner;
                }
            }
            var mesh = new Mesh { name = "Loop", vertices = points, normals = normals, triangles = corners };
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
