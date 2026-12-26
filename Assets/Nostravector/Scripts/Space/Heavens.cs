using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// One system as it is seen from a ship: its sky, its star, its worlds, its station and the rocks that drift about. The worlds are as big
    /// and as far apart as they are, in metres. Whoever flies stays at the middle of the scene and everything else moves past, and what
    /// is far away is drawn nearer and smaller, which looks the same.
    /// </summary>
    public class Heavens : MonoBehaviour
    {
        /// <summary>Metres from which on things are drawn nearer than they are.</summary>
        const double Shell = 22000.0;

        public class Body
        {
            public StarWorld world;
            public double3 at;
            public float radius;
            public Transform root;
            public Streak air;
            public Color sky;
            public MeshFilter ball;
            public bool fine;
        }

        public class Rock
        {
            public double3 at;
            public float size, heart;
            public int ore;
            public Transform root;
            public Vector3 spin;
            public bool gone;
        }

        static readonly (string id, float chance, int least, int most, int colour)[] Ores =
        {
            ("iron", 0.34f, 3, 7, 0xB08A74), ("crystal", 0.22f, 2, 5, 0x7FE0FF), ("coal", 0.12f, 3, 8, 0x2A2A30), ("gold", 0.11f, 1, 4, 0xFFC54A), ("lapis", 0.07f, 1, 3, 0x3A66FF), ("emerald", 0.05f, 1, 2, 0x3DFF8C),
            ("ruby", 0.04f, 1, 2, 0xFF3A55), ("diamond", 0.025f, 1, 1, 0xE8FBFF), ("sunstone", 0.015f, 1, 1, 0xFFA83A), ("lunar", 0.01f, 1, 1, 0xC8D0FF)
        };

        public StarSystem system;
        public SpaceStation station;
        public double3 stationAt;
        /// <summary>Which way its mouth looks.</summary>
        public Quaternion stationTurn;
        public readonly List<Body> bodies = new List<Body>();
        public readonly List<Rock> rocks = new List<Rock>();
        public Transform outside;
        public Color light;
        public float starRadius;
        Transform star;
        Streak glow, wide;
        Material sky, earth;
        Mesh[] boulders;

        public static Heavens Begin(Transform parent, StarSystem system)
        {
            var h = new GameObject(system.name).AddComponent<Heavens>();
            h.transform.SetParent(parent, false);
            h.system = system;
            h.station = SpaceStation.Of(system);
            h.Build();
            return h;
        }

        void Build()
        {
            var luck = new System.Random(station.seed);
            float Next(float from, float to) => from + (to - from) * (float)luck.NextDouble();
            light = Galaxy.Colour(system.light, new Color(1f, 0.95f, 0.88f));
            Color colour = Galaxy.Colour(system.colour, light);

            sky = new Material(Resources.Load<Material>("Space/DeepSky"));
            float hue = Next(0f, 1f), other = Mathf.Repeat(hue + Next(0.22f, 0.48f), 1f);
            if (system.id == "sol") { hue = 0.56f; other = 0.92f; }
            Color a = Color.HSVToRGB(hue, 0.86f, 0.085f), b = Color.HSVToRGB(other, 0.76f, 0.075f);
            sky.SetColor("_GasA", a);
            sky.SetColor("_GasB", b);
            var thick = new Vector3(Next(-1f, 1f), Next(-0.5f, 0.6f), Next(-1f, 1f)).normalized;
            sky.SetVector("_Where", new Vector4(thick.x, thick.y, thick.z, system.id == "sol" ? 0.55f : Next(0.7f, 1.35f)));
            hues = (hue, other);
            Lit();

            starRadius = Mathf.Max(system.starRadius, 1400f);
            star = new GameObject("Star").transform;
            star.SetParent(transform, false);
            var pen = new Pen();
            if (system.hole)
            {
                pen.Paint(Color.black).Dome(Vector3.zero, Vector3.one, -1f, 1f, 40, 20);
                pen.Shine(new Color(1f, 0.70f, 0.36f)).Ring(Vector3.zero, 1.35f, 2.6f, 0.01f, 64);
            }
            else pen.Shine(Color.Lerp(colour, Color.white, 0.35f)).Dome(Vector3.zero, Vector3.one, -1f, 1f, 40, 20);
            Shown.Under(star, pen, "Star", false);
            glow = Streak.Begin(transform, colour, Streak.Kind.Ball, "Glow");
            wide = Streak.Begin(transform, colour, Streak.Kind.Ball, "Glare");

            foreach (var w in system.worlds)
            {
                if (w.kind == "station") continue;
                var body = new Body { world = w, radius = Mathf.Max(w.radius, 120f), at = Position(w, 0) };
                body.sky = Galaxy.Colour(w.atmosphere, Color.black);
                body.root = new GameObject(w.name).transform;
                body.root.SetParent(transform, false);
                if (w.id == "earth" && system.id == "sol") Earth(body);
                else
                {
                    var o = new GameObject("Ground", typeof(MeshFilter), typeof(MeshRenderer));
                    o.transform.SetParent(body.root, false);
                    body.ball = o.GetComponent<MeshFilter>();
                    body.ball.sharedMesh = Ball(w, body.radius < 700f ? 22 : 44);
                    var view = o.GetComponent<MeshRenderer>();
                    view.sharedMaterial = Resources.Load<Material>("Planet/Gear");
                    view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    view.receiveShadows = false;
                }
                if (w.rings) Rings(body, w);
                if (w.atmosphere.Length > 0 || w.kind == "gas") body.air = Streak.Begin(transform, w.atmosphere.Length > 0 ? body.sky : w.Colour, Streak.Kind.Ball, "Air");
                bodies.Add(body);
            }

            // The station keeps near the world that matters, in the light, and shows its mouth to whoever comes from the star.
            var home = bodies.Find(q => q.world.id == system.home) ?? bodies.Find(q => q.world.kind == "earth") ?? (bodies.Count > 0 ? bodies[0] : null);
            if (home != null)
            {
                double3 inwards = -math.normalizesafe(home.at, new double3(1, 0, 0)), aside = math.cross(inwards, new double3(0, 1, 0));
                stationAt = home.at + inwards * (home.radius * 1.5 + 3200.0) + aside * (home.radius * 1.1 + 1800.0) + new double3(0, home.radius * 0.18, 0);
                stationTurn = Quaternion.LookRotation((Vector3)(float3)math.normalize(inwards + aside * 0.35));
            }
            else { stationAt = new double3(starRadius * 5.0, 0, 0); stationTurn = Quaternion.LookRotation(Vector3.forward); }
            // Moons and close neighbours: up, until nothing is in the way
            for (int i = 0; i < 60 && (math.length(stationAt) < starRadius * 2.6 || bodies.Exists(b => math.length(b.at - stationAt) < b.radius * 1.12 + 1900.0)); i++) stationAt += new double3(0, 900.0, 0);
            outside = station.Outside(transform);
            outside.localRotation = stationTurn;

            Scatter(stationAt, 2600f, 7800f, 34, luck);
            int more = 0;
            foreach (var q in bodies) if (q.world.parent.Length == 0 && more++ < 7) Scatter(q.at, q.radius * 1.5f + 900f, q.radius * 1.9f + 3600f, 12, luck);
        }

        (float one, float two) hues;
        /// <summary>The sky, and the light that comes from all sides out here.</summary>
        public void Lit()
        {
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.10f, 0.12f, 0.16f), Color.HSVToRGB(hues.one, 0.5f, 0.30f), 0.5f);
            RenderSettings.ambientEquatorColor = Color.Lerp(new Color(0.09f, 0.10f, 0.13f), Color.HSVToRGB(hues.two, 0.4f, 0.24f), 0.5f);
            RenderSettings.ambientGroundColor = new Color(0.055f, 0.060f, 0.080f);
            RenderSettings.fog = false;
        }

        double3 Position(StarWorld w, int deep)
        {
            double3 from = default;
            if (w.parent.Length > 0 && deep < 4 && Array.Find(system.worlds, o => o.id == w.parent) is StarWorld parent) from = Position(parent, deep + 1);
            double lean = (w.seed % 13 - 6) * 0.012 * w.orbit;
            return from + new double3(math.cos((double)w.angle) * w.orbit, lean, math.sin((double)w.angle) * w.orbit);
        }

        // ------------------------------------------------------------ what a world looks like

        void Earth(Body body)
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(ball.GetComponent<Collider>());
            ball.name = "The Earth";
            ball.transform.SetParent(body.root, false);
            ball.transform.localScale = Vector3.one * 2f;
            var skin = new Material(Resources.Load<Material>("Menu/EarthInHand"));
            earth = skin;
            var view = ball.GetComponent<MeshRenderer>();
            view.sharedMaterial = skin;
            view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            body.fine = true;
        }

        static float Hash(int x, int y, int z, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + z * 2147483647 + seed * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777215f;
            }
        }
        static float Noise(Vector3 p, int seed)
        {
            int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y), z = Mathf.FloorToInt(p.z);
            float u = p.x - x, v = p.y - y, w = p.z - z;
            u = u * u * (3f - 2f * u); v = v * v * (3f - 2f * v); w = w * w * (3f - 2f * w);
            float L(float a, float b, float t) => a + (b - a) * t;
            return L(L(L(Hash(x, y, z, seed), Hash(x + 1, y, z, seed), u), L(Hash(x, y + 1, z, seed), Hash(x + 1, y + 1, z, seed), u), v), L(L(Hash(x, y, z + 1, seed), Hash(x + 1, y, z + 1, seed), u), L(Hash(x, y + 1, z + 1, seed), Hash(x + 1, y + 1, z + 1, seed), u), v), w);
        }
        static float Rough(Vector3 p, int seed, int octaves)
        {
            float sum = 0f, much = 0.5f, all = 0f;
            for (int i = 0; i < octaves; i++) { sum += Noise(p, seed + i) * much; all += much; p *= 2.07f; much *= 0.5f; }
            return sum / all;
        }

        /// <summary>A ball in the colours of that world, with so many rows from pole to pole.</summary>
        static Mesh Ball(StarWorld w, int rows)
        {
            int sides = rows * 2;
            var points = new Vector3[(rows + 1) * (sides + 1)];
            var colours = new Color32[points.Length];
            var faces = new int[rows * sides * 6];
            Color low = Galaxy.Colour(w.low, new Color(0.4f, 0.38f, 0.35f)), mid = Galaxy.Colour(w.mid, Color.Lerp(low, Color.white, 0.2f)), forest = Galaxy.Colour(w.forest, low), rock = Galaxy.Colour(w.rock, Color.Lerp(low, Color.black, 0.4f)), snow = Galaxy.Colour(w.snow, Color.Lerp(mid, Color.white, 0.6f)), sand = Galaxy.Colour(w.sand, mid), sea = Galaxy.Colour(w.sea, low), cloud = Galaxy.Colour(w.clouds, Color.white);
            var bands = Array.ConvertAll(w.bands, b => Galaxy.Colour(b, mid));
            bool gas = w.kind == "gas" && bands.Length > 0, wet = w.sea.Length > 0;
            int octaves = rows > 100 ? 7 : 5, seed = w.seed * 101 + 7;
            for (int y = 0, i = 0; y <= rows; y++)
                for (int x = 0; x <= sides; x++, i++)
                {
                    float up = Mathf.PI * y / rows, round = Mathf.PI * 2f * (x % sides) / sides;
                    var p = new Vector3(Mathf.Sin(up) * Mathf.Cos(round), Mathf.Cos(up), Mathf.Sin(up) * Mathf.Sin(round));
                    points[i] = p;
                    Color c;
                    if (gas)
                    {
                        // Bands that lick into each other
                        float turn = (Rough(new Vector3(p.x * 2.4f, p.y * 9f, p.z * 2.4f), seed, octaves) - 0.5f) * 0.16f, at = Mathf.Clamp01(p.y * 0.5f + 0.5f + turn) * (bands.Length * 1.6f);
                        int k = Mathf.FloorToInt(at);
                        c = Color.Lerp(bands[k % bands.Length], bands[(k + 1) % bands.Length], Mathf.SmoothStep(0f, 1f, at - k));
                        c *= 0.88f + 0.24f * Rough(p * 14f, seed + 40, 3);
                        if (w.spot) { float far = new Vector2((Mathf.DeltaAngle(round * Mathf.Rad2Deg, 80f)) / 17f, (p.y + 0.34f) / 0.12f).magnitude; c = Color.Lerp(c, bands[0] * 0.75f, Mathf.Clamp01(1.4f - far)); }
                    }
                    else
                    {
                        float h = Rough(p * 2.1f + Vector3.one * (w.seed % 17), seed, octaves), fine = Rough(p * 9f, seed + 60, Mathf.Min(octaves, 4)), pole = Mathf.Abs(p.y) + (fine - 0.5f) * 0.18f;
                        float shore = wet ? 0.50f + 0.35f * Mathf.Clamp(w.seaHeight, -0.3f, 0.3f) : -1f;
                        if (h < shore) c = Color.Lerp(Pen.Shade(sea, 0.62f), sea, Mathf.InverseLerp(shore - 0.14f, shore, h));
                        else
                        {
                            float t = Mathf.InverseLerp(wet ? shore : 0.30f, 0.74f, h);
                            c = t < 0.06f && wet ? sand : t < 0.40f ? Color.Lerp(low, forest, Mathf.Clamp01((fine - 0.42f) * 6f)) : t < 0.66f ? Color.Lerp(low, mid, Mathf.InverseLerp(0.40f, 0.66f, t)) : t < 0.86f ? Color.Lerp(mid, rock, Mathf.InverseLerp(0.66f, 0.86f, t)) : snow;
                            c *= 0.80f + 0.42f * fine;
                            // Craters, where there is no air to stop anything
                            if (w.atmosphere.Length == 0) { float hole = Noise(p * 7.3f, seed + 90); c *= hole > 0.80f ? 1.22f : hole > 0.70f ? 0.72f : 1f; }
                        }
                        if (w.kind is "earth" or "ice" || w.snow.Length > 0) c = Color.Lerp(c, snow, Mathf.Clamp01((pole - (w.kind == "ice" ? 0.45f : 0.86f)) * 14f));
                        if (w.clouds.Length > 0 && w.cloudCover > 0f)
                        {
                            float much = Rough(new Vector3(p.x * 2.6f, p.y * 4.4f, p.z * 2.6f) + Vector3.one * 5f, seed + 130, octaves);
                            c = Color.Lerp(c, cloud, Mathf.Clamp01((much - Mathf.Lerp(0.72f, 0.34f, w.cloudCover)) * 5.5f) * 0.92f);
                        }
                    }
                    c.a = 1f;
                    colours[i] = c;
                }
            for (int y = 0, f = 0; y < rows; y++)
                for (int x = 0; x < sides; x++)
                {
                    int a = y * (sides + 1) + x, b = a + sides + 1;
                    faces[f++] = a; faces[f++] = a + 1; faces[f++] = b; faces[f++] = a + 1; faces[f++] = b + 1; faces[f++] = b;
                }
            var mesh = new Mesh { name = w.name, indexFormat = points.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            mesh.vertices = points; mesh.normals = points; mesh.colors32 = colours; mesh.triangles = faces;
            mesh.RecalculateBounds();
            return mesh;
        }

        static void Rings(Body body, StarWorld w)
        {
            var pen = new Pen().Seed(w.seed);
            Color c = w.Colour;
            for (int i = 0; i < 16; i++)
            {
                if (i is 6 or 11) continue;
                float r = 1.42f + i * 0.062f;
                pen.Paint(Pen.Shade(Color.Lerp(c, new Color(0.86f, 0.80f, 0.70f), 0.5f), 0.5f + 0.5f * pen.Next())).Ring(Vector3.zero, r, r + 0.058f, 0.0016f, 72);
            }
            var tilted = new GameObject("Rings").transform;
            tilted.SetParent(body.root, false);
            tilted.localRotation = Quaternion.Euler(18f + w.seed % 17, 0f, 9f);
            Shown.Under(tilted, pen, "Rings", false);
        }

        // ------------------------------------------------------------ rocks

        void Scatter(double3 middle, float near, float far, int count, System.Random luck)
        {
            float Next(float from, float to) => from + (to - from) * (float)luck.NextDouble();
            for (int i = 0; i < count; i++)
            {
                double a = luck.NextDouble() * math.PI * 2.0;
                float r = Next(near, far);
                var rock = new Rock { at = middle + new double3(math.cos(a) * r, Next(-0.18f, 0.18f) * r, math.sin(a) * r), size = Mathf.Lerp(14f, 74f, Mathf.Pow(Next(0f, 1f), 2f)), spin = new Vector3(Next(-6f, 6f), Next(-6f, 6f), Next(-6f, 6f)) };
                rock.heart = rock.size * 1.6f;
                float roll = Next(0f, 1f);
                for (rock.ore = 0; rock.ore < Ores.Length - 1 && (roll -= Ores[rock.ore].chance) > 0f; rock.ore++) { }
                rocks.Add(rock);
            }
        }

        Transform Boulder(Rock rock)
        {
            boulders ??= new Mesh[Ores.Length];
            if (boulders[rock.ore] == null)
            {
                var pen = new Pen().Seed(rock.ore * 31 + 5);
                var ore = Items.Hex(Ores[rock.ore].colour);
                pen.Paint(Color.Lerp(new Color(0.34f, 0.32f, 0.31f), ore, 0.10f)).Boulder(Vector3.zero, new Vector3(1.05f, 0.82f, 0.94f), 0.34f);
                pen.Paint(ore);
                for (int i = 0; i < 9; i++) { var way = new Vector3(pen.Next(-1f, 1f), pen.Next(-1f, 1f), pen.Next(-1f, 1f)).normalized; pen.Crystal(Vector3.Scale(way, new Vector3(0.44f, 0.34f, 0.39f)), way, 0.06f + 0.05f * pen.Next(), 0.20f + 0.14f * pen.Next()); }
                boulders[rock.ore] = pen.solid.Make("Rock");
            }
            var o = new GameObject("Rock", typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(transform, false);
            o.transform.localScale = Vector3.one * rock.size;
            o.transform.localRotation = Quaternion.Euler(rock.spin * 40f);
            o.GetComponent<MeshFilter>().sharedMesh = boulders[rock.ore];
            o.GetComponent<MeshRenderer>().sharedMaterial = Resources.Load<Material>("Planet/Gear");
            return o.transform;
        }

        /// <summary>A shot along this way: the first rock in it, and how far away it is.</summary>
        public Rock Hit(double3 from, Vector3 way, float reach, out float far)
        {
            Rock best = null;
            far = reach;
            foreach (var r in rocks)
            {
                if (r.gone) continue;
                var gap = (Vector3)(float3)(r.at - from);
                float along = Vector3.Dot(gap, way);
                if (along < 0f || along > far + r.size) continue;
                if ((gap - way * along).sqrMagnitude > r.size * r.size * 0.30f) continue;
                far = Mathf.Max(0f, along - r.size * 0.45f);
                best = r;
            }
            return best;
        }

        /// <summary>What comes out of one that breaks.</summary>
        public (string id, int many) Break(Rock rock)
        {
            rock.gone = true;
            if (rock.root != null) Destroy(rock.root.gameObject);
            var o = Ores[rock.ore];
            return (o.id, UnityEngine.Random.Range(o.least, o.most + 1) + (rock.size > 45f ? 1 : 0));
        }
        public static Color OreColour(Rock rock) => Items.Hex(Ores[rock.ore].colour);

        // ------------------------------------------------------------ every frame

        /// <summary>Where something is drawn, and how much smaller than it is.</summary>
        public static (Vector3 at, float scale) Drawn(double3 at, double3 here)
        {
            double3 gap = at - here;
            double far = math.length(gap);
            if (far <= Shell) return ((Vector3)(float3)gap, 1f);
            double near = Shell + 5200.0 * math.log(1.0 + (far - Shell) / Shell);
            return ((Vector3)(float3)(gap / far * near), (float)(near / far));
        }

        /// <param name="here">Where the middle of the scene is.</param>
        /// <param name="aboard">They are inside the station, so nobody sees it from outside.</param>
        public void Tick(double3 here, Light sun, bool aboard, float dt)
        {
            var (to, small) = Drawn(default, here);
            star.localPosition = to;
            star.localScale = Vector3.one * (starRadius * small);
            float seen = starRadius * small;
            glow.Around(transform.TransformPoint(to), seen * 5.2f, system.hole ? 0.25f : 1.1f);
            wide.Around(transform.TransformPoint(to), seen * 15f, system.hole ? 0.05f : 0.32f);
            sun.transform.rotation = Quaternion.LookRotation(transform.rotation * -to.normalized + new Vector3(0f, 0.0001f, 0f));

            if (earth != null) { var way = sun.transform.forward; earth.SetVector("_Sun", new Vector4(-way.x, -way.y, -way.z, 0f)); }
            foreach (var b in bodies)
            {
                var (at, s) = Drawn(b.at, here);
                b.root.localPosition = at;
                b.root.localScale = Vector3.one * (b.radius * s);
                b.root.localRotation = Quaternion.Euler(0f, Time.time * 0.12f + b.world.seed, 0f);
                b.air?.Around(transform.TransformPoint(at), b.radius * s * 2.62f, b.world.kind == "gas" ? 0.22f : 0.5f);
                double far = math.length(b.at - here);
                if (!b.fine && b.ball != null && far < b.radius * 7.0)
                {
                    b.fine = true;
                    Destroy(b.ball.sharedMesh);
                    b.ball.sharedMesh = Ball(b.world, PhoneGraphics.Sparing ? 90 : 150);
                }
            }
            if (outside.gameObject.activeSelf == aboard) outside.gameObject.SetActive(!aboard);
            if (!aboard) { var (at, s) = Drawn(stationAt, here); outside.localPosition = at; outside.localScale = Vector3.one * s; }
            foreach (var r in rocks)
            {
                if (r.gone) continue;
                bool near = !aboard && math.lengthsq(r.at - here) < 26000.0 * 26000.0;
                if (near && r.root == null) r.root = Boulder(r);
                if (r.root == null) continue;
                if (r.root.gameObject.activeSelf != near) r.root.gameObject.SetActive(near);
                if (!near) continue;
                var (at, s) = Drawn(r.at, here);
                r.root.localPosition = at;
                r.root.localScale = Vector3.one * (r.size * s);
                r.root.Rotate(r.spin * dt, Space.Self);
            }
        }

        void OnDestroy()
        {
            if (sky != null) Destroy(sky);
            if (earth != null) Destroy(earth);
            foreach (var b in bodies) if (b.ball != null) Destroy(b.ball.sharedMesh);
            if (boulders != null) foreach (var m in boulders) if (m != null) Destroy(m);
        }
    }
}
