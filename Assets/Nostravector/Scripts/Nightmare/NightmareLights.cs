using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Small lights in one colour: embers that drift through a place for as long as it is there, and bursts of them. One mesh for all, made
    /// again every frame out of squares that face the camera.
    /// </summary>
    public class Motes : MonoBehaviour
    {
        struct Mote { public Vector3 at, way; public float left, life, size; }

        readonly List<Mote> all = new List<Mote>();
        Vector3[] points;
        Mesh mesh;
        int most, drifting;
        /// <summary>How fast they come down, for snow. 0 for what rises.</summary>
        float falls;
        /// <summary>What carries them along. Whatever leaves the field with it comes in again on the other side.</summary>
        Vector3 wind;
        Bounds field;
        float seed;

        /// <summary>Room for so many. Whatever comes after that is not shown.</summary>
        public static Motes Begin(Transform parent, Color colour, int most, string name)
        {
            var o = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(parent, false);
            var m = o.AddComponent<Motes>();
            m.most = most;
            m.points = new Vector3[most * 4];
            var triangles = new int[most * 6];
            for (int i = 0; i < most; i++) for (int k = 0; k < 6; k++) triangles[i * 6 + k] = i * 4 + (k < 3 ? k : k == 3 ? 0 : k - 2);
            m.mesh = new Mesh { name = name };
            m.mesh.MarkDynamic();
            m.mesh.vertices = m.points;
            m.mesh.triangles = triangles;
            m.mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 400f);
            o.GetComponent<MeshFilter>().sharedMesh = m.mesh;
            var view = o.GetComponent<MeshRenderer>();
            view.sharedMaterial = Shown.Lamp(colour);
            view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            m.seed = most * 0.37f;
            return m;
        }

        /// <summary>So many of them rise through this field, over and over, or fall through it.</summary>
        public Motes Drift(int count, Bounds where, float falling = 0f, Vector3 blows = default)
        {
            wind = blows;
            field = where;
            falls = falling;
            drifting = Mathf.Min(count, most);
            for (int i = 0; i < drifting; i++) all.Add(Risen(Random.value));
            return this;
        }

        Mote Risen(float k)
        {
            var low = field.min;
            return new Mote
            {
                at = new Vector3(low.x + Random.value * field.size.x, low.y + k * field.size.y, low.z + Random.value * field.size.z),
                way = new Vector3(Random.Range(-0.2f, 0.2f), falls > 0f ? -falls * Random.Range(0.75f, 1.3f) : Random.Range(0.6f, 1.5f), Random.Range(-0.2f, 0.2f)), life = 1f, left = 1f, size = Random.Range(0.010f, 0.030f)
            };
        }

        /// <summary>Thrown out in every direction, mostly upwards.</summary>
        public void Burst(Vector3 where, int count, float speed, float seconds, float size = 0.05f, float wide = 0.3f)
        {
            for (int i = 0; i < count && all.Count < most; i++)
            {
                var way = Random.onUnitSphere;
                way.y = way.y * 0.7f + 0.45f;
                float life = seconds * Random.Range(0.45f, 1f);
                all.Add(new Mote { at = where + way * (wide * Random.value), way = way * (speed * Random.Range(0.25f, 1f)), life = life, left = life, size = size * Random.Range(0.35f, 1f) });
            }
        }

        /// <summary>Takes away the bursts. What drifts stays.</summary>
        public void Quench() { if (all.Count > drifting) all.RemoveRange(drifting, all.Count - drifting); }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f), t = Time.time;
            var eye = Camera.main != null ? Camera.main.transform : transform;
            Vector3 right = eye.right, up = eye.up;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var m = all[i];
                if (i < drifting)
                {
                    m.at += (m.way + new Vector3(Mathf.PerlinNoise(t * 0.7f + i, seed) - 0.5f, 0f, Mathf.PerlinNoise(seed, t * 0.7f + i) - 0.5f) * 1.4f + wind * (0.7f + 0.6f * Mathf.Repeat(i * 0.618f, 1f))) * dt;
                    if (wind.x != 0f) m.at.x = field.min.x + Mathf.Repeat(m.at.x - field.min.x, field.size.x);
                    if (wind.z != 0f) m.at.z = field.min.z + Mathf.Repeat(m.at.z - field.min.z, field.size.z);
                    if (falls > 0f ? m.at.y < field.min.y : m.at.y > field.max.y) m = Risen(falls > 0f ? 1f : 0f);
                }
                else
                {
                    if ((m.left -= dt) <= 0f) { all.RemoveAt(i); continue; }
                    m.way *= Mathf.Exp(-dt * 1.9f);
                    m.way.y -= 1.1f * dt;
                    m.at += m.way * dt;
                }
                all[i] = m;
            }
            for (int i = 0; i < most; i++)
            {
                // Those that are not there have no size.
                float s = 0f;
                var at = Vector3.zero;
                if (i < all.Count)
                {
                    var m = all[i];
                    s = m.size * (i < drifting ? 0.7f + 0.3f * Mathf.Sin(t * 5f + i) : Mathf.Clamp01(m.left / m.life * 1.8f));
                    at = m.at;
                }
                Vector3 r = right * s, u = up * s;
                points[i * 4] = at - r; points[i * 4 + 1] = at + u; points[i * 4 + 2] = at + r; points[i * 4 + 3] = at - u;
            }
            mesh.SetVertices(points);
        }

        void OnDestroy() => Destroy(mesh);
    }

    /// <summary>Curtains of light over Eris. They sway, and they can turn red.</summary>
    public class Aurora : MonoBehaviour
    {
        class Curtain { public Streak light; public Vector3 from, to; public float tall, bright, seed; public Color colour; public readonly Vector3[] low = new Vector3[Folds + 1], high = new Vector3[Folds + 1]; }

        const int Folds = 40;
        static readonly Color Blood = new Color(1f, 0.10f, 0.16f);
        Curtain[] curtains = System.Array.Empty<Curtain>();
        /// <summary>How red it is, and how red it is going to be.</summary>
        public float red, redTo;

        public static Aurora Begin(Transform parent, params (Vector3 from, Vector3 to, float tall, Color colour, float bright)[] all)
        {
            var a = new GameObject("Aurora").AddComponent<Aurora>();
            a.transform.SetParent(parent, false);
            a.curtains = new Curtain[all.Length];
            for (int i = 0; i < all.Length; i++)
                a.curtains[i] = new Curtain { light = Streak.Begin(a.transform, all[i].colour, Streak.Kind.Aurora, "Curtain", Folds), from = all[i].from, to = all[i].to, tall = all[i].tall, colour = all[i].colour, bright = all[i].bright, seed = i * 2.7f };
            a.Update();
            return a;
        }

        void Update()
        {
            float t = Time.time;
            red = Mathf.MoveTowards(red, redTo, Time.deltaTime / 1.6f);
            foreach (var c in curtains)
            {
                var along = c.to - c.from;
                var out_ = Vector3.Cross(Vector3.up, along).normalized * (along.magnitude * 0.055f);
                for (int i = 0; i <= Folds; i++)
                {
                    float u = i / (float)Folds;
                    var at = c.from + along * u + out_ * (Mathf.Sin(u * 11f + c.seed + t * 0.42f) + 0.45f * Mathf.Sin(u * 26f - c.seed - t * 0.71f));
                    c.low[i] = at + Vector3.up * (c.tall * 0.07f * Mathf.Sin(u * 8f + c.seed * 2f + t * 0.33f));
                    c.high[i] = at + Vector3.up * (c.tall * (0.78f + 0.22f * Mathf.Sin(u * 17f + c.seed + t * 0.9f)));
                }
                c.light.Colour(Color.Lerp(c.colour, Blood, red));
                c.light.Edges(c.low, c.high, c.bright * (0.85f + 0.15f * Mathf.Sin(t * 0.8f + c.seed)) * (1f + 0.5f * red));
            }
        }
    }

    /// <summary>The way out that the Primercer takes, and Obsidnia before him: a ring of fire around a hole, which opens, waits, and falls shut behind them.</summary>
    public class Rift : MonoBehaviour
    {
        /// <summary>From its middle to the fire.</summary>
        public const float Wide = 1.75f;
        static readonly Color Fire = new Color(0.45f, 1f, 0.12f), Heart = new Color(0.86f, 1f, 0.55f), Hole = new Color(0.012f, 0.045f, 0.008f);
        /// <summary>The same in the colours of the dark.</summary>
        static readonly Color DarkFire = new Color(0.56f, 0.16f, 1f), DarkHeart = new Color(0.90f, 0.70f, 1f), DarkHole = new Color(0.030f, 0.006f, 0.050f);

        readonly Transform[] rings = new Transform[3];
        Light glow;
        float open;
        public bool opened;

        public static Rift Begin(Transform parent, Vector3 at, bool dark = false)
        {
            var rift = new GameObject("Rift").AddComponent<Rift>();
            rift.transform.SetParent(parent, false);
            rift.transform.localPosition = at;
            for (int i = 0; i < 3; i++)
            {
                var ring = rift.rings[i] = new GameObject("Ring").transform;
                ring.SetParent(rift.transform, false);
                ring.localPosition = new Vector3(0f, 0f, (i - 1) * 0.03f);
                var pen = new Pen().Seed(40 + i);
                Draw(pen, i, dark);
                Shown.Under(ring, pen, "Fire", false);
            }
            rift.glow = new GameObject("Glow").AddComponent<Light>();
            rift.glow.transform.SetParent(rift.transform, false);
            rift.glow.type = LightType.Point;
            rift.glow.color = dark ? DarkFire : Fire;
            rift.glow.range = 9f;
            rift.transform.localScale = Vector3.zero;
            return rift;
        }

        /// <summary>Tongues of fire around the edge, longer and fewer from ring to ring. The first has the hole in it as well.</summary>
        public static void Draw(Pen pen, int ring, bool dark = false)
        {
            if (ring == 0)
            {
                pen.Shine(dark ? DarkHole : Hole);
                for (int i = 0; i < 40; i++) Both(pen, Vector3.zero, On(i / 40f, Wide), On((i + 1) / 40f, Wide));
            }
            int count = new[] { 54, 34, 22 }[ring];
            pen.Shine(dark ? (ring == 1 ? DarkHeart : DarkFire) : ring == 1 ? Heart : Fire);
            for (int i = 0; i < count; i++)
            {
                float a = i / (float)count, step = 1f / count, inner = Wide - 0.10f - 0.05f * ring, high = pen.Next(0.10f, 0.26f) * (ring == 1 ? 0.6f : 1f + ring * 0.55f), lean = pen.Next(0.6f, 2.4f) * step;
                Both(pen, On(a, inner), On(a + lean, Wide + high), On(a + step * 1.25f, inner));
                Both(pen, On(a, inner + 0.01f), On(a + step * 1.25f, inner + 0.01f), On(a + step * 0.2f - lean * 0.6f, inner - high * 0.6f));
            }
        }

        static Vector3 On(float round, float r) => new Vector3(Mathf.Cos(round * Mathf.PI * 2f) * r, Mathf.Sin(round * Mathf.PI * 2f) * r, 0f);
        static void Both(Pen pen, Vector3 a, Vector3 b, Vector3 c) => pen.Triangle(a, b, c).Triangle(a, c, b);

        void Update()
        {
            open = Mathf.MoveTowards(open, opened ? 1f : 0f, Time.deltaTime / (opened ? 0.7f : 0.45f));
            float k = Mathf.SmoothStep(0f, 1f, open), t = Time.time;
            transform.localScale = new Vector3(k, k * (1f + 0.02f * Mathf.Sin(t * 9f)), 1f);
            for (int i = 0; i < 3; i++) rings[i].localRotation = Quaternion.Euler(0f, 0f, t * (i == 1 ? 74f : -46f - i * 13f));
            glow.intensity = k * (7f + Mathf.PerlinNoise(t * 7f, 1f) * 3f);
        }
    }

    /// <summary>The fleets of half a galaxy on their way down: lights that fall towards a world and are gone.</summary>
    public class Fleet : MonoBehaviour
    {
        Transform[] ships;
        Vector3[] from;
        Vector3 to;
        float reach;

        public static Fleet Begin(Transform parent, Vector3 world, float radius, int count)
        {
            var fleet = new GameObject("Fleet").AddComponent<Fleet>();
            fleet.transform.SetParent(parent, false);
            fleet.to = world;
            fleet.reach = radius;
            fleet.ships = new Transform[count];
            fleet.from = new Vector3[count];
            var pen = new Pen().Seed(5);
            for (int i = 0; i < count; i++)
            {
                float a = pen.Next(0f, Mathf.PI * 2f);
                fleet.from[i] = new Vector3(Mathf.Cos(a) * 130f, pen.Next(10f, 60f), Mathf.Sin(a) * 50f - 50f);
                var ship = fleet.ships[i] = new GameObject("Ship").transform;
                ship.SetParent(fleet.transform, false);
                Shown.Under(ship, new Pen().Shine(i % 3 == 0 ? new Color(0.55f, 0.75f, 1f) : new Color(1f, 0.74f, 0.45f)).Box(Vector3.zero, new Vector3(0.12f, 0.12f, 1.5f), 0.4f), "Ship", false);
            }
            return fleet;
        }

        /// <summary>Where one of them is, k of its way down.</summary>
        void Update()
        {
            for (int i = 0; i < ships.Length; i++)
            {
                float k = Mathf.Repeat(Time.time * 0.055f + i * 0.618f, 1f);
                var way = (to - from[i]).normalized;
                ships[i].localPosition = Vector3.Lerp(from[i], to - way * reach, k);
                ships[i].localRotation = Quaternion.LookRotation(way);
                ships[i].localScale = Vector3.one * Mathf.Clamp01(Mathf.Min(k, 1f - k) * 8f);
            }
        }
    }
}
