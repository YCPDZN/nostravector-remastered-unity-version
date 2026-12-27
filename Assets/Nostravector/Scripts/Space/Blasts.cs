using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>What a fight leaves behind for a moment: balls of fire, flashes, sparks and pieces that tumble away.</summary>
    public class Blasts : MonoBehaviour
    {
        static readonly int Age = Shader.PropertyToID("_Age"), Power = Shader.PropertyToID("_Power"), Seed = Shader.PropertyToID("_Seed");

        class Ball { public MeshRenderer view; public Material skin; public double3 at; public Vector3 drift; public float age = 1f, last, size, power = 1.2f; public bool dust; }
        class Flash { public Streak look; public double3 at; public float age = 1f, last, size, bright; }
        class Spark { public Streak look; public double3 at; public Vector3 way; public float left, last, wide; }
        class Piece { public Transform look; public double3 at; public Vector3 way, spin; public float left, size, falls; }
        readonly List<Ball> balls = new List<Ball>();
        readonly List<Flash> flashes = new List<Flash>();
        readonly List<Spark> sparks = new List<Spark>();
        readonly List<Piece> pieces = new List<Piece>();
        Light lamp;
        double3 lampAt;
        float lampLeft;
        Mesh[] scraps;

        public static Blasts Begin(Transform parent)
        {
            var b = new GameObject("Blasts").AddComponent<Blasts>();
            b.transform.SetParent(parent, false);
            b.lamp = new GameObject("Blast light").AddComponent<Light>();
            b.lamp.transform.SetParent(b.transform, false);
            b.lamp.type = LightType.Point; b.lamp.shadows = LightShadows.None; b.lamp.enabled = false;
            b.lamp.color = new Color(1f, 0.62f, 0.32f);
            return b;
        }

        /// <summary>Only light, for an instant.</summary>
        public void Glint(double3 at, float size, Color c, float bright = 1.7f, float last = 0.4f)
        {
            if (flashes.Count > 60) return;
            flashes.Add(new Flash { look = Streak.Begin(transform, c, Streak.Kind.Ball, "Flash"), at = at, size = size, last = last, bright = bright, age = 0f });
        }

        /// <summary>Sparks off a surface.</summary>
        public void Hit(double3 at, Vector3 off, Color c, int many = 5, float size = 1f)
        {
            Glint(at, 5f * size, c, 1.5f, 0.22f);
            for (int i = 0; i < many; i++) Fling(at, (off + Random.insideUnitSphere * 0.9f).normalized * Random.Range(30f, 120f) * size, c, Random.Range(0.25f, 0.6f), 0.22f * size);
        }

        void Fling(double3 at, Vector3 way, Color c, float last, float wide)
        {
            if (sparks.Count > 220) return;
            sparks.Add(new Spark { look = Streak.Begin(transform, c, Streak.Kind.Stripe, "Spark"), at = at, way = way, left = last, last = last, wide = wide });
        }

        Ball Free(bool dust, Color hot, Color cool)
        {
            var b = balls.Find(q => q.age >= 1f && q.dust == dust);
            if (b != null) return b;
            b = new Ball { dust = dust, skin = SpaceSkins.Fire(2, hot, cool) };
            b.view = SpaceSkins.Put(transform, SpaceSkins.Ball, b.skin, "Fire");
            balls.Add(b);
            return b;
        }

        /// <summary>Dust that an engine throws up.</summary>
        public void Puff(double3 at, float size, Vector3 drift, Color c)
        {
            var b = Free(true, c, c);
            Color l = Color.Lerp(c, Color.white, 0.25f).linear;
            b.skin.SetVector("_Hot", new Vector4(l.r, l.g, l.b, 1f)); b.skin.SetVector("_Cool", new Vector4(l.r * 0.7f, l.g * 0.7f, l.b * 0.7f, 1f));
            b.at = at; b.drift = drift; b.age = 0f; b.last = Random.Range(1.4f, 2.2f); b.size = size; b.power = 0.5f;
            b.skin.SetFloat(Seed, Random.value * 90f);
        }

        /// <summary>A ship goes, or something as big as that.</summary>
        public void Boom(double3 at, float size, Vector3 drift, Color hull, int scrap = 7)
        {
            for (int i = 0; i < 3; i++)
            {
                var b = Free(false, new Color(1f, 0.86f, 0.52f), new Color(1f, 0.34f, 0.08f));
                b.power = 1.2f;
                b.at = at + (double3)(float3)(Random.insideUnitSphere * (size * 0.36f * i)); b.drift = drift * 0.4f; b.age = -0.10f * i; b.last = 1.5f + 0.5f * i; b.size = size * (1f - 0.2f * i);
                b.skin.SetFloat(Seed, Random.value * 90f);
            }
            Glint(at, size * 6f, new Color(1f, 0.74f, 0.45f), 2.4f, 0.55f);
            Glint(at, size * 2.4f, Color.white, 3f, 0.22f);
            for (int i = 0; i < 20; i++) Fling(at, drift * 0.5f + Random.onUnitSphere * Random.Range(40f, 210f), i % 3 == 0 ? Color.white : new Color(1f, 0.62f, 0.28f), Random.Range(0.6f, 1.7f), 0.5f);
            for (int i = 0; i < scrap; i++) Scrap(at, size, drift + Random.onUnitSphere * Random.Range(12f, 60f), hull);
            lampAt = at; lampLeft = 1f;
            lamp.range = size * 26f; lamp.enabled = true;
        }

        void Scrap(double3 at, float size, Vector3 way, Color hull)
        {
            if (scraps == null)
            {
                scraps = new Mesh[4];
                for (int i = 0; i < scraps.Length; i++)
                {
                    var pen = new Pen().Seed(i * 13 + 3);
                    pen.Paint(new Color(0.20f, 0.19f, 0.19f)).Box(Vector3.zero, new Vector3(1f, 0.16f, pen.Next(0.5f, 1.4f)), pen.Next(0.4f, 1f)).Paint(new Color(0.34f, 0.30f, 0.28f)).Box(new Vector3(0.2f, 0.12f, 0.1f), new Vector3(0.4f, 0.2f, 0.7f), 0.7f).Tube(new Vector3(-0.3f, 0f, -0.6f), new Vector3(-0.1f, 0.1f, 0.8f), 0.06f, 0.04f, 6);
                    scraps[i] = pen.solid.Make("Scrap");
                }
            }
            var o = new GameObject("Scrap", typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(transform, false);
            o.GetComponent<MeshFilter>().sharedMesh = scraps[Random.Range(0, scraps.Length)];
            o.GetComponent<MeshRenderer>().sharedMaterial = Resources.Load<Material>("Planet/Gear");
            pieces.Add(new Piece { look = o.transform, at = at, way = way, spin = Random.insideUnitSphere * 260f, left = Random.Range(3f, 7f), size = size * Random.Range(0.10f, 0.34f) });
        }

        readonly Dictionary<Color, Mesh> chips = new Dictionary<Color, Mesh>();

        /// <summary>Chips of stone that a pickaxe strikes off, and some of what is in it. They fly up and fall down again.</summary>
        public void Chips(double3 at, float size, int many, Color? vein)
        {
            for (int i = 0; i < many && pieces.Count < 90; i++)
            {
                var c = vein is Color v && i % 2 == 0 ? v : new Color(0.27f, 0.25f, 0.24f);
                if (!chips.TryGetValue(c, out var mesh))
                {
                    var pen = new Pen().Seed(chips.Count * 17 + 5);
                    pen.Paint(c).Boulder(Vector3.zero, new Vector3(1f, 0.7f, 0.85f), 0.25f);
                    chips[c] = mesh = pen.solid.Make("Chip");
                }
                var way = Random.onUnitSphere;
                way.y = Mathf.Abs(way.y) * 1.3f + 0.2f;
                way = Quaternion.Inverse(transform.rotation) * way;
                var o = new GameObject("Chip", typeof(MeshFilter), typeof(MeshRenderer));
                o.transform.SetParent(transform, false);
                o.GetComponent<MeshFilter>().sharedMesh = mesh;
                o.GetComponent<MeshRenderer>().sharedMaterial = Resources.Load<Material>("Planet/Gear");
                pieces.Add(new Piece { look = o.transform, at = at + (double3)(float3)(way * (size * 0.5f)), way = way * Random.Range(1.5f, 5f), spin = Random.insideUnitSphere * 620f, left = Random.Range(0.6f, 0.95f), size = size * Random.Range(0.08f, 0.22f), falls = 13f });
            }
        }

        public void Tick(double3 here, float dt)
        {
            foreach (var b in balls)
            {
                if (b.age >= 1f) { b.view.enabled = false; continue; }
                b.age += dt / b.last;
                b.at += (double3)(float3)(b.drift * dt);
                b.view.enabled = b.age > 0f && b.age < 1f;
                if (!b.view.enabled) continue;
                var (at, s) = Heavens.Drawn(b.at, here);
                b.view.transform.localPosition = at;
                b.view.transform.localScale = Vector3.one * (b.size * s * (0.35f + 1.05f * Mathf.Pow(b.age, 0.4f)));
                b.skin.SetFloat(Age, b.age); b.skin.SetFloat(Power, b.power);
            }
            for (int i = flashes.Count - 1; i >= 0; i--)
            {
                var f = flashes[i];
                f.age += dt / f.last;
                if (f.age >= 1f) { Destroy(f.look.gameObject); flashes.RemoveAt(i); continue; }
                var (at, s) = Heavens.Drawn(f.at, here);
                f.look.Around(transform.TransformPoint(at), f.size * s * (0.6f + 0.8f * Mathf.Sqrt(f.age)), f.bright * (1f - f.age) * (1f - f.age));
            }
            for (int i = sparks.Count - 1; i >= 0; i--)
            {
                var k = sparks[i];
                k.left -= dt;
                if (k.left <= 0f) { Destroy(k.look.gameObject); sparks.RemoveAt(i); continue; }
                k.at += (double3)(float3)(k.way * dt);
                k.way *= Mathf.Exp(-dt * 0.8f);
                var (at, s) = Heavens.Drawn(k.at, here);
                var p = transform.TransformPoint(at);
                k.look.Between(p, p - transform.rotation * k.way * (0.05f * s), k.wide, 1.7f * k.left / k.last);
            }
            for (int i = pieces.Count - 1; i >= 0; i--)
            {
                var k = pieces[i];
                k.left -= dt;
                if (k.left <= 0f) { Destroy(k.look.gameObject); pieces.RemoveAt(i); continue; }
                if (k.falls > 0f) k.way += Quaternion.Inverse(transform.rotation) * Vector3.down * (k.falls * dt);
                k.at += (double3)(float3)(k.way * dt);
                var (at, s) = Heavens.Drawn(k.at, here);
                k.look.localPosition = at;
                k.look.localScale = Vector3.one * (k.size * s * Mathf.Clamp01(k.left * (k.falls > 0f ? 5f : 1f)));
                k.look.Rotate(k.spin * dt, Space.Self);
            }
            if (!lamp.enabled) return;
            lampLeft -= dt * 1.4f;
            lamp.enabled = lampLeft > 0f;
            lamp.transform.localPosition = (Vector3)(float3)(lampAt - here);
            lamp.intensity = 26000f * Mathf.Max(0f, lampLeft) * lampLeft;
        }

        /// <summary>Another system, another sky: nothing of it comes along.</summary>
        public void Clean()
        {
            foreach (var b in balls) { b.age = 1f; b.view.enabled = false; }
            foreach (var f in flashes) Destroy(f.look.gameObject);
            foreach (var k in sparks) Destroy(k.look.gameObject);
            foreach (var k in pieces) Destroy(k.look.gameObject);
            flashes.Clear(); sparks.Clear(); pieces.Clear();
            lamp.enabled = false;
        }

        void OnDestroy()
        {
            foreach (var b in balls) if (b.skin != null) Destroy(b.skin);
            if (scraps != null) foreach (var m in scraps) Destroy(m);
            foreach (var m in chips.Values) Destroy(m);
        }
    }
}
