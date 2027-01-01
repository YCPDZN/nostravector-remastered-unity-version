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
            public Transform root, shell;
            public Color sky;
            public MeshRenderer ball;
            public WorldRelief relief;
            /// <summary>Its skin comes from a picture of the real one.</summary>
            public bool pictured;
            public Material ground, air, plants;
            /// <summary>The colours of its sky and its low ground, as its materials have them. A material only answers for what its shader lists, and these are not on the list.</summary>
            public Vector4 zenith, horizon, low;
            public WorldLand land;
            public System.Threading.Tasks.Task<WorldRelief.Picture> painting;
            public int painted;
            public Texture2D picture;
            /// <summary>How deep in its air somebody is: 0 outside, 1 on the ground.</summary>
            public float Deep(double height) => relief.air ? Mathf.Exp(-Mathf.Max(0f, (float)height) / (radius * 0.030f)) : 0f;
        }

        /// <summary>A station, and where it hangs.</summary>
        public class Port
        {
            public SpaceStation station;
            public double3 at;
            public Quaternion turn;
            public Transform outside;
            public Body by;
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
        /// <summary>Every station of the system: the great one, one at each other world, and a den of pirates if there is one.</summary>
        public readonly List<Port> ports = new List<Port>();
        /// <summary>The one somebody is at, or the nearest.</summary>
        [System.NonSerialized] public Port port;
        [System.NonSerialized] public Port den;
        public SpaceStation station => port.station;
        public double3 stationAt => port.at;
        /// <summary>Which way its mouth looks.</summary>
        public Quaternion stationTurn => port.turn;
        public readonly List<Body> bodies = new List<Body>();
        public readonly List<Rock> rocks = new List<Rock>();
        public Color light;
        public float starRadius;
        Transform star;
        Streak glow, wide;
        Material sky, face;
        Mesh[] boulders;

        /// <summary>The worlds are this many times as large as in the browser game, and as far apart: here somebody lands on them.</summary>
        public const float Grand = 3f;

        public static Heavens Begin(Transform parent, StarSystem system)
        {
            var h = new GameObject(system.name).AddComponent<Heavens>();
            h.transform.SetParent(parent, false);
            h.system = system;
            h.Build();
            return h;
        }

        void Build()
        {
            var luck = new System.Random(SpaceStation.Of(system).seed);
            float Next(float from, float to) => from + (to - from) * (float)luck.NextDouble();
            light = Galaxy.Colour(system.light, new Color(1f, 0.95f, 0.88f));
            Color colour = system.hole && system.disc.Length > 0 ? Galaxy.Colour(system.disc, light) : Galaxy.Colour(system.colour, light);

            sky = new Material(Resources.Load<Material>("Space/DeepSky"));
            float hue = Next(0f, 1f), other = Mathf.Repeat(hue + Next(0.22f, 0.48f), 1f);
            if (system.id == "sol") { hue = 0.56f; other = 0.92f; }
            // Each galaxy has a sky of its own colours
            if (Galaxies.Get(system.galaxy) is Galaxies.Far far_)
            {
                Color.RGBToHSV(far_.colour, out float h1, out _, out _); Color.RGBToHSV(far_.other, out float h2, out _, out _);
                hue = Mathf.Repeat(h1 + (hue - 0.5f) * 0.10f, 1f); other = Mathf.Repeat(h2 + (other - 0.5f) * 0.12f, 1f);
            }
            Color a = Color.HSVToRGB(hue, 0.84f, 0.16f), b = Color.HSVToRGB(other, 0.78f, 0.15f);
            sky.SetVector("_GasA", a);
            sky.SetVector("_GasB", b);
            var thick = new Vector3(Next(-1f, 1f), Next(-0.5f, 0.6f), Next(-1f, 1f)).normalized;
            sky.SetVector("_Where", new Vector4(thick.x, thick.y, thick.z, system.id == "sol" ? 0.55f : Next(0.7f, 1.35f)));
            hues = (hue, other);
            Lit();

            starRadius = Mathf.Max(system.starRadius, 1400f) * Grand;
            star = new GameObject("Star").transform;
            star.SetParent(transform, false);
            if (system.hole)
            {
                var pen = new Pen();
                pen.Paint(Color.black).Dome(Vector3.zero, Vector3.one, -1f, 1f, 40, 20);
                pen.Shine(Galaxy.Colour(system.disc, new Color(1f, 0.70f, 0.36f))).Ring(Vector3.zero, 1.35f, 2.6f, 0.01f, 64);
                Shown.Under(star, pen, "Star", false);
            }
            else
            {
                face = new Material(Resources.Load<Material>("Space/Star")) { name = system.star };
                Color hot = Color.Lerp(colour, Color.white, 0.45f).linear, cool = Color.Lerp(colour, new Color(1f, 0.35f, 0.10f), 0.45f).linear;
                face.SetVector("_Hot", hot); face.SetVector("_Cool", cool); face.SetFloat("_Power", 5.5f);
                SpaceSkins.Put(star, SpaceSkins.Ball, face, "Star");
            }
            glow = Streak.Begin(transform, colour, Streak.Kind.Ball, "Glow");
            wide = Streak.Begin(transform, colour, Streak.Kind.Ball, "Glare");

            foreach (var w in system.worlds)
            {
                if (w.kind == "station") continue;
                var body = new Body { world = w, radius = Mathf.Max(w.radius, 45f) * Grand, at = Position(w, 0) };
                body.sky = Galaxy.Colour(w.atmosphere, Color.black);
                body.root = new GameObject(w.name).transform;
                body.root.SetParent(transform, false);
                Dress(body);
                if (w.rings) Rings(body, w);
                bodies.Add(body);
            }

            // The great station keeps near the world that matters, in the light, and shows its mouth to whoever comes from the star.
            var home = bodies.Find(q => q.world.id == system.home) ?? bodies.Find(q => q.world.kind == "earth") ?? bodies.Find(q => !q.world.minor);
            Hang(SpaceStation.Of(system), home, 1.5f, 3200f);
            port = ports[0];
            // And every other world has one of its own, except the crumbs that only have a number
            foreach (var q in bodies) if (q != home && !q.world.minor) Hang(SpaceStation.At(system, q.world), q, 1.35f, 1700f);
            if (SpaceStation.Den(system) is SpaceStation lair)
            {
                // Pirates keep away from everybody, but not so far that they would miss anything
                double far = home != null ? math.length(home.at) * 1.16 + 9000.0 : starRadius * 7.0, a1 = (home != null ? math.atan2(home.at.z, home.at.x) : 0.0) + 0.42;
                den = new Port { station = lair, at = new double3(math.cos(a1) * far, far * 0.05 + 5200.0, math.sin(a1) * far), turn = Quaternion.LookRotation(new Vector3(-Mathf.Cos((float)a1), 0f, -Mathf.Sin((float)a1))) };
                Clear(den);
                ports.Add(den);
            }

            Scatter(ports[0].at, 2600f, 7800f, 34, luck);
            if (den != null) Scatter(den.at, 1100f, 5200f, 42, luck);
            int more = 0;
            foreach (var q in bodies) if (q.world.parent.Length == 0 && more++ < 7) Scatter(q.at, q.radius * 1.5f + 900f, q.radius * 1.8f + 3600f, 12, luck);
        }

        void Hang(SpaceStation station, Body by, float around, float off)
        {
            var p = new Port { station = station, by = by };
            if (by != null)
            {
                double3 inwards = -math.normalizesafe(by.at, new double3(1, 0, 0)), aside = math.cross(inwards, new double3(0, 1, 0));
                p.at = by.at + inwards * (by.radius * (double)around + off) + aside * (by.radius * 0.8 + off * 0.5) + new double3(0, by.radius * 0.18, 0);
                p.turn = Quaternion.LookRotation((Vector3)(float3)math.normalize(inwards + aside * 0.35));
            }
            else { p.at = new double3(starRadius * 5.0, 0, 0); p.turn = Quaternion.LookRotation(Vector3.forward); }
            Clear(p);
            ports.Add(p);
        }

        /// <summary>Moons, close neighbours and other stations: up, until nothing is in the way.</summary>
        void Clear(Port p)
        {
            for (int i = 0; i < 90 && (math.length(p.at) < starRadius * 2.6 || bodies.Exists(b => math.length(b.at - p.at) < b.radius * 1.16 + 1300.0) || ports.Exists(o => o != p && math.length(o.at - p.at) < 2600.0)); i++) p.at += new double3(0, 900.0, 0);
        }

        /// <summary>The nearest station from here on is the one that is meant, unless somebody is in one.</summary>
        public void Nearest(double3 here)
        {
            foreach (var p in ports) if (math.lengthsq(p.at - here) < math.lengthsq(port.at - here)) port = p;
        }
        public Port Find(string id) => ports.Find(p => p.station.id == id) ?? ports[0];

        (float one, float two) hues;
        /// <summary>They go below. The ground that they stood on would stay around them there; it comes back when they do.</summary>
        public void Strips()
        {
            foreach (var b in bodies)
            {
                if (b.land == null) continue;
                Destroy(b.land.gameObject); Destroy(b.plants);
                b.land = null; b.plants = null; b.ball.enabled = true;
            }
        }

        /// <summary>The sky, and the light that comes from all sides out here.</summary>
        public void Lit()
        {
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            above = Color.Lerp(new Color(0.13f, 0.15f, 0.20f), Color.HSVToRGB(hues.one, 0.55f, 0.36f), 0.55f);
            around = Color.Lerp(new Color(0.12f, 0.13f, 0.17f), Color.HSVToRGB(hues.two, 0.45f, 0.30f), 0.55f);
            below = new Color(0.075f, 0.080f, 0.105f);
            RenderSettings.ambientSkyColor = above; RenderSettings.ambientEquatorColor = around; RenderSettings.ambientGroundColor = below;
            RenderSettings.fog = false;
            mirrored = false;
        }
        Color above, around, below;
        bool mirrored;

        /// <summary>
        /// In the air of a world its sky lights everything and is mirrored in it. Out in space the gas does that.
        /// </summary>
        /// <param name="up">Away from the ground, in the scene.</param>
        void Air(Vector3 up, Vector3 toStar)
        {
            Color a = above, b = around, c = below;
            if (Within != null)
            {
                Vector4 z = Within.zenith, h = Within.horizon, g = Within.low;
                float day = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.16f, 0.26f, Vector3.Dot(up, toStar))), k = Depth * Mathf.Clamp01(z.w * 3f);
                Color Of(Vector4 v, float much) => (new Color(v.x, v.y, v.z) * much).gamma;
                a = Color.Lerp(a * Mathf.Lerp(1f, 0.55f, k), Of(z, 1.1f) + new Color(0.05f, 0.05f, 0.06f), k * day);
                b = Color.Lerp(b * Mathf.Lerp(1f, 0.55f, k), Of(h, 0.85f), k * day);
                c = Color.Lerp(c, Of(g, 0.8f), Depth * (0.25f + 0.75f * day));
                RenderSettings.ambientSkyColor = a; RenderSettings.ambientEquatorColor = b; RenderSettings.ambientGroundColor = c;
            }
            SpaceSkins.Mirror(a.linear, b.linear, c.linear, toStar, light.linear, !mirrored);
            mirrored = true;
        }
        /// <summary>The light in a hall, which is that of its own lamps thrown back from every side.</summary>
        public void Indoors()
        {
            var c = station.light;
            bool foul = station.kind == SpaceStation.Kind.Den;
            RenderSettings.ambientSkyColor = Color.Lerp(foul ? new Color(0.24f, 0.18f, 0.15f) : new Color(0.46f, 0.48f, 0.52f), c, 0.14f); RenderSettings.ambientEquatorColor = Color.Lerp(foul ? new Color(0.20f, 0.14f, 0.12f) : new Color(0.36f, 0.38f, 0.42f), c, 0.20f); RenderSettings.ambientGroundColor = foul ? new Color(0.10f, 0.08f, 0.07f) : new Color(0.22f, 0.23f, 0.26f);
            SpaceSkins.Mirror(RenderSettings.ambientSkyColor.linear * 2.2f, RenderSettings.ambientEquatorColor.linear * 1.4f, RenderSettings.ambientGroundColor.linear, Vector3.up, Color.Lerp(c, Color.white, 0.6f).linear * 0.6f, true);
            mirrored = false;
            // Under glass, with green all around
            if (station.Flower) { RenderSettings.ambientSkyColor = new Color(0.60f, 0.67f, 0.74f); RenderSettings.ambientEquatorColor = new Color(0.47f, 0.52f, 0.50f); RenderSettings.ambientGroundColor = new Color(0.22f, 0.27f, 0.18f); }
        }

        /// <summary>The world in whose air somebody is, and how deep, 0 to 1. The star sinks behind a world: how much of it is left.</summary>
        public Body Within { get; private set; }
        public float Depth { get; private set; }
        public float Lightness { get; private set; } = 1f;

        double3 Position(StarWorld w, int deep)
        {
            double3 from = default;
            if (w.parent.Length > 0 && deep < 4 && Array.Find(system.worlds, o => o.id == w.parent) is StarWorld parent) from = Position(parent, deep + 1);
            double far = w.orbit * (double)Grand, lean = (w.seed % 13 - 6) * 0.012 * far, along = w.id == "earth" && system.id == "sol" && HomeWorld.Along is double a ? a : w.angle;
            return from + new double3(math.cos(along) * far, lean, math.sin(along) * far);
        }

        // ------------------------------------------------------------ what a world looks like

        static readonly int Relief = Shader.PropertyToID("_Relief"), Detail = Shader.PropertyToID("_Detail"), Centre = Shader.PropertyToID("_Centre"), SunWay = Shader.PropertyToID("_Sun");

        /// <summary>The same numbers for its ground, its air and what grows there.</summary>
        void Colour(Body b, Material m)
        {
            var w = b.world;
            var r = b.relief;
            Vector4 Put(string name, Color c, float last = 1f) { var l = c.linear; var v = new Vector4(l.r, l.g, l.b, last); m.SetVector(name, v); return v; }
            Color low = Galaxy.Colour(w.low, new Color(0.40f, 0.38f, 0.35f)), mid = Galaxy.Colour(w.mid, Color.Lerp(low, Color.white, 0.2f)), high = Galaxy.Colour(w.skyHigh, new Color(0.25f, 0.45f, 0.80f)), horizon = Galaxy.Colour(w.skyLow, Color.Lerp(high, Color.white, 0.5f));
            float thick = !r.air ? 0f : w.kind == "venus" ? 0.75f : w.kind == "gas" ? 0.30f : r.sort is "arid" or "frozen" ? 0.34f : r.sort == "lava" ? 0.55f : 0.42f;
            if (w.kind == "gas") { high = horizon = w.atmosphere.Length > 0 ? b.sky : Color.Lerp(w.Colour, Color.white, 0.25f); }
            // The colour of a sky is only bright enough if it is deep: pale ones turn white over the horizon
            b.zenith = Put("_Zenith", Color.Lerp(high, b.sky, r.air ? 0.25f : 0f), thick);
            b.horizon = Put("_Horizon", horizon, w.kind == "venus" ? 0.6f : 0.32f);
            Put("_Clouds", Galaxy.Colour(w.clouds, Color.white), r.gas || w.clouds.Length == 0 ? 0f : Mathf.Clamp(w.cloudCover, 0.12f, 0.95f));
            Put("_SunColour", light);
            b.low = Put("_Low", low); Put("_Mid", mid); Put("_Forest", Galaxy.Colour(w.forest, Color.Lerp(low, mid, 0.35f))); Put("_Rock", Galaxy.Colour(w.rock, Color.Lerp(low, Color.black, 0.4f)));
            Put("_Snow", Galaxy.Colour(w.snow, Color.Lerp(mid, Color.white, 0.6f))); Put("_Sand", Galaxy.Colour(w.sand, mid)); Put("_Sea", Galaxy.Colour(w.sea, low), w.seaGlow ? r.sort == "lava" ? 1.5f : 0.6f : 0f);
            if (r.gas)
            {
                var bands = w.bands.Length > 0 ? Array.ConvertAll(w.bands, c => Galaxy.Colour(c, mid)) : new[] { mid, low };
                b.low = Put("_Low", bands[0]); Put("_Mid", bands[1 % bands.Length]); Put("_Sand", bands[2 % bands.Length]); Put("_Rock", bands[3 % bands.Length]); Put("_Forest", Pen.Shade(bands[0], 0.72f) + new Color(0.10f, 0f, 0f));
            }
            if (r.gas) m.EnableKeyword("NV_GAS"); else if (b.pictured) m.EnableKeyword("NV_EARTH");
            m.SetVector("_Where", new Vector4(w.seed % 97 * 0.37f, w.seed % 53 * 0.61f, w.seed % 31 * 0.83f, 0f));
            m.SetVector("_Shape", new Vector4(r.high, b.radius, b.pictured ? -1f : r.gas ? 1f : 0f, r.wet ? 1f : 0f));
            float snow = w.kind == "ice" ? -0.4f : r.sort switch { "lush" => 0.58f, "ocean" => 0.66f, "frozen" => 0.30f, "arid" => 1.05f, _ => 3f }, poles = r.sort switch { "lush" => 0.85f, "ocean" => 0.85f, "frozen" => 0.8f, "arid" => 1.15f, _ => 0f };
            // The real snow line, a good deal further from the equator
            if (b.pictured) { snow = 1.15f; poles = 1.12f; }
            bool settled = w.kind == "earth" && w.Native(3).Length > 0 && !w.Native(3).StartsWith("Unclaimed");
            m.SetVector("_Climate", new Vector4(snow, poles, settled ? 1f : 0f, r.gas ? w.spot ? 1f : 0f : r.sort == "lava" ? 1f : 0f));
        }

        /// <summary>Our own sky, which goes with the picture.</summary>
        static void Pictured(Body b, Material m)
        {
            m.SetVector("_Zenith", b.zenith = new Vector4(0.055f, 0.19f, 0.56f, 0.42f));
            m.SetVector("_Horizon", b.horizon = new Vector4(0.36f, 0.56f, 0.86f, 0.34f));
            m.SetVector("_Clouds", new Vector4(1f, 1f, 1f, 0.52f));
        }

        void Dress(Body body)
        {
            var w = body.world;
            body.pictured = w.id == "earth" && system.id == "sol";
            body.relief = new WorldRelief(w, body.radius);
            body.ground = new Material(Resources.Load<Material>("Space/WorldGround")) { name = w.name };
            if (body.pictured)
            {
                // Our own, from its picture
                var skin = Resources.Load<Material>("Menu/EarthInHand");
                body.ground.SetTexture("_Day", skin.GetTexture("_Day")); body.ground.SetTexture("_Cities", skin.GetTexture("_Detail"));
            }
            Colour(body, body.ground);
            if (body.pictured) Pictured(body, body.ground);
            body.ball = SpaceSkins.Put(body.root, SpaceSkins.Ball, body.ground, "Ground");
            if (body.relief.air)
            {
                body.air = new Material(Resources.Load<Material>("Space/WorldAir")) { name = w.name };
                Colour(body, body.air);
                if (body.pictured) Pictured(body, body.air);
                body.shell = SpaceSkins.Put(body.root, SpaceSkins.Ball, body.air, "Air").transform;
                body.shell.localScale = Vector3.one * 1.14f;
            }
        }

        /// <summary>Has its picture painted beside the game. Until it is ready the world is a smooth ball in its colours.</summary>
        void Picture(Body b, int wide)
        {
            var r = b.relief;
            b.painted = wide;
            var stop = over.Token;
            b.painting = Quietly.Run(() => r.Paint(wide, stop), stop);
        }

        static void Rings(Body body, StarWorld w)
        {
            var pen = new Pen().Seed(w.seed);
            Color c = w.Colour;
            for (int i = 0; i < 16; i++)
            {
                if (i is 6 or 11) continue;
                float r = 1.42f + i * 0.062f;
                pen.Paint(Pen.Shade(Color.Lerp(c, new Color(0.86f, 0.80f, 0.70f), 0.5f), 0.5f + 0.5f * pen.Next())).Ring(Vector3.zero, r, r + 0.058f, 0.0016f, 180);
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
            if (boulders[rock.ore] == null) { var ore = Items.Hex(Ores[rock.ore].colour); boulders[rock.ore] = SpaceSkins.Lump(rock.ore * 31 + 5, Color.Lerp(new Color(0.40f, 0.37f, 0.35f), ore, 0.10f), ore); }
            var o = new GameObject("Rock", typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(transform, false);
            o.transform.localScale = Vector3.one * rock.size;
            o.transform.localRotation = Quaternion.Euler(rock.spin * 40f);
            o.GetComponent<MeshFilter>().sharedMesh = boulders[rock.ore];
            o.GetComponent<MeshRenderer>().sharedMaterial = SpaceSkins.Stone;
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

        static readonly int SkyX = Shader.PropertyToID("_NVSkyX"), SkyY = Shader.PropertyToID("_NVSkyY"), SkyZ = Shader.PropertyToID("_NVSkyZ");
        /// <summary>Whether somebody has picked that up already.</summary>
        public Func<Body, WorldLand.Deposit, bool> Taken;
        /// <summary>For a world that is about to get its ground: where nothing may grow on it.</summary>
        public Func<Body, Func<Vector3, float, bool>> Cleared;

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
            var toStar = transform.rotation * to.normalized;
            sun.transform.rotation = Quaternion.LookRotation(-toStar + new Vector3(0f, 0.0001f, 0f));
            Shader.SetGlobalVector(SkyX, transform.right); Shader.SetGlobalVector(SkyY, transform.up); Shader.SetGlobalVector(SkyZ, transform.forward);

            Within = null; Depth = 0f; Lightness = 1f;
            Body nearest = null;
            double least = double.MaxValue;
            foreach (var b in bodies)
            {
                double far = math.length(b.at - here), room = far - b.radius;
                if (room < least) { least = room; nearest = b; }
                // Whoever is behind a world has no star
                double along = math.dot(b.at - here, math.normalizesafe(-here, new double3(1, 0, 0)));
                if (along > 0.0) Lightness = Mathf.Min(Lightness, Mathf.InverseLerp(-0.02f, 0.03f, (float)((math.sqrt(math.max(0.0, far * far - along * along)) - b.radius) / b.radius)));
            }
            foreach (var b in bodies)
            {
                var (at, s) = Drawn(b.at, here);
                double far = math.length(b.at - here);
                float r = b.radius * s;
                b.root.localPosition = at;
                b.root.localScale = Vector3.one * r;
                var middle = transform.TransformPoint(at);
                // From this world to its star, which is not quite where it is from here
                var way = transform.rotation * (Vector3)(float3)math.normalizesafe(-b.at, new double3(1, 0, 0));
                foreach (var m in new[] { b.ground, b.air, b.plants }) if (m != null) { m.SetVector(Centre, new Vector4(middle.x, middle.y, middle.z, r)); m.SetVector(SunWay, new Vector4(way.x, way.y, way.z, 1.5f)); }

                if (b.painting != null && b.painting.IsCompleted)
                {
                    if (b.painting.IsCanceled) { }
                    else if (b.painting.IsFaulted) Debug.LogException(b.painting.Exception);
                    else
                    {
                        if (b.picture != null) Destroy(b.picture);
                        b.picture = WorldRelief.Shown(b.painting.Result, b.world.name);
                        b.ground.SetTexture(Relief, b.picture);
                    }
                    b.painting = null;
                }
                if (b.relief.gas) continue;
                int wide = PhoneGraphics.Sparing ? 512 : 2048;
                if (!b.pictured && b.painting == null)
                {
                    // From far away it is a dot, and nobody has to know what is on it
                    if (b.painted < wide && far < b.radius * 16.0) Picture(b, wide);
                    else if (b.painted == 0 && far < b.radius * 260.0) Picture(b, 256);
                }
                if (aboard) continue;
                bool close = b == nearest && far < b.radius * 4.0;
                if (close && b.land == null)
                {
                    b.plants = new Material(Resources.Load<Material>("Space/WorldGrowth")) { name = b.world.name };
                    Colour(b, b.plants);
                    if (b.pictured) Pictured(b, b.plants);
                    b.land = WorldLand.Begin(transform, b.relief, b.ground, b.plants, d => Taken != null && Taken(b, d));
                    if (Cleared != null) b.land.cleared = Cleared(b);
                }
                if (b.land != null)
                {
                    if (far > b.radius * 6.0) { Destroy(b.land.gameObject); Destroy(b.plants); b.land = null; b.plants = null; b.ball.enabled = true; }
                    else { b.land.Tick(here - b.at, s); b.ball.enabled = !b.land.Ready; }
                }
            }
            if (nearest != null && !aboard)
            {
                float deep = nearest.relief.air ? nearest.Deep(least) : Mathf.Clamp01(1f - (float)least / nearest.radius * 4f);
                if (deep > 0.02f) { Within = nearest; Depth = deep; }
            }
            if (!aboard) Air(transform.rotation * (Within != null ? (Vector3)(float3)math.normalize(here - Within.at) : Vector3.up), toStar);

            foreach (var p in ports)
            {
                double far = math.length(p.at - here);
                bool shows = !aboard && far < 260000.0;
                if (shows && p.outside == null && (far < 60000.0 || p == ports[0])) { p.outside = p.station.Outside(transform); p.outside.localRotation = p.turn; }
                if (p.outside == null) continue;
                if (p.outside.gameObject.activeSelf != shows) p.outside.gameObject.SetActive(shows);
                if (shows) { var (at, s) = Drawn(p.at, here); p.outside.localPosition = at; p.outside.localScale = Vector3.one * s; }
            }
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

        /// <summary>Whoever leaves a system does not need the pictures any more that are still being painted.</summary>
        readonly System.Threading.CancellationTokenSource over = new System.Threading.CancellationTokenSource();

        void OnDestroy()
        {
            over.Cancel();
            if (sky != null) Destroy(sky);
            if (face != null) Destroy(face);
            foreach (var b in bodies)
            {
                foreach (var m in new[] { b.ground, b.air, b.plants }) if (m != null) Destroy(m);
                if (b.picture != null) Destroy(b.picture);
            }
            Shader.SetGlobalVector(SkyX, Vector4.zero);
            if (boulders != null) foreach (var m in boulders) if (m != null) Destroy(m);
        }
    }
}
