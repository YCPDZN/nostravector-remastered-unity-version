using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>
    /// Puts pieces up and takes them down. Where the player looks a see-through copy shows what would come; it is cyan when it fits
    /// and red when it does not, and says why. Floors, walls and roofs line up on a grid of three metres, furniture stands anywhere.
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
        readonly Transform ghost;
        readonly Material fits, fails;
        string drawn = "";
        int spin;
        SiteView site;                 // the one it would join; null for a new one
        Placed next;
        Vector3 at;                    // in the scene
        float founding, turn;          // height and turn of a new site
        SiteView aimedSite;
        Placed aimed;

        public Builder(Planet planet, PlanetLife life, Settlement town, OreField ore, Belongings bag)
        {
            this.planet = planet; this.life = life; this.town = town; this.ore = ore; this.bag = bag;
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
            if (!Kind.Building && bag.Count(Kind.id) == 0) Kind = Pieces.All[0];
            spin = 0;
        }

        public void Close()
        {
            On = false;
            ghost.gameObject.SetActive(false);
        }

        /// <summary>The next piece: everything to build with, and whatever furniture is in the bag.</summary>
        public void Turn(int by)
        {
            int i = Array.IndexOf(Pieces.All, Kind);
            for (int n = 0; n < Pieces.All.Length; n++)
            {
                i = (i + by + Pieces.All.Length) % Pieces.All.Length;
                if (!Pieces.All[i].Building && bag.Count(Pieces.All[i].id) == 0) continue;
                Kind = Pieces.All[i];
                return;
            }
        }

        public void TurnMatter(int by) => Of = Items.Walls[(Array.IndexOf(Items.Walls, Of) + by + Items.Walls.Length) % Items.Walls.Length];
        public void Rotate() => spin++;

        public string Title => Kind.Building ? $"{Of.name} {Kind.name.ToLowerInvariant()}" : Kind.name;
        public string Price => Kind.Building ? $"{Kind.cost} {Items.Called(Of.item)}  \u00b7  you have {bag.Count(Of.item)}" : $"{bag.Count(Kind.id)} in your bag";
        public bool Paid => Kind.Building ? bag.Count(Of.item) >= Kind.cost : bag.Count(Kind.id) > 0;
        /// <summary>What X would take down.</summary>
        public Placed Aimed => aimed;

        // ------------------------------------------------------------ every frame

        /// <param name="eye">The camera and where it looks.</param>
        /// <param name="facing">The way the camera looks, in degrees.</param>
        public void Tick(Vector3 eye, Vector3 way, Vector3 player, float facing)
        {
            if (!On) return;
            if (!Kind.Building && bag.Count(Kind.id) == 0) Turn(1);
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
            next = new Placed { kind = Kind.id, matter = Kind.Building ? Of.id : "" };
            var hit = Meet(eye, way, player);
            site = Kind.id == "rover" ? null : town.Joining(hit, Join) ?? town.Joining(player, Join);
            if (Kind.snap == Snap.Free) PlanNear(hit, facing);
            else if (site == null) PlanFirst(hit, facing);
            else PlanGrid(eye, way, player, facing);
            Why ??= Near();
            if (Why == null && !Paid) Why = Kind.Building ? $"Not enough {Items.Called(Of.item)}" : "None left in your bag";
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
        void PlanNear(Vector3 hit, float facing)
        {
            PlanFree(hit, facing);
            Why ??= Near();
            if (Why == null || Kind.id == "rover") return;
            string first = Why;
            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI / 4f + (i < 8 ? 0f : 0.4f), r = i < 8 ? 0.7f : 1.4f;
                Why = null;
                PlanFree(hit + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), facing);
                Why ??= Near();
                if (Why == null) return;
            }
            Why = null;
            PlanFree(hit, facing);
            Why = first;
        }

        void PlanFree(Vector3 hit, float facing)
        {
            float floor = Mathf.Max(planet.Height(hit.x, hit.z), town.Top(hit.x, hit.z, hit.y + 0.6f));
            at = new Vector3(hit.x, floor, hit.z);
            float own = Kind.id == "rover" ? facing : facing + 180f;
            if (site != null)
            {
                var p = site.Local(at);
                next.x = p.x; next.z = p.z; next.y = p.y;
                next.turn = Mathf.Repeat(Mathf.Round((own - site.turn) / 45f) * 45f + spin * 45f, 360f);
                turn = site.turn + next.turn;
            }
            else { turn = own + spin * 45f; founding = floor; }
            if (floor < planet.Sea(at.x, at.z) - 0.2f) { Why = "Not in the sea"; return; }
            var q = Quaternion.Euler(0f, turn, 0f);
            for (int i = 0; i < 9 && Why == null; i++)
            {
                var p = at + q * new Vector3((i % 3 - 1) * Kind.room.x, 0f, (i / 3 - 1) * Kind.room.y);
                float h = Mathf.Max(planet.Height(p.x, p.z), town.Top(p.x, p.z, floor + 0.6f));
                if (Mathf.Abs(h - floor) > (Kind.id == "rover" ? 1.2f : 0.5f)) Why = "It needs level ground";
                foreach (var v in town.Sites) if ((v.at - p).sqrMagnitude < 90f * 90f && (v.Holds(p + new Vector3(0f, 0.35f, 0f), -0.01f) || v.Holds(p + new Vector3(0f, Kind.high * 0.8f, 0f), -0.01f))) Why = "Something is in the way";
            }
            if (Why == null && life.Blocked(at, Mathf.Min(Kind.room.x, Kind.room.y))) Why = "Something is in the way";
        }

        void PlanGrid(Vector3 eye, Vector3 way, Vector3 player, float facing)
        {
            // The storey is the one the player stands on.
            int level = Mathf.Max(0, Mathf.FloorToInt((player.y - site.at.y + 0.6f) / Pieces.Storey));
            bool over = Kind.id == "roof";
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
            }
            at = site.Scene(next);
            turn = site.turn + next.turn;
            Why = Taken(site.site, next) ?? Stands(site, next) ?? Ground(next);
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
                return "There is one already";
            }
            return null;
        }

        /// <summary>Whether something holds this piece up. Null when it does.</summary>
        public static string Stands(SiteView on, Placed piece)
        {
            var kind = Pieces.Get(piece.kind);
            int x = Mathf.RoundToInt(piece.x / Pieces.Cell), z = Mathf.RoundToInt(piece.z / Pieces.Cell), level = Mathf.RoundToInt(piece.y / Pieces.Storey);
            bool Floor(int i, int k) => on.HasFloor(i, k, level);
            bool Beside(int i, int k) => Floor(i + 1, k) || Floor(i - 1, k) || Floor(i, k + 1) || Floor(i, k - 1);
            switch (kind.snap)
            {
                case Snap.Cell when piece.kind == "stairs":
                    return !Floor(x, z) ? "Stairs stand on a floor" : on.HasCover(x, z, level) ? "There is a roof over it" : null;
                case Snap.Cell when level == 0:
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
            if (Kind.Building ? !bag.Take(Of.item, Kind.cost) : !bag.Take(Kind.id, 1)) return false;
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
            on.site.pieces.Add(next);
            town.Redraw(on);
            Built?.Invoke(next, on, true);
            return true;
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
            var (v, piece) = (aimedSite, aimed);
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
            if (kind.Building) bag.Add(Items.Wall(piece.matter).item, kind.cost); else bag.Add(piece.kind, 1);
            foreach (var s in piece.holds) bag.Add(s.id, s.count);
            foreach (string w in piece.worn) if (!string.IsNullOrEmpty(w)) bag.Add(w, 1);
            if (v.site.pieces.Count == 0) town.Abandon(v); else town.Redraw(v);
            aimed = null;
            Built?.Invoke(piece, v, false);
            return null;
        }

        void Show()
        {
            string look = Kind.id + Of.id;
            if (look != drawn)
            {
                drawn = look;
                Shown.Strip(ghost);
                var pen = new Pen();
                Pieces.Draw(pen, new Placed { kind = Kind.id, matter = Of.id, text = "" });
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
