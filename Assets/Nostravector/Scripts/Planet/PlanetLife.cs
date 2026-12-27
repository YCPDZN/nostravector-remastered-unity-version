using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>Stones, trees and grass around the player. They grow where the climate lets them and are always in the same places.</summary>
    public class PlanetLife : MonoBehaviour
    {
        class Cell
        {
            public Tile tile;
            public int layer;
            public double3 middle;
            public Vector3 at;
            public List<Rooted> rooted;
            public readonly Matrix4x4[][] groups = new Matrix4x4[(int)Plant.Count][];
            public bool ready, near;
            public LifeJob job;
            public JobHandle handle;
        }

        struct Chip { public Vector3 at, speed, axis; public float turn, size, life; }

        static readonly int[] Levels = { 11, 12, 14 };
        static readonly float[][] Reach = { new[] { 240f, 400f, 560f }, new[] { 85f, 140f, 190f }, new[] { 0f, 22f, 30f } };
        static readonly string[] Meshes = { "Rock_A", "Rock_B", "Rock_C", "Rock_A", "Rock_B", "Rock_C", "Pine", "Pine", "Oak", "Acacia", "Palm", "Cactus", "Bush", "Shrub", "Grass" };

        Planet planet;
        readonly Dictionary<Tile, Cell> cells = new Dictionary<Tile, Cell>();
        readonly List<Cell> working = new List<Cell>(), gone = new List<Cell>();
        readonly Mesh[] meshes = new Mesh[(int)Plant.Count];
        readonly Matrix4x4[] upright = new Matrix4x4[(int)Plant.Count];
        readonly RenderParams[] paint = new RenderParams[(int)Plant.Count];
        readonly List<Chip> chips = new List<Chip>();
        readonly Matrix4x4[] flying = new Matrix4x4[160];
        readonly Vector3[] looked = { Vector3.one * 1e6f, Vector3.one * 1e6f, Vector3.one * 1e6f };
        int quality;
        Vector3 chopping;
        int blows;

        /// <summary>Where nothing may grow, because something was built there.</summary>
        public System.Func<Vector3, bool> Built;

        public static PlanetLife Begin(Planet planet)
        {
            var life = planet.gameObject.AddComponent<PlanetLife>();
            life.planet = planet;
            life.quality = Mathf.Min(QualitySettings.GetQualityLevel(), 2);
            var models = Resources.Load<GameObject>("Planet/Planet_Life").GetComponentsInChildren<MeshFilter>(true);
            Material bare = Resources.Load<Material>("Planet/Stone"), snowy = Resources.Load<Material>("Planet/SnowyStone"),
                plant = Resources.Load<Material>("Planet/Plant"), frosted = Resources.Load<Material>("Planet/FrostedPlant");
            for (int i = 0; i < (int)Plant.Count; i++)
            {
                foreach (var m in models) if (m.name == Meshes[i]) { life.meshes[i] = m.sharedMesh; life.upright[i] = Matrix4x4.TRS(Vector3.zero, m.transform.rotation, m.transform.lossyScale); }
                life.paint[i] = new RenderParams(i < 3 ? bare : i < 6 ? snowy : i == (int)Plant.SnowPine || i == (int)Plant.Shrub ? frosted : plant)
                {
                    receiveShadows = true, lightProbeUsage = LightProbeUsage.Off, reflectionProbeUsage = ReflectionProbeUsage.Off
                };
            }
            planet.Moved += move =>
            {
                foreach (var c in life.cells.Values) if (c.ready) life.Place(c);
                for (int i = 0; i < 3; i++) life.looked[i] = Vector3.one * 1e6f;
                for (int i = 0; i < life.chips.Count; i++) { var c = life.chips[i]; c.at = move(c.at); life.chips[i] = c; }
            };
            // The planet may go first, and it takes the land with it that these are still reading.
            planet.Closing += () => { foreach (var c in life.working) c.handle.Complete(); };
            return life;
        }

        void OnDestroy()
        {
            foreach (var c in working) { c.handle.Complete(); c.job.found.Dispose(); c.job.count.Dispose(); }
        }

        public void Tick(float dt, Vector3 player)
        {
            for (int layer = 0; layer < 3; layer++)
            {
                float reach = Reach[layer][quality] * (PhoneGraphics.Sparing ? 0.75f : 1f), size = (float)(Terra.Radius * math.PI_DBL * 0.5 / (1 << Levels[layer]));
                if (reach <= 0f || (player - looked[layer]).sqrMagnitude < size * size * 0.06f) continue;
                looked[layer] = player;
                foreach (var c in cells.Values) if (c.layer == layer) c.near = false;
                int n = Mathf.CeilToInt(reach / (size * 0.8f));
                for (int j = -n; j <= n; j++)
                    for (int i = -n; i <= n; i++)
                    {
                        var offset = new Vector3(i, 0f, j) * (size * 0.8f);
                        if (offset.magnitude > reach + size * 0.5f) continue;
                        var tile = Tile.Holding(planet.DirectionAt(player + offset), Levels[layer]);
                        if (!cells.TryGetValue(tile, out var cell)) cells[tile] = cell = Grow(tile, layer);
                        cell.near = true;
                    }
            }
            gone.Clear();
            foreach (var c in cells.Values) if (!c.near && c.ready) gone.Add(c);
            foreach (var c in gone) cells.Remove(c.tile);

            for (int i = working.Count - 1; i >= 0; i--)
            {
                var c = working[i];
                if (!c.handle.IsCompleted) continue;
                c.handle.Complete();
                working.RemoveAt(i);
                c.rooted = new List<Rooted>(c.job.count[0]);
                for (int k = 0; k < c.job.count[0]; k++) c.rooted.Add(c.job.found[k]);
                c.job.found.Dispose();
                c.job.count.Dispose();
                c.ready = true;
                c.at = planet.SceneOf(c.middle);
                Mow(c);
                Place(c);
            }

            foreach (var c in cells.Values)
            {
                if (!c.ready || c.rooted.Count == 0) continue;
                float size = (float)c.tile.Size, away = (c.at - player).magnitude;
                for (int kind = 0; kind < c.groups.Length; kind++)
                {
                    var group = c.groups[kind];
                    if (group == null || group.Length == 0 || meshes[kind] == null) continue;
                    var p = paint[kind];
                    p.worldBounds = new Bounds(c.at + new Vector3(0f, 6f, 0f), new Vector3(size * 1.3f, 60f + size * 0.6f, size * 1.3f));
                    p.shadowCastingMode = kind != (int)Plant.Grass && away < size * 0.7f + 45f ? ShadowCastingMode.On : ShadowCastingMode.Off;
                    Graphics.RenderMeshInstanced(p, meshes[kind], 0, group);
                }
            }
            Fly(dt);
        }

        Cell Grow(Tile tile, int layer)
        {
            var d = tile.Direction(0.5, 0.5);
            var c = new Cell { tile = tile, layer = layer, middle = d * (Terra.Radius + planet.Terra.At(d, 8f).height), near = true };
            c.job = new LifeJob
            {
                terra = planet.Terra, tile = tile, centre = c.middle, layer = layer,
                found = new NativeArray<Rooted>(LifeJob.Most, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
                count = new NativeArray<int>(1, Allocator.Persistent)
            };
            c.handle = c.job.Schedule();
            working.Add(c);
            return c;
        }

        Vector3 Foot(Cell c, Rooted r) => c.at + planet.Turned * (Vector3)r.position;

        void Place(Cell c)
        {
            c.at = planet.SceneOf(c.middle);
            var lists = new List<Matrix4x4>[(int)Plant.Count];
            foreach (var r in c.rooted)
                (lists[r.kind] ??= new List<Matrix4x4>()).Add(Matrix4x4.TRS(Foot(c, r) - new Vector3(0f, 0.04f * r.size, 0f), Quaternion.Euler(0f, r.turn, 0f), Vector3.one * r.size) * upright[r.kind]);
            for (int i = 0; i < lists.Length; i++) c.groups[i] = lists[i]?.ToArray();
        }

        bool Mow(Cell c) => Built != null && c.rooted.Count > 0 && c.rooted.RemoveAll(r => Built(Foot(c, r))) > 0;

        /// <summary>After something was built: takes away what grows inside it.</summary>
        public virtual void Mow() { foreach (var c in cells.Values) if (c.ready && Mow(c)) Place(c); }

        /// <summary>A trunk or a big stone stands within so many metres.</summary>
        public virtual bool Blocked(Vector3 p, float room)
        {
            foreach (var c in cells.Values)
            {
                if (!c.ready || c.layer == 2 || (c.at - p).sqrMagnitude > c.tile.Size * c.tile.Size) continue;
                foreach (var r in c.rooted)
                {
                    float girth = Girth(r);
                    if (girth <= 0f || (Stone(r.kind) && r.size < 0.55f)) continue;
                    var gap = Foot(c, r) - p;
                    if (gap.x * gap.x + gap.z * gap.z < (girth + room) * (girth + room) && Mathf.Abs(gap.y) < 5f) return true;
                }
            }
            return false;
        }

        static bool Stone(int kind) => kind <= (int)Plant.SnowRockC;
        static float Girth(Rooted r) => Stone(r.kind) ? r.size * 0.78f : r.kind >= (int)Plant.Pine && r.kind <= (int)Plant.Cactus ? 0.28f * r.size + 0.12f : 0f;

        /// <summary>Keeps somebody out of trunks and big stones. Stones can be stood on from above.</summary>
        public virtual Vector3 Around(Vector3 p, float room = 0.24f)
        {
            foreach (var c in cells.Values)
            {
                if (!c.ready || c.layer == 2 || (c.at - p).sqrMagnitude > c.tile.Size * c.tile.Size) continue;
                foreach (var r in c.rooted)
                {
                    float girth = Girth(r);
                    if (girth <= 0f || (Stone(r.kind) && r.size < 0.55f)) continue;
                    var foot = Foot(c, r);
                    float dx = p.x - foot.x, dz = p.z - foot.z, close = girth + room, d2 = dx * dx + dz * dz;
                    if (d2 >= close * close || p.y > foot.y + (Stone(r.kind) ? r.size * 0.85f : 5f * r.size)) continue;
                    float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
                    p.x = foot.x + dx / d * close;
                    p.z = foot.z + dz / d * close;
                }
            }
            return p;
        }

        /// <summary>The nearest tree or loose stone somebody could break, how thick it is, and whether it is a tree. Null for none.</summary>
        public virtual (Vector3 foot, float girth, bool tree)? Nearest(Vector3 p, float within, bool trees, bool stones, System.Func<Vector3, bool> wanted)
        {
            (Vector3, float, bool)? best = null;
            foreach (var c in cells.Values)
            {
                if (!c.ready || c.layer == 2) continue;
                foreach (var r in c.rooted)
                {
                    bool stone = Stone(r.kind), tree = r.kind >= (int)Plant.Pine && r.kind < (int)Plant.Cactus;
                    if (!(stone && stones && r.size > 0.35f || tree && trees)) continue;
                    var foot = Foot(c, r);
                    float far = new Vector2(foot.x - p.x, foot.z - p.z).magnitude;
                    if (far >= within || foot.y < Planet.SeaLevel(foot.x, foot.z) || !wanted(foot)) continue;
                    within = far;
                    best = (foot, stone && r.size < 0.55f ? 0.2f : Girth(r), tree);
                }
            }
            return best;
        }

        /// <summary>
        /// A blow at whatever stands there. Stones break at once, bushes give cloth, a tree takes three blows, or fewer with an axe. What it yields goes into
        /// the list. True when something was hit.
        /// </summary>
        public virtual bool Smash(Vector3 at, float reach, List<(string item, int count)> found, int fells = 3)
        {
            bool any = false;
            foreach (var c in cells.Values)
            {
                if (!c.ready || c.layer == 2 || (c.at - at).sqrMagnitude > c.tile.Size * c.tile.Size) continue;
                bool broke = false;
                for (int i = c.rooted.Count - 1; i >= 0; i--)
                {
                    var r = c.rooted[i];
                    var foot = Foot(c, r);
                    if (Stone(r.kind))
                    {
                        foot.y += r.size * 0.4f;
                        if ((foot - at).magnitude > reach + r.size * 0.8f) continue;
                        Burst(foot, r.size, Mathf.Clamp((int)(6 + r.size * 9f), 6, 26));
                        found.Add(("stone", Mathf.Clamp(Mathf.RoundToInt(r.size * 2.6f), 1, 6)));
                    }
                    else
                    {
                        bool tree = r.kind >= (int)Plant.Pine && r.kind <= (int)Plant.Cactus;
                        float flat = new Vector2(foot.x - at.x, foot.z - at.z).magnitude;
                        if (flat > reach * (tree ? 0.75f : 0.6f) + (tree ? Girth(r) : 0.3f * r.size) || Mathf.Abs(foot.y - at.y) > 1.8f) continue;
                        if (tree)
                        {
                            any = true;
                            blows = (foot - chopping).sqrMagnitude < 0.04f ? blows + 1 : 1;
                            chopping = foot;
                            Burst(foot + new Vector3(0f, 0.9f, 0f), 0.35f, 5);
                            if (blows < fells) continue;
                            blows = 0;
                            Burst(foot + new Vector3(0f, 1.6f, 0f), 0.8f, 24);
                            if (r.kind == (int)Plant.Cactus) found.Add(("cloth", 2)); else found.Add(("wood", Mathf.Clamp(Mathf.RoundToInt(4f + r.size * 4f), 5, 12)));
                        }
                        else found.Add(("cloth", UnityEngine.Random.Range(1, 3)));
                    }
                    c.rooted.RemoveAt(i);
                    broke = true;
                }
                if (broke) Place(c);
                any |= broke;
            }
            return any;
        }

        /// <summary>Throws chips of stone, or lumps of snow when they are small.</summary>
        public virtual void Burst(Vector3 at, float size, int count)
        {
            for (int i = 0; i < count && chips.Count < flying.Length; i++)
            {
                var way = UnityEngine.Random.onUnitSphere;
                way.y = Mathf.Abs(way.y) * 1.3f + 0.2f;
                chips.Add(new Chip
                {
                    at = at + way * size * 0.3f, speed = way * UnityEngine.Random.Range(1.5f, 5.5f), axis = UnityEngine.Random.onUnitSphere,
                    turn = UnityEngine.Random.Range(0f, 360f), size = size * UnityEngine.Random.Range(0.08f, 0.26f), life = UnityEngine.Random.Range(0.8f, 1.6f)
                });
            }
        }

        void Fly(float dt)
        {
            if (chips.Count == 0) return;
            for (int i = chips.Count - 1; i >= 0; i--)
            {
                var c = chips[i];
                c.life -= dt;
                if (c.life <= 0f) { chips.RemoveAt(i); continue; }
                c.speed.y -= 13f * dt;
                c.at += c.speed * dt;
                float floor = planet.Height(c.at.x, c.at.z) + c.size * 0.3f;
                if (c.at.y < floor) { c.at.y = floor; c.speed = new Vector3(c.speed.x * 0.5f, -c.speed.y * 0.3f, c.speed.z * 0.5f); }
                c.turn += c.speed.magnitude * 140f * dt;
                chips[i] = c;
            }
            for (int i = 0; i < chips.Count; i++) flying[i] = Matrix4x4.TRS(chips[i].at, Quaternion.AngleAxis(chips[i].turn, chips[i].axis), Vector3.one * (chips[i].size * Mathf.Clamp01(chips[i].life * 4f))) * upright[0];
            if (chips.Count > 0)
            {
                var p = paint[0];
                p.worldBounds = new Bounds(chips[0].at, Vector3.one * 40f);
                Graphics.RenderMeshInstanced(p, meshes[0], 0, flying, chips.Count);
            }
        }
    }
}
