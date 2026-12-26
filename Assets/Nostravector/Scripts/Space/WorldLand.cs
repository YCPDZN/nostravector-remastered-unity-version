using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>
    /// The ground of one world for whoever comes near it. Six sides, each of them a tile, and every tile near the eye falls into four finer
    /// ones, down to a step from point to point. They are worked out beside the game and put up when they are ready, so there is never a
    /// moment without ground. What grows on a tile comes with it (WorldGrowth.cs).
    /// </summary>
    public class WorldLand : MonoBehaviour
    {
        /// <summary>Squares along the edge of a tile, and how many of its own lengths away a tile may be before it falls into four.</summary>
        const int N = 32;
        const float Split = 1.9f;
        const int Points = (N + 1) * (N + 1) + 4 * (N + 1);

        class Tile
        {
            public int face, level, x, y;
            public Vector3 way;
            public double3 middle;
            public float size;
            public Tile[] four;
            public Task<Built> work;
            public bool ready;
            public Transform root;
            public MeshRenderer ground, growth;
            public int shown = -1, seen = -1;
            public List<Deposit> deposits;
        }

        class Built { public Vector3[] points, normals; public Vector4[] land, more; public Bounds bounds; public WorldGrowth.Crowd crowd; public List<Deposit> deposits; }

        /// <summary>Something worth picking up.</summary>
        public class Deposit { public Vector3 way; public string id; public int many; public Transform shown; }

        public WorldRelief relief;
        /// <summary>From here on there is ground on all sides, and the picture of the world can go.</summary>
        public bool Ready { get; private set; }
        public int Tiles { get; private set; }

        readonly Tile[] sides = new Tile[6];
        readonly List<Tile> all = new List<Tile>(), late = new List<Tile>();
        WorldGrowth growth;
        Material ground, plants;
        int deepest, trees, frame, working;
        Func<Deposit, bool> taken;
        static int[] faces;
        static readonly Vector3[] Out = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };

        public static WorldLand Begin(Transform parent, WorldRelief relief, Material ground, Material plants, Func<Deposit, bool> taken)
        {
            var land = new GameObject(relief.world.name + ", its ground").AddComponent<WorldLand>();
            land.transform.SetParent(parent, false);
            land.relief = relief;
            land.ground = ground; land.plants = plants; land.taken = taken;
            float side = relief.radius * Mathf.PI * 0.5f;
            land.deepest = Mathf.Clamp(Mathf.CeilToInt(Mathf.Log(side / (N * (PhoneGraphics.Sparing ? 2.6f : 1.6f)), 2f)), 1, 11);
            // Trees belong to tiles of about this size, however big the world is
            land.trees = Mathf.Clamp(Mathf.RoundToInt(Mathf.Log(side / 130f, 2f)), 0, land.deepest);
            land.growth = WorldGrowth.Of(relief);
            for (int i = 0; i < 6; i++) land.sides[i] = land.Make(i, 0, 0, 0);
            return land;
        }

        static Vector3 Toward(int face, float a, float b)
        {
            var n = Out[face];
            Vector3 u = face < 2 ? Vector3.up : face < 4 ? Vector3.forward : Vector3.right, v = Vector3.Cross(n, u);
            // Turned so that the squares are nearly the same size all over
            return (n + u * Mathf.Tan(a * Mathf.PI * 0.25f) + v * Mathf.Tan(b * Mathf.PI * 0.25f)).normalized;
        }

        Tile Make(int face, int level, int x, int y)
        {
            float part = 2f / (1 << level);
            var t = new Tile { face = face, level = level, x = x, y = y, size = relief.radius * Mathf.PI * 0.5f / (1 << level) };
            t.way = Toward(face, -1f + (x + 0.5f) * part, -1f + (y + 0.5f) * part);
            t.middle = (double3)(float3)t.way * (double)relief.radius;
            all.Add(t);
            return t;
        }

        // ------------------------------------------------------------ beside the game

        static Built Work(WorldRelief relief, WorldGrowth growth, int face, int level, int x, int y, float size, Vector3 way, double3 middle, bool trees, bool grass)
        {
            var b = new Built { points = new Vector3[Points], normals = new Vector3[Points], land = new Vector4[Points], more = new Vector4[Points] };
            const int W = N + 3;
            float part = 2f / (1 << level), square = size / N;
            var ways = new Vector3[W * W];
            var heights = new float[W * W];
            var at = new Vector3[W * W];
            for (int j = 0; j < W; j++)
                for (int i = 0; i < W; i++)
                {
                    var d = Toward(face, -1f + (x + (i - 1) / (float)N) * part, -1f + (y + (j - 1) / (float)N) * part);
                    int k = j * W + i;
                    ways[k] = d;
                    heights[k] = relief.Height(d);
                    float h = relief.wet ? Mathf.Max(heights[k], 0f) : heights[k];
                    // From the middle of the tile, worked out so that nothing is lost: the world is large and a step is small
                    var gap = d - way;
                    at[k] = gap * relief.radius + d * h;
                }
            // The numbers of the pattern go on from tile to tile
            double metres = relief.radius * Math.PI * 0.25, a0 = (-1.0 + x * (double)part) * metres, b0 = (-1.0 + y * (double)part) * metres;
            a0 -= Math.Floor(a0 / 640.0) * 640.0; b0 -= Math.Floor(b0 / 640.0) * 640.0;
            var bounds = new Bounds(at[W + 1], Vector3.zero);
            for (int j = 0; j <= N; j++)
                for (int i = 0; i <= N; i++)
                {
                    int k = (j + 1) * W + i + 1, p = j * (N + 1) + i;
                    b.points[p] = at[k];
                    bounds.Encapsulate(at[k]);
                    // The sea hides the ground under it, but its slope is still that of the ground.
                    Vector3 e = at[k + 1] - at[k - 1], n = at[k + W] - at[k - W];
                    b.normals[p] = relief.wet && heights[k] < 0f ? ways[k] : Vector3.Cross(e, n).normalized;
                    b.land[p] = new Vector4((float)(a0 + i * (double)square), (float)(b0 + j * (double)square), heights[k], relief.Moist(ways[k]));
                    // Where the coarser tile would have this point: between two or four of its own
                    float drop = 0f;
                    if ((i & 1) == 1 || (j & 1) == 1)
                    {
                        int l = k - (i & 1) - (j & 1) * W, m = k + (i & 1) + (j & 1) * W;
                        // Its squares are cut from one corner to the other, and this is the corner they share
                        if ((i & 1) == 1 && (j & 1) == 1) { l = k - 1 + W; m = k + 1 - W; }
                        drop = Vector3.Dot((at[l] + at[m]) * 0.5f - at[k], ways[k]);
                    }
                    b.more[p] = new Vector4(square, drop, size, 0f);
                }
            // A hem along the edges, which hides the gap to a neighbour that is coarser
            for (int s = 0; s < 4; s++)
                for (int i = 0; i <= N; i++)
                {
                    int p = s == 0 ? i : s == 1 ? N * (N + 1) + i : s == 2 ? i * (N + 1) : i * (N + 1) + N, q = (N + 1) * (N + 1) + s * (N + 1) + i;
                    b.points[q] = b.points[p] - way * (size * 0.05f);
                    b.normals[q] = b.normals[p]; b.land[q] = b.land[p]; b.more[q] = b.more[p];
                }
            bounds.Expand(size * 0.12f);
            b.bounds = bounds;
            if (trees || grass) (b.crowd, b.deposits) = growth.Sow(face * 7919 + x * 104729 + y * 1299709 + level, size, way, trees, grass, (u, v) => Toward(face, -1f + (x + u) * part, -1f + (y + v) * part));
            return b;
        }

        static int[] Faces()
        {
            var f = new int[N * N * 6 + 4 * N * 6];
            int at = 0;
            void Two(int a, int b, int c, int d) { f[at++] = a; f[at++] = b; f[at++] = c; f[at++] = b; f[at++] = d; f[at++] = c; }
            // a b     and the cut from b to c, which the hem and the drop above count on
            // c d
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int a = j * (N + 1) + i; Two(a, a + 1, a + N + 1, a + N + 2); }
            int h = (N + 1) * (N + 1);
            for (int i = 0; i < N; i++)
            {
                Two(h + i, h + i + 1, i, i + 1);
                Two(N * (N + 1) + i, N * (N + 1) + i + 1, h + N + 1 + i, h + N + 2 + i);
                Two(i * (N + 1), (i + 1) * (N + 1), h + 2 * (N + 1) + i, h + 2 * (N + 1) + i + 1);
                Two(h + 3 * (N + 1) + i, h + 3 * (N + 1) + i + 1, i * (N + 1) + N, (i + 1) * (N + 1) + N);
            }
            return f;
        }

        // ------------------------------------------------------------ every frame

        /// <param name="eye">Where the middle of the scene is, in metres from the middle of the world. Tiles hang from there and not from the middle of the world, which is far away and would make them tremble.</param>
        /// <param name="small">How much smaller the world is drawn than it is.</param>
        public void Tick(double3 eye, float small)
        {
            frame++;
            double far = math.length(eye);
            var above = (Vector3)(float3)(eye / math.max(far, 1.0));
            // Not what lies behind the horizon, even the peaks there
            float r = relief.radius, seen = Mathf.Acos(Mathf.Clamp01(r / Mathf.Max((float)far, r))) + Mathf.Acos(r / (r + relief.high * 1.6f));
            late.Clear();
            bool ready = true;
            foreach (var t in sides) { Visit(t, eye, above, seen); ready &= t.ready; }
            Ready = ready;

            // The coarsest first and then the nearest: that is what is missed most.
            late.Sort((a, b) => a.level != b.level ? a.level.CompareTo(b.level) : math.lengthsq(a.middle - eye).CompareTo(math.lengthsq(b.middle - eye)));
            int most = Mathf.Clamp(SystemInfo.processorCount - 2, 2, 8);
            foreach (var t in late)
            {
                if (working >= most) break;
                if (t.work != null) continue;
                working++;
                Tile q = t;
                bool grow = t.level == trees, leaf = t.level == deepest;
                t.work = Task.Run(() => Work(relief, growth, q.face, q.level, q.x, q.y, q.size, q.way, q.middle, grow, leaf));
            }

            int put = 0;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var t = all[i];
                if (t.work != null && t.work.IsCompleted && put < 5) { working--; put++; Put(t); }
                if (!t.ready) continue;
                bool on = t.shown == frame, near = t.seen == frame;
                if (t.root.gameObject.activeSelf != near) t.root.gameObject.SetActive(near);
                if (!near) continue;
                if (t.ground.enabled != on) t.ground.enabled = on;
                t.root.localPosition = (Vector3)(float3)((t.middle - eye) * (double)small);
                t.root.localScale = Vector3.one * small;
            }
            Prune(eye);
        }

        void Visit(Tile t, double3 eye, Vector3 above, float seen)
        {
            float away = Mathf.Max(0f, (float)math.length(t.middle - eye) - t.size * 0.5f), turned = Mathf.Acos(Mathf.Clamp(Vector3.Dot(t.way, above), -1f, 1f));
            bool hidden = turned > seen + t.size / relief.radius * 0.75f;
            if (hidden && t.level > 0) return;
            t.seen = frame;
            if (!t.ready) { if (t.work == null) late.Add(t); return; }
            if (t.level < deepest && away < t.size * Split && !hidden)
            {
                if (t.four == null) { t.four = new Tile[4]; for (int i = 0; i < 4; i++) t.four[i] = Make(t.face, t.level + 1, t.x * 2 + (i & 1), t.y * 2 + (i >> 1)); }
                bool ready = true;
                foreach (var c in t.four) { ready &= c.ready; if (!c.ready && c.work == null) late.Add(c); }
                if (ready) { foreach (var c in t.four) Visit(c, eye, above, seen); return; }
            }
            t.shown = frame;
        }

        void Put(Tile t)
        {
            if (t.work.IsFaulted) { Debug.LogException(t.work.Exception); t.work = null; return; }
            var b = t.work.Result;
            t.work = null;
            t.ready = true;
            Tiles++;
            faces ??= Faces();
            var mesh = new Mesh { name = "Ground" };
            mesh.vertices = b.points; mesh.normals = b.normals;
            mesh.SetUVs(0, b.land); mesh.SetUVs(1, b.more);
            mesh.SetTriangles(faces, 0, false);
            mesh.bounds = b.bounds;
            mesh.UploadMeshData(true);
            var o = Shown.Mesh(transform, mesh, ground, "Ground", false);
            t.root = o.transform;
            t.ground = o.GetComponent<MeshRenderer>();
            t.ground.enabled = false;
            o.SetActive(false);
            if (b.crowd != null && b.crowd.points.Count > 0)
            {
                var crowd = new Mesh { name = "Growth", indexFormat = b.crowd.points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                crowd.SetVertices(b.crowd.points); crowd.SetNormals(b.crowd.normals); crowd.SetColors(b.crowd.colours); crowd.SetUVs(0, b.crowd.shine);
                crowd.SetTriangles(b.crowd.faces, 0);
                crowd.RecalculateBounds();
                crowd.UploadMeshData(true);
                t.growth = Shown.Mesh(t.root, crowd, plants, "Growth", t.level == trees).GetComponent<MeshRenderer>();
            }
            t.deposits = b.deposits;
            if (t.deposits != null)
                foreach (var d in t.deposits)
                    if (taken == null || !taken(d)) d.shown = growth.Show(d, t.root, (Vector3)(float3)((double3)(float3)d.way * (double)(relief.radius + relief.Height(d.way)) - t.middle));
        }

        readonly List<Tile> gone = new List<Tile>();
        void Prune(double3 eye)
        {
            if (all.Count < 60 || frame % 20 != 0) return;
            gone.Clear();
            foreach (var t in all)
                if (t.four != null && math.length(t.middle - eye) - t.size * 0.5 > t.size * (Split + 1.6f) && !Array.Exists(t.four, c => c.work != null || c.four != null)) gone.Add(t);
            foreach (var t in gone)
            {
                foreach (var c in t.four) { all.Remove(c); if (c.root != null) { Destroy(c.root.gameObject); Tiles--; } }
                t.four = null;
            }
        }

        /// <summary>The nearest of what can be picked up, within so many metres.</summary>
        public Deposit Near(Vector3 way, float within)
        {
            Deposit best = null;
            float most = Mathf.Cos(within / relief.radius);
            foreach (var t in all)
            {
                if (t.deposits == null) continue;
                foreach (var d in t.deposits) { float k = Vector3.Dot(d.way, way); if (d.shown != null && k > most) { most = k; best = d; } }
            }
            return best;
        }

        public void Take(Deposit d) { if (d.shown != null) Destroy(d.shown.gameObject); d.shown = null; }
    }
}
