using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What a room of a ship is for. It decides what stands in it and who likes to be there.</summary>
    public enum Quarter
    {
        Hall, Lift, Cockpit, Charts, Comms, War, Cabin, Mess, Medical, Bunks, Lounge, Lab, Armoury, Workshop, Core, Hold, Battery, Light, Garden
    }

    /// <summary>
    /// The inside of a ship, worked out from her design and always the same for the same ship. Every ship has a corridor down her middle with
    /// rooms on both sides, and a lift that stops at the same spot on every deck. Deck 1 is the highest. Whatever is worth walking to has a
    /// number on its deck, and the map shows the same numbers. Nothing here draws anything: DecksView.cs does that.
    /// </summary>
    public class Decks
    {
        /// <summary>A rectangle on the floor. The bow is at +z and starboard at +x.</summary>
        public struct Box
        {
            public float x0, z0, x1, z1;
            public Box(float x0, float z0, float x1, float z1) { this.x0 = Mathf.Min(x0, x1); this.z0 = Mathf.Min(z0, z1); this.x1 = Mathf.Max(x0, x1); this.z1 = Mathf.Max(z0, z1); }
            public static Box At(float x, float z, float wide, float deep) => new Box(x - wide * 0.5f, z - deep * 0.5f, x + wide * 0.5f, z + deep * 0.5f);
            public Vector2 Middle => new Vector2((x0 + x1) * 0.5f, (z0 + z1) * 0.5f);
            public float Wide => x1 - x0;
            public float Deep => z1 - z0;
            public Box Grown(float by) => new Box { x0 = x0 - by, z0 = z0 - by, x1 = x1 + by, z1 = z1 + by };
            public bool Has(Vector2 p) => p.x >= x0 && p.x <= x1 && p.y >= z0 && p.y <= z1;
            public bool Holds => x1 >= x0 && z1 >= z0;
            public Vector2 Nearest(Vector2 p) => new Vector2(Mathf.Clamp(p.x, x0, x1), Mathf.Clamp(p.y, z0, z1));
        }

        /// <summary>Somewhere on a deck that has a number on the map.</summary>
        public class Place
        {
            /// <summary>Counted on its own deck, from the bow to the stern.</summary>
            public int number, deck;
            public Quarter kind;
            public string name = "", about = "";
            /// <summary>Where somebody stands to use it, and which way they look, in degrees.</summary>
            public Vector2 at;
            public float face;
            /// <summary>What E does there: helm, chart, guild, table, mail, rest, eat, mend, craft, arms, core, ramp, lift, log, candle, or nothing.</summary>
            public string use = "";
            /// <summary>Where the others stand when they spend time here, and which way each of them looks.</summary>
            public readonly List<(Vector2 at, float face)> spots = new List<(Vector2, float)>();
        }

        public class Room
        {
            public Quarter kind;
            public Box box;
            public float high;
            public string name = "";
            /// <summary>Which of its walls have a window: 1 port, 2 starboard, 4 ahead, 8 astern, and 16 for one overhead.</summary>
            public int window;
        }

        /// <summary>An opening between two rooms.</summary>
        public class Door
        {
            public Vector2 at;
            public float wide;
            /// <summary>One walks through it along x.</summary>
            public bool across;
            /// <summary>It is an open arch and not a door that slides.</summary>
            public bool open;
            public Room a, b;
        }

        public class Deck
        {
            public int number;
            public string name = "";
            public readonly List<Room> rooms = new List<Room>();
            public readonly List<Door> doors = new List<Door>();
            /// <summary>What nobody walks through.</summary>
            public readonly List<Box> solid = new List<Box>();
            /// <summary>And what nobody looks over.</summary>
            public readonly List<Box> tall = new List<Box>();
            public readonly List<Place> places = new List<Place>();
            public Box bounds;
            public Room RoomAt(Vector2 p) => rooms.Find(r => r.box.Has(p));
            /// <summary>The named place somebody is at, by the room they stand in and what is nearest in it.</summary>
            public Place PlaceAt(Vector2 p)
            {
                var room = RoomAt(p);
                Place best = null;
                float near = float.PositiveInfinity;
                foreach (var q in places)
                {
                    float far = (q.at - p).magnitude + (RoomAt(q.at) == room ? 0f : 9f);
                    if (far < near) { near = far; best = q; }
                }
                return near < 9f ? best : null;
            }

            // How far every spot of this deck is from the one somebody goes to
            internal bool[] free;
            internal int across, along;
            internal readonly Dictionary<int, float[]> ways = new Dictionary<int, float[]>();
        }

        public readonly ShipDesign ship;
        /// <summary>The Jewel of Archamus: white stone, gold and candles.</summary>
        public readonly bool jewel;
        public readonly List<Deck> decks = new List<Deck>();
        /// <summary>The middle of the lift, the same on every deck, and the spot in front of its door.</summary>
        public Vector2 lift, landing;
        /// <summary>1 when the lift is on the starboard side.</summary>
        public int side = 1;
        /// <summary>Half the width of the hull.</summary>
        public readonly float half;
        public const float Corridor = 1.7f, LiftDeep = 3.8f;
        const float Cell = 0.4f;

        public Deck this[int number] => decks[Mathf.Clamp(number, 1, decks.Count) - 1];
        public int Count => decks.Count;
        public IEnumerable<Place> Places => decks.SelectMany(d => d.places);
        public Place Find(string use) => Places.FirstOrDefault(p => p.use == use);

        /// <summary>The Jewel has no number among the ships that can be bought.</summary>
        public const int Jewel = -200000;

        /// <summary>The Jewel as a design. Nothing the Grek have made flies faster, and Archamus gives her away in Chapter IV (SpaceWakes.cs).</summary>
        public static ShipDesign OfArchamus()
        {
            var d = ShipDesign.Of(ShipDesign.Nostra);
            return new ShipDesign { number = Jewel, name = "Jewel of Archamus", kind = "THE SHIP OF ARCHAMUS", make = ShipDesign.Make.Flagship, grade = 3, shape = new Vector3(1.6f, 1.6f, 1.6f), hull = Items.Hex(0xEDE6D8), trim = Items.Hex(0xD9A94A), engine = Items.Hex(0xFFE2A0), speed = 330f, turn = 70f, pulse = d.pulse * 1.5f, range = 30000, perCell = 10000, armour = 230f };
        }

        /// <summary>Thomas Hawthorne's flagship, once she is taken, and the small ship that goes down for her: she is too long for any station.</summary>
        public const int Cygnus = -200001, Lander = -200002;

        /// <summary>All that is left of the Nostra. It has no decks (EscapePod.cs).</summary>
        public const int Pod = -200003;
        public static ShipDesign OfPod() => new ShipDesign
        {
            number = Pod, name = "escape pod", kind = "ESCAPE POD", make = ShipDesign.Make.Courier, grade = 0, inner = false, outer = false, shape = new Vector3(0.44f, 0.68f, 0.44f), hull = EscapePod.White, trim = Items.Hex(0xD3D8DF),
            engine = EscapePod.Flame, speed = 190f, pulse = 8200f * 2.6f, turn = 76f, armour = 60f, range = 2600
        };

        public static ShipDesign OfCygnus() => new ShipDesign
        {
            number = Cygnus, name = "Cygnus Terra Imperius", kind = "FLAGSHIP", make = ShipDesign.Make.Flagship, grade = 3, shape = new Vector3(6f, 6f, 6f), hull = Items.Hex(0x565C66), trim = Items.Hex(0x86101A), engine = new Color(1f, 0.48f, 0.16f),
            speed = 300f, pulse = 14500f * 2.6f, turn = 34f, armour = 320f, range = 9000
        };
        public static ShipDesign OfLander() => new ShipDesign
        {
            number = Lander, name = "Cygnus lander", kind = "LANDER", make = ShipDesign.Make.Courier, grade = 3, outer = false, shape = new Vector3(0.98f, 1.02f, 0.82f), hull = Items.Hex(0x3C414B), trim = Items.Hex(0x86101A), engine = new Color(1f, 0.48f, 0.16f)
        };

        float forward, aft;
        Deck now;
        readonly uint seed;
        readonly float longer;

        float Luck(string key) => Residents.Hash($"{seed}|deck|{key}");

        /// <summary>Something that is no ship but has decks with numbered places all the same, like a station.</summary>
        public static Decks Laid(string name, IEnumerable<Deck> all) { var d = new Decks(name); d.decks.AddRange(all); return d; }
        Decks(string name) { ship = new ShipDesign { name = name }; half = 20f; }

        public Decks(ShipDesign ship)
        {
            this.ship = ship;
            jewel = ship.number == Jewel;
            seed = unchecked((uint)(ship.number * 7919 + 13));
            bool her = ship.number == ShipDesign.Nostra, swan = ship.number == Cygnus;
            var make = ship.make;
            half = jewel || swan ? 9f : her ? 6.6f : make switch { ShipDesign.Make.Courier => 5.6f, ShipDesign.Make.Interceptor => 5.8f, ShipDesign.Make.Freighter => 7.6f, ShipDesign.Make.Flagship => 8.2f, _ => 6.8f };
            if (!her && !jewel && !swan) half *= Mathf.Clamp(0.5f + 0.5f * ship.shape.x, 0.92f, 1.1f);
            longer = her || jewel || swan ? 1f : Mathf.Clamp(0.5f + 0.5f * ship.shape.z, 0.92f, 1.12f);
            // Some of her sisters have everything the other way round
            side = !her && !jewel && !swan && Luck("side") < 0.5f ? -1 : 1;
            lift = new Vector2(side * (Corridor + 1.6f), 0f);
            landing = new Vector2(side * 0.5f, 0f);

            if (jewel) Archamus();
            else if (swan) TheCygnus();
            else if (her) TheNostra();
            else switch (make)
            {
                case ShipDesign.Make.Courier: Courier(); break;
                case ShipDesign.Make.Interceptor: Interceptor(); break;
                case ShipDesign.Make.Freighter: Freighter(); break;
                case ShipDesign.Make.Pathfinder: Pathfinder(); break;
                default: Flagship(); break;
            }
            foreach (var d in decks) Finish(d);
        }

        // ------------------------------------------------------------ the ships

        void TheNostra()
        {
            Begin("Bridge", Quarter.War);
            Ahead(Quarter.Charts, 8.4f); Ahead(Quarter.Cockpit, 7.4f, 0.72f);
            Behind(Quarter.Cabin, 7.6f, 0.86f);
            Begin("Crew deck", Quarter.Medical);
            Ahead(Quarter.Mess, 9.2f); Ahead(Quarter.Lounge, 6.4f, 0.80f);
            Behind(Quarter.Bunks, Quarter.Lab, 6.4f);
            Begin("Engines and cargo", Quarter.Workshop);
            Ahead(Quarter.Armoury, Quarter.Battery, 5.4f);
            Ahead(Quarter.Hold, 11.5f);
            Behind(Quarter.Core, 10.5f, 0.9f, 5.8f);
        }

        void Courier()
        {
            Begin("Bridge", Quarter.Comms);
            Ahead(Quarter.Charts, 6.4f); Ahead(Quarter.Cockpit, 6.2f, 0.74f);
            Behind(Quarter.Cabin, 6.2f, 0.88f);
            Begin("Crew and cargo", Luck("side room") < 0.5f ? Quarter.Medical : Quarter.Workshop);
            Ahead(Quarter.Bunks, Quarter.Mess, 6.6f); Ahead(Quarter.Hold, 8.4f, 0.92f);
            Behind(Quarter.Core, 8f, 0.86f, 4.8f);
        }

        void Interceptor()
        {
            Begin("Bridge", Quarter.War);
            Ahead(Quarter.Battery, Quarter.Armoury, 5.6f); Ahead(Quarter.Charts, 5.6f, 0.9f); Ahead(Quarter.Cockpit, 6.4f, 0.64f);
            Behind(Quarter.Cabin, 6f, 0.84f);
            Begin("Lower deck", Quarter.Medical);
            Ahead(Quarter.Bunks, Quarter.Mess, 6.4f); Ahead(Quarter.Hold, 7.6f, 0.9f);
            Behind(Quarter.Core, 9.4f, 0.9f, 4.8f);
        }

        void Freighter()
        {
            Begin("Bridge", Quarter.Comms);
            Ahead(Quarter.Charts, 7f, 0.9f); Ahead(Quarter.Cockpit, 6.4f, 0.7f);
            Behind(Quarter.Cabin, 7.4f, 0.82f);
            Begin("Crew deck", Quarter.Medical);
            Ahead(Quarter.Mess, 8.6f); Ahead(Quarter.Lounge, 6.2f, 0.84f);
            Behind(Quarter.Bunks, Luck("aft room") < 0.5f ? Quarter.Lab : Quarter.Bunks, 6.4f);
            Begin("Main hold", Quarter.Workshop);
            Ahead(Quarter.Hold, 17f, 1f, 6.2f);
            Behind(Quarter.Core, 9.6f, 0.94f, 5.8f);
        }

        void Pathfinder()
        {
            Begin("Bridge", Quarter.Lab);
            Ahead(Quarter.Charts, 8f); Ahead(Quarter.Cockpit, 7f, 0.74f);
            Behind(Quarter.Cabin, 7f, 0.86f);
            Begin("Crew deck", Quarter.Medical);
            Ahead(Quarter.Mess, 8.4f); Ahead(Quarter.Garden, 8f, 0.9f, 4.6f);
            Behind(Quarter.Lounge, Quarter.Bunks, 6.6f);
            Begin("Engines and cargo", Quarter.Workshop);
            Ahead(Quarter.Armoury, Quarter.Comms, 5f); Ahead(Quarter.Hold, 9.6f);
            Behind(Quarter.Core, 9.6f, 0.9f, 5.8f);
        }

        void Flagship()
        {
            Begin("Captain\u2019s deck", Quarter.Comms);
            Ahead(Quarter.Cabin, 9f, 0.84f);
            Behind(Quarter.Lounge, 6.4f, 0.80f);
            Begin("Command deck", Quarter.War);
            Ahead(Quarter.Lab, Quarter.Comms, 6f); Ahead(Quarter.Charts, 9.4f); Ahead(Quarter.Cockpit, 7.6f, 0.70f);
            Behind(Quarter.Battery, Quarter.Armoury, 6f);
            Begin("Crew deck", Quarter.Medical);
            Ahead(Quarter.Mess, 9.6f); Ahead(Quarter.Garden, 8.4f, 0.88f, 4.6f);
            Behind(Quarter.Bunks, Quarter.Bunks, 7f);
            Begin("Engines and cargo", Quarter.Workshop);
            Ahead(Quarter.Hold, 15f, 1f, 6.2f);
            Behind(Quarter.Core, 12f, 0.92f, 6.4f);
        }

        /// <summary>The part of the Cygnus that her captain lives in. The five decks where her soldiers were are below it, and the lift goes there.</summary>
        void TheCygnus()
        {
            Begin("Command deck", Quarter.War);
            Ahead(Quarter.Charts, 10f, 1f, 4.6f); Ahead(Quarter.Cockpit, 9f, 0.74f, 5f);
            Behind(Quarter.Cabin, 9f, 0.86f, 4.2f);
            Begin("Officers\u2019 deck", Quarter.Comms);
            Ahead(Quarter.Lounge, 8.4f, 0.90f, 4.2f); Ahead(Quarter.Garden, 9f, 0.86f, 4.8f);
            Behind(Quarter.Lab, Quarter.Bunks, 7.4f);
            Begin("Crew deck", Quarter.Medical);
            Ahead(Quarter.Mess, 11f, 1f, 4.2f);
            Behind(Quarter.Bunks, Quarter.Bunks, 7.4f); Behind(Quarter.Bunks, Quarter.Bunks, 7.4f);
            Begin("Guns and reactor", Quarter.Workshop);
            Ahead(Quarter.Battery, Quarter.Armoury, 6.4f);
            Behind(Quarter.Core, 14f, 0.92f, 6.4f);
            Begin("Hangar bay", Quarter.Armoury);
            Ahead(Quarter.Hold, 19f, 1f, 6.6f);
            Behind(Quarter.Battery, Quarter.Workshop, 6.4f);
        }

        void Archamus()
        {
            Begin("Bridge of Archamus", Quarter.War);
            Ahead(Quarter.Charts, 10f, 1f, 4.6f); Ahead(Quarter.Cockpit, 9f, 0.74f, 5f);
            Behind(Quarter.Cabin, 9f, 0.86f, 4.2f);
            Begin("Garden", Quarter.Comms);
            Ahead(Quarter.Garden, 19f, 1f, 7.4f);
            Behind(Quarter.Lounge, 7.4f, 0.86f, 4.2f);
            Begin("Crew deck", Quarter.Medical);
            Ahead(Quarter.Mess, 11f, 1f, 4.2f); Ahead(Quarter.Lounge, 7f, 0.84f, 4.2f);
            Behind(Quarter.Bunks, Quarter.Bunks, 7.4f); Behind(Quarter.Lab, Quarter.Bunks, 7.4f);
            Begin("The Light Core", Quarter.Workshop);
            Ahead(Quarter.Light, 16f, 1f, 8f);
            Behind(Quarter.Core, 10f, 0.9f, 6f);
            Begin("Hangar bay", Quarter.Armoury);
            Ahead(Quarter.Hold, 19f, 1f, 6.6f);
            Behind(Quarter.Battery, Quarter.Workshop, 6.4f);
        }

        // ------------------------------------------------------------ putting a deck together

        const float Usual = 3.5f, HighRooms = 4.2f;

        /// <summary>A new deck under the one before: the lift, the corridor in front of it, and a room across from it.</summary>
        void Begin(string name, Quarter across)
        {
            now = new Deck { number = decks.Count + 1, name = name };
            decks.Add(now);
            forward = LiftDeep * 0.5f; aft = -LiftDeep * 0.5f;
            var hall = Add(Quarter.Hall, new Box(-Corridor, aft, Corridor, forward), Usual);
            var car = Add(Quarter.Lift, new Box(side * Corridor, -1.6f, side * (Corridor + 3.2f), 1.6f), 3.2f);
            Open(hall, car, new Vector2(side * Corridor, 0f), 2f, true, false);
            // Behind the lift is nothing but machinery, and nobody gets there
            var room = Add(across, new Box(-side * Corridor, aft, -side * half, forward), Usual, Windowed(across, -side));
            Open(hall, room, new Vector2(-side * Corridor, 0f), 1.8f, true, across is Quarter.Comms or Quarter.War);
        }

        Room Add(Quarter kind, Box box, float high, int window = 0)
        {
            var r = new Room { kind = kind, box = box, high = high, window = window, name = Called(kind) };
            now.rooms.Add(r);
            return r;
        }

        /// <summary>Nobody needs a window behind a shelf.</summary>
        static int Windowed(Quarter kind, int side) => kind is Quarter.Lounge or Quarter.Medical or Quarter.War ? side > 0 ? 2 : 1 : 0;

        void Open(Room a, Room b, Vector2 at, float wide, bool across, bool open) => now.doors.Add(new Door { a = a, b = b, at = at, wide = wide, across = across, open = open });

        Room Edge(bool bow) => now.rooms.Where(r => r.box.Has(new Vector2(0f, bow ? forward - 0.01f : aft + 0.01f))).First();

        /// <summary>One room over the whole width, in front of everything so far.</summary>
        void Ahead(Quarter kind, float deep, float wide = 1f, float high = 0f) => Row(kind, null, deep, wide, high, true);
        void Ahead(Quarter port, Quarter starboard, float deep) => Row(port, starboard, deep, 1f, 0f, true);
        void Behind(Quarter kind, float deep, float wide = 1f, float high = 0f) => Row(kind, null, deep, wide, high, false);
        void Behind(Quarter port, Quarter starboard, float deep) => Row(port, starboard, deep, 1f, 0f, false);

        void Row(Quarter port, Quarter? starboard, float deep, float wide, float high, bool bow)
        {
            deep *= longer;
            if (high <= 0f) high = port is Quarter.Hold or Quarter.Charts ? HighRooms : Usual;
            var from = Edge(bow);
            float z0 = bow ? forward : aft - deep, z1 = bow ? forward + deep : aft, w = half * wide;
            var through = new Vector2(0f, bow ? z0 : z1);
            if (starboard is Quarter other)
            {
                if (side < 0) (port, other) = (other, port);
                var hall = Add(Quarter.Hall, new Box(-Corridor, z0, Corridor, z1), Usual);
                Open(from, hall, through, Corridor * 2f - 0.5f, false, true);
                var a = Add(port, new Box(-w, z0, -Corridor, z1), Usual, Windowed(port, -1));
                var b = Add(other, new Box(Corridor, z0, w, z1), Usual, Windowed(other, 1));
                float z = (z0 + z1) * 0.5f;
                Open(hall, a, new Vector2(-Corridor, z), 1.8f, true, false);
                Open(hall, b, new Vector2(Corridor, z), 1.8f, true, false);
            }
            else
            {
                var room = Add(port, new Box(-w, z0, w, z1), high, port switch
                {
                    Quarter.Cockpit => 7, Quarter.Lounge or Quarter.Garden => bow ? 7 : 11, Quarter.Cabin => 16, Quarter.Charts => 3, Quarter.Mess => side > 0 ? 2 : 1, _ => 0
                });
                Open(from, room, through, port is Quarter.Cabin or Quarter.Core or Quarter.Hold ? 2.2f : 2.6f, false, !(port is Quarter.Cabin or Quarter.Core or Quarter.Hold));
            }
            if (bow) forward += deep; else aft -= deep;
        }

        public static string Called(Quarter kind) => kind switch
        {
            Quarter.Cockpit => "Cockpit", Quarter.Charts => "Galaxy map", Quarter.Comms => "Comms", Quarter.War => "War room", Quarter.Cabin => "Captain\u2019s cabin", Quarter.Mess => "Mess", Quarter.Medical => "Medical bay",
            Quarter.Bunks => "Crew quarters", Quarter.Lounge => "Observation lounge", Quarter.Lab => "Laboratory", Quarter.Armoury => "Armoury", Quarter.Workshop => "Workshop", Quarter.Core => "Engine room",
            Quarter.Hold => "Cargo hold", Quarter.Battery => "Main battery", Quarter.Light => "Light Core", Quarter.Garden => "Garden", Quarter.Lift => "Lift", _ => "Corridor"
        };

        // ------------------------------------------------------------ what stands in the rooms

        void Finish(Deck d)
        {
            foreach (var r in d.rooms) Furnish(d, r);
            // From the bow to the stern, port before starboard, and the lift where it is
            d.places.Sort((a, b) => Mathf.Abs(a.at.y - b.at.y) > 1.5f ? b.at.y.CompareTo(a.at.y) : a.at.x.CompareTo(b.at.x));
            for (int i = 0; i < d.places.Count; i++) { d.places[i].number = i + 1; d.places[i].deck = d.number; }
            d.bounds = new Box(d.rooms.Min(r => r.box.x0), d.rooms.Min(r => r.box.z0), d.rooms.Max(r => r.box.x1), d.rooms.Max(r => r.box.z1));
            d.across = Mathf.CeilToInt(d.bounds.Wide / Cell) + 1;
            d.along = Mathf.CeilToInt(d.bounds.Deep / Cell) + 1;
            d.free = new bool[d.across * d.along];
            for (int i = 0; i < d.free.Length; i++) { var p = Spot(d, i); d.free[i] = (Kept(d, p, 0.36f) - p).sqrMagnitude < 1e-5f; }
            // Nobody waits inside a wall or a table
            foreach (var q in d.places)
            {
                q.at = Kept(d, q.at, 0.4f);
                for (int i = 0; i < q.spots.Count; i++) q.spots[i] = (Kept(d, q.spots[i].at, 0.4f), q.spots[i].face);
                // Nor behind a table that stands too close to the wall
                q.spots.RemoveAll(o => Near(d, o.at) is var there && (there < 0 || Near(d, landing) is var here && (here < 0 || float.IsInfinity(Field(d, here)[there]))));
            }
        }

        void Furnish(Deck d, Room r)
        {
            var b = r.box;
            var m = b.Middle;
            // Side rooms are said from their door: "in" leads away from the corridor
            int s = m.x > 0.1f ? 1 : m.x < -0.1f ? -1 : 0;
            float w = b.Wide, l = b.Deep;
            void Solid(float x, float z, float wide, float deep) => d.solid.Add(Box.At(x, z, wide, deep));
            // As high as somebody, so that no camera looks through it
            void Tall(float x, float z, float wide, float deep) { Solid(x, z, wide, deep); d.tall.Add(Box.At(x, z, wide, deep)); }
            Place Put(string name, string use, float x, float z, float face, string about)
            {
                var p = new Place { kind = r.kind, name = name, use = use, at = new Vector2(x, z), face = face, about = about };
                d.places.Add(p);
                return p;
            }
            float inwards = s * 90f, outer = s > 0 ? b.x1 : b.x0;
            switch (r.kind)
            {
                case Quarter.Lift:
                {
                    // One waits in the corridor for it
                    var p = Put("Lift", "lift", landing.x, landing.y, side * 90f, "To every deck.");
                    p.kind = Quarter.Lift;
                    break;
                }
                case Quarter.Cockpit:
                {
                    float z = b.z1;
                    Solid(0f, z - 0.9f, w - 0.4f, 1.8f);                       // the console under the great window
                    Solid(0f, z - 2.6f, 1.0f, 1.0f);                           // the pilot's seat
                    foreach (int k in new[] { -1, 1 }) Solid(k * (w * 0.5f - 0.55f), z - 3.9f, 1.1f, 2.2f);
                    var p = Put("Cockpit", "helm", -1.1f, z - 2.7f, 20f, "The pilot\u2019s seat. She takes off from here.");
                    p.spots.Add((new Vector2(1.2f, z - 2.7f), 0f)); p.spots.Add((new Vector2(-w * 0.5f + 1.6f, z - 3.9f), 270f)); p.spots.Add((new Vector2(w * 0.5f - 1.6f, z - 3.9f), 90f)); p.spots.Add((new Vector2(0.9f, b.z0 + 1.5f), 0f));
                    break;
                }
                case Quarter.Charts:
                {
                    Solid(m.x, m.y, 2.9f, 2.9f);
                    foreach (int k in new[] { -1, 1 }) Solid(k * (w * 0.5f - 0.6f), m.y, 1.2f, Mathf.Min(l - 2.4f, 5.6f));
                    var p = Put("Galaxy map", "chart", m.x, m.y - 2.1f, 0f, "Every star within reach hangs over this table.");
                    p.spots.Add((new Vector2(m.x + 2.2f, m.y + 0.5f), 270f)); p.spots.Add((new Vector2(m.x - 2.2f, m.y - 0.4f), 90f)); p.spots.Add((new Vector2(m.x + 0.5f, m.y + 2.1f), 180f));
                    if (w > 9f) { p.spots.Add((new Vector2(w * 0.5f - 1.7f, m.y + 1.2f), 90f)); p.spots.Add((new Vector2(-w * 0.5f + 1.7f, m.y - 1.2f), 270f)); }
                    break;
                }
                case Quarter.Comms:
                {
                    Solid(outer - s * 0.6f, m.y, 1.2f, l - 0.8f);
                    var p = Put("Comms", "guild", outer - s * 1.7f, m.y, inwards, "Call your guild from here, wherever it is.");
                    p.spots.Add((new Vector2(outer - s * 1.75f, m.y + 1.1f), inwards)); p.spots.Add((new Vector2(outer - s * 1.75f, m.y - 1.1f), inwards));
                    break;
                }
                case Quarter.War:
                {
                    Solid(m.x, m.y, 1.7f, 2.0f);
                    var p = Put("War room", "table", m.x - s * 1.4f, m.y, inwards, "Your companions, and what you want them to do.");
                    p.spots.Add((new Vector2(m.x + s * 1.4f, m.y + 0.5f), -inwards)); p.spots.Add((new Vector2(m.x + s * 0.2f, m.y + 1.5f), 180f)); p.spots.Add((new Vector2(m.x + s * 0.2f, m.y - 1.5f), 0f));
                    break;
                }
                case Quarter.Cabin:
                {
                    bool bow = m.y > 0f;
                    float far = bow ? b.z1 : b.z0, back = bow ? -1f : 1f;      // from the far wall to the door
                    Solid(-w * 0.5f + 1.5f, far + back * 1.5f, 2.4f, 2.7f);     // the bed
                    Tall(w * 0.5f - 0.5f, m.y, 1.0f, Mathf.Min(4.2f, l - 1.6f)); // the aquarium
                    Solid(w * 0.5f - 1.9f, far + back * 0.7f, 2.2f, 1.1f);      // the desk
                    var p = Put("Captain\u2019s bed", "rest", -w * 0.5f + 3.2f, far + back * 1.5f, 270f, "Yours. Nobody else has the code of this door.");
                    p.name = "Captain\u2019s cabin";
                    var q = Put("Captain\u2019s desk", "log", w * 0.5f - 1.9f, far + back * 1.75f, bow ? 0f : 180f, "The log of the ship, and models of all you own.");
                    q.spots.Add((new Vector2(w * 0.5f - 1.6f, m.y - back * 0.4f), 90f));
                    break;
                }
                case Quarter.Mess:
                {
                    if (s != 0)
                    {
                        Tall(outer - s * 0.5f, m.y, 1.0f, l - 0.6f);
                        Solid(m.x - s * 0.1f, m.y + 1.6f, 1.1f, 1.5f);
                        var g = Put("Mess", "eat", outer - s * 1.45f, m.y - 0.7f, inwards, "Something hot, most of the day.");
                        g.spots.Add((new Vector2(m.x - s * 1.0f, m.y + 1.5f), inwards)); g.spots.Add((new Vector2(outer - s * 1.5f, m.y - 2f), inwards));
                        break;
                    }
                    // The kitchen along one side, two long tables on the other
                    Solid(-side * (w * 0.5f - 0.6f), m.y, 1.2f, l - 1.4f);
                    float x = side * (w * 0.5f - 2.5f);
                    Solid(x, m.y + 2.1f, 2.6f, 1.2f); Solid(x, m.y - 2.1f, 2.6f, 1.2f);
                    var k = Put("Galley", "eat", -side * (w * 0.5f - 1.65f), m.y, -side * 90f, "Something hot, most of the day.");
                    k.spots.Add((new Vector2(-side * (w * 0.5f - 1.7f), m.y + 1.8f), -side * 90f)); k.spots.Add((new Vector2(-side * (w * 0.5f - 1.7f), m.y - 1.8f), -side * 90f));
                    var t = Put("Mess", "", x, m.y, 0f, "Two long tables. Everybody has a seat they call theirs.");
                    t.spots.Add((new Vector2(x - 0.7f, m.y + 1.1f), 0f)); t.spots.Add((new Vector2(x + 0.7f, m.y + 3.1f), 180f)); t.spots.Add((new Vector2(x + 0.6f, m.y - 1.1f), 180f)); t.spots.Add((new Vector2(x - 0.6f, m.y - 3.1f), 0f));
                    break;
                }
                case Quarter.Medical:
                {
                    Solid(outer - s * 1.15f, m.y + 1.0f, 2.1f, 0.95f);
                    Tall(outer - s * 0.45f, m.y - 1.2f, 0.9f, 1.2f);
                    var p = Put("Medical bay", "mend", m.x + s * 0.1f, m.y + 0.05f, 0f, "One bed, one scanner, and a cupboard nobody may open.");
                    p.spots.Add((new Vector2(outer - s * 1.4f, m.y - 1.0f), inwards)); p.spots.Add((new Vector2(b.Middle.x - s * 0.7f, m.y + 1.3f), 90f * s));
                    break;
                }
                case Quarter.Bunks:
                {
                    Tall(outer - s * 0.6f, m.y, 1.2f, l - 0.6f);
                    Tall(m.x - s * 0.2f, b.z1 - 0.35f, w - 2.6f, 0.7f);
                    var p = Put("Crew quarters", "rest", outer - s * 1.7f, m.y, inwards, "Bunks for whoever stays aboard.");
                    p.spots.Add((new Vector2(outer - s * 1.75f, m.y + 1.7f), inwards)); p.spots.Add((new Vector2(outer - s * 1.75f, m.y - 1.7f), -inwards)); p.spots.Add((new Vector2(m.x - s * 0.8f, m.y - 1.6f), 0f)); p.spots.Add((new Vector2(m.x - s * 0.5f, b.z1 - 1.25f), 0f));
                    break;
                }
                case Quarter.Lounge:
                {
                    if (s != 0)
                    {
                        Solid(m.x - s * 0.2f, b.z0 + 0.6f, Mathf.Min(3f, w - 1.4f), 1.1f);
                        var a = Put("Observation lounge", "gaze", outer - s * 0.9f, m.y + 0.4f, inwards, "The widest window aboard.");
                        a.spots.Add((new Vector2(outer - s * 0.9f, m.y + 1.6f), inwards)); a.spots.Add((new Vector2(m.x, b.z0 + 1.6f), 0f)); a.spots.Add((new Vector2(outer - s * 0.9f, m.y - 0.8f), inwards));
                        break;
                    }
                    bool bow = m.y > 0f;
                    float glass = bow ? b.z1 : b.z0, back = bow ? -1f : 1f, look = bow ? 0f : 180f;
                    foreach (int k in new[] { -1, 1 }) Solid(k * Mathf.Min(2.6f, w * 0.5f - 1.7f), m.y - back * 0.2f, 2.6f, 1.1f);
                    var p = Put("Observation lounge", "gaze", 0f, glass + back * 1.1f, look, "The widest window aboard.");
                    p.spots.Add((new Vector2(-1.5f, glass + back * 1.1f), look)); p.spots.Add((new Vector2(1.6f, glass + back * 1.2f), look)); p.spots.Add((new Vector2(-2.9f, glass + back * 1.3f), look)); p.spots.Add((new Vector2(0.1f, m.y + back * 1.6f), look));
                    break;
                }
                case Quarter.Lab:
                {
                    Tall(outer - s * 0.55f, m.y, 1.1f, l - 0.6f);
                    if (l > 5f) Solid(m.x - s * 0.1f, m.y - 1.9f, 1.4f, 1.2f);
                    var p = Put("Laboratory", "study", outer - s * 1.6f, m.y + 0.3f, inwards, "What the worlds out there have left on your boots.");
                    p.spots.Add((new Vector2(outer - s * 1.65f, m.y + 1.4f), inwards)); p.spots.Add((new Vector2(m.x - s * 0.3f, m.y - 0.8f), 180f));
                    break;
                }
                case Quarter.Armoury:
                {
                    Tall(outer - s * 0.5f, m.y, 1.0f, l - 0.6f);
                    var p = Put("Armoury", "arms", outer - s * 1.55f, m.y, inwards, "Whatever you carry, and whatever your companions carry.");
                    p.spots.Add((new Vector2(outer - s * 1.6f, m.y + 1.4f), inwards)); p.spots.Add((new Vector2(outer - s * 1.6f, m.y - 1.4f), inwards)); p.spots.Add((new Vector2(m.x - s * 0.7f, m.y + 1.2f), 180f));
                    break;
                }
                case Quarter.Workshop:
                {
                    Tall(outer - s * 0.6f, m.y, 1.2f, l - 0.7f);
                    var p = Put("Workshop", "craft", outer - s * 1.7f, m.y, inwards, "A crafting table and a furnace. Everything can be made here.");
                    p.spots.Add((new Vector2(outer - s * 1.75f, m.y + 1.2f), inwards)); p.spots.Add((new Vector2(outer - s * 1.75f, m.y - 1.2f), inwards));
                    break;
                }
                case Quarter.Battery:
                {
                    Tall(outer - s * 0.9f, m.y, 1.8f, l - 1.2f);
                    var p = Put("Main battery", "guns", outer - s * 2.3f, m.y, inwards, "What stands between you and every pirate in the galaxy.");
                    p.spots.Add((new Vector2(outer - s * 2.35f, m.y + 1.4f), inwards)); p.spots.Add((new Vector2(outer - s * 2.35f, m.y - 1.4f), inwards));
                    break;
                }
                case Quarter.Core:
                {
                    // It lies along the ship behind a rail, with a console on both sides
                    float z = b.z0 + l * 0.42f;
                    Solid(0f, z, 3.6f, l * 0.84f - 1.0f); d.tall.Add(Box.At(0f, z, 2.7f, l * 0.84f - 1.0f));
                    foreach (int k in new[] { -1, 1 }) Solid(k * (w * 0.5f - 0.45f), m.y, 0.9f, l - 2f);
                    var p = Put("Engine room", "core", 0f, b.z1 - 1.15f, 180f, "The core. It hums a little higher when she is pleased.");
                    p.spots.Add((new Vector2(-w * 0.5f + 1.5f, m.y + 0.8f), 270f)); p.spots.Add((new Vector2(w * 0.5f - 1.5f, m.y - 0.6f), 90f)); p.spots.Add((new Vector2(1.4f, b.z1 - 1.1f), 180f)); p.spots.Add((new Vector2(-w * 0.5f + 1.5f, m.y - 1.8f), 90f));
                    break;
                }
                case Quarter.Hold:
                {
                    // Crates along the walls, a skiff or a rover to one side, the ramp at the bow end
                    float x = w * 0.5f - 1.1f;
                    for (float z = b.z0 + 2.1f; z < b.z1 - 3.2f; z += 2.6f) Tall(-side * x, z, 2.0f, 2.0f);
                    float mid = Mathf.Lerp(b.z0, b.z1, l > 13f ? 0.42f : 0.46f);
                    Solid(side * (w * 0.5f - 1.7f), mid, 2.4f, Mathf.Min(4.6f, l - 5f));
                    var c = Put("Cargo hold", "cargo", -side * (x - 1.75f), Mathf.Min(b.z0 + 4.4f, m.y), -side * 90f, "What you carry, and room for a good deal more.");
                    c.spots.Add((new Vector2(-side * (x - 1.8f), Mathf.Min(b.z0 + 2.4f, m.y - 1.4f)), -side * 90f)); c.spots.Add((new Vector2(side * 0.4f, mid), side * 90f)); c.spots.Add((new Vector2(side * 0.5f, mid + 1.6f), side * 90f));
                    var p = Put("Ramp", "ramp", 0f, b.z1 - 2.0f, 0f, "Down to whatever she stands on.");
                    p.spots.Add((new Vector2(-1.5f, b.z1 - 2.2f), 0f)); p.spots.Add((new Vector2(1.6f, b.z1 - 2.5f), 330f));
                    break;
                }
                case Quarter.Light:
                {
                    Solid(m.x, m.y, 5.0f, 5.0f); d.tall.Add(Box.At(m.x, m.y, 2.2f, 2.2f));
                    foreach (int k in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) Tall(k * (w * 0.5f - 1.3f), m.y + j * (l * 0.5f - 1.6f), 1.2f, 1.2f);
                    var p = Put("Light Core", "core", 0f, m.y - 3.4f, 0f, "A column of living light in three turning rings of gold.");
                    p.spots.Add((new Vector2(-3.6f, m.y), 90f)); p.spots.Add((new Vector2(3.6f, m.y + 0.6f), 270f)); p.spots.Add((new Vector2(0.8f, m.y + 3.5f), 180f)); p.spots.Add((new Vector2(-2.6f, m.y + 2.9f), 140f));
                    break;
                }
                case Quarter.Garden:
                {
                    float pool = Mathf.Min(l, w) * (jewel ? 0.5f : 0.42f);
                    Solid(m.x, m.y, pool, pool);
                    foreach (int k in new[] { -1, 1 }) Solid(k * (w * 0.5f - 0.5f), m.y, 1.0f, l * 0.6f);
                    var p = Put(jewel ? "The white tree" : "Garden", jewel ? "candle" : "gaze", 0f, m.y - pool * 0.5f - 0.8f, 0f, jewel ? "It grows on an island in a glowing pool. Light a candle to Archamus." : "The only place aboard that smells of rain.");
                    p.spots.Add((new Vector2(-pool * 0.5f - 0.7f, m.y), 90f)); p.spots.Add((new Vector2(pool * 0.5f + 0.7f, m.y + 0.8f), 270f)); p.spots.Add((new Vector2(0.6f, m.y + pool * 0.5f + 0.7f), 180f)); p.spots.Add((new Vector2(1.6f, m.y - pool * 0.5f - 0.7f), 0f));
                    break;
                }
            }
        }

        // ------------------------------------------------------------ walls

        /// <summary>The nearest spot of a deck where somebody so wide can stand: in a room or a door, and beside whatever stands there.</summary>
        public static Vector2 Kept(Deck d, Vector2 p, float room)
        {
            for (int go = 0; go < 3; go++)
            {
                var before = p;
                foreach (var s in d.solid)
                {
                    var b = s.Grown(room);
                    if (p.x <= b.x0 || p.x >= b.x1 || p.y <= b.z0 || p.y >= b.z1) continue;
                    // Out over the nearest side that does not lead into a wall
                    float best = float.PositiveInfinity;
                    var to = p;
                    foreach (var q in new[] { new Vector2(b.x0, p.y), new Vector2(b.x1, p.y), new Vector2(p.x, b.z0), new Vector2(p.x, b.z1) })
                    {
                        float far = (q - p).sqrMagnitude + (Floored(d, q, room - 0.02f) ? 0f : 400f);
                        if (far < best) { best = far; to = q; }
                    }
                    p = to;
                }
                p = OnFloor(d, p, room);
                if ((p - before).sqrMagnitude < 1e-6f) break;
            }
            return p;
        }

        static Box Way(Door d, float room) => d.across
            ? new Box { x0 = d.at.x - room - 0.2f, x1 = d.at.x + room + 0.2f, z0 = d.at.y - d.wide * 0.5f + room, z1 = d.at.y + d.wide * 0.5f - room }
            : new Box { x0 = d.at.x - d.wide * 0.5f + room, x1 = d.at.x + d.wide * 0.5f - room, z0 = d.at.y - room - 0.2f, z1 = d.at.y + room + 0.2f };

        static bool Floored(Deck d, Vector2 p, float room)
        {
            foreach (var r in d.rooms) if (r.box.Grown(-room).Has(p)) return true;
            foreach (var w in d.doors) if (Way(w, room).Has(p)) return true;
            return false;
        }

        static Vector2 OnFloor(Deck d, Vector2 p, float room)
        {
            if (Floored(d, p, room)) return p;
            float best = float.PositiveInfinity;
            var to = p;
            void Try(Box b)
            {
                if (!b.Holds) return;
                var q = b.Nearest(p);
                float far = (q - p).sqrMagnitude;
                if (far < best) { best = far; to = q; }
            }
            foreach (var r in d.rooms) Try(r.box.Grown(-room));
            foreach (var w in d.doors) Try(Way(w, room));
            return to;
        }

        public Vector3 Inside(int deck, Vector3 p, float room)
        {
            var q = Kept(this[deck], new Vector2(p.x, p.z), room);
            return new Vector3(q.x, 0f, q.y);
        }

        /// <summary>How high the ceiling is over a spot.</summary>
        public float Roof(int deck, Vector3 p) => this[deck].RoomAt(new Vector2(p.x, p.z))?.high ?? 2.6f;

        /// <summary>A door that slides is open for whoever is this near.</summary>
        public const float Opens = 2.3f;

        /// <summary>How far a camera gets from somebody before it stands in a wall: 0 to 1 of the way.</summary>
        public float Sees(int deck, Vector3 from, Vector3 to)
        {
            var d = this[deck];
            const int Steps = 14;
            for (int i = 1; i <= Steps; i++)
            {
                var p = Vector3.Lerp(from, to, i / (float)Steps);
                var q = new Vector2(p.x, p.z);
                // Under the lintel of a door it goes through only if it is low enough
                bool free = d.rooms.Exists(r => p.y < r.high - 0.2f && r.box.Grown(-0.22f).Has(q)) || p.y < 2.2f && d.doors.Exists(w => (w.open || (w.at - new Vector2(from.x, from.z)).magnitude < Opens - 0.4f) && Way(w, 0.22f).Has(q));
                free &= !d.tall.Exists(t => t.Grown(0.2f).Has(q));
                if (!free) return Mathf.Max(0.14f, (i - 1) / (float)Steps);
            }
            return 1f;
        }

        // ------------------------------------------------------------ finding the way

        /// <summary>Nothing between two spots but floor, or a table one reaches across. Not through a wall.</summary>
        public bool Clear(int deck, Vector2 a, Vector2 b)
        {
            var d = this[deck];
            for (int i = 1; i < 8; i++) if (!Floored(d, Vector2.Lerp(a, b, i / 8f), 0.05f)) return false;
            return true;
        }

        static Vector2 Spot(Deck d, int i) => new Vector2(d.bounds.x0 + i % d.across * Cell, d.bounds.z0 + i / d.across * Cell);

        static int Near(Deck d, Vector2 p)
        {
            int x = Mathf.Clamp(Mathf.RoundToInt((p.x - d.bounds.x0) / Cell), 0, d.across - 1), z = Mathf.Clamp(Mathf.RoundToInt((p.y - d.bounds.z0) / Cell), 0, d.along - 1), best = -1;
            float near = float.PositiveInfinity;
            for (int reach = 0; reach <= 4 && best < 0; reach++)
                for (int i = x - reach; i <= x + reach; i++) for (int k = z - reach; k <= z + reach; k++)
                {
                    if (i < 0 || k < 0 || i >= d.across || k >= d.along || !d.free[k * d.across + i]) continue;
                    float far = (Spot(d, k * d.across + i) - p).sqrMagnitude;
                    if (far < near) { near = far; best = k * d.across + i; }
                }
            return best;
        }

        static float[] Field(Deck d, int goal)
        {
            if (d.ways.TryGetValue(goal, out var known)) return known;
            if (d.ways.Count > 90) d.ways.Clear();
            var far = new float[d.free.Length];
            for (int i = 0; i < far.Length; i++) far[i] = float.PositiveInfinity;
            far[goal] = 0f;
            // Two kinds of step, so that nobody walks in stairs: along, and across a corner
            var open = new Queue<int>();
            open.Enqueue(goal);
            while (open.Count > 0)
            {
                int i = open.Dequeue(), x = i % d.across, z = i / d.across;
                for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++)
                {
                    int u = x + dx, v = z + dz;
                    if (dx == 0 && dz == 0 || u < 0 || v < 0 || u >= d.across || v >= d.along) continue;
                    int k = v * d.across + u;
                    if (!d.free[k] || !d.free[z * d.across + u] || !d.free[v * d.across + x]) continue;
                    float so = far[i] + (dx != 0 && dz != 0 ? 1.4142f : 1f);
                    if (so >= far[k] - 1e-4f) continue;
                    far[k] = so;
                    open.Enqueue(k);
                }
            }
            return d.ways[goal] = far;
        }

        static bool Straight(Deck d, Vector2 a, Vector2 b)
        {
            int steps = Mathf.CeilToInt((b - a).magnitude / 0.2f);
            for (int i = 1; i < steps; i++) { var p = Vector2.Lerp(a, b, i / (float)steps); if ((Kept(d, p, 0.32f) - p).sqrMagnitude > 1e-4f) return false; }
            return true;
        }

        /// <summary>Where to walk first on the way from one spot of a deck to another.</summary>
        public Vector3 Toward(int deck, Vector3 from, Vector3 to)
        {
            var d = this[deck];
            Vector2 a = new Vector2(from.x, from.z), b = new Vector2(to.x, to.z);
            if ((b - a).magnitude < 0.5f || Straight(d, a, b)) return to;
            int at = Near(d, a), goal = Near(d, b);
            if (at < 0 || goal < 0) return to;
            var far = Field(d, goal);
            if (float.IsInfinity(far[at])) return to;
            var seen = Spot(d, at);
            for (int go = 0; go < 60 && at != goal; go++)
            {
                int x = at % d.across, z = at / d.across, best = at;
                for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++)
                {
                    int u = x + dx, v = z + dz;
                    if (u < 0 || v < 0 || u >= d.across || v >= d.along) continue;
                    int k = v * d.across + u;
                    if (far[k] < far[best] && d.free[z * d.across + u] && d.free[v * d.across + x]) best = k;
                }
                if (best == at) break;
                at = best;
                var p = Spot(d, at);
                if (go > 1 && !Straight(d, a, p)) break;
                seen = p;
            }
            return new Vector3(seen.x, 0f, seen.y);
        }

        /// <summary>Metres on foot. Infinite when there is no way.</summary>
        public float Walked(int deck, Vector3 from, Vector3 to)
        {
            var d = this[deck];
            int a = Near(d, new Vector2(from.x, from.z)), b = Near(d, new Vector2(to.x, to.z));
            return a < 0 || b < 0 ? float.PositiveInfinity : Field(d, b)[a] * Cell;
        }
    }
}
