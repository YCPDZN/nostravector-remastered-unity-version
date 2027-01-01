using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The screen of the first two chapters, filled with what is there in space: where somebody is and what time it is there, how high and how
    /// warm, what to do next, their level, the compass and the way back to the ship, the tank of the jetpack, and the map of the world.
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly (string key, string what)[] FlightKeys =
        {
            ("W S", "Speed"), ("A D", "Roll"), ("SHIFT", "Pulse drive"), ("X", "Brake"), ("CLICK", "Fire"), ("RIGHT", "Rocket"), ("T", "Target"),
            ("E", "Walk the decks"), ("Q", "Station"), ("N", "Next track"), ("C", "Bag"), ("M", "Map"), ("ESC", "Menu")
        };
        /// <summary>The same in a ship without a radio.</summary>
        static readonly (string key, string what)[] QuietKeys = System.Array.FindAll(FlightKeys, k => k.key is not ("Q" or "N"));

        /// <summary>On foot and in a rover the row is that of Earth. In the ship it says what the ship does. Null while something else has the keyboard.</summary>
        (string key, string what)[] Shortcuts => doing != Doing.Flies || Mobile.On || leaving || pause.Open || Pocketed || ui.SheetOpen || ui.MapOpen ? null : Fitted == Dial.None ? QuietKeys : FlightKeys;

        float signsAt, airAt;
        int shownXp = -1;

        /// <summary>Every frame.</summary>
        void Whereabouts(float dt)
        {
            bool foot = doing is Doing.Ashore or Doing.Walks && walker != null;
            folk.Guests(ui.Films || ui.SheetOpen || ui.MapOpen || !(foot || doing == Doing.Flies), !foot);
            ui.Shortcuts(Shortcuts, true);
            int now = save.growth.experience;
            if (now != shownXp) { folk.Grown(now, shownXp < 0 ? 0 : now - shownXp); shownXp = now; }
            if (foot)
            {
                folk.Fuel(fuel, airborne && power > 0f);
                var way = decks != null ? Vector2.zero : Flat((cave != null ? cave.dock ? cave.Toward(feet, Moor_) : cave.throne && khaz == null && pont == null && !(cave.camp && !save.station.siegeDecided) ? cave.up : cave.Toward(feet, cave.throne ? Cavern.Centre : cave.up + cave.upWay) : ship.transform.position) - feet);
                bool far = way.magnitude > (cave != null ? 1f : 18f) && !bout.On;
                if (decks != null) folk.Compass(orbit, 0f, null, "");
                else if (cave != null) folk.Compass(orbit, 0f, far && !Fights && (!cave.pinnacle || homeward_ || Tower && save.station.towerFloor > cave.tower) ? Direction(way) : (float?)null, $"{(cave.dock ? save.station.javekHome ? "YOUR SHIP" : "THE OUTPOST" : cave.nest ? cave.throne ? "THE DOOR" : "THE WAY ON" : cave.camp ? "THE GATE" : cave.house ? "THE DOORS" : cave.hold ? "THE GATE" : cave.pinnacle ? Tower && !homeward_ ? cave.tower == 0 ? "THE BASTION" : "THE WAY UP" : "YOUR SHIP" : cave.deep ? "THE STAIRS" : cave.aboard ? "THE LIFT" : "THE WAY UP")}  {cave.Walked(feet, cave.dock ? Moor_ : cave.up + cave.upWay * 2f):0} m");
                else
                folk.Compass(orbit, haunt != null ? haunt.world.NorthIn(feet) : 0f, far ? Direction(way) : (float?)null, way.magnitude < 1000f ? $"YOUR SHIP  {way.magnitude:0} m" : $"YOUR SHIP  {way.magnitude / 1000f:0.0} km");
            }
            if (folk.MapOpen) { charts?.Tick(6); if (charts != null && !folk.MapNear && charts.Whole != null && !globed) Chart(); }
            if ((signsAt -= dt) > 0f && airAt > 0f) return;
            // Twice a second, so that the numbers can be read
            signsAt = airAt = 0.5f;
            folk.Goal(bout.On ? null : Goal ?? (doing == Doing.Ashore && on != null ? $"Board your ship, or explore {on.world.name}" : doing == Doing.Walks ? "Board your ship, or look around the station" : "Land on a world, or dock at a station"));
            string purse = $"{space.credits:N0} credits  \u00b7  {space.cells} warp cells";
            if (doing == Doing.Ashore && on != null && foot) { Stands_(); return; }
            airNow = null;
            folk.Purse(purse);
            if (cave != null)
            {
                folk.Hour(DateTime.UtcNow.TimeOfDay.TotalHours);
                folk.Sign(cave.dock && feet.z > Outpost.To ? "The Chamber" : cave.dock && feet.z > Outpost.From ? "The North Corridor" : cave.look.name, cave.dock ? $"{Outpost.Name}  \u00b7  {Outpost.Place}" : cave.nest ? $"{Outpost.Den}  \u00b7  floor {Outpost.Depth(cave.floor)} of {Outpost.Floors}" : cave.camp ? cave.bastion.place : cave.house ? Commons.Place : cave.hold ? Gaol.Place : Tower ? cave.tower == 0 ? "Carax" : $"{CaraxTower.Name}  \u00b7  floor {cave.tower} of {CaraxTower.Floors}" : cave.pinnacle ? Pinnacle.Place : cave.aboard ? cave.throne ? Cygnus.Name : $"{Cygnus.Name}  \u00b7  deck {Cygnus.Deck(cave.floor)} of {Cygnus.Decks}" : cave.deep ? $"{Crypt.Place}  \u00b7  below {Crypt.Name.ToLowerInvariant()}" : $"{Olympus.Name}  \u00b7  floor {cave.floor} of {Olympus.Floors}");
            }
            else if (decks != null)
            {
                var room = decks[deck].RoomAt(Flat(feet));
                folk.Hour(DateTime.UtcNow.TimeOfDay.TotalHours);
                folk.Sign(room != null && room.name.Length > 0 ? room.name : decks[deck].name, $"{Ship.name}  \u00b7  deck {deck} of {decks.Count}");
            }
            else if (doing == Doing.Walks)
            {
                var s = heavens.station;
                folk.Hour(DateTime.UtcNow.TimeOfDay.TotalHours);
                folk.Sign(s.name, $"{s.Flies}  \u00b7  {s.trade}" + (s.trade.EndsWith("market") ? "" : " station"));
            }
            else
            {
                var d = hangar.Flown;
                folk.Hour($"{d.name.ToUpperInvariant()}   CLASS {d.Grade}");
                folk.Sign(heavens.system.name, $"{heavens.ports[0].station.Flies}  \u00b7  {heavens.system.worlds.Length} worlds");
            }
        }

        /// <summary>The corner, for somebody who stands on a world.</summary>
        void Stands_()
        {
            var b = on;
            var way = haunt != null ? haunt.world.DirectionAt(feet) : math.normalize(here - b.at + (double3)(float3)(Quaternion.Inverse(transform.rotation) * feet));
            var (latitude, longitude) = Terra.Place(way);
            float metres = b.relief.Height((Vector3)(float3)way);
            if (b.relief.wet) metres = Mathf.Max(metres, 0f);
            metres += airborne ? height : 0f;
            var star = Quaternion.Inverse(transform.rotation) * -key.transform.forward;
            float sun = Vector3.Dot((Vector3)(float3)way, star);
            // What the sun says: noon where it stands highest
            folk.Hour((12.0 + (longitude - Terra.Place((double3)(float3)star).longitude) / 15.0 + 48.0) % 24.0);
            string warm = "";
            airNow = null;
            if (b.world.measured)
            {
                float t = b.world.WarmthAt(sun, b.relief.air) + (storm != null && stormOn == b ? storm.Heat(b.world) : 0f);
                // The water holds it in, and a closed room is as warm as anybody likes it
                if (swims) t = Mathf.Clamp(t, -2f, 32f);
                if (indoors) t = 21f;
                airNow = t;
                warm = $"     {StarWorld.Whole(t)} \u00b0C";
            }
            var town = towns.Find(q => q.on == b && math.length(Middle(b, q.plan) - (here + (double3)(float3)(Quaternion.Inverse(transform.rotation) * feet))) < Hamlet.Wide + 8f);
            folk.Sign(town != null ? town.plan.name : b.world.name, $"{WorldPlaces.Degrees(latitude, longitude)}     {StarWorld.Whole(metres)} m{warm}");
            folk.Purse("");
        }

        // ------------------------------------------------------------ the map of the world

        WorldChart charts;
        bool globed;

        /// <summary>M, on a world. Once more is the galaxy.</summary>
        void Unfolds()
        {
            if (haunt == null || on == null) { OpenMap(); return; }
            if (charts == null || charts.world != haunt.world) { charts = new WorldChart(haunt.world, on.world); globed = false; folk.Globe(on.world.name, charts.Blank); }
            Sound(beep, 0.25f);
            folk.Map(true, "");
            Chart();
        }

        void Folds()
        {
            if (!folk.MapOpen) return;
            folk.Map(false, "");
            stowed = Time.frameCount;
            Sound(beep, 0.2f, 0.8f);
        }

        void Chart()
        {
            if (!folk.MapOpen || charts == null || haunt == null) return;
            bool close = folk.MapNear;
            if (!globed && charts.Whole != null) { globed = true; folk.Globe(on.world.name, charts.Whole); }
            var spots = new List<MapSpot>();
            void Add(string name, string style, (double latitude, double longitude) at, string where = null) => spots.Add(new MapSpot { name = name, style = style, latitude = at.latitude, longitude = at.longitude, where = where });
            var w = haunt.world;
            var own = w.PlaceOf(feet);
            Add(hangar.Flown.name, "", w.PlaceOf(ship.transform.position));
            Add(Speech.Name(save.look.callsign) + " (you)", "you", own, $"On {on.world.name}, {WorldPlaces.Degrees(own.latitude, own.longitude)}");
            if (party != null) foreach (var c in party.Imported) if (!c.Follows && c.Shown) Add(c.file.name, "wanderer", w.PlaceOf(c.who.at), char.ToUpperInvariant(c.Doing[0]) + c.Doing.Substring(1));
            foreach (var a in crowd.Around.Concat(band.Around).Concat(hands.Around)) if (!(a.who is Stranger)) Add(Speech.Name(a.who.look.callsign), "resident", w.PlaceOf(a.actor.ground), Ours.Has(a.who.id) ? $"Of {Ours.name}" : lives.Words(a.who, DateTime.UtcNow));
            if (Built_(on) is Outland o)
            {
                foreach (var s in o.works.sites)
                {
                    if (s.owner.Length > 0) continue;
                    if (s.pieces.Exists(p => p.kind == "floor")) Add("Your building", "home", (s.latitude, s.longitude));
                    foreach (var p in s.pieces) if (p.kind == "teleporter") Add(p.text, "pad", (s.latitude, s.longitude));
                }
                foreach (var r in o.works.rovers) Add("Rover", "home", (r.latitude, r.longitude));
            }
            if (colony?.Hearth is Vector3 hearth) Add("Base of " + Ours.name, "home", w.PlaceOf(hearth));
            foreach (var m in lodging.All) if (m.town && m.world == Whereat && Town_(m.who) is Townsperson lodger && lodging.House(m) is SiteView theirs) Add(Speech.Name(lodger.look.callsign), "resident", (theirs.site.latitude, theirs.site.longitude), m.Tenant ? "Your tenant" : "Lives with you");
            if (Lease.Runs && Town_(Lease.who) is Townsperson owner && owner.world == Whereat) Add("Your room", "home", (owner.latitude, owner.longitude), $"At {Speech.Name(owner.look.callsign)}\u2019s in {Where(owner)}");
            // Those they have been to, and those one can see from here
            var known = space.gates.Where(g => !g.hall && g.system == heavens.system.id && g.world == on.world.id).ToList();
            foreach (var g in known) Add(g.name, "city", (g.latitude, g.longitude), "You have been there");
            foreach (var h in Hamlet.Near(heavens.system.id, on.world, on.relief, (Vector3)(float3)w.DirectionAt(feet), 1500f).Take(12))
                if (!known.Exists(g => g.name == h.name)) Add(h.name, "city", Terra.Place((double3)(float3)h.way), $"A town of {h.realm}");
            float reach = charts.Reach;
            string about = $"{on.world.type}  \u00b7  {on.world.weather}  \u00b7  {on.world.Temperature}.   ";
            folk.Map(true, (close ? $"{reach * 2f / 1000f:0.0} km across.   North is up.   " : about) + (Mobile.On ? "Tap the map to close." : "M again for the galaxy, Esc to close."));
            if (close) { charts.Around(feet); folk.Spots(spots, charts.Near, charts.Spot); }
            else folk.Spots(spots, null, (latitude, longitude) => new Vector2((float)(longitude / 360.0 + 0.5), (float)(0.5 - latitude / 180.0)));
        }
    }

    /// <summary>Two pictures of a world for its map: the whole of it, painted beside the game, and the country around the player, a few rows at a time (as Frontier/NearMap.cs does it on Earth).</summary>
    public sealed class WorldChart
    {
        const int Side = 144, Broad = 384, Tall = 192;
        public readonly FarWorld world;
        readonly WorldRelief relief;
        readonly Color low, mid, rock, snow, sea;
        readonly Color32[] pixels = new Color32[Side * Side];
        readonly float[] above = new float[Side];
        readonly System.Threading.Tasks.Task<Color32[]> painting;
        Texture2D whole;
        Vector3 middle;
        float north;
        int row = Side;
        bool drawn;

        /// <summary>Metres from the middle to the edge of the picture of the country.</summary>
        public float Reach { get; }
        public Texture2D Near { get; } = New(Side, Side, "Nearby");
        public Texture2D Blank { get; } = New(2, 1, "Not painted yet");

        static Texture2D New(int wide, int tall, string name)
        {
            var t = new Texture2D(wide, tall, TextureFormat.RGBA32, false) { name = name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var dark = new Color32[wide * tall];
            for (int i = 0; i < dark.Length; i++) dark[i] = new Color32(12, 16, 26, 255);
            t.SetPixels32(dark);
            t.Apply(false);
            return t;
        }

        public WorldChart(FarWorld world, StarWorld w)
        {
            this.world = world;
            relief = world.relief;
            Reach = Mathf.Min(620f, relief.radius * 0.6f);
            mid = Galaxy.Colour(w.mid, w.Colour);
            low = Galaxy.Colour(w.forest.Length > 0 ? w.forest : w.low, mid);
            rock = Galaxy.Colour(w.rock, mid * 0.6f);
            snow = Galaxy.Colour(w.snow, Color.Lerp(mid, Color.white, 0.5f));
            sea = Galaxy.Colour(w.sea, new Color(0.10f, 0.24f, 0.36f));
            world.Moved += move => { middle = move(middle); north = world.NorthIn(middle); };
            painting = System.Threading.Tasks.Task.Run(() =>
            {
                var all = new Color32[Broad * Tall];
                var line = new float[Broad];
                for (int y = 0; y < Tall; y++)
                    for (int x = 0; x < Broad; x++)
                    {
                        var way = (Vector3)(float3)Terra.Direction((0.5 - (y + 0.5) / Tall) * 180.0, ((x + 0.5) / Broad - 0.5) * 360.0);
                        float h = relief.Height(way), slope = y == 0 ? 0f : h - line[x];
                        line[x] = h;
                        all[(Tall - 1 - y) * Broad + x] = Colour(way, h, slope * 40f / Mathf.Max(20f, relief.high), false);
                    }
                return all;
            });
        }

        /// <summary>Null until it is painted.</summary>
        public Texture2D Whole
        {
            get
            {
                if (whole != null || !painting.IsCompleted) return whole;
                whole = New(Broad, Tall, "World");
                whole.SetPixels32(painting.Result);
                whole.Apply(false);
                return whole;
            }
        }

        Color32 Colour(Vector3 way, float h, float slope, bool lines)
        {
            if (relief.wet && h < 0f) return Opaque(Color.Lerp(sea, sea * 0.35f, Mathf.InverseLerp(0f, -30f, h)));
            float up = relief.high > 0f ? h / relief.high : 0f;
            var c = Color.Lerp(mid, low, relief.Moist(way));
            c = Color.Lerp(c, rock, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.30f, 0.70f, up)));
            c = Color.Lerp(c, snow, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.68f, 0.92f, up)));
            // Lit from the north-west, with a line every ten metres of height
            float light = Mathf.Clamp(1f - slope * 0.055f, 0.55f, 1.35f), line = lines && Mathf.Abs(Mathf.Repeat(h / 10f, 1f) - 0.5f) > 0.455f ? 0.84f : 1f;
            return Opaque(c * (light * line));
        }
        static Color32 Opaque(Color c) { c.a = 1f; return c; }

        /// <summary>Starts again around a place, unless the old picture still does.</summary>
        public void Around(Vector3 player)
        {
            if (drawn && Mathf.Abs(player.x - middle.x) + Mathf.Abs(player.z - middle.z) < Reach * 0.11f) return;
            if (!drawn) for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(12, 16, 26, 255);
            drawn = true;
            middle = player;
            north = world.NorthIn(player);
            row = 0;
        }

        /// <summary>A few rows more.</summary>
        public void Tick(int rows)
        {
            if (row >= Side || !drawn) return;
            for (int n = 0; n < rows && row < Side; n++, row++)
                for (int x = 0; x < Side; x++)
                {
                    float e = ((x + 0.5f) / Side * 2f - 1f) * Reach, up = (1f - (row + 0.5f) / Side * 2f) * Reach, a = north * Mathf.Deg2Rad;
                    var p = new Vector3(middle.x + e * Mathf.Cos(a) + up * Mathf.Sin(a), middle.y, middle.z - e * Mathf.Sin(a) + up * Mathf.Cos(a));
                    var way = (Vector3)(float3)world.DirectionAt(p);
                    float h = relief.Height(way, 6f), slope = row == 0 ? 0f : h - above[x];
                    above[x] = h;
                    pixels[(Side - 1 - row) * Side + x] = Colour(way, h, slope, true);
                }
            Near.SetPixels32(pixels);
            Near.Apply(false);
        }

        /// <summary>Where a place lies on the picture of the country, 0 to 1 from the west and from the north. Null when it lies beyond the edge.</summary>
        public Vector2? Spot(double latitude, double longitude)
        {
            if (Planet.Between(Terra.Direction(latitude, longitude), world.DirectionAt(middle)) / Terra.Radius * relief.radius > Reach * 1.5) return null;
            var p = world.At(latitude, longitude, 0f) - middle;
            float a = north * Mathf.Deg2Rad, e = p.x * Mathf.Cos(a) - p.z * Mathf.Sin(a), n = p.x * Mathf.Sin(a) + p.z * Mathf.Cos(a);
            return Mathf.Abs(e) > Reach || Mathf.Abs(n) > Reach ? (Vector2?)null : new Vector2(0.5f + e / Reach * 0.5f, 0.5f - n / Reach * 0.5f);
        }
    }
}
