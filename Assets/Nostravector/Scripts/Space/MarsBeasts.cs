using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// What lives inside Olympus Mons: rust hounds in packs, dust stalkers, basalt brutes, cinder crawlers and ash wings. They are made of the
    /// mountain, and when one has had enough it falls apart into dust and embers. The strongest of each floor keeps the stairs.
    /// </summary>
    public partial class MarsBeasts
    {
        /// <summary>What a kind can take and what it does, before the floor has its say.</summary>
        public class Sort
        {
            public Kind kind;
            public string name;
            /// <summary>Health, the harm of a blow, metres a second, how near it comes before it strikes, and seconds to gather itself and to rest.</summary>
            public float health, harm, run, reach, gathers, rests;
            /// <summary>How far it leaps with a blow, how thick it is, how high its chest is, and how high it flies.</summary>
            public float leap, thick, chest, flies;
            /// <summary>It strikes everybody around it, and not only whoever is in front.</summary>
            public bool stamps;
            public int worth;
            /// <summary>A person with a weapon (Trooper.cs), and not an animal.</summary>
            public bool person;
            public string arms;
            public Color ember;
            /// <summary>What it is built like, for those that are only made up as something else.</summary>
            public Sort like;
            public bool Is(Sort other) => this == other || like == other;
        }

        static Color Hex(int rgb) => new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f);
        static Func<bool, Flesh> Quad(Beast b) => plain => Bodies.Quad(b, plain);

        static readonly Sort Hound = new Sort
        {
            name = "Rust hound", health = 46f, harm = 8f, run = 6.4f, reach = 2.6f, gathers = 0.42f, rests = 1.0f, leap = 2.6f, thick = 0.42f, chest = 0.7f, worth = 14, ember = Hex(0xFF7A2A),
            kind = new Kind
            {
                id = "rusthound", name = "Rust hound", walk = 1.6f, run = 6.4f, room = 0.45f, leg = 0.66f, varies = 0.16f, lives = _ => 0f,
                draw = Quad(new Beast
                {
                    len = 1.02f, wide = 0.15f, deep = 0.21f, leg = 0.66f, shank = 0.030f, thigh = 1.25f, slope = 0.07f, neck = 0.32f, neckUp = 26f, neckWide = 0.8f, head = 0.38f, headWide = 0.095f, headDown = 12f, snout = 0.55f,
                    tail = 0.46f, tailWide = 0.022f, tailDown = 34f, ears = 0.17f, earWide = 0.32f, earOut = 0.35f, paws = true, waist = 0.34f, coat = "blotches", fur = Hex(0x7E4A34), dark = Hex(0x3E1C12), belly = Hex(0x5A2A1A), points = Hex(0x1C0E0A), mane = Hex(0x2A1410), maneSize = 0.12f
                })
            }
        };
        static readonly Sort Stalker = new Sort
        {
            name = "Dust stalker", health = 96f, harm = 15f, run = 7.2f, reach = 5.0f, gathers = 0.62f, rests = 1.35f, leap = 5.2f, thick = 0.55f, chest = 0.85f, worth = 30, ember = Hex(0xE8B070),
            kind = new Kind
            {
                id = "duststalker", name = "Dust stalker", walk = 1.5f, run = 7.2f, room = 0.6f, leg = 0.82f, varies = 0.12f, lives = _ => 0f,
                draw = Quad(new Beast
                {
                    len = 1.55f, wide = 0.18f, deep = 0.24f, leg = 0.82f, shank = 0.040f, thigh = 1.35f, slope = -0.06f, neck = 0.46f, neckUp = 20f, neckWide = 0.6f, head = 0.40f, headWide = 0.12f, headDown = 10f, snout = 0.66f,
                    tail = 1.25f, tailWide = 0.045f, tailDown = 22f, ears = 0.10f, earWide = 0.4f, earOut = 0.7f, paws = true, waist = 0.38f, hump = 0.05f, humpAt = 0.8f, coat = "stripes", fur = Hex(0xB08A66), dark = Hex(0x5A3A28), belly = Hex(0xD8BC98), points = Hex(0x3A241A)
                })
            }
        };
        static readonly Sort Brute = new Sort
        {
            name = "Basalt brute", health = 210f, harm = 24f, run = 5.0f, reach = 2.9f, gathers = 0.95f, rests = 1.7f, leap = 1.4f, thick = 0.95f, chest = 1.15f, stamps = true, worth = 60, ember = Hex(0xFF5A1E),
            kind = new Kind
            {
                id = "basaltbrute", name = "Basalt brute", walk = 1.1f, run = 5.6f, room = 1.1f, leg = 0.80f, varies = 0.1f, lives = _ => 0f,
                draw = Quad(new Beast
                {
                    len = 1.85f, wide = 0.50f, deep = 0.56f, leg = 0.80f, shank = 0.13f, thigh = 1.25f, slope = 0.22f, neck = 0.36f, neckUp = 4f, neckWide = 0.95f, head = 0.56f, headWide = 0.23f, headDown = 26f, snout = 0.6f, hump = 0.24f, humpAt = 0.78f, humpLong = 0.34f,
                    tail = 0.24f, tailWide = 0.07f, tailDown = 60f, ears = 0.05f, waist = 0.05f, horns = "ram", horn = 0.42f, coat = "patches", fur = Hex(0x3A3436), dark = Hex(0x1C1819), belly = Hex(0x4C2A20), points = Hex(0x120E0E)
                })
            }
        };
        static readonly Sort Crawler = new Sort
        {
            name = "Cinder crawler", health = 165f, harm = 22f, run = 4.9f, reach = 3.0f, gathers = 0.72f, rests = 1.35f, leap = 2.4f, thick = 0.8f, chest = 0.5f, worth = 50, ember = Hex(0xFF9A2A),
            kind = new Kind
            {
                id = "cindercrawler", name = "Cinder crawler", moves = Moves.Crawls, walk = 0.9f, run = 5.6f, room = 0.9f, leg = 0.34f, varies = 0.12f, lives = _ => 0f,
                draw = Quad(new Beast
                {
                    len = 1.65f, wide = 0.34f, deep = 0.23f, leg = 0.34f, shank = 0.060f, thigh = 1.2f, neck = 0.34f, neckUp = 8f, neckWide = 0.9f, head = 0.62f, headWide = 0.20f, headDown = 0f, snout = 0.7f, tail = 1.9f, tailWide = 0.16f, tailDown = 4f, sprawls = true, ears = 0.02f, waist = 0f,
                    coat = "spots", fur = Hex(0x2A2322), dark = Hex(0xE8641C), belly = Hex(0x8A3416), points = Hex(0x1A1212)
                })
            }
        };
        static readonly Sort Wing = new Sort
        {
            name = "Ash wing", health = 48f, harm = 10f, run = 7.0f, reach = 3.2f, gathers = 0.5f, rests = 1.9f, leap = 4.6f, thick = 0.5f, chest = 0.1f, flies = 2.5f, worth = 18, ember = Hex(0xC8B8A8),
            kind = new Kind
            {
                id = "ashwing", name = "Ash wing", moves = Moves.Flies, walk = 3f, run = 8f, room = 0.5f, leg = 0.1f, high = 3f, varies = 0.15f, lives = _ => 0f,
                draw = plain => Bodies.Feathered(new Bodies.Bird
                {
                    len = 0.62f, girth = 0.13f, wing = 1.15f, chord = 0.42f, leg = 0.10f, neck = 0.14f, head = 0.085f, beak = 0.12f, tail = 0.46f, tailWide = 0.05f, hooked = true,
                    back = Hex(0x4A4442), belly = Hex(0x6A5E58), wings = Hex(0x3E3836), tips = Hex(0xC8501E), crown = Hex(0x2A2524), bill = Hex(0x1A1616), feet = Hex(0x2A2020)
                }, plain)
            }
        };
        static readonly Sort[] Sorts = { Hound, Stalker, Brute, Crawler, Wing };
        public static Sort Of(string id) => Array.Find(Sorts, s => s.kind.id == id) ?? Array.Find(Thralls, s => s.kind.id == id);

        // ------------------------------------------------------------

        public enum Does { Rests, Hunts, Circles, Gathers, Strikes, Recovers, Falls, Kneels }

        public class One
        {
            public Sort sort;
            public Creature body;
            public Does does = Does.Rests;
            public float time, health, most, scale = 1f, harm, round, way, growl, stirs, spin;
            public bool warden, struck;
            /// <summary>One who kneels instead of falling, and can be anointed; one who was; and one who has been let be.</summary>
            public bool elite, woman, left;
            /// <summary>They stand there and wait, whoever comes near.</summary>
            public bool held;
            /// <summary>Seconds for which it cannot move, whatever it was about to do.</summary>
            public float bound;
            public Cygnus.Anointed hunter;
            /// <summary>Whom they have sworn themselves to, for a resident.</summary>
            public Cause cause;
            public int level, phase = 1;
            public string name;
            public Vector3 home, from, to, goal;
            public Transform eyes;
            public string Name(Cavern cave) => name ?? (warden ? cave.look.warden : sort.name);
        }

        public readonly List<One> all = new List<One>();
        readonly Cavern cave;
        readonly Transform root;
        readonly System.Random luck;
        readonly Action<AudioClip, float, float> sound;
        readonly AudioClip roar = Sounds.Roar(0), growl = Sounds.Roar(1), yelp = Sounds.Roar(2), crumbles = Sounds.Smash(), stamps = Sounds.Thud(), whirls = Sounds.Swing();
        readonly Impacts impacts;
        /// <summary>Raw harm, from where, and whom: 0 is the player, and the others in the order of Prey.</summary>
        public Action<One, float, Vector3, int> Bites;
        /// <summary>One of them has fallen apart, or to their knees.</summary>
        public Action<One> Fallen;
        /// <summary>An anointed one has something to say.</summary>
        public Action<One, string> Speaks;
        /// <summary>Whom they can go for, the player first. Whoever is down is not in it.</summary>
        public Func<List<(Vector3 at, bool free)>> Prey;
        float turn;

        public MarsBeasts(Cavern cave, Transform parent, Impacts impacts, Action<AudioClip, float, float> sound)
        {
            this.cave = cave; this.sound = sound; this.impacts = impacts;
            root = new GameObject("Beasts").transform;
            root.SetParent(parent, false);
            luck = new System.Random(cave.floor * 977 + 3);
        }

        /// <summary>One wakes in every room but the first, more of them further in, and the warden before the stairs.</summary>
        public void Fill(bool warden)
        {
            if (cave.camp || cave.Bare) return;
            if (cave.nest) { Hatch(warden); return; }
            if (cave.aboard) { Musters(); return; }
            foreach (var r in cave.rooms)
            {
                if (r == cave.path[0]) continue;
                bool last = r == cave.path[cave.path.Count - 1];
                if (last)
                {
                    if (!warden) continue;
                    Add(Of(cave.floor >= 5 ? "cindercrawler" : "basaltbrute"), r.Middle, true);
                    continue;
                }
                string id = cave.look.lives[luck.Next(cave.look.lives.Length)];
                var s = Of(id);
                int many = s == Hound ? 2 + luck.Next(2) + (cave.floor > 4 ? 1 : 0) : s == Wing ? 2 : s == Stalker && cave.floor > 3 ? 2 : 1;
                // The first room beyond the stairs is for finding out
                if (r.far == 1) many = Mathf.Min(many, 2);
                for (int i = 0; i < many; i++) Add(s, cave.Inside(r.Middle + Quaternion.Euler(0f, i * 137f, 0f) * new Vector3(0f, 0f, 3.6f), s.thick), false);
            }
        }

        public One Add(Sort s, Vector3 at, bool warden, PrologueActor person = null)
        {
            var one = new One { sort = s, warden = warden, home = at, goal = at, round = (float)luck.NextDouble() * 6.28f, way = luck.Next(2) == 0 ? 1f : -1f, growl = 2f + (float)luck.NextDouble() * 5f, scale = warden && !s.person ? 1.6f : 1f };
            one.health = one.most = s.health * (cave.tower >= 0 ? CaraxTower.Tough : cave.nest ? Outpost.Tough(cave.floor) : cave.camp ? cave.bastion.tough : cave.house ? Commons.Tough : cave.aboard ? Cygnus.Tough(cave.floor) : Olympus.Tough(cave.floor)) * (warden ? cave.nest ? 4.6f : s.person ? 2f : 2.6f : 1f);
            one.harm = s.harm * (cave.tower >= 0 ? CaraxTower.Fierce : cave.nest ? Outpost.Fierce(cave.floor) : cave.camp ? cave.bastion.fierce : cave.house ? Commons.Fierce : cave.aboard ? Cygnus.Fierce(cave.floor) : Olympus.Fierce(cave.floor)) * (warden ? 1.2f : 1f);
            if (person != null) { one.body = new Trooper(s.kind, person, at, (float)luck.NextDouble() * 360f); all.Add(one); return one; }
            one.body = new Creature(s.kind, null, root, at, (float)luck.NextDouble() * 360f, luck, PhoneGraphics.Sparing);
            one.body.root.localScale = Vector3.one * (one.body.size * one.scale);
            Eyes(one);
            all.Add(one);
            return one;
        }

        /// <summary>Two embers in its head, and for a warden more of them along its back.</summary>
        void Eyes(One one)
        {
            Transform Find(Transform t, string name)
            {
                if (t.name == name) return t;
                for (int i = 0; i < t.childCount; i++) if (Find(t.GetChild(i), name) is Transform found && found != null) return found;
                return null;
            }
            var head = Find(one.body.root, "Head");
            if (head == null) return;
            var pen = new Pen();
            var k = one.sort.kind;
            float wide = one.sort.Is(Brute) ? 0.15f : one.sort.Is(Crawler) ? 0.13f : one.sort.Is(Wing) ? 0.05f : 0.055f, along = one.sort.Is(Brute) ? 0.20f : one.sort.Is(Crawler) ? 0.16f : one.sort.Is(Wing) ? 0.05f : 0.13f, up = one.sort.Is(Brute) ? 0.10f : one.sort.Is(Crawler) ? 0.10f : one.sort.Is(Wing) ? 0.03f : 0.05f;
            pen.Shine(one.warden ? new Color(1f, 0.24f, 0.10f) : one.sort.ember);
            foreach (float s in new[] { -1f, 1f }) pen.Dome(new Vector3(s * wide, up, along), Vector3.one * (wide * 0.32f), -1f, 1f, 6, 4);
            one.eyes = new GameObject("Eyes").transform;
            one.eyes.SetParent(head, false);
            Shown.Under(one.eyes, pen, "Eyes", false);
            var back = Find(one.body.root, "Body");
            if (back == null || one.sort.Is(Wing)) return;
            var spine = new Pen().Seed(7);
            int many = one.warden ? 9 : one.sort.Is(Hound) || one.sort.Is(Stalker) ? 0 : 5;
            if (many == 0) return;
            float long_ = one.sort.Is(Crawler) ? 1.3f : 1.2f, high = one.sort.Is(Crawler) ? 0.20f : 0.50f;
            for (int i = 0; i < many; i++)
            {
                float u = i / (many - 1f) - 0.5f;
                (i % 2 == 0 ? spine.Paint(new Color(0.16f, 0.13f, 0.14f)) : spine.Shine(one.sort.ember)).Crystal(new Vector3(spine.Next(-0.10f, 0.10f), high * (1f - 0.5f * u * u), u * long_), new Vector3(spine.Next(-0.3f, 0.3f), 1f, -0.35f), 0.06f, spine.Next(0.22f, 0.42f));
            }
            var o = new GameObject("Spine").transform;
            o.SetParent(back, false);
            Shown.Under(o, spine, "Spine", false);
        }

        public void Remove() { foreach (var o in all) o.body.Remove(); all.Clear(); if (root != null) UnityEngine.Object.Destroy(root.gameObject); }

        public One Warden => all.Find(o => o.warden && !(o.does is Does.Falls or Does.Kneels));
        /// <summary>Those that have noticed somebody and are not gone.</summary>
        public static bool Awake(One o) => o.does != Does.Rests && o.does != Does.Falls && o.does != Does.Kneels;
        public int Left { get { int n = 0; foreach (var o in all) if (!(o.does is Does.Falls or Does.Kneels)) n++; return n; } }

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Angle(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
        static void Set(One o, Does does) { o.does = does; o.time = 0f; }

        /// <summary>They have been left alone, and are back where they were, as they were.</summary>
        public void Calm()
        {
            foreach (var o in all)
            {
                if (o.does is Does.Falls or Does.Kneels) continue;
                o.health = o.most;
                o.body.at = o.home;
                Set(o, Does.Rests);
            }
        }

        /// <summary>A pack that has heard them, out of a room they cannot see.</summary>
        public void Prowl(Vector3 player, int many)
        {
            var rooms = cave.rooms.FindAll(r => (r.Middle - player).magnitude > 20f && !cave.Sees(r.Middle, player) && r != cave.path[cave.path.Count - 1]);
            if (rooms.Count == 0) return;
            var from = rooms[luck.Next(rooms.Count)].Middle;
            for (int i = 0; i < many; i++)
            {
                var at = cave.Inside(from + Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 2f, 0.5f);
                Set(cave.aboard ? Soldier(Legionary, at, false, false) : Add(cave.nest ? Runner : Hound, at, false), Does.Hunts);
            }
            if (!cave.aboard) sound(roar, 0.35f, 1.3f);
        }

        /// <summary>Up out of the floor around that place, for the fight at the throne.</summary>
        public void Wakes(string id, Vector3 around, int many, float wide)
        {
            for (int i = 0; i < many; i++)
            {
                var at = cave.Inside(around + Quaternion.Euler(0f, i * 360f / many + 40f, 0f) * Vector3.forward * wide, 1f);
                Set(Add(Of(id), at, false), Does.Hunts);
                impacts?.Hit(at + Vector3.up * 0.5f, Vector3.up, Of(id).ember, 1f);
            }
            sound(roar, 0.8f, 1.1f);
        }

        // ------------------------------------------------------------ every frame

        void Go(One o, Vector3 to, float pace, float dt, float turns = 300f, float? face = null)
        {
            var c = o.body;
            var next = cave.Toward(c.at, to);
            var gap = Flat(next) - Flat(c.at);
            float far = gap.magnitude;
            c.speed = Mathf.MoveTowards(c.speed, far > 0.15f ? pace : 0f, dt * 16f);
            if (far > 0.15f)
            {
                var way = gap / far;
                // Round each other
                foreach (var other in all)
                {
                    if (other == o || other.does == Does.Falls) continue;
                    var off = Flat(c.at) - Flat(other.body.at);
                    float close = (o.sort.thick * o.scale + other.sort.thick * other.scale) * 1.15f, near = off.magnitude;
                    if (near < close && near > 0.01f) way += off / near * ((close - near) / close * 1.6f);
                }
                way = way.normalized * Mathf.Min(far, c.speed * dt);
                var at = cave.Inside(new Vector3(c.at.x + way.x, 0f, c.at.z + way.y), o.sort.thick * o.scale * 0.8f);
                c.at.x = at.x; c.at.z = at.z;
            }
            c.heading = Mathf.MoveTowardsAngle(c.heading, face ?? (far > 0.15f ? Angle(gap) : c.heading), turns * dt);
        }

        public void Tick(float dt)
        {
            turn -= dt;
            var prey = Prey();
            int striking = 0;
            foreach (var o in all) if (o.does == Does.Gathers || o.does == Does.Strikes) striking++;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var o = all[i];
                var c = o.body;
                o.time += dt;
                c.climb = c.bowing = c.raising = c.looking = c.sitting = 0f;
                c.flapping = 1f;
                float height = o.sort.flies;
                // The nearest they can go for; the player counts for more than those with them
                int whom = -1;
                float far = float.MaxValue;
                for (int k = 0; k < prey.Count; k++)
                {
                    if (!prey[k].free) continue;
                    float d = cave.Walked(c.at, prey[k].at) * (k == 0 ? 0.75f : 1f);
                    if (d < far) { far = d; whom = k; }
                }
                var at = whom >= 0 ? prey[whom].at : c.at;
                far = whom >= 0 ? (Flat(at) - Flat(c.at)).magnitude : 999f;
                float towards = Angle(Flat(at) - Flat(c.at));
                bool sees = whom >= 0 && cave.Sees(c.at, at);
                float room = o.sort.reach + (o.scale - 1f) * 1.4f;
                if (o.bound > 0f && o.does is not (Does.Falls or Does.Kneels))
                {
                    o.bound -= dt;
                    c.speed = 0f; c.flapping = 0.4f;
                    c.bank = 3f * Mathf.Sin(Time.time * 9f);
                    if (o.bound <= 0f) { c.bank = 0f; Set(o, Does.Hunts); }
                }
                else switch (o.does)
                {
                    case Does.Rests:
                        if (o.held) { c.speed = 0f; break; }
                        if (sees && far < (o.warden ? 11f : 12.5f) || o.health < o.most) { Wake(o); break; }
                        o.stirs -= dt;
                        if (o.stirs <= 0f) { o.stirs = Random.Range(3f, 8f); o.goal = cave.Inside(o.home + new Vector3(Random.Range(-3.5f, 3.5f), 0f, Random.Range(-3.5f, 3.5f)), o.sort.thick); }
                        if ((o.goal - c.at).sqrMagnitude > 0.3f) Go(o, o.goal, o.sort.kind.walk, dt, 120f); else { c.speed = Mathf.MoveTowards(c.speed, 0f, dt * 4f); if (o.sort.flies <= 0f) c.sitting = o.warden ? 1f : 0f; }
                        c.looking = Mathf.Sin(c.stance.clock * 0.6f) * 28f;
                        if ((o.growl -= dt) <= 0f) { o.growl = Random.Range(6f, 13f); if (far < 24f && !o.sort.person) sound(growl, 0.22f * (1f - far / 30f), Tone(o)); }
                        break;
                    case Does.Hunts:
                        if (whom < 0) { Set(o, Does.Rests); break; }
                        // Hounds take turns, and so does everything else when there are many
                        if (far < room * 1.5f + 2.5f && (striking >= (o.warden ? 9 : cave.floor > 4 ? 3 : 2) || turn > 0f && !o.warden)) { Set(o, Does.Circles); break; }
                        c.bowing = 0.15f;
                        Go(o, at, o.sort.run * (o.warden ? 0.92f : 1f), dt);
                        if (sees && far < room && Mathf.Abs(Mathf.DeltaAngle(c.heading, towards)) < 28f) { Set(o, Does.Gathers); striking++; turn = 0.7f; if (o.body is Trooper t) t.actor.Attack(o.sort.gathers + 0.02f); else sound(growl, 0.6f, Tone(o)); }
                        break;
                    case Does.Circles:
                        if (whom < 0) { Set(o, Does.Rests); break; }
                        o.round = Mathf.Atan2(c.at.x - at.x, c.at.z - at.z) + o.way * dt * 0.9f;
                        Go(o, cave.Inside(at + new Vector3(Mathf.Sin(o.round + o.way * 0.3f), 0f, Mathf.Cos(o.round + o.way * 0.3f)) * (room + 2.4f), o.sort.thick), o.sort.run * 0.5f, dt, 240f);
                        c.looking = Mathf.Clamp(Mathf.DeltaAngle(c.heading, towards), -75f, 75f);
                        if (o.time > 0.5f && striking < 2 && turn <= 0f || far > room * 1.5f + 5f) Set(o, Does.Hunts);
                        break;
                    case Does.Gathers:
                        c.bowing = 0.42f; c.climb = o.sort.stamps ? -16f : -7f;
                        height *= 1.25f;
                        Go(o, c.at, 0f, dt, 220f, towards);
                        if (o.time < o.sort.gathers) break;
                        Set(o, Does.Strikes);
                        o.from = c.at;
                        o.to = cave.Inside(c.at + c.Ahead * Mathf.Min(o.sort.leap * (o.warden ? 1.2f : 1f), Mathf.Max(far - 0.4f, 0.6f) + 0.9f), o.sort.thick);
                        o.struck = false;
                        if (o.sort.person) sound(whirls, 0.5f, 0.9f); else sound(roar, o.warden ? 0.8f : 0.4f, Tone(o));
                        break;
                    case Does.Strikes:
                    {
                        float long_ = o.sort.stamps ? 0.32f : 0.40f, u = Mathf.Clamp01(o.time / long_);
                        var p = Vector3.Lerp(o.from, o.to, u);
                        // Not through the frame of the doors
                        if (cave.house) p = cave.Inside(p, o.sort.thick);
                        c.at.x = p.x; c.at.z = p.z;
                        height = o.sort.person ? 0f : o.sort.flies > 0f ? Mathf.Lerp(o.sort.flies * 1.2f, 0.9f, Mathf.Sin(u * Mathf.PI)) : (o.sort.stamps ? 0.25f : 0.55f) * 4f * u * (1f - u);
                        c.speed = o.sort.run;
                        c.climb = Mathf.Lerp(-22f, 20f, u);
                        if (!o.struck && (o.sort.stamps ? u >= 1f : u > 0.35f))
                        {
                            float touch = o.sort.stamps ? 2.6f * o.scale : 1.05f + o.sort.thick * o.scale;
                            for (int k = 0; k < prey.Count; k++)
                            {
                                if (!prey[k].free || (Flat(prey[k].at) - Flat(c.at)).magnitude > touch || prey[k].at.y > 1.5f + o.sort.flies * 0.4f) continue;
                                o.struck = true;
                                Bites?.Invoke(o, o.harm, c.at + new Vector3(0f, o.sort.chest, 0f), k);
                                if (!o.sort.stamps) break;
                            }
                        }
                        if (u < 1f) break;
                        if (o.sort.stamps) { sound(stamps, 0.8f, 0.7f); impacts?.Hit(c.at + new Vector3(0f, 0.15f, 0f), Vector3.up, o.sort.ember, 0.8f); }
                        Set(o, Does.Recovers);
                        break;
                    }
                    case Does.Recovers:
                        c.speed = Mathf.MoveTowards(c.speed, 0f, dt * 20f);
                        Go(o, c.at, 0f, dt, 130f, whom >= 0 ? towards : (float?)null);
                        if (o.time > o.sort.rests * (o.warden ? 0.8f : 1f)) Set(o, Does.Hunts);
                        break;
                    case Does.Kneels:
                        c.speed = 0f;
                        break;
                    case Does.Falls:
                    {
                        // It sinks into itself
                        if (o.sort.person) { c.speed = 0f; if (o.time > 6f) { c.Remove(); all.RemoveAt(i); continue; } break; }
                        float u = o.time / 0.75f, k = Mathf.Clamp01(1f - u);
                        c.speed = 0f; c.climb = 26f * Mathf.Clamp01(u * 2f); c.bank = 40f * o.way * Mathf.Clamp01(u * 1.6f);
                        height *= k;
                        c.root.localScale = Vector3.one * (c.size * o.scale) * Mathf.Lerp(0.35f, 1f, k);
                        if (u >= 1f) { c.Remove(); all.RemoveAt(i); continue; }
                        break;
                    }
                }
                c.at.y = Mathf.Lerp(c.at.y, height + (o.sort.flies > 0f ? 0.25f * Mathf.Sin(c.stance.clock * 2.2f) : 0f), 1f - Mathf.Exp(-dt * (o.does == Does.Strikes ? 30f : 9f)));
                if (c is Trooper man) man.Does(o, dt);
                c.Pose(dt, true);
            }
        }

        float Tone(One o) => o.warden ? 0.62f : o.sort.Is(Hound) ? 1.35f : o.sort.Is(Wing) ? 2.1f : o.sort.Is(Brute) ? 0.75f : 1f;

        void Wake(One o)
        {
            Set(o, Does.Hunts);
            if (!o.sort.person) sound(roar, o.warden ? 1f : 0.35f, Tone(o));
            // And so do those with it
            foreach (var other in all) if (other.does == Does.Rests && !other.warden && (other.body.at - o.body.at).sqrMagnitude < 81f) Set(other, Does.Hunts);
        }

        // ------------------------------------------------------------ being hit

        /// <summary>The nearest of them that is awake, as somebody walks.</summary>
        public One Nearest(Vector3 from, float within)
        {
            One best = null;
            foreach (var o in all)
            {
                if (!Awake(o)) continue;
                float far = (Flat(o.body.at) - Flat(from)).magnitude;
                if (far < within && cave.Sees(from, o.body.at)) { within = far; best = o; }
            }
            return best;
        }

        /// <summary>Whoever is that near and in sight cannot move for so many seconds; those with a name for fewer.</summary>
        /// <returns>Where each of them stands, for as long as it lasts for them.</returns>
        public List<Func<Vector3?>> Binds(Vector3 from, float wide, float seconds, float theirs)
        {
            var held = new List<Func<Vector3?>>();
            foreach (var o in all)
            {
                if (!Awake(o) || (Flat(o.body.at) - Flat(from)).magnitude > wide || !cave.Sees(from, o.body.at)) continue;
                o.bound = o.warden || o.hunter != null ? theirs : seconds;
                Set(o, Does.Recovers);
                if (o.body is Trooper t) { t.actor.Calm(); t.actor.Reel(o.bound); }
                held.Add(() => o.bound > 0f && o.does is not (Does.Falls or Does.Kneels) && all.Contains(o) ? root.TransformPoint(new Vector3(o.body.at.x, 0f, o.body.at.z)) : (Vector3?)null);
            }
            return held;
        }

        /// <summary>A blow from that place, to that side. It goes through as many as stand in its way.</summary>
        /// <param name="further">How much further than a fist the weapon reaches.</param>
        /// <param name="sweep">Degrees to either side.</param>
        /// <returns>Where it struck the first of them, or null.</returns>
        public Vector3? Struck(Vector3 from, float heading, float further, float sweep, float hurt, bool mine, int most = 3)
        {
            Vector3? first = null;
            int many = 0;
            foreach (var o in all.ToArray())
            {
                if (o.does is Does.Falls or Does.Kneels) continue;
                var gap = Flat(o.body.at) - Flat(from);
                float far = gap.magnitude - o.sort.thick * o.scale;
                if (far > 1.45f + further || o.body.at.y + o.sort.chest > from.y + 3.4f) continue;
                if (gap.magnitude > 0.8f && Mathf.Abs(Mathf.DeltaAngle(heading, Angle(gap))) > sweep + 12f) continue;
                if (!cave.Sees(from, o.body.at)) continue;
                var at = o.body.at + new Vector3(0f, o.sort.chest * o.scale, 0f);
                Hit(o, from, hurt * (many == 0 ? 1f : 0.6f), at);
                first ??= at;
                if (++many >= most) break;
            }
            return first;
        }

        void Hit(One o, Vector3 from, float hurt, Vector3 at)
        {
            o.health -= hurt;
            var away = Flat(o.body.at) - Flat(from);
            away = away.sqrMagnitude > 0.01f ? away.normalized : Vector2.up;
            impacts?.Hit(at, new Vector3(away.x, 0.3f, away.y), o.sort.ember, Mathf.Clamp01(hurt / 60f));
            if (o.health <= 0f)
            {
                o.health = 0f;
                if (o.elite || o.hunter != null)
                {
                    // They do not fall: what becomes of them is up to the player
                    Set(o, Does.Kneels);
                    if (o.body is Trooper t) t.actor.Calm();
                    sound(stamps, 0.8f, 0.6f);
                    Fallen?.Invoke(o);
                    return;
                }
                Set(o, Does.Falls);
                if (o.sort.person) { sound(stamps, 0.7f, 0.8f); Fallen?.Invoke(o); return; }
                sound(crumbles, o.warden ? 1f : 0.55f, o.warden ? 0.6f : 1.1f);
                sound(yelp, 0.5f, Tone(o));
                impacts?.Break(at);
                Fallen?.Invoke(o);
                return;
            }
            if (!o.sort.person) sound(yelp, 0.45f, Tone(o));
            if (o.does == Does.Rests) Wake(o);
            if (o.hunter != null && o.phase < 3 && o.health < o.most * (o.phase == 1 ? 0.64f : 0.32f)) { o.phase++; Speaks?.Invoke(o, o.phase == 2 ? o.hunter.second : o.hunter.third); }
            // The heavy ones are not thrown off by every blow
            if (o.does == Does.Strikes || (o.warden || o.hunter != null) && Random.value < 0.75f || o.elite && Random.value < 0.4f || o.sort.Is(Brute) && Random.value < 0.5f) return;
            var p = cave.Inside(o.body.at + new Vector3(away.x, 0f, away.y) * 0.5f, o.sort.thick);
            o.body.at.x = p.x; o.body.at.z = p.z;
            if (o.body is Trooper hurt_) { hurt_.actor.Calm(); hurt_.actor.Flinch(0f, 0.4f); }
            Set(o, Does.Recovers);
            o.time = o.sort.rests * 0.55f;
        }
    }
}
