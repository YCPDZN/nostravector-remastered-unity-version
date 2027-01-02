using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>One building site as it stands in the scene: its shapes, its solid blocks, and which cells are closed in.</summary>
    public class SiteView
    {
        class Swinging { public Placed piece; public Transform leaf; public float open; }
        /// <summary>Twelve metres of it, drawn as one. Only those in which something changed are drawn again.</summary>
        class Part { public Transform root; public ulong sign; public readonly List<Placed> pieces = new List<Placed>(); }
        class Turning { public Transform part; public Vector3 axis; public float speed; }
        class Bed { public Placed piece; public Transform crop; public int stage; }

        public readonly Site site;
        public readonly Transform root;
        public Vector3 at;
        public float turn;
        /// <summary>How far its pieces reach from its middle.</summary>
        public float reach { get; private set; }
        public bool Drawn { get; private set; }

        readonly List<Block> blocks = new List<Block>();
        /// <summary>Whose block it is, one for one.</summary>
        readonly List<Placed> owners = new List<Placed>();
        readonly Dictionary<(int, int), List<int>> buckets = new Dictionary<(int, int), List<int>>();
        readonly HashSet<(int, int, int)> floors = new HashSet<(int, int, int)>(), covers = new HashSet<(int, int, int)>(), sides = new HashSet<(int, int, int)>();
        /// <summary>The sloping roofs, by the cell and storey they lie on.</summary>
        readonly Dictionary<(int, int, int), Placed> slopes = new Dictionary<(int, int, int), Placed>();
        readonly List<Swinging> doors = new List<Swinging>();
        readonly Dictionary<(int, int), Part> parts = new Dictionary<(int, int), Part>();
        readonly List<Turning> wheels = new List<Turning>();
        readonly List<Bed> beds = new List<Bed>();
        Vector3 right, forward, up = Vector3.up;
        double size = Terra.Radius;
        readonly Dictionary<int, Paths> paths = new Dictionary<int, Paths>();
        bool stale = true, leans;

        public SiteView(Site site, Transform parent)
        {
            this.site = site;
            root = new GameObject(site.owner.Length > 0 ? "House" : "Building").transform;
            root.SetParent(parent, false);
            Count();
        }

        public void Place(Planet planet)
        {
            size = planet.Size;
            at = planet.At(site.latitude, site.longitude, site.height);
            var stands = planet.Upright(site.latitude, site.longitude, site.turn);
            up = stands * Vector3.up;
            leans = up.y < 0.99999f;
            if (!leans) { up = Vector3.up; Face(site.turn + planet.NorthIn(at)); stands = Quaternion.Euler(0f, turn, 0f); }
            else
            {
                // On a small round world a building some way off stands at an angle to the ground here
                right = stands * Vector3.right;
                forward = stands * Vector3.forward;
                turn = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            }
            root.SetPositionAndRotation(at, stands);
        }

        public void Face(float degrees)
        {
            turn = degrees;
            float a = turn * Mathf.Deg2Rad;
            right = new Vector3(Mathf.Cos(a), 0f, -Mathf.Sin(a));
            forward = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
        }

        public Vector3 Local(Vector3 scene) { var d = scene - at; return new Vector3(Vector3.Dot(d, right), Vector3.Dot(d, up), Vector3.Dot(d, forward)); }
        public Vector3 Scene(Vector3 local) => at + right * local.x + forward * local.z + up * local.y;
        public Vector3 Scene(Placed p) => Scene(new Vector3(p.x, p.y, p.z));

        /// <summary>Where a piece is on the planet, also when the site lies far beyond the scene.</summary>
        public (double latitude, double longitude) PlaceOf(Placed p) => PlaceOf(site, p, size);

        /// <param name="size">From the middle of that world to its sea.</param>
        public static (double latitude, double longitude) PlaceOf(Site site, Placed p, double size)
        {
            double a = site.turn * System.Math.PI / 180.0, e = p.x * System.Math.Cos(a) + p.z * System.Math.Sin(a), n = -p.x * System.Math.Sin(a) + p.z * System.Math.Cos(a);
            var d = Terra.Direction(site.latitude, site.longitude);
            var north = Planet.North(d);
            return Terra.Place(math.normalize(d * size + math.cross(d, north) * e + north * n));
        }

        /// <summary>After pieces came or went.</summary>
        public void Changed() { stale = true; Count(); }

        static int Near(float v, float step) => Mathf.RoundToInt(v / step);
        public static int Level(float y) => Mathf.FloorToInt(y / Pieces.Storey + 0.15f);

        void Count()
        {
            blocks.Clear(); owners.Clear(); buckets.Clear(); paths.Clear(); floors.Clear(); covers.Clear(); sides.Clear(); slopes.Clear();
            reach = 2f;
            foreach (var p in site.pieces)
            {
                var kind = Pieces.Get(p.kind);
                if (kind == null) continue;
                int level = Near(p.y, Pieces.Storey);
                if (kind.snap == Snap.Cell && p.kind != "stairs")
                {
                    var cell = (Near(p.x, Pieces.Cell), Near(p.z, Pieces.Cell), level);
                    if (kind.pitched) slopes[cell] = p; else floors.Add(cell);
                    covers.Add((cell.Item1, cell.Item2, level - 1));
                }
                else if (kind.closes) sides.Add((Near(p.x, 1.5f), Near(p.z, 1.5f), level));
            }
            foreach (var p in site.pieces) Fit(p);
            foreach (var p in site.pieces)
            {
                int first = blocks.Count;
                Pieces.Blocks(p, blocks);
                while (owners.Count < blocks.Count) owners.Add(p);
                for (int i = first; i < blocks.Count; i++)
                {
                    var b = blocks[i];
                    for (int x = Mathf.FloorToInt((b.x0 - 1.6f) / 4f); x <= Mathf.FloorToInt((b.x1 + 1.6f) / 4f); x++)
                        for (int z = Mathf.FloorToInt((b.z0 - 1.6f) / 4f); z <= Mathf.FloorToInt((b.z1 + 1.6f) / 4f); z++)
                        {
                            if (!buckets.TryGetValue((x, z), out var list)) buckets[(x, z)] = list = new List<int>();
                            list.Add(i);
                        }
                }
                reach = Mathf.Max(reach, new Vector2(p.x, p.z).magnitude + 4f);
            }
        }

        /// <summary>Works out where a sloping roof sits in its row, how high a chimney has to go and how long the cord of a lamp is. Also for one that does not stand here yet.</summary>
        public void Fit(Placed p)
        {
            var kind = Pieces.Get(p.kind);
            if (kind == null || !kind.pitched && kind.hang != Hang.Roof && kind.hang != Hang.Ceiling) return;
            int x = Near(p.x, Pieces.Cell), z = Near(p.z, Pieces.Cell), level = kind.hang == Hang.Ceiling ? Near(p.y + 0.2f, Pieces.Storey) : Near(p.y, Pieces.Storey);
            if (kind.pitched) { p.pitch = Pitch.Of(p, x, z, (i, k) => SlopeAt(i, k, level), (i, k) => HasFloor(i, k, level)); return; }
            var slope = SlopeAt(x, z, level);
            p.pitch = default;
            if (slope == null) { p.pitch.top = kind.hang == Hang.Roof ? 1.4f : 0f; return; }
            // It may be asked for before the roof has been fitted itself.
            var row = Pitch.Of(slope, x, z, (i, k) => SlopeAt(i, k, level), (i, k) => HasFloor(i, k, level));
            float dx = p.x - x * Pieces.Cell, dz = p.z - z * Pieces.Cell, surface = row.High(row.Along((Pieces.Quarter(slope.turn) & 1) == 1 ? dx : dz));
            if (kind.hang == Hang.Roof) p.pitch.top = Mathf.Max(0.9f, Mathf.Min(row.Ridge + 0.55f, surface + 4.5f));
            else if (!HasFloor(x, z, level)) p.pitch.top = Mathf.Max(0f, surface + 0.06f);
        }

        public Placed SlopeAt(int x, int z, int level) => slopes.TryGetValue((x, z, level), out var p) ? p : null;
        /// <summary>Whether there is any floor to line up with.</summary>
        public bool Gridded => floors.Count > 0;
        /// <summary>Its tiles of floor.</summary>
        public int Rooms => floors.Count;

        /// <summary>The floor under somebody that is not above the limit, in the scene. Minus infinity for none.</summary>
        public float FloorUnder(Vector3 scene, float limit)
        {
            var p = Local(scene);
            int x = Near(p.x, Pieces.Cell), z = Near(p.z, Pieces.Cell);
            for (int level = Mathf.FloorToInt((limit - at.y) / Pieces.Storey + 0.01f); level >= 0; level--)
                if (floors.Contains((x, z, level))) return Scene(new Vector3(p.x, level * Pieces.Storey, p.z)).y;
            return float.NegativeInfinity;
        }

        /// <summary>Under glass, where things grow twice as fast.</summary>
        public bool UnderGlass(Placed p)
        {
            int x = Near(p.x, Pieces.Cell), z = Near(p.z, Pieces.Cell);
            for (int level = Level(p.y) + 1; level < 6; level++)
            {
                if (HasFloor(x, z, level)) return false;
                if (SlopeAt(x, z, level) is Placed roof) return Pieces.Get(roof.kind).glass;
            }
            return false;
        }

        // ------------------------------------------------------------ solid

        List<int> Bucket(Vector3 local) => buckets.TryGetValue((Mathf.FloorToInt(local.x / 4f), Mathf.FloorToInt(local.z / 4f)), out var list) ? list : null;

        /// <summary>The highest thing to stand on that is not above the limit.</summary>
        public float Top(float x, float z, float limit)
        {
            var p = Local(new Vector3(x, 0f, z));
            float best = float.NegativeInfinity;
            if (leans) return Leaning(x, z, limit);
            var near = Bucket(p);
            if (near == null) return best;
            foreach (int i in near)
            {
                var b = blocks[i];
                if (p.x < b.x0 || p.x > b.x1 || p.z < b.z0 || p.z > b.z1) continue;
                float top = b.TopAt(p.x, p.z) + at.y;
                if (top <= limit && top > best) best = top;
            }
            return best;
        }

        /// <summary>The same for a building that stands at an angle: where the line straight down through that spot meets each top.</summary>
        float Leaning(float x, float z, float limit)
        {
            var foot = Local(new Vector3(x, 0f, z));
            var rise = new Vector3(right.y, up.y, forward.y);
            float best = float.NegativeInfinity;
            var near = Bucket(foot + rise * at.y);
            if (near == null) return best;
            foreach (int i in near)
            {
                var b = blocks[i];
                float t = (b.y1 - foot.y) / rise.y;
                var q = foot + rise * t;
                if (b.ramp != 0) { t = (b.TopAt(q.x, q.z) - foot.y) / rise.y; q = foot + rise * t; t = (b.TopAt(q.x, q.z) - foot.y) / rise.y; }
                if (q.x < b.x0 || q.x > b.x1 || q.z < b.z0 || q.z > b.z1) continue;
                if (t <= limit && t > best) best = t;
            }
            return best;
        }

        /// <summary>Moves somebody out of the walls. Whatever reaches no higher than their step does not stop them.</summary>
        public Vector3 Around(Vector3 scene, float room, float step, float tall)
        {
            var p = Local(scene);
            var near = Bucket(p);
            if (near == null) return scene;
            bool moved = false;
            for (int pass = 0; pass < 2; pass++)
                foreach (int i in near)
                {
                    var b = blocks[i];
                    if (b.y0 > p.y + tall) continue;
                    float x0 = b.x0 - room, x1 = b.x1 + room, z0 = b.z0 - room, z1 = b.z1 + room;
                    if (p.x <= x0 || p.x >= x1 || p.z <= z0 || p.z >= z1 || b.TopAt(p.x, p.z) <= p.y + step) continue;
                    float w = p.x - x0, e = x1 - p.x, s = p.z - z0, n = z1 - p.z, least = Mathf.Min(Mathf.Min(w, e), Mathf.Min(s, n));
                    if (least == w) p.x = x0; else if (least == e) p.x = x1; else if (least == s) p.z = z0; else p.z = z1;
                    moved = true;
                }
            return moved ? Scene(p) : scene;
        }

        /// <summary>The lowest thing over somebody's head, in the scene.</summary>
        public float Ceiling(Vector3 scene)
        {
            var p = Local(scene);
            float best = float.PositiveInfinity;
            var near = Bucket(p);
            if (near == null) return best;
            foreach (int i in near)
            {
                var b = blocks[i];
                if (p.x > b.x0 - 0.15f && p.x < b.x1 + 0.15f && p.z > b.z0 - 0.15f && p.z < b.z1 + 0.15f && b.y0 > p.y + 0.9f) best = Mathf.Min(best, scene.y + (b.y0 - p.y));
            }
            return best;
        }

        /// <param name="but">Pieces that do not count.</param>
        public bool Holds(Vector3 scene, float room, Predicate<Placed> but = null)
        {
            var p = Local(scene);
            var near = Bucket(p);
            if (near == null) return false;
            foreach (int i in near)
            {
                var b = blocks[i];
                if (but != null && but(owners[i])) continue;
                if (p.x > b.x0 - room && p.x < b.x1 + room && p.z > b.z0 - room && p.z < b.z1 + room && p.y > b.y0 - room && p.y < b.TopAt(p.x, p.z) + room) return true;
            }
            return false;
        }

        /// <summary>The piece at a point, whatever stands on a floor before the floor itself.</summary>
        public Placed PieceAt(Vector3 scene, float room)
        {
            var p = Local(scene);
            Placed best = null;
            float closest = float.PositiveInfinity;
            var own = new List<Block>();
            foreach (var piece in site.pieces)
            {
                if (Mathf.Abs(piece.x - p.x) > 4f || Mathf.Abs(piece.z - p.z) > 4f) continue;
                var kind = Pieces.Get(piece.kind);
                if (kind == null) continue;
                own.Clear();
                Pieces.Blocks(piece, own);
                if (own.Count == 0) own.Add(Cozy.Outline(piece, kind));
                float last = kind.snap == Snap.Cell && piece.kind != "stairs" ? 1f : kind.flat ? 0.5f : 0f;
                foreach (var b in own)
                {
                    float off = Mathf.Max(Mathf.Max(b.x0 - p.x, p.x - b.x1), Mathf.Max(Mathf.Max(b.y0 - p.y, p.y - b.TopAt(p.x, p.z)), Mathf.Max(b.z0 - p.z, p.z - b.z1)));
                    if (off > room) continue;
                    off += last;
                    if (off < closest) { closest = off; best = piece; }
                }
            }
            return best;
        }

        /// <summary>For the plants: whether a spot lies under a floor or on a doorstep.</summary>
        public bool Covers(Vector3 scene)
        {
            var p = Local(scene);
            if (floors.Contains((Near(p.x, Pieces.Cell), Near(p.z, Pieces.Cell), 0))) return true;
            foreach (var piece in site.pieces)
            {
                float dx = piece.x - p.x, dz = piece.z - p.z, room = piece.kind == "teleporter" ? 1.9f : 0.9f;
                if (dx * dx + dz * dz < room * room && Mathf.Abs(piece.y - p.y) < 2f) return true;
                if (dx * dx + dz * dz > 20f || !(Pieces.Get(piece.kind) is PieceKind kind) || kind.snap != Snap.Free || kind.hang != Hang.No || Mathf.Abs(piece.y - p.y) > 2f) continue;
                float a = piece.turn * Mathf.Deg2Rad, along = dx * Mathf.Cos(a) - dz * Mathf.Sin(a), aside = dx * Mathf.Sin(a) + dz * Mathf.Cos(a);
                if (Mathf.Abs(along) < kind.room.x + 0.25f && Mathf.Abs(aside) < kind.room.y + 0.25f) return true;
            }
            return false;
        }

        // ------------------------------------------------------------ rooms

        public bool HasFloor(int x, int z, int level) => floors.Contains((x, z, level));
        public bool HasCover(int x, int z, int level) => covers.Contains((x, z, level));
        /// <summary>Counted in half cells, so one of the two is odd.</summary>
        public bool HasSide(int x, int z, int level) => sides.Contains((x, z, level));

        /// <summary>
        /// Whether somebody here is out of the weather: a floor and a roof on every cell of the room, and at most one open side.
        /// </summary>
        public bool Shelters(Vector3 scene)
        {
            var p = Local(scene);
            int level = Level(p.y);
            var first = (Near(p.x, Pieces.Cell), Near(p.z, Pieces.Cell));
            if (!floors.Contains((first.Item1, first.Item2, level))) return false;
            var seen = new HashSet<(int, int)> { first };
            var next = new Stack<(int, int)>();
            next.Push(first);
            int open = 0;
            while (next.Count > 0)
            {
                var (x, z) = next.Pop();
                if (!covers.Contains((x, z, level)) || seen.Count > 160) return false;
                foreach (var (dx, dz) in Ways)
                {
                    if (sides.Contains((x * 2 + dx, z * 2 + dz, level))) continue;
                    var cell = (x + dx, z + dz);
                    if (!floors.Contains((cell.Item1, cell.Item2, level)) || !covers.Contains((cell.Item1, cell.Item2, level))) { if (++open > 1) return false; continue; }
                    if (seen.Add(cell)) next.Push(cell);
                }
            }
            return true;
        }

        /// <summary>The ways on the storey somebody at that spot is on.</summary>
        public Paths On(Vector3 local)
        {
            int level = Level(local.y + 0.1f);
            if (level < 0 || !floors.Contains((Near(local.x, Pieces.Cell), Near(local.z, Pieces.Cell), level))) level = 0;
            if (!paths.TryGetValue(level, out var found))
                paths[level] = found = new Paths(blocks, level * Pieces.Storey, Settlement.StepUp, Settlement.Tall, level == 0 ? null : (x, z) => floors.Contains((Near(x, Pieces.Cell), Near(z, Pieces.Cell), level)));
            return found;
        }

        static readonly (int, int)[] Ways = { (1, 0), (-1, 0), (0, 1), (0, -1) };

        /// <summary>A closed room anywhere in it: the middle of its floor, or null.</summary>
        public Vector3? AnyShelter()
        {
            foreach (var (x, z, level) in floors)
            {
                var middle = Scene(new Vector3(x * Pieces.Cell, level * Pieces.Storey + 0.05f, z * Pieces.Cell));
                if (Shelters(middle)) return middle;
            }
            return null;
        }

        // ------------------------------------------------------------ to look at

        public void Show(bool on)
        {
            if (on == Drawn && !(on && stale)) return;
            Drawn = on;
            root.gameObject.SetActive(on);
            if (!on || !stale) return;
            stale = false;
            foreach (var part in parts.Values) part.pieces.Clear();
            foreach (var p in site.pieces)
            {
                var where = (Mathf.FloorToInt(p.x / 12f + 0.5f), Mathf.FloorToInt(p.z / 12f + 0.5f));
                if (!parts.TryGetValue(where, out var part)) parts[where] = part = new Part();
                part.pieces.Add(p);
            }
            foreach (var part in parts.Values)
            {
                ulong sign = Sign(part.pieces);
                if (part.root != null && part.sign == sign) continue;
                part.sign = sign;
                if (part.root == null) { part.root = new GameObject("Part").transform; part.root.gameObject.layer = root.gameObject.layer; part.root.SetParent(root, false); }
                Shown.Strip(part.root);
                if (part.pieces.Count == 0) continue;
                var pen = new Pen();
                foreach (var p in part.pieces) { Pieces.Draw(pen, p); if (p.kind == "mannequin") Armoury.OnFigure(pen, p); }
                Shown.Under(part.root, pen, "Site");
            }
            foreach (var d in doors) UnityEngine.Object.Destroy(d.leaf.gameObject);
            foreach (var w in wheels) UnityEngine.Object.Destroy(w.part.gameObject);
            foreach (var b in beds) UnityEngine.Object.Destroy(b.crop.gameObject);
            doors.Clear(); wheels.Clear(); beds.Clear();
            foreach (var p in site.pieces)
            {
                if (p.kind == "vegetables") beds.Add(new Bed { piece = p, crop = Holder("Crop", p), stage = -1 });
                if (p.kind == "spheres")
                    foreach (var t in CozyShapes.Turning(p))
                    {
                        var own_ = new Pen();
                        t.draw(own_);
                        var hub = Holder("Ring", p);
                        hub.localPosition += hub.localRotation * t.at;
                        Shown.Under(hub, own_, "Ring");
                        wheels.Add(new Turning { part = hub, axis = t.axis, speed = t.speed });
                    }
                if (p.kind != "door") continue;
                var leaf = new GameObject("Door").transform;
                leaf.SetParent(root, false);
                float a = p.turn * Mathf.Deg2Rad;
                leaf.localPosition = new Vector3(p.x - Mathf.Cos(a) * 0.54f, p.y, p.z + Mathf.Sin(a) * 0.54f);
                leaf.localRotation = Quaternion.Euler(0f, p.turn, 0f);
                var own = new Pen();
                Pieces.Leaf(own, Items.Wall(p.matter));
                Shown.Under(leaf, own, "Leaf");
                doors.Add(new Swinging { piece = p, leaf = leaf });
            }
            Ripen();
        }

        Transform Holder(string name, Placed p)
        {
            var t = new GameObject(name).transform;
            t.gameObject.layer = root.gameObject.layer;
            t.SetParent(root, false);
            t.localPosition = new Vector3(p.x, p.y, p.z);
            t.localRotation = Quaternion.Euler(0f, p.turn, 0f);
            return t;
        }

        /// <summary>A number that is another one when anything about these pieces looks different.</summary>
        static ulong Sign(List<Placed> pieces)
        {
            ulong h = 14695981039346656037UL;
            void One(int v) { h = unchecked((h ^ (uint)v) * 1099511628211UL); }
            void Word(string s) { if (s != null) foreach (char c in s) One(c); One(-1); }
            void Size(float v) => One(Mathf.RoundToInt(v * 1000f));
            foreach (var p in pieces)
            {
                Word(p.kind); Word(p.matter); Word(p.text); Size(p.x); Size(p.y); Size(p.z); Size(p.turn); One(p.stage); One(p.off ? 1 : 0);
                foreach (string w in p.worn) Word(w);
                var t = p.pitch;
                One(t.at); One(t.of); Size(t.top);
                One((t.openLow ? 1 : 0) | (t.openHigh ? 2 : 0) | (t.openLeft ? 4 : 0) | (t.openRight ? 8 : 0) | (t.gableLeft ? 16 : 0) | (t.gableRight ? 32 : 0));
            }
            return h;
        }

        /// <summary>Draws again what has grown since.</summary>
        public void Ripen()
        {
            if (beds.Count == 0) return;
            var now = DateTime.UtcNow;
            foreach (var b in beds)
            {
                int stage = Mathf.FloorToInt(Cozy.Grown(b.piece, now, UnderGlass(b.piece)) * Cozy.Ripe + 0.0001f);
                if (stage == b.stage) continue;
                b.stage = stage;
                Shown.Strip(b.crop);
                var pen = new Pen();
                CozyShapes.Crop(pen, Cozy.TintOf(b.piece).id, stage);
                Shown.Under(b.crop, pen, "Crop");
            }
        }

        /// <summary>Whatever never stands still.</summary>
        public void Spin(float dt) { foreach (var w in wheels) w.part.localRotation *= Quaternion.AngleAxis(w.speed * dt, w.axis); }

        /// <summary>Doors open to whoever comes near.</summary>
        public void Swing(List<Vector3> people, float dt)
        {
            foreach (var d in doors)
            {
                var middle = Scene(new Vector3(d.piece.x, d.piece.y, d.piece.z));
                bool wanted = false;
                foreach (var p in people)
                {
                    var gap = p - middle;
                    wanted |= gap.x * gap.x + gap.z * gap.z < 2.9f && Mathf.Abs(gap.y) < 1.4f;
                }
                float goal = wanted ? 1f : 0f;
                if (d.open == goal) continue;
                d.open = Mathf.MoveTowards(d.open, goal, dt / 0.35f);
                d.leaf.localRotation = Quaternion.Euler(0f, d.piece.turn - 98f * Mathf.SmoothStep(0f, 1f, d.open), 0f);
            }
        }
    }

    /// <summary>Everything that was built in this world and is near enough to matter: the player's own sites, the houses of the residents, and the rovers.</summary>
    public class Settlement : MonoBehaviour
    {
        const float Seen = 330f;
        internal const float StepUp = 0.55f, Tall = 1.65f;

        public readonly List<SiteView> Sites = new List<SiteView>();
        public readonly List<Rover> Rovers = new List<Rover>();
        /// <summary>The feet of everybody about, for the doors. Filled again every frame.</summary>
        public readonly List<Vector3> People = new List<Vector3>();
        public Works Works { get; private set; }
        /// <summary>The cities and wonders. Their walls are as solid as anybody’s.</summary>
        public SightShow Sights { get; private set; }
        /// <summary>The ferry, wherever it is.</summary>
        public Ship Ship { get; private set; }

        Planet planet;
        PlanetLife life;
        readonly List<SiteView> near = new List<SiteView>();
        struct Fire { public Vector3 at; public Color colour; public float power, range, far; public bool flickers; public float? hue; }
        /// <summary>The middle of a room with a party in it, in the scene. Its lamps go round the colours.</summary>
        public Vector3? Party { get; set; }
        /// <summary>People are lit by lamps of the engine, which allows only a few of them. Houses and the ground get theirs from NVWorld.hlsl, where there is room for more.</summary>
        readonly Light[] lamps = new Light[6];
        const int Most = 12;
        static readonly int LampsAt = Shader.PropertyToID("_NVLights"), LampsColour = Shader.PropertyToID("_NVLightColours"), LampsCount = Shader.PropertyToID("_NVLightCount");
        readonly Vector4[] lampsAt = new Vector4[Most], lampsColour = new Vector4[Most];
        readonly List<Fire> fires = new List<Fire>();
        readonly List<(Vector3 at, Color colour, float far)> lit = new List<(Vector3, Color, float)>();
        float lookAgain, edge = Shines;
        /// <summary>Lamps further away than this are only bright spots.</summary>
        const float Shines = 70f;
        static int Lamps => Application.isMobilePlatform ? 5 : Most;

        public static Settlement Begin(Planet planet, PlanetLife life, Works works) => Begin(planet, life, works, true);
        /// <summary>On another world. There are no cities, no wonders and no ferry there.</summary>
        public static Settlement Out(Planet planet, PlanetLife life, Works works) => Begin(planet, life, works, false);

        static Settlement Begin(Planet planet, PlanetLife life, Works works, bool earth)
        {
            var s = new GameObject("Settlement").AddComponent<Settlement>();
            s.planet = planet; s.life = life; s.Works = works;
            if (earth) s.Open();
            foreach (var site in works.sites) s.Adopt(site);
            foreach (var r in works.rovers) s.Rovers.Add(Rover.Make(r, planet, life, s, s.transform));
            for (int i = 0; i < s.lamps.Length; i++)
            {
                s.lamps[i] = new GameObject("Lamp").AddComponent<Light>();
                s.lamps[i].transform.SetParent(s.transform, false);
                s.lamps[i].type = LightType.Point;
                s.lamps[i].range = 9f;
                s.lamps[i].enabled = false;
            }
            life.Built = s.Built;
            planet.Moved += move =>
            {
                if (s == null) return;
                foreach (var v in s.Sites) v.Place(planet);
                foreach (var r in s.Rovers) r.Shift(move);
                s.lookAgain = 0f;
            };
            return s;
        }

        void Open()
        {
            Sights = SightShow.Begin(planet);
            Ship = Ship.Begin();
            Ship.gameObject.SetActive(false);
            Sights.Stood += _ => life.Mow();
        }

        /// <summary>Puts a site into the scene, a resident's house or one of the player's.</summary>
        public SiteView Adopt(Site site)
        {
            var v = new SiteView(site, transform);
            v.Place(planet);
            v.root.gameObject.SetActive(false);
            Sites.Add(v);
            lookAgain = 0f;
            return v;
        }

        /// <summary>Starts a new site of the player's own.</summary>
        public SiteView Found(Vector3 at, float height, float turn)
        {
            var (latitude, longitude) = planet.PlaceOf(at);
            // The middle lies on the vertical through that spot, at the height asked for.
            var site = new Site { id = Person.NewId(), latitude = latitude, longitude = longitude, height = planet.Lift(new Vector3(at.x, height, at.z)), turn = turn - planet.NorthIn(at) };
            Works.sites.Add(site);
            return Adopt(site);
        }

        public void Abandon(SiteView v)
        {
            Works.sites.Remove(v.site);
            Sites.Remove(v);
            near.Remove(v);
            Destroy(v.root.gameObject);
        }

        public Rover Park(Vector3 at, float heading)
        {
            var (latitude, longitude) = planet.PlaceOf(at);
            var record = new ParkedRover { id = Person.NewId(), latitude = latitude, longitude = longitude, heading = heading - planet.NorthIn(at) };
            Works.rovers.Add(record);
            var rover = Rover.Make(record, planet, life, this, transform);
            Rovers.Add(rover);
            return rover;
        }

        public void Remove(Rover rover)
        {
            Works.rovers.Remove(rover.Record);
            Rovers.Remove(rover);
            Destroy(rover.gameObject);
        }

        /// <summary>Looks again at once, after a jump.</summary>
        public void Look(Vector3 player) { if (Sights != null) Sights.Now(player); lookAgain = 0f; Tick(player, 0f); }

        public void Tick(Vector3 player, float dt)
        {
            if ((lookAgain -= dt) <= 0f)
            {
                lookAgain = 0.5f;
                near.Clear();
                foreach (var v in Sites)
                {
                    bool close = (v.at - player).magnitude < Seen + v.reach;
                    v.Show(close);
                    if (close) near.Add(v);
                }
                foreach (var v in near) v.Ripen();
                foreach (var r in Rovers) r.gameObject.SetActive((r.at - player).sqrMagnitude < 700f * 700f);
                Kindle(player);
            }
            foreach (var v in near) if ((v.at - player).sqrMagnitude < 6400f + v.reach * v.reach) { v.Swing(People, dt); v.Spin(dt); }
            Burn(player);
        }

        /// <summary>A glow changes a little all the time, and fades towards the distance from which on there are too many of them.</summary>
        void Burn(Vector3 player)
        {
            int count = Mathf.Min(fires.Count, Lamps);
            for (int i = 0; i < Mathf.Max(count, lamps.Length); i++)
            {
                if (i >= count) { if (i < lamps.Length) lamps[i].enabled = false; continue; }
                var f = fires[i];
                float fade = Mathf.Clamp01((edge - (f.at - player).magnitude) / (edge * 0.25f));
                float power = f.power * fade * (f.flickers ? 1f + 0.06f * Mathf.Sin(Time.time * 11f + f.at.x * 2f) + 0.04f * Mathf.Sin(Time.time * 23f + f.at.z) : 1f);
                if (f.hue is float hue)
                {
                    // Slowly round the colours, and a little brighter on every beat of Sounds.Club
                    f.colour = Color.HSVToRGB(Mathf.Repeat(hue + Time.time * (GameSettings.ReducedMotion ? 0.03f : 0.10f), 1f), 0.82f, 1f);
                    if (!GameSettings.ReducedMotion) power *= 1f + 0.22f * Mathf.Sin(Time.time * Mathf.PI * 2f * (124f / 60f));
                }
                var c = f.colour.linear * power;
                lampsAt[i] = new Vector4(f.at.x, f.at.y, f.at.z, f.range);
                lampsColour[i] = new Vector4(c.r, c.g, c.b, 0f);
                if (i >= lamps.Length) continue;
                lamps[i].enabled = fade > 0f;
                lamps[i].transform.position = f.at;
                lamps[i].color = f.colour;
                lamps[i].range = f.range;
                lamps[i].intensity = power;
            }
            Shader.SetGlobalFloat(LampsCount, count);
            if (count == 0) return;
            Shader.SetGlobalVectorArray(LampsAt, lampsAt);
            Shader.SetGlobalVectorArray(LampsColour, lampsColour);
        }

        void OnDisable() => Shader.SetGlobalFloat(LampsCount, 0f);

        /// <summary>Redraws a site at once, so building feels immediate.</summary>
        public void Redraw(SiteView v)
        {
            Refresh(v);
            life.Mow();
        }

        /// <summary>The same when nothing takes up more or less room than before.</summary>
        public void Refresh(SiteView v)
        {
            v.Changed();
            v.Show(true);
            if (!near.Contains(v)) near.Add(v);
            lookAgain = 0f;
        }

        /// <summary>Finds the nearest lamps and fires. They really shine.</summary>
        void Kindle(Vector3 player)
        {
            fires.Clear();
            foreach (var v in near)
                foreach (var p in v.site.pieces)
                {
                    if (!(Cozy.Shines(p) is Glow g)) continue;
                    var at = v.Scene(g.at);
                    float far = (at - player).sqrMagnitude;
                    if (far < Shines * Shines) fires.Add(new Fire { at = at, colour = g.colour, power = g.power, range = g.range, flickers = g.flickers, far = far });
                }
            lit.Clear();
            if (Sights != null) Sights.Lamps(player, 40f, lit);
            foreach (var (at, colour, far) in lit) if (far < Shines * Shines) fires.Add(new Fire { at = at, colour = colour, power = 2.1f, range = 9f, flickers = true, far = far });
            if (Party is Vector3 floor)
                for (int i = 0; i < 3; i++)
                {
                    float round = i * Mathf.PI * 2f / 3f;
                    var at = floor + new Vector3(Mathf.Cos(round) * 1.1f, 2.2f, Mathf.Sin(round) * 1.1f);
                    float far = (at - player).sqrMagnitude;
                    if (far < Shines * Shines) fires.Add(new Fire { at = at, colour = Color.white, power = 1.9f, range = 7.5f, far = far, hue = i / 3f });
                }
            fires.Sort((a, b) => a.far.CompareTo(b.far));
            edge = fires.Count > Lamps ? Mathf.Max(Mathf.Sqrt(fires[Lamps].far), 4f) : Shines;
        }

        // ------------------------------------------------------------ sitting, warmth and what the garden gives

        /// <summary>The nearest fire that is lit and not inside somebody's house. Null for none.</summary>
        public (SiteView site, Placed piece)? Hearth(Vector3 p, float within, string kind = null)
        {
            (SiteView, Placed)? best = null;
            foreach (var v in near)
            {
                if (v.site.owner.Length > 0 || Far(v, p.x, p.z, within)) continue;
                foreach (var piece in v.site.pieces)
                {
                    if (!Cozy.Warm(piece) || kind != null && piece.kind != kind) continue;
                    var gap = v.Scene(piece) - p;
                    if (Mathf.Abs(gap.y) > 1.8f || gap.magnitude > within) continue;
                    within = gap.magnitude;
                    best = (v, piece);
                }
            }
            return best;
        }

        /// <summary>Every place to sit on a piece: where the middle of somebody is who sits there, and which way they look.</summary>
        public static IEnumerable<(Vector3 at, float yaw)> Seats(SiteView v, Placed p)
        {
            var kind = Pieces.Get(p.kind);
            if (kind?.seats == null) yield break;
            float a = p.turn * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
            foreach (var q in kind.seats) yield return (v.Scene(new Vector3(p.x + c * q.x + s * q.z, p.y + q.y, p.z - s * q.x + c * q.z)), v.turn + p.turn + 180f);
        }

        /// <summary>The nearest free place to sit on that piece, or null.</summary>
        /// <param name="me">Somebody who does not take it from themselves.</param>
        public (Vector3 at, float yaw)? FreeSeat(SiteView v, Placed p, Vector3 me)
        {
            (Vector3, float)? best = null;
            float nearest = float.PositiveInfinity;
            foreach (var seat in Seats(v, p))
            {
                bool free = true;
                foreach (var q in People) { var gap = q - seat.at; free &= gap.x * gap.x + gap.z * gap.z > 0.16f || Mathf.Abs(gap.y) > 1f || (q - me).sqrMagnitude < 0.01f; }
                float d = (seat.at - me).sqrMagnitude;
                if (free && d < nearest) { nearest = d; best = seat; }
            }
            return best;
        }

        /// <summary>A place to spend the evening for somebody who lives at that spot: the campfire outside more often than not, or the nearest fire, and the seats round it.</summary>
        public (Vector3 fire, List<(Vector3 at, float yaw)> seats)? Evening(Vector3 home, float within)
        {
            var outside = UnityEngine.Random.value < 0.65f ? Hearth(home, within, "campfire") : null;
            if (!((outside ?? Hearth(home, within)) is (SiteView v, Placed p))) return null;
            var at = v.Scene(p);
            return (at, SeatsAround(at, 4.6f));
        }

        /// <summary>A spot in one of the player's closed rooms on which somebody can stand.</summary>
        public bool Indoor(Vector3 p)
        {
            foreach (var v in near)
                if (v.site.owner.Length == 0 && !Far(v, p.x, p.z, 0f) && v.Shelters(p + new Vector3(0f, 0.1f, 0f))) { var q = v.Local(p); return !v.On(q).Barred(q.x, q.z); }
            return false;
        }

        /// <summary>Where to walk first on the way from one place to another: through the doors of the player's buildings and round their corners.</summary>
        public Vector3 Through(Vector3 from, Vector3 to)
        {
            if (Mathf.Abs(from.y - to.y) >= 1.5f) return Out(from, to);
            SiteView first = null;
            float closest = float.PositiveInfinity;
            var line = new Vector2(to.x - from.x, to.z - from.z);
            float far = line.magnitude;
            if (far < 0.05f) return to;
            foreach (var v in near)
            {
                if (v.site.owner.Length > 0) continue;
                var gap = new Vector2(v.at.x - from.x, v.at.z - from.z);
                float along = Mathf.Clamp(Vector2.Dot(gap, line) / far, 0f, far);
                if ((gap - line * (along / far)).magnitude > v.reach || along >= closest) continue;
                Vector3 a = v.Local(from), b = v.Local(to);
                if (v.On(a).Sees(new Vector2(a.x, a.z), new Vector2(b.x, b.z))) continue;
                closest = along; first = v;
            }
            if (first == null) return to;
            Vector3 me = first.Local(from), goal = first.Local(to);
            if (!(first.On(me).Toward(new Vector2(me.x, me.z), new Vector2(goal.x, goal.z)) is Vector2 next)) return Out(from, to);
            return first.Scene(new Vector3(next.x, me.y, next.y));
        }

        /// <summary>The same when one of them is higher up than the other, or there is no way at all: to the door, and through it.</summary>
        Vector3 Out(Vector3 from, Vector3 to)
        {
            SiteView In(Vector3 p) { foreach (var v in near) if (v.site.owner.Length == 0 && !Far(v, p.x, p.z, 0f) && v.Shelters(p)) return v; return null; }
            SiteView a = In(from + new Vector3(0f, 0.1f, 0f)), b = In(to + new Vector3(0f, 0.1f, 0f)), house = a ?? b;
            if (house == null || a == b && Mathf.Abs(from.y - to.y) < 1.5f) return to;
            Placed door = null;
            var me = house.Local(from);
            float best = float.PositiveInfinity;
            foreach (var p in house.site.pieces)
            {
                if (p.kind != "door" && p.kind != "doorway" || Mathf.Abs(p.y - me.y) > 1.5f) continue;
                float d = new Vector2(p.x - me.x, p.z - me.z).magnitude;
                if (d < best) { best = d; door = p; }
            }
            if (door == null) return to;
            float r = door.turn * Mathf.Deg2Rad;
            var back = new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
            var off = me - new Vector3(door.x, door.y, door.z);
            float side = Vector3.Dot(off, back) < 0f ? -1f : 1f, aside = (off - back * Vector3.Dot(off, back)).magnitude;
            var middle = new Vector3(door.x, door.y, door.z);
            // First in front of it, then through to the other side
            return house.Scene(aside > 0.35f ? middle + back * (side * 0.9f) : middle - back * (side * 1.1f));
        }

        /// <summary>All free places to sit within so many metres of a fire, from which one can see it.</summary>
        public List<(Vector3 at, float yaw)> SeatsAround(Vector3 fire, float within)
        {
            var found = new List<(Vector3, float)>();
            foreach (var v in near)
            {
                if (v.site.owner.Length > 0 || Far(v, fire.x, fire.z, within)) continue;
                foreach (var p in v.site.pieces)
                    foreach (var seat in Seats(v, p))
                    {
                        var gap = fire - seat.at;
                        if (new Vector2(gap.x, gap.z).magnitude > within || Mathf.Abs(gap.y) > 1.5f || Mathf.Abs(Mathf.DeltaAngle(seat.yaw, Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg)) > 75f) continue;
                        found.Add(seat);
                    }
            }
            return found;
        }

        // ------------------------------------------------------------ solid

        static bool Far(SiteView v, float x, float z, float more)
        {
            float dx = v.at.x - x, dz = v.at.z - z, r = v.reach + more;
            return dx * dx + dz * dz > r * r;
        }

        /// <summary>The highest floor, roof or step at a spot that is not above the limit. Minus infinity for none.</summary>
        public float Top(float x, float z, float limit)
        {
            float best = Sights != null ? Mathf.Max(Sights.Top(x, z, limit), Ship.Top(x, z, limit)) : float.NegativeInfinity;
            foreach (var v in near) if (!Far(v, x, z, 0f)) best = Mathf.Max(best, v.Top(x, z, limit));
            return best;
        }

        public Vector3 Around(Vector3 p, float room = 0.26f)
        {
            if (Sights != null) p = Ship.Around(Sights.Around(p, room, StepUp, Tall), room, StepUp, Tall);
            foreach (var v in near) if (!Far(v, p.x, p.z, room)) p = v.Around(p, room, StepUp, Tall);
            foreach (var r in Rovers) if (!r.Driven) p = r.Around(p, room);
            return p;
        }

        public float Ceiling(Vector3 p)
        {
            float best = Sights != null ? Mathf.Min(Sights.Ceiling(p), Ship.Ceiling(p)) : float.PositiveInfinity;
            foreach (var v in near) if (!Far(v, p.x, p.z, 1f)) best = Mathf.Min(best, v.Ceiling(p));
            return best;
        }

        /// <summary>For the camera: how far it can back away before a wall is in between.</summary>
        public Vector3 Clear(Vector3 from, Vector3 to)
        {
            const int Steps = 18;
            var clear = from;
            foreach (var v in near)
            {
                if (Far(v, from.x, from.z, 8f)) continue;
                clear = from;
                bool blocked = false;
                for (int i = 1; i <= Steps && !blocked; i++)
                {
                    var p = Vector3.Lerp(from, to, i / (float)Steps);
                    if (v.Holds(p, 0.14f)) blocked = true; else clear = p;
                }
                to = clear;
            }
            if (Sights == null) return to;
            clear = from;
            for (int i = 1; i <= Steps; i++)
            {
                var p = Vector3.Lerp(from, to, i / (float)Steps);
                if (Sights.Holds(p, 0.14f) || Ship.Holds(p, 0.14f)) return clear;
                clear = p;
            }
            return to;
        }

        public bool Built(Vector3 p)
        {
            if (Sights != null && Sights.Built(p)) return true;
            foreach (var v in Sites) if (!Far(v, p.x, p.z, 0f) && Mathf.Abs(v.at.y - p.y) < 60f && v.Covers(p)) return true;
            return false;
        }

        /// <summary>A roof is right over their head.</summary>
        public bool Covered(Vector3 p) => Ceiling(p) < p.y + 5f;

        /// <summary>Inside a closed room, where no storm gets in.</summary>
        public SiteView ShelterAt(Vector3 p)
        {
            foreach (var v in near) if (!Far(v, p.x, p.z, 0f) && v.Shelters(p)) return v;
            return null;
        }

        /// <summary>The site a new piece here would join.</summary>
        /// <param name="grid">Only one that has a floor to line up with.</param>
        public SiteView Joining(Vector3 p, float within, bool grid = false)
        {
            SiteView best = null;
            foreach (var v in near)
            {
                if (v.site.owner.Length > 0 || grid && !v.Gridded || Far(v, p.x, p.z, within)) continue;
                foreach (var piece in v.site.pieces)
                {
                    var gap = v.Scene(piece) - p;
                    if (new Vector2(gap.x, gap.z).magnitude > within || Mathf.Abs(gap.y) > 14f) continue;
                    within = new Vector2(gap.x, gap.z).magnitude;
                    best = v;
                }
            }
            return best;
        }

        /// <summary>The house of a resident that stands within so many metres.</summary>
        public SiteView Neighbour(Vector3 p, float within)
        {
            foreach (var v in near) if (v.site.owner.Length > 0 && (v.at - p).magnitude < within + 3f) return v;
            return null;
        }

        /// <summary>The owner of the house in which the player rents a room. The bed there is the player's too, and nothing else is.</summary>
        public string rented = "";

        /// <summary>How readily somebody uses a piece: what only has a switch comes after everything else. 0 for not at all.</summary>
        static int Use(Placed p)
        {
            switch (p.kind)
            {
                case "table": case "furnace": case "bed": case "chest": case "mannequin": case "sign": case "teleporter": case "kitchen": case "vegetables": return 2;
                case "spheres": case "moongate": return Cozy.Next(p) != null ? 2 : 0;
                case "lantern": case "streetlamp": case "strings": case "festoon": case "hanging": case "hearth": return 1;
                case "campfire": return 2;
            }
            return Pieces.Get(p.kind)?.seats != null ? 2 : 0;
        }

        /// <summary>The nearest piece of furniture somebody could use.</summary>
        public (SiteView site, Placed piece) Usable(Vector3 p, float heading)
        {
            (SiteView, Placed) best = default;
            int first = 0;
            float a = heading * Mathf.Deg2Rad, nearest = 2.3f;
            var ahead = p + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.6f;
            foreach (var v in near)
            {
                // Nobody uses what stands in somebody's house, but the station's teleporter is everybody's.
                bool lodger = v.site.owner.Length > 0 && v.site.owner == rented;
                if (v.site.owner.Length > 0 && v.site.owner != Camp.Station && !lodger || Far(v, p.x, p.z, 3f)) continue;
                foreach (var piece in v.site.pieces)
                {
                    if (lodger && piece.kind != "bed") continue;
                    int use = Use(piece);
                    if (use == 0 || use < first) continue;
                    var kind = Pieces.Get(piece.kind);
                    // Lamps hang overhead, and large things are reached at their edge.
                    float within = Mathf.Max(0f, kind.snap == Snap.Free ? Mathf.Min(kind.room.x, 2.8f) - 1.2f : 0f), high = kind.hang == Hang.Ceiling ? 3f : 1.4f;
                    var gap = v.Scene(piece) - p;
                    if (Mathf.Abs(gap.y) > high || new Vector2(gap.x, gap.z).magnitude > 2.3f + within) continue;
                    gap = v.Scene(piece) - ahead;
                    float d = Mathf.Max(0f, new Vector2(gap.x, gap.z).magnitude - within);
                    if (use == 1 && d > 1.5f) continue;
                    if (use > first) { first = use; nearest = 2.3f; }
                    if (d < nearest) { nearest = d; best = (v, piece); }
                }
            }
            return best;
        }

        public Rover NearestRover(Vector3 p, float within)
        {
            Rover best = null;
            foreach (var r in Rovers)
            {
                float d = (r.at - p).magnitude;
                if (d < within) { within = d; best = r; }
            }
            return best;
        }
    }
}
