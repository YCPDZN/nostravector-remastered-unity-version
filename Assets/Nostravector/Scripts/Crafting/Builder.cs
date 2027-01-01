using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>
    /// Puts pieces up and takes them down. Where the player looks a see-through copy shows what would come; it is cyan when it fits
    /// and red when it does not, and says why. Floors, walls and roofs line up on a grid of three metres, furniture stands anywhere.
    /// Most things find their own place: a sofa its wall, a chair its table, a fence the end of the last one, and a chimney its fireplace.
    /// </summary>
    public class Builder
    {
        const float Far = 8.5f, Join = 14f;

        public bool On { get; private set; }
        public PieceKind Kind { get; private set; }
        public Matter Of { get; private set; } = Items.Walls[0];
        /// <summary>Why it cannot go there, or null when it can.</summary>
        public string Why { get; private set; }
        /// <summary>Raised after something was put up or taken down.</summary>
        public event Action<Placed, SiteView, bool> Built;

        readonly Planet planet;
        readonly PlanetLife life;
        readonly Settlement town;
        readonly OreField ore;
        readonly Belongings bag;
        /// <summary>The bag and the chests nearby.</summary>
        public Stores Stores { get; }
        readonly Transform ghost;
        readonly Material fits, fails;
        /// <summary>Which of its colours each kind was last put up in.</summary>
        readonly Dictionary<string, int> tints = new Dictionary<string, int>();
        /// <summary>What was put up lately, the last one at the end.</summary>
        readonly List<(SiteView site, Placed piece)> done = new List<(SiteView, Placed)>();
        string drawn = "";
        int spin;
        float stocked;
        SiteView site;                 // the one it would join; null for a new one
        Placed next;
        Vector3 at;                    // in the scene
        float founding, turn;          // height and turn of a new site
        SiteView aimedSite;
        Placed aimed;

        public Builder(Planet planet, PlanetLife life, Settlement town, OreField ore, Belongings bag)
        {
            this.planet = planet; this.life = life; this.town = town; this.ore = ore; this.bag = bag;
            Stores = new Stores(bag, town);
            Kind = Pieces.All[0];
            ghost = new GameObject("Plan").transform;
            ghost.SetParent(town.transform, false);
            fits = Clear(new Color(0.35f, 0.85f, 1f, 0.30f));
            fails = Clear(new Color(1f, 0.25f, 0.20f, 0.30f));
            ghost.gameObject.SetActive(false);
        }

        static Material Clear(Color colour)
        {
            var m = new Material(Resources.Load<Material>("Crafting/Plan"));
            m.SetColor("_BaseColor", colour);
            return m;
        }

        public void Open(PieceKind kind)
        {
            On = true;
            Kind = kind ?? Kind;
            if (!Offered(Kind)) Kind = Pieces.All[0];
            spin = 0;
            stocked = 0f;
        }

        public void Close()
        {
            On = false;
            ghost.gameObject.SetActive(false);
        }

        /// <summary>Everything that is built on the spot can be chosen at any time, the rest while it is in the bag.</summary>
        bool Offered(PieceKind kind) => !kind.Bagged || bag.Count(kind.id) > 0;

        /// <summary>The next piece under the same heading.</summary>
        public void Turn(int by) => Step(by, k => k.group == Kind.group);

        /// <summary>The first piece under the next heading that has any.</summary>
        public void TurnGroup(int by = 1)
        {
            int at = Array.IndexOf(Cozy.Groups, Kind.group), all = Cozy.Groups.Length;
            for (int n = 1; n <= all; n++)
            {
                string group = Cozy.Groups[((at + by * n) % all + all) % all];
                if (Array.Find(Pieces.All, k => k.group == group && Offered(k)) is PieceKind first) { Choose(first); return; }
            }
        }

        void Step(int by, Predicate<PieceKind> among)
        {
            int i = Array.IndexOf(Pieces.All, Kind), all = Pieces.All.Length;
            for (int n = 0; n < all; n++)
            {
                i = (i + by + all) % all;
                if (!among(Pieces.All[i]) || !Offered(Pieces.All[i])) continue;
                Choose(Pieces.All[i]);
                return;
            }
            if (!Offered(Kind)) TurnGroup();
        }

        void Choose(PieceKind kind)
        {
            if (kind != Kind) spin = 0;
            Kind = kind;
        }

        /// <summary>The next material, or the next colour for what comes in several.</summary>
        public void TurnMatter(int by)
        {
            if (Kind.tints != null) tints[Kind.id] = (TintNow + by + Kind.tints.Length) % Kind.tints.Length;
            else if (Kind.Building) Of = Items.Walls[(Array.IndexOf(Items.Walls, Of) + by + Items.Walls.Length) % Items.Walls.Length];
        }

        int TintNow => tints.TryGetValue(Kind.id, out int i) ? i : 0;
        string MatterNow => Kind.Building ? Of.id : Kind.tints != null ? Kind.tints[TintNow].id : "";
        public void Rotate() => spin++;

        /// <summary>Takes the same as what the player looks at, in the same colour and turned the same way. Null when it worked.</summary>
        public string Copy()
        {
            if (aimed == null || !(Pieces.Get(aimed.kind) is PieceKind kind)) return "Look at something you built";
            if (!Offered(kind)) return $"No {kind.name.ToLowerInvariant()} in your bag";
            Choose(kind);
            if (kind.Building) Of = Items.Wall(aimed.matter);
            else if (kind.tints != null) tints[kind.id] = Mathf.Max(0, Array.FindIndex(kind.tints, t => t.id == aimed.matter));
            return null;
        }

        public string Title => Kind.Building ? $"{Of.name} {Kind.name.ToLowerInvariant()}" : Kind.tints != null ? $"{Kind.name}, {Kind.tints[TintNow].name}" : Kind.name;
        IEnumerable<(string item, int count)> Needs => Kind.Building ? new[] { (Of.item, Kind.cost) } : Kind.stages != null ? Kind.stages[0].needs : Kind.needs ?? new[] { (Kind.id, 1) };
        public string Price => (Kind.stages != null ? $"First {Kind.stages[0].name}: " : "") + (Kind.Bagged ? $"{bag.Count(Kind.id)} in your bag" : Stores.Priced(Needs));
        public bool Paid => Kind.Bagged ? bag.Count(Kind.id) > 0 : Stores.Has(Needs);
        /// <summary>What X would take down.</summary>
        public Placed Aimed => aimed;

        // ------------------------------------------------------------ every frame

        /// <param name="eye">The camera and where it looks.</param>
        /// <param name="facing">The way the camera looks, in degrees.</param>
        public void Tick(Vector3 eye, Vector3 way, Vector3 player, float facing)
        {
            if (!On) return;
            if (!Offered(Kind)) Turn(1);
            if (Time.unscaledTime >= stocked) { stocked = Time.unscaledTime + 0.5f; Stores.Look(player); }
            Plan(eye, way.normalized, player, facing);
            Find(eye, way.normalized, player);
            Show();
        }

        /// <summary>Where the look meets the ground or something built, at most so far from the player.</summary>
        Vector3 Meet(Vector3 eye, Vector3 way, Vector3 player)
        {
            float start = Mathf.Max(0f, Vector3.Dot(player + new Vector3(0f, 1.3f, 0f) - eye, way) - 0.2f);
            var p = eye + way * start;
            for (float t = start; t < start + 14f; t += 0.18f)
            {
                var q = eye + way * t;
                if (Flat(q - player) > Far) break;
                p = q;
                if (q.y <= Mathf.Max(planet.Height(q.x, q.z), town.Top(q.x, q.z, q.y + 0.3f)) + 0.02f) break;
                foreach (var v in town.Sites) if ((v.at - q).sqrMagnitude < 90f * 90f && v.Holds(q, 0f)) return q - way * 0.15f;
            }
            return p;
        }

        static float Flat(Vector3 v) => Mathf.Sqrt(v.x * v.x + v.z * v.z);

        /// <summary>Where the look meets a level plane, or a few steps ahead when it never does.</summary>
        static Vector3 OnLevel(Vector3 eye, Vector3 way, Vector3 player, float y)
        {
            var flat = new Vector3(way.x, 0f, way.z).normalized;
            float t = Mathf.Abs(way.y) > 0.02f ? (y - eye.y) / way.y : -1f;
            var p = t > 0f ? eye + way * t : player + flat * 4f;
            var off = p - player;
            float ahead = off.x * flat.x + off.z * flat.z;
            if (ahead < 0f || Flat(off) > Far - 1f) p = player + flat * Mathf.Clamp(ahead, 1.5f, Far - 1.5f);
            p.y = y;
            return p;
        }

        void Plan(Vector3 eye, Vector3 way, Vector3 player, float facing)
        {
            Why = null;
            next = new Placed { kind = Kind.id, matter = MatterNow };
            var hit = Meet(eye, way, player);
            // What lines up with a grid needs one: a garden without a house has none, and a floor there begins its own.
            bool grid = Kind.snap != Snap.Free || Kind.hang != Hang.No;
            site = Kind.id == "rover" ? null : town.Joining(hit, Join, grid) ?? town.Joining(player, Join, grid);
            if (Kind.hang != Hang.No) PlanHung(eye, way, hit, player, facing);
            else if (Kind.snap == Snap.Free) PlanNear(hit, player, facing);
            else if (site == null) PlanFirst(hit, facing);
            else PlanGrid(eye, way, player, facing);
            Why ??= Near();
            if (Why == null && !Paid) Why = Kind.Bagged ? "None left in your bag" : Stores.Lacks(Needs);
        }

        /// <summary>The first floor of a new building lies just above the highest ground under it.</summary>
        void PlanFirst(Vector3 hit, float facing)
        {
            turn = Mathf.Round(facing) + spin * 90f;
            float low = float.PositiveInfinity, high = float.NegativeInfinity;
            var q = Quaternion.Euler(0f, turn, 0f);
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                {
                    var p = hit + q * new Vector3(x * 1.45f, 0f, z * 1.45f);
                    float h = planet.Height(p.x, p.z);
                    low = Mathf.Min(low, h); high = Mathf.Max(high, h);
                }
            founding = high + 0.10f;
            at = new Vector3(hit.x, founding, hit.z);
            if (Kind.id != "floor") Why = "Start with a floor";
            else if (high - low > 2.2f) Why = "Too steep";
            else if (low < planet.Sea(hit.x, hit.z) - 0.4f) Why = "Not in the sea";
        }

        /// <summary>Furniture goes where the player looks, or on the nearest free spot beside it: a stone in the way should stop nobody.</summary>
        void PlanNear(Vector3 hit, Vector3 player, float facing)
        {
            PlanFree(hit, player, facing);
            Why ??= Near();
            if (Why == null || Kind.id == "rover") return;
            string first = Why;
            foreach (float r in Around)
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI / 4f + r * 0.57f;
                    Why = null;
                    PlanFree(hit + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), player, facing);
                    Why ??= Near();
                    if (Why == null) return;
                }
            Why = null;
            PlanFree(hit, player, facing);
            Why = first;
        }

        static readonly float[] Around = { 0.35f, 0.7f, 1.4f };

        /// <summary>What a flat thing lies on: the ground or a floor, and nothing that stands on them.</summary>
        float Bottom(float x, float z, float limit)
        {
            float h = planet.Height(x, z);
            if (!Kind.flat) return Mathf.Max(h, town.Top(x, z, limit));
            foreach (var v in town.Sites) if ((v.at - at).sqrMagnitude < 90f * 90f) h = Mathf.Max(h, v.FloorUnder(new Vector3(x, h, z), limit));
            return h;
        }

        void PlanFree(Vector3 hit, Vector3 player, float facing)
        {
            at = hit;
            float floor = Bottom(hit.x, hit.z, hit.y + 0.6f);
            at = new Vector3(hit.x, floor, hit.z);
            float own = Kind.id == "rover" ? facing : facing + 180f, step = Kind.square ? 90f : 45f;
            if (site != null)
            {
                var p = site.Local(at);
                next.x = p.x; next.z = p.z; next.y = p.y;
                next.turn = Mathf.Repeat(Mathf.Round((own - site.turn) / step) * step + spin * step, 360f);
                if (spin == 0 && Settle())
                {
                    at = site.Scene(next);
                    floor = Bottom(at.x, at.z, hit.y + 0.6f);
                    at.y = floor;
                    next.y = site.Local(at).y;
                }
                turn = site.turn + next.turn;
            }
            else { turn = own + spin * step; founding = floor; }
            if (floor < planet.Sea(at.x, at.z) - 0.2f) { Why = "Not in the sea"; return; }
            var q = Quaternion.Euler(0f, turn, 0f);
            float highest = floor, rough = Kind.id == "rover" ? 1.2f : Kind.raised || Kind.joins > 0f ? 0.85f : 0.5f;
            for (int i = 0; i < 9 && Why == null; i++)
            {
                var p = at + q * new Vector3((i % 3 - 1) * Kind.room.x, 0f, (i / 3 - 1) * Kind.room.y);
                // A bridge only has to come down at both ends.
                if (Kind.over && i % 3 == 1) continue;
                float h = Bottom(p.x, p.z, floor + 0.6f);
                highest = Mathf.Max(highest, h);
                if (Mathf.Abs(h - floor) > rough) Why = "It needs level ground";
                if (Kind.flat) continue;
                // A fence may touch the next one.
                bool Mine(Placed o) => Kind.joins > 0f && Joined(Pieces.Get(o.kind));
                foreach (var v in town.Sites) if ((v.at - p).sqrMagnitude < 90f * 90f && (v.Holds(p + new Vector3(0f, 0.35f, 0f), -0.01f, Mine) || v.Holds(p + new Vector3(0f, Mathf.Max(Kind.high * 0.8f, 0.36f), 0f), -0.01f, Mine))) Why = "Something is in the way";
            }
            if (Why == null && Kind.joins > 0f && site != null && Doubled()) Why = "There is one already";
            if (Why == null && life.Blocked(at, Mathf.Min(Kind.room.x, Kind.room.y))) Why = "Something is in the way";
            if (Why != null || !Kind.raised || Kind.over || Kind.joins > 0f) return;
            // What is filled with something lies as high as the highest ground under it.
            at.y = highest;
            if (site != null) next.y = site.Local(at).y; else founding = highest;
        }

        bool Joined(PieceKind other) => other != null && other.joins > 0f && (other == Kind || Fenced(other) && Fenced(Kind));
        static bool Fenced(PieceKind kind) => kind.id == "fence" || kind.id == "gate";

        /// <summary>Whether a piece that joins on to others lies right on top of one.</summary>
        bool Doubled()
        {
            foreach (var p in site.site.pieces)
            {
                if (!Joined(Pieces.Get(p.kind)) || Mathf.Abs(p.y - next.y) > 1f) continue;
                float gap = new Vector2(p.x - next.x, p.z - next.z).magnitude, across = Mathf.Abs(Mathf.DeltaAngle(p.turn, next.turn)) % 180f;
                if (gap < Mathf.Min(Kind.joins, Pieces.Get(p.kind).joins) * 0.45f && (across < 20f || across > 160f)) return true;
            }
            return false;
        }

        static Vector2 Right(float turn) => new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));
        static Vector2 Back(float turn) => new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));
        static float TurnTo(Vector2 back) => Mathf.Repeat(Mathf.Atan2(back.x, back.y) * Mathf.Rad2Deg, 360f);

        /// <summary>
        /// Moves the piece to where it belongs, if something like that is near: on to the end of the last one, with its back to a wall, to
        /// a table, or round to the fire. Turning it by hand keeps it where the player looks.
        /// </summary>
        bool Settle()
        {
            var here = new Vector2(next.x, next.z);
            if (Kind.joins > 0f) return Chain(here);
            if (Kind.id == "chair" && Table(here)) return true;
            if (Kind.over && Nearest("pond", here, 3.6f) is Placed pond) { next.x = pond.x; next.z = pond.z; return true; }
            if (Kind.against && Wall(here)) return true;
            if (!Kind.faces) return false;
            var fire = Nearest("campfire", here, 4.5f) ?? Nearest("spheres", here, 6f);
            if (fire == null || (here - new Vector2(fire.x, fire.z)).magnitude < 0.5f) return false;
            next.turn = TurnTo(here - new Vector2(fire.x, fire.z));
            return true;
        }

        Placed Nearest(string kind, Vector2 here, float within)
        {
            Placed best = null;
            foreach (var p in site.site.pieces)
            {
                if (p.kind != kind || Mathf.Abs(p.y - next.y) > 1.2f) continue;
                float d = (new Vector2(p.x, p.z) - here).magnitude;
                if (d < within) { within = d; best = p; }
            }
            return best;
        }

        /// <summary>On to the free end of another one, straight on or round a corner, whichever is nearest to where the player looks.</summary>
        bool Chain(Vector2 here)
        {
            float best = Kind.joins * 0.5f + 0.9f;
            bool found = false;
            foreach (var p in site.site.pieces)
            {
                var kind = Pieces.Get(p.kind);
                if (!Joined(kind) || Mathf.Abs(p.y - next.y) > 1.6f || (new Vector2(p.x, p.z) - here).magnitude > 7f) continue;
                foreach (float s in new[] { -1f, 1f })
                {
                    var end = new Vector2(p.x, p.z) + Right(p.turn) * (s * kind.joins * 0.5f);
                    foreach (float turn in new[] { p.turn, p.turn + 90f })
                        foreach (float t in new[] { -1f, 1f })
                        {
                            // A corner of beds or of a path is not a line but a square.
                            bool wide = Kind.room.y > 0.35f && turn != p.turn;
                            var middle = end + Right(turn) * (t * (Kind.joins * 0.5f - (wide ? kind.room.y : 0f))) + (wide ? Right(p.turn) * (s * Kind.room.y) : Vector2.zero);
                            float d = (middle - here).magnitude;
                            if (d >= best || turn == p.turn && t != s) continue;
                            bool free = true;
                            foreach (var o in site.site.pieces) if (Joined(Pieces.Get(o.kind)) && (new Vector2(o.x, o.z) - middle).magnitude < 0.4f && Mathf.Abs(o.y - next.y) < 1.6f) free = false;
                            if (!free) continue;
                            best = d; found = true;
                            next.x = middle.x; next.z = middle.y; next.turn = Mathf.Repeat(turn, 360f);
                        }
                }
            }
            return found;
        }

        static readonly (float x, float z, float turn)[] Places = { (-0.55f, 0.8f, 0f), (0.55f, 0.8f, 0f), (-0.55f, -0.8f, 180f), (0.55f, -0.8f, 180f), (1.3f, 0f, 90f), (-1.3f, 0f, 270f) };

        bool Table(Vector2 here)
        {
            var table = Nearest("diningtable", here, 2.1f);
            if (table == null) return false;
            float best = float.PositiveInfinity;
            var (right, back) = (Right(table.turn), Back(table.turn));
            foreach (var (x, z, turn) in Places)
            {
                var spot = new Vector2(table.x, table.z) + right * x + back * z;
                if (site.site.pieces.Exists(o => o.kind == "chair" && (new Vector2(o.x, o.z) - spot).magnitude < 0.4f && Mathf.Abs(o.y - table.y) < 0.5f)) continue;
                float d = (spot - here).magnitude;
                if (d >= best) continue;
                best = d;
                next.x = spot.x; next.z = spot.y; next.turn = Mathf.Repeat(table.turn + turn, 360f);
            }
            return best < float.PositiveInfinity;
        }

        /// <summary>The nearest wall, window or door frame within reach of a piece that likes its back covered.</summary>
        bool Wall(Vector2 here)
        {
            float best = Kind.room.y + 0.95f;
            bool found = false;
            foreach (var p in site.site.pieces)
            {
                if (!(Pieces.Get(p.kind) is PieceKind kind) || !kind.closes || p.kind == "door" || p.kind == "doorway" || Mathf.Abs(p.y - next.y) > 0.5f) continue;
                var (along, back) = (Right(p.turn), Back(p.turn));
                var off = here - new Vector2(p.x, p.z);
                float u = Vector2.Dot(off, along), away = Vector2.Dot(off, back);
                if (Mathf.Abs(u) > 1.5f || Mathf.Abs(away) >= best) continue;
                best = Mathf.Abs(away);
                found = true;
                float side = away < 0f ? -1f : 1f;
                var spot = new Vector2(p.x, p.z) + along * u + back * (side * (0.125f + Kind.room.y));
                next.x = spot.x; next.z = spot.y; next.turn = TurnTo(back * -side);
            }
            return found;
        }

        // ------------------------------------------------------------ what hangs

        void PlanHung(Vector3 eye, Vector3 way, Vector3 hit, Vector3 player, float facing)
        {
            at = hit;
            if (site == null) { turn = facing + 180f; founding = hit.y; Why = Kind.hang == Hang.Wall ? "It hangs on a wall" : "It needs a roof"; return; }
            int level = Mathf.Max(0, Mathf.FloorToInt((player.y - site.at.y + 0.6f) / Pieces.Storey));
            if (Kind.hang == Hang.Wall) Hung(eye, way, hit, player);
            else
            {
                bool inside = Kind.hang == Hang.Ceiling;
                // Somebody who looks up means the roof, and somebody who looks down the spot under it.
                var p = site.Local(OnLevel(eye, way, player, site.at.y + (way.y > 0.05f ? level + 1 : level) * Pieces.Storey));
                next.x = Mathf.Round(p.x * 4f) / 4f; next.z = Mathf.Round(p.z * 4f) / 4f;
                next.turn = Mathf.Repeat(Mathf.Round(Mathf.DeltaAngle(site.turn, facing) / 90f) * 90f + spin * 90f, 360f);
                next.y = level * Pieces.Storey;
                var under = spin > 0 ? null : Nearest(inside ? "diningtable" : "hearth", new Vector2(next.x, next.z), inside ? 1.1f : 2f);
                if (under != null) { next.x = under.x; next.z = under.z; next.turn = inside ? next.turn : Mathf.Round(under.turn / 90f) * 90f; }
                int top = level + 1, x = Mathf.RoundToInt(next.x / Pieces.Cell), z = Mathf.RoundToInt(next.z / Pieces.Cell);
                if (!inside) while (top < level + 4 && site.HasCover(x, z, top)) top++;
                next.y = top * Pieces.Storey - (inside ? 0.2f : 0f);
            }
            site.Fit(next);
            at = site.Scene(next);
            turn = site.turn + next.turn;
            Why ??= Stands(site, next);
            if (Why != null) return;
            foreach (var p in site.site.pieces)
                if (Pieces.Get(p.kind)?.hang == Kind.hang && Mathf.Abs(p.y - next.y) < (Kind.hang == Hang.Wall ? 0.75f : 1f) && new Vector2(p.x - next.x, p.z - next.z).magnitude < Mathf.Max(0.3f, Kind.room.x + Pieces.Get(p.kind).room.x - 0.1f) && Mathf.Abs(Mathf.DeltaAngle(p.turn, next.turn)) < 100f) { Why = "There is one already"; return; }
        }

        /// <summary>On the wall the player looks at, on their side of it.</summary>
        void Hung(Vector3 eye, Vector3 way, Vector3 hit, Vector3 player)
        {
            Vector3 look = site.Local(hit), from = site.Local(player), start = site.Local(eye), ahead = site.Local(eye + way) - start;
            var here = new Vector2(look.x, look.z);
            Placed wall = null;
            float best = 1.9f;
            foreach (var p in site.site.pieces)
            {
                if (!Bears(Kind, p) || look.y < p.y - 0.5f || look.y > p.y + 3.2f) continue;
                var off = here - new Vector2(p.x, p.z);
                float d = new Vector2(Mathf.Max(0f, Mathf.Abs(Vector2.Dot(off, Right(p.turn))) - 1.5f), Vector2.Dot(off, Back(p.turn))).magnitude;
                if (d < best) { best = d; wall = p; }
            }
            if (wall == null)
            {
                next.x = look.x; next.y = look.y; next.z = look.z;
                next.turn = Mathf.Repeat(TurnTo(new Vector2(ahead.x, ahead.z)), 360f);
                Why = Kind.id == "picture" ? "It hangs on a wall" : "It hangs on a wall, under a window or on a railing";
                return;
            }
            var (middle, along, back) = (new Vector2(wall.x, wall.z), Right(wall.turn), Back(wall.turn));
            float side = (Vector2.Dot(new Vector2(from.x, from.z) - middle, back) < 0f ? -1f : 1f) * (spin % 2 == 1 ? -1f : 1f);
            // Where the look goes through the wall
            float speed = Vector2.Dot(new Vector2(ahead.x, ahead.z), back), t = Mathf.Abs(speed) > 0.05f ? Vector2.Dot(middle - new Vector2(start.x, start.z), back) / speed : -1f;
            var through = t > 0f ? start + ahead * t : look;
            float room = 1.5f - Kind.room.x, u = Mathf.Clamp(Mathf.Round(Vector2.Dot(new Vector2(through.x, through.z) - middle, along) * 8f) / 8f, -room, room), high = Mathf.Round((through.y - wall.y) * 8f) / 8f;
            if (Kind.id == "picture") high = Mathf.Clamp(high, 1.1f, 2.3f);
            else if (wall.kind == "window") { u = 0f; high = 0.68f; }
            else if (wall.kind == "railing") high = 0.6f;
            else high = Mathf.Clamp(high, 0.4f, 1.9f);
            var spot = middle + along * u + back * (side * ((wall.kind == "railing" ? 0.05f : 0.1f) + (Kind.id == "picture" ? 0.03f : 0.145f)));
            next.x = spot.x; next.z = spot.y; next.y = wall.y + high;
            next.turn = TurnTo(back * -side);
        }

        /// <summary>Whether something can hang on that piece at all.</summary>
        static bool Bears(PieceKind hung, Placed wall) => wall.kind == "wall" || hung.id == "flowerbox" && (wall.kind == "window" || wall.kind == "railing");

        void PlanGrid(Vector3 eye, Vector3 way, Vector3 player, float facing)
        {
            // The storey is the one the player stands on.
            int level = Mathf.Max(0, Mathf.FloorToInt((player.y - site.at.y + 0.6f) / Pieces.Storey));
            bool over = Kind.id == "roof";
            if (Kind.pitched)
            {
                // Over the walls, or on the flat roof the player stands on.
                string first = null;
                for (int up = level + 1; up >= Mathf.Max(1, level); up--)
                {
                    Slope(eye, way, player, up, up > level && way.y <= 0.05f ? level : up);
                    Why = Taken(site.site, next) ?? Stands(site, next);
                    if (Why == null) return;
                    first ??= Why;
                }
                Slope(eye, way, player, level + 1, way.y > 0.05f ? level + 1 : level);
                Why = first;
                return;
            }
            var p = site.Local(OnLevel(eye, way, player, site.at.y + (over && way.y > 0.05f ? level + 1 : level) * Pieces.Storey));
            float cx = p.x / Pieces.Cell, cz = p.z / Pieces.Cell;
            int x = Mathf.RoundToInt(cx), z = Mathf.RoundToInt(cz), quarter = Mathf.RoundToInt(Mathf.DeltaAngle(site.turn, facing) / 90f) + spin;
            next.y = (over ? level + 1 : level) * Pieces.Storey;
            if (Kind.snap == Snap.Cell) { next.x = x * Pieces.Cell; next.z = z * Pieces.Cell; next.turn = Kind.id == "stairs" ? Mathf.Repeat(quarter * 90f, 360f) : 0f; }
            else if (Kind.snap == Snap.Corner) { next.x = (Mathf.Floor(cx) + 0.5f) * Pieces.Cell; next.z = (Mathf.Floor(cz) + 0.5f) * Pieces.Cell; }
            else
            {
                float dx = cx - x, dz = cz - z;
                bool side = Mathf.Abs(dx) > Mathf.Abs(dz);
                next.x = (x + (side ? Mathf.Sign(dx) * 0.5f : 0f)) * Pieces.Cell;
                next.z = (z + (side ? 0f : Mathf.Sign(dz) * 0.5f)) * Pieces.Cell;
                next.turn = (side ? 90f : 0f) + (spin % 2) * 180f;
                if (Kind.layer == 1)
                {
                    // Out from under the roof, and where there is roof on both sides towards the player.
                    var (ax, az) = side ? (Mathf.FloorToInt(next.x / Pieces.Cell), z) : (x, Mathf.FloorToInt(next.z / Pieces.Cell));
                    bool low = site.HasCover(ax, az, level), high = site.HasCover(ax + (side ? 1 : 0), az + (side ? 0 : 1), level);
                    var from = site.Local(player);
                    bool inward = low == high ? side ? from.x < next.x : from.z < next.z : high;
                    next.turn = Mathf.Repeat((side ? 90f : 0f) + (inward ? 0f : 180f) + spin % 2 * 180f, 360f);
                }
            }
            at = site.Scene(next);
            turn = site.turn + next.turn;
            Why = Taken(site.site, next) ?? Stands(site, next) ?? Ground(next);
        }

        /// <summary>A cell of sloping roof. Its ridge runs like that of the roof beside it, or along the longer side of the house.</summary>
        void Slope(Vector3 eye, Vector3 way, Vector3 player, int level, int looked)
        {
            var p = site.Local(OnLevel(eye, way, player, site.at.y + looked * Pieces.Storey));
            int x = Mathf.RoundToInt(p.x / Pieces.Cell), z = Mathf.RoundToInt(p.z / Pieces.Cell);
            next.x = x * Pieces.Cell; next.z = z * Pieces.Cell; next.y = level * Pieces.Storey;
            Placed beside = null;
            foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) beside ??= site.SlopeAt(x + dx, z + dz, level) is Placed q && q.kind == Kind.id ? q : null;
            bool Under(int i, int k) => site.HasFloor(i, k, level - 1);
            int Run(int dx, int dz)
            {
                int n = 1;
                while (n < 30 && Under(x + dx * n, z + dz * n)) n++;
                for (int i = 1; i < 30 && Under(x - dx * i, z - dz * i); i++) n++;
                return n;
            }
            bool turned = beside != null ? (Pieces.Quarter(beside.turn) & 1) == 1 : Run(1, 0) < Run(0, 1);
            next.turn = turned != (spin % 2 == 1) ? 90f : 0f;
            site.Fit(next);
            at = site.Scene(next);
            turn = site.turn + next.turn;
        }

        // ------------------------------------------------------------ the rules

        static string Taken(Site on, Placed piece)
        {
            var kind = Pieces.Get(piece.kind);
            foreach (var p in on.pieces)
            {
                if (Mathf.Abs(p.y - piece.y) > 0.5f) continue;
                var other = Pieces.Get(p.kind);
                if (other == null || other.snap != kind.snap || Mathf.Abs(p.x - piece.x) > 0.3f || Mathf.Abs(p.z - piece.z) > 0.3f) continue;
                if ((p.kind == "stairs") != (piece.kind == "stairs")) continue;     // stairs stand on a floor
                if (other.pitched != kind.pitched || other.layer != kind.layer) continue;
                return "There is one already";
            }
            return null;
        }

        /// <summary>Whether something holds this piece up. Null when it does.</summary>
        public static string Stands(SiteView on, Placed piece)
        {
            var kind = Pieces.Get(piece.kind);
            int x = Mathf.RoundToInt(piece.x / Pieces.Cell), z = Mathf.RoundToInt(piece.z / Pieces.Cell), level = Mathf.RoundToInt(piece.y / Pieces.Storey);
            // Nobody stands where a roof slopes over the floor.
            bool Floor(int i, int k) => on.HasFloor(i, k, level) && on.SlopeAt(i, k, level) == null;
            bool Roof(int i, int k) => on.HasFloor(i, k, level) || on.SlopeAt(i, k, level) != null;
            bool Beside(int i, int k) => Roof(i + 1, k) || Roof(i - 1, k) || Roof(i, k + 1) || Roof(i, k - 1);
            switch (kind.hang)
            {
                case Hang.Roof: return on.HasCover(x, z, level - 1) ? on.HasCover(x, z, level) ? "There is a room over it" : null : "It goes on a roof";
                case Hang.Ceiling: return on.HasCover(x, z, Mathf.RoundToInt((piece.y + 0.2f) / Pieces.Storey) - 1) ? null : "It needs a roof above it";
                case Hang.Wall:
                    foreach (var p in on.site.pieces)
                    {
                        if (!Bears(kind, p) || piece.y < p.y || piece.y > p.y + Pieces.Storey) continue;
                        var off = new Vector2(piece.x - p.x, piece.z - p.z);
                        if (Mathf.Abs(Vector2.Dot(off, Right(p.turn))) < 1.45f && Mathf.Abs(Vector2.Dot(off, Back(p.turn))) < 0.4f) return null;
                    }
                    return "It hangs on a wall";
            }
            switch (kind.snap)
            {
                case Snap.Cell when kind.pitched:
                    foreach (var p in on.site.pieces)
                    {
                        if (Mathf.Abs(p.x - piece.x) > 1.7f || Mathf.Abs(p.z - piece.z) > 1.7f) continue;
                        if (Mathf.Abs(p.y - piece.y) < 0.5f && Pieces.Get(p.kind) is PieceKind up && (up.closes || p.kind == "stairs") && on.HasFloor(x, z, level) && !Elsewhere(p, x, z, (i, k) => on.HasFloor(i, k, level) && on.SlopeAt(i, k, level) == null)) return "There is a room up there";
                        if (p.kind == "stairs" && Mathf.Abs(p.y - (piece.y - Pieces.Storey)) < 0.5f && Mathf.Abs(p.x - piece.x) < 0.3f && Mathf.Abs(p.z - piece.z) < 0.3f) return "The stairs come up here";
                    }
                    if (on.HasFloor(x, z, level)) return null;
                    goto case Snap.Cell;
                case Snap.Cell when piece.kind == "stairs":
                    return !Floor(x, z) ? "Stairs stand on a floor" : on.HasCover(x, z, level) ? "There is a roof over it" : null;
                case Snap.Cell when level == 0 && !kind.pitched:
                    return piece.kind == "roof" ? "A roof goes over walls" : on.site.pieces.Count == 0 || Beside(x, z) || Alone(on.site, piece) ? null : "It must touch another floor";
                case Snap.Cell:
                    foreach (var p in on.site.pieces)
                    {
                        if (p == piece || Mathf.Abs(p.y - (piece.y - Pieces.Storey)) > 0.5f) continue;
                        var k = Pieces.Get(p.kind);
                        if (k == null || !k.closes && p.kind != "pillar" && p.kind != "stairs") continue;
                        if (p.kind == "stairs" && Mathf.Abs(p.x - piece.x) < 0.3f && Mathf.Abs(p.z - piece.z) < 0.3f) return "The stairs come up here";
                        if (p.kind != "stairs" && Mathf.Abs(p.x - piece.x) < 1.7f && Mathf.Abs(p.z - piece.z) < 1.7f) return null;
                    }
                    return Beside(x, z) ? null : "It needs a wall, a pillar or another roof beside it";
                case Snap.Edge when kind.layer == 1:
                    int sx = Mathf.RoundToInt(piece.x / 1.5f), sz = Mathf.RoundToInt(piece.z / 1.5f);
                    return ((sx & 1) != 0 ? on.HasCover((sx - 1) / 2, sz / 2, level) || on.HasCover((sx + 1) / 2, sz / 2, level) : on.HasCover(sx / 2, (sz - 1) / 2, level) || on.HasCover(sx / 2, (sz + 1) / 2, level)) ? null : "They hang from the edge of a roof";
                case Snap.Edge:
                    int ex = Mathf.RoundToInt(piece.x / 1.5f), ez = Mathf.RoundToInt(piece.z / 1.5f);
                    bool along = (ex & 1) != 0;                  // between two cells in x
                    return (along ? Floor((ex - 1) / 2, ez / 2) || Floor((ex + 1) / 2, ez / 2) : Floor(ex / 2, (ez - 1) / 2) || Floor(ex / 2, (ez + 1) / 2)) ? null : "It stands on the edge of a floor";
                case Snap.Corner:
                    int lx = Mathf.FloorToInt(piece.x / Pieces.Cell), lz = Mathf.FloorToInt(piece.z / Pieces.Cell);
                    return Floor(lx, lz) || Floor(lx + 1, lz) || Floor(lx, lz + 1) || Floor(lx + 1, lz + 1) ? null : "It stands on the corner of a floor";
                default:
                    if (piece.y < 1.5f) return null;
                    int fl = Mathf.RoundToInt(piece.y / Pieces.Storey);
                    return Mathf.Abs(piece.y - fl * Pieces.Storey) > 0.3f || on.HasFloor(x, z, fl) ? null : "Nothing is under it";
            }
        }

        /// <summary>Whether a wall upstairs belongs to the cell next to this one, which still has a floor of its own.</summary>
        static bool Elsewhere(Placed wall, int x, int z, Func<int, int, bool> floor)
        {
            int dx = Mathf.RoundToInt((wall.x - x * Pieces.Cell) / 1.5f), dz = Mathf.RoundToInt((wall.z - z * Pieces.Cell) / 1.5f);
            return Mathf.Abs(dx) + Mathf.Abs(dz) == 1 && floor(x + dx, z + dz);
        }

        static bool Alone(Site on, Placed piece)
        {
            foreach (var p in on.pieces) if (p != piece && (p.kind == "floor" || p.kind == "roof")) return false;
            return true;
        }

        /// <summary>For the lowest floor: the ground may neither stick out of it nor drop away under it.</summary>
        string Ground(Placed piece)
        {
            if (piece.kind != "floor" || piece.y > 0.5f) return null;
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                {
                    var p = site.Scene(new Vector3(piece.x + x * 1.4f, 0f, piece.z + z * 1.4f));
                    float h = planet.Height(p.x, p.z);
                    if (h > site.at.y + 0.06f) return "The ground is too high here";
                    if (h < site.at.y - 2.5f) return "The ground is too low here";
                }
            return null;
        }

        /// <summary>What was there before is left alone.</summary>
        string Near()
        {
            if (planet.AtHome)
            {
                if (Flat(at) < 20f) return "This is where everybody meets. Build a little further out";
                if (Flat(at - new Vector3(5f, 0f, -20f)) < 12f) return "Too close to the station";
            }
            if (planet.Taken(at) is string no) return no;
            var sight = town.Sights != null ? town.Sights.At(at) : null;
            if (sight != null && town.Sights.Built(at, 2.5f)) return $"{sight.sight.name} is built already. Go a little further out";
            if (town.Neighbour(at, 7f) != null) return "Too close to somebody\u2019s house";
            float room = Kind.snap == Snap.Free ? 0.4f : 1.4f;
            if (Kind.snap != Snap.Edge && Kind.snap != Snap.Corner && next.y < 1f)
                foreach (var n in ore.Near) if (Flat(n.at - at) < room + 0.8f) return $"Break the {n.lode.name.ToLowerInvariant()} first";
            return Kind.id == "floor" && next.y < 0.5f && life.Blocked(at, 1.2f) ? "Clear the trees and stones first" : null;
        }

        // ------------------------------------------------------------ doing it

        public bool Place()
        {
            if (!On || Why != null) return false;
            if (Kind.Bagged ? !bag.Take(Kind.id, 1) : !Stores.Pay(Needs)) return false;
            if (Kind.id == "rover")
            {
                town.Park(at, turn);
                Built?.Invoke(next, null, true);
                return true;
            }
            var on = site;
            if (on == null)
            {
                on = town.Found(at, founding, turn);
                next.x = next.y = next.z = next.turn = 0f;
            }
            if (Kind.grows) next.since = DateTime.UtcNow.Ticks;
            on.site.pieces.Add(next);
            done.Add((on, next));
            if (done.Count > 40) done.RemoveAt(0);
            // The next one finds its own place again.
            if (Kind.joins > 0f || Kind.pitched || Kind.hang == Hang.Wall) spin = 0;
            town.Redraw(on);
            Built?.Invoke(next, on, true);
            return true;
        }

        /// <summary>Takes back the last thing that was put up. Null when it worked.</summary>
        public string Undo()
        {
            while (done.Count > 0)
            {
                var (v, piece) = done[done.Count - 1];
                if (!town.Sites.Contains(v) || !v.site.pieces.Contains(piece)) { done.RemoveAt(done.Count - 1); continue; }
                string why = Dismantle(v, piece);
                if (why == null) done.RemoveAt(done.Count - 1);
                return why;
            }
            return "Nothing to take back";
        }

        void Find(Vector3 eye, Vector3 way, Vector3 player)
        {
            aimed = null;
            aimedSite = null;
            float start = Mathf.Max(0f, Vector3.Dot(player + new Vector3(0f, 1.3f, 0f) - eye, way) - 0.2f);
            for (float t = start; t < start + 9f; t += 0.12f)
            {
                var q = eye + way * t;
                foreach (var v in town.Sites)
                {
                    if (v.site.owner.Length > 0 || Flat(v.at - q) > v.reach + 1f) continue;
                    var p = v.PieceAt(q, 0.06f);
                    if (p == null) continue;
                    aimed = p; aimedSite = v;
                    return;
                }
                if (q.y < planet.Height(q.x, q.z) - 0.1f) return;
            }
        }

        /// <summary>Takes down what the player looks at and gives everything back. Null when it worked, otherwise why not.</summary>
        public string Dismantle()
        {
            if (aimed == null) return "Look at something you built";
            string why = Dismantle(aimedSite, aimed);
            if (why == null) aimed = null;
            return why;
        }

        string Dismantle(SiteView v, Placed piece)
        {
            var unsure = new List<Placed>();
            foreach (var p in v.site.pieces) if (p != piece && Stands(v, p) == null) unsure.Add(p);
            v.site.pieces.Remove(piece);
            v.Changed();
            foreach (var p in unsure)
                if (Stands(v, p) != null)
                {
                    v.site.pieces.Add(piece);
                    v.Changed();
                    return $"The {Pieces.Get(p.kind).name.ToLowerInvariant()} needs it";
                }
            var kind = Pieces.Get(piece.kind);
            if (kind.Bagged) bag.Add(piece.kind, 1);
            else foreach (var (item, count) in Cozy.Spent(piece)) bag.Add(item, count);
            foreach (var s in piece.holds) bag.Add(s.id, s.count);
            foreach (string w in piece.worn) if (!string.IsNullOrEmpty(w)) bag.Add(w, 1);
            if (v.site.pieces.Count == 0) town.Abandon(v); else town.Redraw(v);
            Built?.Invoke(piece, v, false);
            return null;
        }

        void Show()
        {
            var t = next.pitch;
            string look = $"{Kind.id} {next.matter} {t.at} {t.of} {t.top:0.0} {t.openLow} {t.openHigh} {t.openLeft} {t.openRight} {t.gableLeft} {t.gableRight}";
            if (look != drawn)
            {
                drawn = look;
                Shown.Strip(ghost);
                var pen = new Pen();
                Pieces.Draw(pen, new Placed { kind = Kind.id, matter = next.matter, text = "", stage = Kind.stages != null ? Kind.stages.Length - 1 : 0, pitch = t }, true);
                if (Kind.id == "door") { pen.At(new Vector3(-0.54f, 0f, 0f), 0f); Pieces.Leaf(pen, Of); }
                Shown.Under(ghost, pen, "Plan", false);
            }
            ghost.gameObject.SetActive(true);
            // A hair larger than the real thing, so it never flickers against what stands there.
            ghost.SetPositionAndRotation(at + new Vector3(0f, 0.012f, 0f), site != null ? site.root.rotation * Quaternion.Euler(0f, next.turn, 0f) : Quaternion.Euler(0f, turn, 0f));
            ghost.localScale = Vector3.one * 1.003f;
            foreach (var r in ghost.GetComponentsInChildren<MeshRenderer>()) { r.sharedMaterial = Why == null ? fits : fails; r.shadowCastingMode = ShadowCastingMode.Off; }
        }
    }
}
