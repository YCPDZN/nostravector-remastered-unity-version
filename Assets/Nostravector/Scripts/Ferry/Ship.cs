using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The ferry. In its own frame the bow is at +z, the middle of the hull at the origin and the water at height 0. It can be walked on
    /// wherever it is, and carries whoever stands on it. Somebody else decides where it goes; it rocks, smokes and hums by itself.
    /// </summary>
    public class Ship : MonoBehaviour
    {
        public const float Deck = 3.35f, Half = 6f, Long = 22f;
        /// <summary>Where the gangway leaves the deck: on the side of -x.</summary>
        public const float Gate = -14f;
        const float Reach = 27f;

        public Vector3 at;
        public float turn;
        /// <summary>The gangway is down.</summary>
        public bool Tied { get => gangway.activeSelf; set { if (gangway.activeSelf != value) gangway.SetActive(value); } }
        /// <summary>0 at the quay, 1 out at sea.</summary>
        public float swell = 0.08f;
        /// <summary>Metres a second, for the wake and the sound.</summary>
        public float pace;
        public bool Here => gameObject.activeSelf;

        class Puff { public Transform body; public float age, life, size; public Vector3 speed; }

        Solids hull, stairs;
        Transform body;
        GameObject gangway;
        Transform[] wake;
        readonly List<Puff> puffs = new List<Puff>();
        readonly List<Light> lamps = new List<Light>();
        AudioSource engine;
        float cos = 1f, sin, clock, next;

        public static Ship Begin()
        {
            var s = new GameObject("Ferry").AddComponent<Ship>();
            s.body = new GameObject("Body").transform;
            s.body.SetParent(s.transform, false);
            var m = new Mason(11, false, (x, z) => 0f);
            Draw(m);
            s.hull = m.solids;
            Shown.Under(s.body, m.pen, "Ferry");
            var g = new Mason(12, false, (x, z) => 0f);
            // From the planks of the pier, just under a metre lower, up to the deck.
            const float Low = Deck - 0.80f;
            g.Way(new Vector3(-9.1f, Low, Gate), new Vector3(-Half + 0.35f, Deck + 0.01f, Gate), 1.9f, 0.14f);
            g.Go(0f, 0f);
            // Its rails are there to be leaned on.
            foreach (float z in new[] { Gate - 1.0f, Gate + 1.0f }) g.Block(-7.0f, Low, z, 2.6f, 1.75f, 0.12f);
            g.Paint(Mason.Hex(0xD8DEE4));
            foreach (float z in new[] { Gate - 0.95f, Gate + 0.95f })
            {
                g.Bar(new Vector3(-9.1f, Low + 0.95f, z), new Vector3(-Half + 0.3f, Deck + 0.95f, z), 0.03f);
                foreach (float k in new[] { 0f, 0.5f, 1f }) { float x = Mathf.Lerp(-9.1f, -Half + 0.3f, k), y = Mathf.Lerp(Low, Deck, k); g.Bar(new Vector3(x, y, z), new Vector3(x, y + 0.95f, z), 0.025f); }
            }
            s.stairs = g.solids;
            s.gangway = new GameObject("Gangway");
            s.gangway.transform.SetParent(s.transform, false);
            Shown.Under(s.gangway.transform, g.pen, "Gangway");

            foreach (var (x, y, z, far) in new[] { (0f, Deck + 2.9f, -1.6f, 15f), (-4.8f, Deck + 2.6f, -13f, 10f), (0f, Deck + 5f, 17.5f, 14f) })
            {
                var lamp = new GameObject("Deck lamp").AddComponent<Light>();
                lamp.transform.SetParent(s.body, false);
                lamp.transform.localPosition = new Vector3(x, y, z);
                lamp.type = LightType.Point;
                lamp.range = far;
                lamp.color = new Color(1f, 0.80f, 0.55f);
                s.lamps.Add(lamp);
            }

            s.wake = new Transform[14];
            for (int i = 0; i < s.wake.Length; i++)
            {
                var pen = new Pen().Seed(i + 40);
                pen.Paint(new Color(0.62f, 0.76f, 0.83f)).Boulder(Vector3.zero, new Vector3(1.5f, 0.10f, 2.9f), 0.22f, 0.04f);
                s.wake[i] = new GameObject("Foam").transform;
                s.wake[i].SetParent(s.transform, false);
                Shown.Under(s.wake[i], pen, "Foam", false);
                s.wake[i].gameObject.SetActive(false);
            }
            for (int i = 0; i < 16; i++)
            {
                var pen = new Pen().Seed(i + 90);
                pen.Paint(new Color(0.20f, 0.21f, 0.23f)).Boulder(Vector3.zero, Vector3.one, 0.14f, 0.05f);
                var o = new GameObject("Smoke").transform;
                o.SetParent(s.transform, false);
                Shown.Under(o, pen, "Smoke", false);
                o.gameObject.SetActive(false);
                s.puffs.Add(new Puff { body = o, life = 0f });
            }
            s.engine = s.gameObject.AddComponent<AudioSource>();
            s.engine.clip = Sounds.Engine();
            s.engine.loop = true;
            s.engine.volume = 0f;
            s.engine.Play();
            return s;
        }

        // ------------------------------------------------------------ what it looks like

        static void Draw(Mason m)
        {
            Color white = Mason.Hex(0xE9ECEF), red = Mason.Hex(0xB3202A), dark = Mason.Hex(0x24282F), deck = Mason.Hex(0x7C6A54), steel = Mason.Hex(0x9AA4AE);
            m.Go(0f, 0f);
            // The hull in slices: how wide it is at the water and at the deck from stern to bow.
            var slices = new[] { (-22f, 5.2f, 5.9f), (-20f, 5.6f, 6f), (10f, 5.6f, 6f), (15f, 4.4f, 5.3f), (19f, 2.6f, 3.9f), (22.4f, 0.4f, 1.9f), (24f, 0.1f, 0.5f) };
            for (int i = 0; i + 1 < slices.Length; i++)
            {
                var (z0, w0, d0) = slices[i];
                var (z1, w1, d1) = slices[i + 1];
                void Band(float y0, float y1, Color c)
                {
                    float A(float w, float d, float y) => Mathf.LerpUnclamped(w, d, y / Deck);
                    float a0 = A(w0, d0, y0), b0 = A(w1, d1, y0), a1 = A(w0, d0, y1), b1 = A(w1, d1, y1);
                    m.Paint(c).pen.Block(new Vector3(-a0, y0, z0), new Vector3(a0, y0, z0), new Vector3(b0, y0, z1), new Vector3(-b0, y0, z1), new Vector3(-a1, y1, z0), new Vector3(a1, y1, z0), new Vector3(b1, y1, z1), new Vector3(-b1, y1, z1));
                }
                Band(-1.6f, 0.45f, red); Band(0.45f, 0.62f, dark); Band(0.62f, Deck - 0.06f, white); Band(Deck - 0.06f, Deck, deck);
                // The rail, except where the gangway comes up.
                foreach (float s in new[] { -1f, 1f })
                {
                    int n = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 1.5f));
                    for (int k = 0; k < n; k++)
                    {
                        float t0 = k / (float)n, t1 = (k + 1f) / n, za = Mathf.Lerp(z0, z1, t0), zb = Mathf.Lerp(z0, z1, t1);
                        if (s < 0f && zb > Gate - 1.2f && za < Gate + 1.2f) continue;
                        Vector3 a = new Vector3(s * (Mathf.Lerp(d0, d1, t0) - 0.12f), Deck, za), b = new Vector3(s * (Mathf.Lerp(d0, d1, t1) - 0.12f), Deck, zb);
                        m.Paint(white);
                        m.Bar(a, a + Vector3.up * 1.05f, 0.03f);
                        foreach (float y in new[] { 0.40f, 0.72f }) m.Bar(a + Vector3.up * y, b + Vector3.up * y, 0.016f, 4);
                        m.Paint(Mason.Hex(0x6E4A2E)).Bar(a + Vector3.up * 1.05f, b + Vector3.up * 1.05f, 0.045f);
                    }
                }
            }
            m.Paint(white); for (float x = -5.6f; x < 5.7f; x += 1.4f) m.Bar(new Vector3(x, Deck, -21.9f), new Vector3(x, Deck + 1.05f, -21.9f), 0.03f);
            foreach (float y in new[] { 0.40f, 0.72f }) m.Bar(new Vector3(-5.7f, Deck + y, -21.9f), new Vector3(5.7f, Deck + y, -21.9f), 0.016f, 4);
            m.Paint(Mason.Hex(0x6E4A2E)).Bar(new Vector3(-5.8f, Deck + 1.05f, -21.9f), new Vector3(5.8f, Deck + 1.05f, -21.9f), 0.045f);
            m.Paint(Pen.Shade(deck, 0.82f)); for (float x = -5.5f; x < 5.6f; x += 0.5f) m.Trim(x, Deck, -10.5f, 0.03f, 0.008f, 22.5f);

            // What holds people up and keeps them aboard.
            m.Block(0f, -1.6f, -5f, 12f, 1.6f + Deck, 34f); m.Block(0f, -1.6f, 15.5f, 8.4f, 1.6f + Deck, 7f); m.Block(0f, -1.6f, 21f, 3.6f, 1.6f + Deck, 4f);
            m.Block(5.9f, Deck, -5f, 0.16f, 1.05f, 34f); m.Block(0f, Deck, -21.9f, 12f, 1.05f, 0.16f);
            m.Block(-5.9f, Deck, -18.6f, 0.16f, 1.05f, 6.8f); m.Block(-5.9f, Deck, -0.4f, 0.16f, 1.05f, 24.8f);

            // The house with its saloon, and the bridge on top of it.
            m.Paint(white).Box(0f, Deck, 7f, 9.6f, 2.9f, 14f);
            m.Paint(Pen.Shade(white, 0.86f)).Trim(0f, Deck + 2.9f, 6.6f, 10.4f, 0.16f, 15.6f);
            m.Paint(white).Box(0f, Deck + 3.06f, 10.4f, 7.4f, 2.5f, 5.4f);
            m.Paint(red).Trim(0f, Deck + 5.56f, 10.4f, 7.9f, 0.18f, 5.9f);
            m.Paint(dark);
            m.Trim(0f, Deck + 4.1f, 13.12f, 6.9f, 1.0f, 0.05f); foreach (float s in new[] { -3.72f, 3.72f }) m.Trim(s, Deck + 4.1f, 10.6f, 0.05f, 1.0f, 4.4f);
            m.Trim(1.6f, Deck, -0.02f, 1.1f, 2.1f, 0.08f);
            m.Shine(Mason.Hex(0xFFCF92));
            for (float z = 1.4f; z < 13.5f; z += 2.1f) foreach (float s in new[] { -4.82f, 4.82f }) m.Trim(s, Deck + 1.2f, z, 0.05f, 0.85f, 1.2f);
            foreach (float x in new[] { -3.2f, -1.2f }) m.Trim(x, Deck + 1.2f, -0.02f, 1.2f, 0.85f, 0.05f);
            m.pen.Box(0f, Deck + 2.72f, -0.55f, 0.7f, 0.10f, 0.22f);
            m.pen.Box(-5.4f, Deck + 2.45f, -13f, 0.18f, 0.18f, 0.18f);
            m.Paint(steel).Bar(new Vector3(-5.75f, Deck, -13f), new Vector3(-5.4f, Deck + 2.5f, -13f), 0.05f);

            // The funnel, with the mast behind the bridge.
            m.Paint(red).Column(0f, Deck + 3.06f, 4f, 1.15f, 4.1f, 1.05f, 16); m.Paint(dark).Column(0f, Deck + 7.1f, 4f, 1.08f, 0.55f, 1.04f, 16);
            m.Paint(white).Column(0f, Deck + 5.3f, 4f, 1.13f, 0.5f, 1.11f, 16, false);
            m.Paint(steel).Column(0f, Deck + 5.7f, 9f, 0.10f, 5f, 0.05f, 6, false).Bar(new Vector3(-1.5f, Deck + 9f, 9f), new Vector3(1.5f, Deck + 9f, 9f), 0.04f);
            m.Shine(Mason.Hex(0xFFF2D8)); m.pen.Box(0f, Deck + 10.75f, 9f, 0.18f, 0.22f, 0.18f);
            m.Shine(Mason.Hex(0xFF3A2C)); m.pen.Box(-3.95f, Deck + 4.9f, 12.6f, 0.12f, 0.22f, 0.3f); m.Shine(Mason.Hex(0x3CFF7A)); m.pen.Box(3.95f, Deck + 4.9f, 12.6f, 0.12f, 0.22f, 0.3f);

            // Two boats, benches, a hatch and what was never stowed.
            foreach (float s in new[] { -1f, 1f })
            {
                m.Paint(Mason.Hex(0xD9772B)).pen.Dome(new Vector3(s * 4.6f, Deck + 4.0f, 3.4f), new Vector3(0.85f, 0.8f, 2.4f), -0.98f, 0.2f, 14, 5);
                m.Paint(steel); foreach (float z in new[] { 1.9f, 4.9f }) m.Bar(new Vector3(s * 3.8f, Deck + 3.06f, z), new Vector3(s * 5.0f, Deck + 5.1f, z), 0.05f);
            }
            m.Paint(steel).Box(-1.8f, Deck, -8.5f, 3.4f, 0.55f, 3f); m.Paint(Pen.Shade(steel, 0.8f)).Trim(-1.8f, Deck + 0.55f, -8.5f, 3.6f, 0.08f, 3.2f);
            m.Go(0f, 0f, 0f, Deck); m.Bench(4.7f, -8.2f, -90f); m.Bench(4.7f, -11f, -90f);
            m.Paint(Mason.Hex(0x8A6A45)).Box(3.9f, 0f, -18.6f, 1.1f, 1.1f, 1.1f); m.Paint(Mason.Hex(0x7A5C3A)).Box(2.7f, 0f, -19.2f, 0.9f, 0.8f, 0.9f);
            m.Paint(Mason.Hex(0xC9B58A)).pen.Ring(new Vector3(-3.9f, 0.10f, -19.4f), 0.25f, 0.62f, 0.2f, 18);
            m.Paint(steel).Column(-4.9f, 0f, -20.2f, 0.16f, 0.6f, 0.2f, 8).Column(4.9f, 0f, -20.6f, 0.16f, 0.6f, 0.2f, 8);
            m.Go(0f, 0f);
        }

        // ------------------------------------------------------------ where it is

        public void Put(Vector3 where, float degrees)
        {
            at = where;
            turn = degrees;
            float a = degrees * Mathf.Deg2Rad;
            cos = Mathf.Cos(a); sin = Mathf.Sin(a);
            transform.SetPositionAndRotation(where, Quaternion.Euler(0f, degrees, 0f));
        }

        public Vector3 Local(Vector3 p) { float x = p.x - at.x, z = p.z - at.z; return new Vector3(x * cos - z * sin, p.y - at.y, x * sin + z * cos); }
        public Vector3 Scene(Vector3 q) => new Vector3(at.x + q.x * cos + q.z * sin, at.y + q.y, at.z - q.x * sin + q.z * cos);
        /// <summary>A spot on the ship as it is drawn, rocking included.</summary>
        public Vector3 Rocked(Vector3 q) => body.TransformPoint(q);
        public Transform Body => body;
        bool Far(float x, float z) { x -= at.x; z -= at.z; return !Here || x * x + z * z > Reach * Reach; }

        /// <summary>Whether somebody stands on it.</summary>
        public bool Aboard(Vector3 p)
        {
            if (Far(p.x, p.z)) return false;
            var q = Local(p);
            return Mathf.Abs(q.x) < Half && Mathf.Abs(q.z) < Long + 1f && q.y > Deck - 0.4f && q.y < Deck + 9f;
        }

        // ------------------------------------------------------------ solid

        public float Top(float x, float z, float limit)
        {
            if (Far(x, z)) return float.NegativeInfinity;
            var q = Local(new Vector3(x, at.y, z));
            float best = hull.Top(q.x, q.z, limit - at.y);
            if (Tied) best = Mathf.Max(best, stairs.Top(q.x, q.z, limit - at.y));
            return best + at.y;
        }

        public Vector3 Around(Vector3 p, float room, float step, float tall)
        {
            if (Far(p.x, p.z)) return p;
            var q = Local(p);
            var clear = hull.Around(q, room, step, tall);
            if (Tied) clear = stairs.Around(clear, room, step, tall);
            return clear == q ? p : Scene(clear);
        }

        public float Ceiling(Vector3 p) => Far(p.x, p.z) ? float.PositiveInfinity : hull.Ceiling(Local(p)) + at.y;
        public bool Holds(Vector3 p, float room) => !Far(p.x, p.z) && hull.Holds(Local(p), room);

        // ------------------------------------------------------------ by itself

        /// <param name="day">0 at night, when its lamps matter.</param>
        public void Tick(float dt, float day)
        {
            if (!Here) return;
            clock += dt;
            body.localPosition = new Vector3(0f, Mathf.Sin(clock * 0.75f) * 0.34f * swell, 0f);
            body.localRotation = Quaternion.Euler(Mathf.Sin(clock * 0.62f + 1f) * 1.5f * swell, 0f, Mathf.Sin(clock * 0.47f) * 2.6f * swell);
            foreach (var l in lamps) l.intensity = 2.8f * (1f - 0.85f * day);
            float push = Mathf.Clamp01(Mathf.Abs(pace) / 6f);
            engine.volume = (0.05f + 0.13f * push) * GameSettings.Master * GameSettings.Effects;
            engine.pitch = 0.85f + 0.4f * push;

            if ((next -= dt) <= 0f)
            {
                next = Mathf.Lerp(0.7f, 0.26f, push);
                var p = puffs.Find(q => q.life <= 0f);
                if (p != null)
                {
                    p.age = 0f; p.life = 4.2f; p.size = Random.Range(0.8f, 1.2f);
                    p.body.position = body.TransformPoint(new Vector3(0f, Deck + 7.8f, 4f));
                    p.body.rotation = Random.rotation;
                    p.speed = new Vector3(Random.Range(-0.2f, 0.2f), 1.7f, Random.Range(-0.2f, 0.2f)) + transform.forward * (-0.35f * pace);
                    p.body.gameObject.SetActive(true);
                }
            }
            foreach (var p in puffs)
            {
                if (p.life <= 0f) continue;
                p.age += dt;
                if (p.age >= p.life) { p.life = 0f; p.body.gameObject.SetActive(false); continue; }
                float u = p.age / p.life;
                p.speed += new Vector3(0.7f, -0.25f, 0.25f) * dt;
                p.body.position += p.speed * dt;
                p.body.localScale = Vector3.one * (p.size * Mathf.Lerp(0.7f, 3.0f, Mathf.Sqrt(u)) * Mathf.Clamp01((1f - u) * 2.2f));
            }
            for (int i = 0; i < wake.Length; i++)
            {
                bool on = push > 0.08f;
                if (wake[i].gameObject.activeSelf != on) wake[i].gameObject.SetActive(on);
                if (!on) continue;
                // It is thrown up at the bow and the stern, and left behind.
                float u = Mathf.Repeat(clock * Mathf.Abs(pace) / 46f + i / (float)wake.Length, 1f), side = i % 2 == 0 ? -1f : 1f, z = Mathf.Lerp(20f, -52f, u);
                float x = z > -22f ? 6.1f + 0.9f * Mathf.Sin(u * 9f + i) : Mathf.Lerp(4.6f, 9f, Mathf.InverseLerp(-22f, -52f, z));
                wake[i].localPosition = new Vector3(side * x, 0.02f, z);
                float s = Mathf.Lerp(0.35f, 1.3f, u) * push * Mathf.Clamp01((1f - u) * 4f);
                wake[i].localScale = new Vector3(s, 1f, s * 1.4f);
                wake[i].localRotation = Quaternion.Euler(0f, side * 14f, 0f);
            }
        }
    }
}
