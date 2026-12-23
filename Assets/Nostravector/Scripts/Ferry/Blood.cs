using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Drops that fly and fall, and the stains they leave on the ground or on a deck.</summary>
    public class Blood : MonoBehaviour
    {
        const int Count = 90;
        static readonly int Grow = Shader.PropertyToID("_Grow"), Seed = Shader.PropertyToID("_Seed");

        public class Stain { public Transform body; public Renderer view; public MaterialPropertyBlock block; public float now, to, speed; }

        readonly Transform[] drops = new Transform[Count];
        readonly Vector3[] speed = new Vector3[Count];
        readonly float[] left = new float[Count];
        readonly List<Stain> stains = new List<Stain>();
        Mesh sheet;
        int next;
        /// <summary>How high the ground, the deck or the water is.</summary>
        public System.Func<Vector3, float> floor;

        /// <param name="water">Splashes of the sea instead.</param>
        public static Blood Begin(System.Func<Vector3, float> floor, bool water = false)
        {
            var b = new GameObject(water ? "Splashes" : "Blood").AddComponent<Blood>();
            b.floor = floor;
            for (int i = 0; i < Count; i++)
            {
                var pen = new Pen();
                if (water) pen.Paint(new Color(0.80f, 0.90f, 0.96f)).Box(0f, 0f, 0f, 0.05f, 0.05f, 0.13f, 0.5f);
                else pen.Paint(new Color(0.24f, 0.008f, 0.012f)).Box(0f, 0f, 0f, 0.010f, 0.010f, 0.032f, 0.5f);
                var one = new GameObject("Drop").transform;
                one.SetParent(b.transform, false);
                Shown.Under(one, pen, "Drop", false);
                one.gameObject.SetActive(false);
                b.drops[i] = one;
            }
            b.sheet = new Mesh { name = "Stain", vertices = new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };
            b.sheet.bounds = new Bounds(Vector3.zero, new Vector3(1f, 0.2f, 1f));
            return b;
        }

        void OnDestroy() => Destroy(sheet);

        public void Spray(Vector3 where, Vector3 way, int count, float wild = 0.55f)
        {
            float strength = way.magnitude;
            for (int i = 0; i < count; i++)
            {
                next = (next + 1) % Count;
                speed[next] = way * Random.Range(0.35f, 1.1f) + Random.insideUnitSphere * (strength * wild + 0.25f);
                left[next] = 2.2f;
                drops[next].position = where + Random.insideUnitSphere * 0.05f;
                drops[next].localScale = Vector3.one * Random.Range(0.6f, 1.5f);
                drops[next].gameObject.SetActive(true);
            }
        }

        /// <param name="on">What it lies on. It moves along with it.</param>
        public Stain Pool(Vector3 where, float size, float seconds, Transform on = null)
        {
            var o = new GameObject("Stain", typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(on != null ? on : transform, false);
            o.transform.position = where;
            o.transform.rotation = (on != null ? on.rotation : Quaternion.identity) * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            o.transform.localScale = new Vector3(size, 1f, size);
            o.GetComponent<MeshFilter>().sharedMesh = sheet;
            var s = new Stain { body = o.transform, view = o.GetComponent<MeshRenderer>(), block = new MaterialPropertyBlock(), to = 1f, speed = 1f / Mathf.Max(seconds, 0.02f) };
            s.view.sharedMaterial = Resources.Load<Material>("Ferry/Blood");
            s.view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            s.view.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            s.view.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            s.block.SetFloat(Seed, Random.Range(0f, 40f));
            s.block.SetFloat(Grow, 0.02f);
            s.view.SetPropertyBlock(s.block);
            stains.Add(s);
            return s;
        }

        /// <summary>Washes everything away.</summary>
        public void Clean()
        {
            foreach (var s in stains) if (s.body != null) Destroy(s.body.gameObject);
            stains.Clear();
            for (int i = 0; i < Count; i++) { left[i] = 0f; drops[i].gameObject.SetActive(false); }
        }

        public void Tick(float dt)
        {
            foreach (var s in stains)
            {
                if (s.now >= s.to || s.body == null) continue;
                s.now = Mathf.MoveTowards(s.now, s.to, s.speed * dt);
                s.block.SetFloat(Grow, 1f - (1f - s.now) * (1f - s.now));
                s.view.SetPropertyBlock(s.block);
            }
            for (int i = 0; i < Count; i++)
            {
                if (left[i] <= 0f) continue;
                left[i] -= dt;
                speed[i] += new Vector3(0f, -9.8f * dt, 0f);
                var p = drops[i].position + speed[i] * dt;
                if (left[i] <= 0f || p.y < floor(p)) { left[i] = 0f; drops[i].gameObject.SetActive(false); continue; }
                drops[i].SetPositionAndRotation(p, Quaternion.LookRotation(speed[i].sqrMagnitude > 0.001f ? speed[i] : Vector3.down));
            }
        }
    }
}
