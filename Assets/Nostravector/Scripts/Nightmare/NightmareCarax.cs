using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// On the way to Carax, as in the browser game: Lord Zark comes up out of Sagittarius A* and tears across the core, with Thomas Hawthorne beside him, and with Orion Mascar if the
    /// Catharsis has him. The fleets of the galaxy lie in their way, and burn. Then whoever travels with the wanderer has a word to say, aboard the Jewel, with Carax in the window.
    /// "coreflight" is the way there, and "jewelbridge" the bridge. The words are in Tools/Films/carax.py, and the recordings in Resources/Carax.
    /// </summary>
    public static partial class NightmareSets
    {
        public const string CoreFlight_ = "coreflight", JewelBridge = "jewelbridge";

        static readonly Mood Racing = new Mood
        {
            sky = new Color(0.150f, 0.080f, 0.060f), middle = new Color(0.110f, 0.052f, 0.040f), ground = new Color(0.070f, 0.026f, 0.022f),
            key = new Color(1f, 0.80f, 0.62f), rim = new Color(1f, 0.46f, 0.16f), other = new Color(1f, 0.20f, 0.10f), power = 1.0f, rims = 80f, high = 30f, stars = 1.7f
        },
        Aboard_ = new Mood
        {
            sky = new Color(0.150f, 0.140f, 0.160f), middle = new Color(0.130f, 0.105f, 0.110f), ground = new Color(0.075f, 0.050f, 0.050f),
            key = new Color(1f, 0.90f, 0.80f), rim = new Color(1f, 0.34f, 0.20f), other = new Color(1f, 0.72f, 0.40f), power = 0.95f, rims = 60f, stars = 1.4f
        };
        static Mood MoodOfCarax(string set) => set == CoreFlight_ ? Racing : set == JewelBridge ? Aboard_ : null;

        static bool DrawToCarax(Pen pen, string set)
        {
            if (set == CoreFlight_) return true;
            if (set != JewelBridge) return false;
            DrawJewelBridge(pen);
            return true;
        }

        /// <summary>Pale stone and gold, as Archamus has his ships built: eleven metres wide, with one tall window at -z.</summary>
        static void DrawJewelBridge(Pen pen)
        {
            Color floor = Items.Hex(0x3A3632), pale = Items.Hex(0xA89E8C), frame = Items.Hex(0x5E564A), dark = Items.Hex(0x241F1E), gold = new Color(1f, 0.72f, 0.30f), teal = new Color(0.30f, 0.95f, 0.82f);
            const float W = 5.6f, H = 4.6f, B = -5.0f, F = 5.2f;
            for (int x = -4; x < 4; x++) for (int z = 0; z < 7; z++) Worn(pen, floor, 0.14f).Box(new Vector3(x * 1.42f + 0.71f, -0.1f, B + 0.7f + z * 1.46f), new Vector3(1.38f, 0.2f, 1.42f));
            pen.Paint(frame).Box(new Vector3(0f, H + 0.12f, 0.1f), new Vector3(W * 2f + 0.6f, 0.24f, F - B + 0.6f)).Paint(pale).Box(new Vector3(0f, H * 0.5f, F + 0.1f), new Vector3(W * 2f, H, 0.2f));
            foreach (int s in new[] { -1, 1 })
            {
                pen.Paint(pale).Box(new Vector3(s * (W + 0.12f), H * 0.5f, 0.1f), new Vector3(0.24f, H, F - B + 0.6f));
                foreach (float z in new[] { -2.9f, 0.1f, 3.1f }) pen.Paint(frame).Tube(new Vector3(s * (W - 0.25f), 0f, z), new Vector3(s * (W - 0.25f), H, z), 0.30f, 0.24f, 10).Shine(gold).Ring(new Vector3(s * (W - 0.25f), 1.0f, z), 0.29f, 0.33f, 0.05f, 16).Ring(new Vector3(s * (W - 0.25f), H - 0.8f, z), 0.26f, 0.30f, 0.05f, 16);
                pen.Shine(Pen.Shade(gold, 0.6f)).Box(new Vector3(s * 4.2f, 0.012f, 0.2f), new Vector3(0.05f, 0.02f, 8.6f));
                // A desk on either side, with its light on
                pen.Paint(dark).Box(new Vector3(s * 3.9f, 0.48f, -3.5f), new Vector3(1.9f, 0.96f, 0.8f), 0.94f).Shine(Pen.Shade(teal, 0.55f)).Box(new Vector3(s * 3.9f, 0.975f, -3.5f), new Vector3(1.6f, 0.02f, 0.56f));
                pen.Paint(pale).Box(new Vector3(s * (W - 0.55f), H * 0.5f, B), new Vector3(1.1f, H, 0.4f));
                pen.Paint(frame).Tube(new Vector3(s * 1.7f, 0.5f, B), new Vector3(s * 1.15f, H - 0.3f, B), 0.07f, 0.07f, 8);
            }
            pen.Paint(frame).Box(new Vector3(0f, 0.26f, B), new Vector3(W * 2f, 0.52f, 0.4f)).Box(new Vector3(0f, H - 0.15f, B), new Vector3(W * 2f, 0.4f, 0.4f));
            pen.Shine(gold).Box(new Vector3(0f, 0.54f, B + 0.18f), new Vector3(9f, 0.03f, 0.06f));
            pen.Shine(Pen.Shade(gold, 0.8f)).Ring(new Vector3(0f, 0.012f, -0.4f), 1.72f, 1.77f, 0.02f, 48).Shine(Pen.Shade(teal, 0.5f)).Ring(new Vector3(0f, 0.012f, -0.4f), 1.90f, 1.92f, 0.02f, 48);
        }

        /// <summary>Somebody's ship, with her bow at -z, towards whoever comes: gold for the Chompies, steel for the Humans, white for the Erisians and green for the Grek.</summary>
        internal static void DrawDefender(Pen pen, int kind, float l)
        {
            var (hull, light) = (kind % 4) switch
            {
                0 => (Items.Hex(0x6A5420), new Color(1f, 0.78f, 0.28f)), 1 => (Items.Hex(0x46505E), new Color(0.50f, 0.85f, 1f)), 2 => (Items.Hex(0xC8CCD8), new Color(0.72f, 0.58f, 1f)), _ => (Items.Hex(0x3A4A2E), new Color(0.62f, 0.91f, 0.54f))
            };
            Color dark = Pen.Shade(hull, 0.5f);
            pen.Paint(hull).Box(new Vector3(0f, 0f, 0f), new Vector3(l * 0.26f, l * 0.15f, l), 0.9f).Box(new Vector3(0f, l * 0.10f, l * 0.12f), new Vector3(l * 0.15f, l * 0.10f, l * 0.42f), 0.86f);
            pen.Paint(dark).Tube(new Vector3(0f, 0f, -l * 0.5f), new Vector3(0f, -l * 0.01f, -l * 0.94f), l * 0.12f, l * 0.01f, 6).Box(new Vector3(0f, -l * 0.09f, l * 0.05f), new Vector3(l * 0.18f, l * 0.05f, l * 0.8f));
            foreach (int s in new[] { -1, 1 })
            {
                if (kind % 4 == 2) pen.Paint(hull).Crystal(new Vector3(s * l * 0.12f, 0f, l * 0.1f), new Vector3(s, 0.15f, 0.35f), l * 0.07f, l * 0.62f);
                else if (kind % 4 == 3) pen.Paint(hull).Tube(new Vector3(s * l * 0.1f, 0f, l * 0.1f), new Vector3(s * l * 0.40f, l * 0.16f, l * 0.3f), l * 0.06f, l * 0.02f, 7).Tube(new Vector3(s * l * 0.1f, 0f, l * 0.1f), new Vector3(s * l * 0.40f, -l * 0.16f, l * 0.3f), l * 0.06f, l * 0.02f, 7);
                else pen.Paint(hull).Box(new Vector3(s * l * 0.32f, 0f, l * 0.14f), new Vector3(l * 0.46f, l * 0.03f, l * 0.34f), 0.7f).Paint(dark).Box(new Vector3(s * l * 0.54f, 0f, l * 0.10f), new Vector3(l * 0.04f, l * 0.10f, l * 0.5f));
                pen.Shine(light).Tube(new Vector3(s * l * 0.09f, 0f, l * 0.50f), new Vector3(s * l * 0.09f, 0f, l * 0.53f), l * 0.05f, l * 0.04f, 10);
            }
            for (int i = 0; i < 9; i++) pen.Shine(light).Box(new Vector3((i % 2 * 2 - 1) * l * 0.131f, l * 0.02f, -l * 0.4f + i * l * 0.09f), new Vector3(0.05f, l * 0.018f, l * 0.03f));
        }

        internal static Transform World_(Transform root) => Ball(root, "BurningWorld", new Vector3(0f, -12f, 620f), 120f, "Carax");

        static void Heads_for(Transform root, string set)
        {
            bool few = PhoneGraphics.Sparing;
            if (set == JewelBridge)
            {
                Sky(root, (0f, 0x0A0406), (0.40f, 0x160708), (0.50f, 0x2A0D0C), (0.60f, 0x180809), (0.78f, 0x0C0508), (1f, 0x050306));
                Ball(root, "BurningWorld", new Vector3(-7f, -6f, -64f), 44f, "Carax").localRotation = Quaternion.Euler(12f, 70f, 0f);
                Hole(root, new Vector3(36f, 24f, -130f), 15f, -18f);
                Flicker.Begin(root, new Vector3(0f, 2.2f, -4.0f), new Color(1f, 0.26f, 0.14f), 9f, 9f, 0.05f);
                foreach (float s in new[] { -1f, 1f }) Flicker.Begin(root, new Vector3(s * 4.4f, 3.2f, 0.6f), new Color(1f, 0.76f, 0.44f), 7f, 7f, 0.02f);
                return;
            }
            if (set != CoreFlight_) return;
            Sky(root, (0f, 0x0A0303), (0.30f, 0x1A0705), (0.46f, 0x3A1209), (0.50f, 0x6A2410), (0.54f, 0x3C130A), (0.70f, 0x160706), (1f, 0x060304));
            Hole(root, new Vector3(0f, 26f, -210f), 46f, -16f);
            CoreFlight.Begin(root, few);
        }
    }

    /// <summary>Everything that rushes past somebody who flies towards +z: dust, ships, and the light of those that burn. At the end of it lies Carax.</summary>
    public class CoreFlight : MonoBehaviour
    {
        class Ship { public Transform body; public float x, y, z, l, dies, spin; public bool dead; }
        class Blast { public Streak ball, wave; public Vector3 at; public float t; }
        readonly List<Ship> ships = new List<Ship>();
        readonly List<Blast> blasts = new List<Blast>();
        readonly Streak[] beams = new Streak[3], shots = new Streak[6], dust = new Streak[60];
        readonly Vector3[] motes = new Vector3[60], shotAt = new Vector3[6];
        readonly float[] beamFor = new float[3];
        readonly Vector3[] beamTo = new Vector3[3];
        Motes sparks;
        Transform carax;
        AudioSource sound;
        AudioClip boom, zap;
        float next, age;
        /// <summary>Metres a second, and where those three have their hands: Hawthorne on the left, Zark, and Orion Mascar on the right.</summary>
        const float Speed = 74f;
        static readonly Vector3[] Hands = { new Vector3(-3.5f, 1.5f, 1.0f), new Vector3(0f, 1.9f, 2.0f), new Vector3(3.5f, 1.5f, 1.0f) };
        static readonly Color Red = new Color(1f, 0.16f, 0.09f), Blue = new Color(0.42f, 0.72f, 1f), Fire = new Color(1f, 0.52f, 0.18f);

        public static void Begin(Transform root, bool few)
        {
            var f = new GameObject("The way to Carax").AddComponent<CoreFlight>();
            f.transform.SetParent(root, false);
            f.carax = NightmareSets.World_(f.transform);
            f.sparks = Motes.Begin(f.transform, Fire, few ? 200 : 620, "Wreckage");
            for (int i = 0; i < f.beams.Length; i++) { f.beams[i] = Streak.Begin(f.transform, Red, Streak.Kind.Stripe, "Beam"); f.beams[i].Hide(); }
            for (int i = 0; i < f.shots.Length; i++) { f.shots[i] = Streak.Begin(f.transform, Blue, Streak.Kind.Stripe, "Their fire"); f.shotAt[i] = new Vector3(0f, 0f, -999f); }
            for (int i = 0; i < f.dust.Length; i++) { f.dust[i] = Streak.Begin(f.transform, i % 3 == 0 ? new Color(1f, 0.70f, 0.44f) : new Color(1f, 0.90f, 0.82f), Streak.Kind.Stripe, "Dust"); f.motes[i] = Anywhere(Random.Range(-60f, 200f)); }
            f.sound = f.gameObject.AddComponent<AudioSource>();
            f.sound.playOnAwake = false;
            f.boom = Sounds.Blast(); f.zap = Sounds.Zap();
            for (int i = 0; i < 12; i++) f.Launch(40f + i * 26f);
        }
        static Vector3 Anywhere(float z) { float a = Random.value * 6.283f, r = Random.Range(7f, 46f); return new Vector3(Mathf.Cos(a) * r, 2f + Mathf.Sin(a) * r * 0.7f, z); }

        void Launch(float z)
        {
            var s = new Ship { z = z, l = Random.Range(9f, 27f), dies = Random.Range(4f, 34f), spin = Random.Range(-40f, 40f) };
            // Left, right, and now and then dead ahead
            int lane = Random.Range(0, 5);
            s.x = lane == 0 ? Random.Range(-4f, 4f) : (lane % 2 == 0 ? 1f : -1f) * Random.Range(11f, 34f);
            s.y = lane == 0 ? Random.Range(6f, 12f) : Random.Range(-10f, 16f);
            if (lane == 0) s.dies = Random.Range(38f, 60f);
            var pen = new Pen().Seed(Random.Range(1, 999));
            NightmareSets.DrawDefender(pen, Random.Range(0, 4), s.l);
            s.body = new GameObject("A ship").transform;
            s.body.SetParent(transform, false);
            Shown.Under(s.body, pen, "Hull", false);
            s.body.localPosition = new Vector3(s.x, s.y, s.z);
            s.body.localRotation = Quaternion.Euler(0f, -s.x * 0.3f, Random.Range(-14f, 14f));
            ships.Add(s);
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            age += dt;
            // It grows for as long as they fly, and is never reached in here
            float near = Mathf.Lerp(620f, 210f, 1f - Mathf.Exp(-age / 70f));
            carax.localPosition = new Vector3(0f, -12f, near);
            carax.Rotate(0f, dt * 0.8f, 0f, Space.Self);
            if ((next -= dt) <= 0f) { next = Random.Range(0.22f, 0.46f); if (ships.Count < 16) Launch(300f + Random.Range(0f, 40f)); }
            for (int i = ships.Count - 1; i >= 0; i--)
            {
                var s = ships[i];
                s.z -= Speed * dt;
                if (!s.dead)
                {
                    s.body.localPosition = new Vector3(s.x, s.y, s.z);
                    if (Random.value < dt * 0.9f && s.z < 190f && s.z > 30f) Fires(s);
                    if (s.z < s.dies) Burns(s);
                }
                if (s.z < -90f || s.dead) { Destroy(s.body.gameObject); ships.RemoveAt(i); }
            }
            for (int i = blasts.Count - 1; i >= 0; i--)
            {
                var b = blasts[i];
                b.t += dt;
                b.at.z -= Speed * 0.55f * dt;
                float u = b.t / 1.5f;
                if (u >= 1f) { Destroy(b.ball.gameObject); Destroy(b.wave.gameObject); blasts.RemoveAt(i); continue; }
                b.ball.Around(transform.TransformPoint(b.at), 7f + 22f * Mathf.Sqrt(u), 3.2f * (1f - u) * (1f - u));
                b.wave.Around(transform.TransformPoint(b.at), 12f + 62f * u, 0.5f * (1f - u));
            }
            for (int i = 0; i < beams.Length; i++)
            {
                if ((beamFor[i] -= dt) <= 0f) { beams[i].Hide(); continue; }
                beamTo[i].z -= Speed * dt;
                beams[i].Between(transform.TransformPoint(Hands[i]), transform.TransformPoint(beamTo[i]), 0.55f, 2.6f * Mathf.Clamp01(beamFor[i] * 8f));
            }
            for (int i = 0; i < shots.Length; i++)
            {
                if (shotAt[i].z < -40f) { shots[i].Hide(); continue; }
                shotAt[i].z -= (Speed + 120f) * dt;
                shots[i].Between(transform.TransformPoint(shotAt[i]), transform.TransformPoint(shotAt[i] + new Vector3(0f, 0f, 9f)), 0.22f, 2.0f);
            }
            for (int i = 0; i < dust.Length; i++)
            {
                motes[i].z -= (Speed + 60f) * dt;
                if (motes[i].z < -60f) motes[i] = Anywhere(200f);
                dust[i].Between(transform.TransformPoint(motes[i]), transform.TransformPoint(motes[i] + new Vector3(0f, 0f, 7f)), 0.05f, 0.55f);
            }
        }

        /// <summary>They fire at them, and miss.</summary>
        void Fires(Ship s)
        {
            int i = System.Array.FindIndex(shotAt, p => p.z < -40f);
            if (i < 0) return;
            shotAt[i] = new Vector3(Mathf.Clamp(s.x * 0.35f, -8f, 8f) + (s.x < 0f ? -4.5f : 4.5f), s.y * 0.3f + 2f, s.z);
        }

        void Burns(Ship s)
        {
            s.dead = true;
            var at = new Vector3(s.x, s.y, s.z);
            int by = s.x < -8f ? 0 : s.x > 8f ? 2 : 1;
            beamFor[by] = 0.24f; beamTo[by] = at;
            blasts.Add(new Blast { at = at, ball = Streak.Begin(transform, Fire, Streak.Kind.Ball, "Blast"), wave = Streak.Begin(transform, new Color(1f, 0.74f, 0.50f), Streak.Kind.Ball, "Wave") });
            sparks.Burst(transform.TransformPoint(at), 34, 26f, 1.5f, 0.30f, 3f);
            float far = at.magnitude, loud = Mathf.Lerp(0.5f, 0.1f, Mathf.Clamp01(far / 60f)) * GameSettings.Master * GameSettings.Effects;
            sound.pitch = Random.Range(0.55f, 0.85f);
            sound.PlayOneShot(boom, loud);
            sound.PlayOneShot(zap, loud * 0.6f);
        }
    }

    public partial class NightmareDirector
    {
        /// <summary>The way to Carax, once they have jumped to Sagittarius A*.</summary>
        public const string ToCarax = "Carax";
        /// <summary>For a film that is only looked at: "good", "neutral" or "bad", whatever the save says.</summary>
        public const string PreviewRoad = Preview + ".Road";
        string road;

        /// <summary>Whom a shot needs: "good:nico" is Nico on the road to the good ending, and "sealed" the road to the bad one, where Orion Mascar lives and gloats.</summary>
        bool Along_(string id, bool fallen)
        {
            if (road == null)
            {
#if UNITY_EDITOR
                road = rehearsal ? UnityEditor.SessionState.GetString(PreviewRoad, "") : "";
                UnityEditor.SessionState.EraseString(PreviewRoad);
                if (road.Length == 0 && rehearsal) road = fallen ? "neutral" : "good";
#else
                road = "";
#endif
                if (road.Length == 0) road = Fate.Road(save.station);
            }
            if (id == "sealed") return road == "bad";
            int cut = id.IndexOf(':');
            if (cut >= 0) { if (id.Substring(0, cut) != road) return false; id = id.Substring(cut + 1); }
            var s = save.station;
            if (id == "orion" && fallen) return false;
            // She has killed Nico, and is on her way to somebody else already
            if (id == "malia" && s?.duelDead == "nico") return false;
            return rehearsal || id is "hak" or "darius" or "vishara" || save.party?.Exists(c => c.id == id) == true || s != null && !s.Ahead(id) && (s.company.Contains(id) || id == "orion" && s.joined && !s.orionGone);
        }

        /// <summary>The pose "soars": flat on the wind, head first, with their arms swept back.</summary>
        void Soars(Part p)
        {
            if (p.place.pose != "soars") return;
            var a = p.actor;
            float t = Time.time + p.seed, sways = Mathf.Sin(t * 0.9f);
            var pivot = a.transform.position;
            a.transform.rotation = Quaternion.Euler(0f, a.yaw, 0f) * Quaternion.Euler(64f + 2f * Mathf.Sin(t * 1.3f), 0f, 5f * sways);
            a.leftArm = (new Vector3(26f, 0f, -24f + 3f * sways), new Vector3(-14f, 0f, 0f), 1f);
            a.rightArm = (new Vector3(26f, 0f, 24f + 3f * sways), new Vector3(-14f, 0f, 0f), 1f);
            a.transform.position = pivot + new Vector3(0.10f * sways, 0.12f * Mathf.Sin(t * 1.7f), 0f);
        }
    }
}
