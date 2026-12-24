using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The lions at the farmhouse. They pace the yard before the broken door until somebody comes. Then one after another creeps up,
    /// gathers itself for a moment, and leaps where the wanderer stands, while the others circle. As everywhere, no animal dies: a lion
    /// that has had enough runs for the hills.
    /// </summary>
    public class Lions
    {
        enum Does { Paces, Creeps, Gathers, Leaps, Recovers, Flees }

        class Lion
        {
            public Creature body;
            public Does does;
            public float time, heart = Heart, round, wide, way, growl;
            public Vector3 from, to;
            public bool bitten;
        }

        /// <summary>What a lion can take, measured like the health of anybody else, and what it does with its claws.</summary>
        const float Heart = 62f, Claws = 21f;
        /// <summary>Metres at which they notice somebody, leap at them, and reach them.</summary>
        const float Notice = 19f, Spring = 5.4f, Touch = 1.35f;
        const float Gathering = 0.72f, Flight = 0.46f, Rest = 1.25f;

        readonly List<Lion> all = new List<Lion>();
        readonly Planet planet;
        readonly Settlement town;
        readonly SightView farm;
        readonly Transform root;
        readonly Action<AudioClip, float> sound;
        readonly AudioClip roar = Sounds.Roar(0), growl = Sounds.Roar(1), yelp = Sounds.Roar(2);
        readonly int first;
        float pause;

        /// <summary>How hard, and from where.</summary>
        public Action<float, Vector3> Bites;

        /// <summary>Those that have not run yet.</summary>
        public int Left { get { int n = 0; foreach (var l in all) if (l.does != Does.Flees) n++; return n; } }
        /// <summary>How much fight is left in all of them together, 0 to 1.</summary>
        public float Fight { get { float sum = 0f; foreach (var l in all) if (l.does != Does.Flees) sum += Mathf.Max(l.heart, 0f); return sum / (first * Heart); } }
        /// <summary>Nothing of them is to be seen any more.</summary>
        public bool Gone => all.Count == 0;

        public Lions(Planet planet, Settlement town, SightView farm, Transform parent, int count, Action<AudioClip, float> sound)
        {
            this.planet = planet; this.town = town; this.farm = farm; this.sound = sound;
            first = count;
            root = new GameObject("Lions").transform;
            root.SetParent(parent, false);
            var kind = Fauna.Get("lion");
            var luck = new System.Random(71);
            for (int i = 0; i < count; i++)
            {
                var l = new Lion { round = i * 2.2f + 2.4f, wide = 3.6f + i * 1.1f, way = i % 2 == 0 ? 1f : -1f, growl = 1.5f + i * 2.3f };
                l.body = new Creature(kind, null, root, OnGround(Round(l)), Random.Range(0f, 360f), luck, PhoneGraphics.Sparing);
                all.Add(l);
            }
        }

        public void Shift(Func<Vector3, Vector3> move) { foreach (var l in all) { l.body.at = move(l.body.at); l.from = move(l.from); l.to = move(l.to); l.body.Moved(); } }

        public void Remove() { foreach (var l in all) l.body.Remove(); all.Clear(); UnityEngine.Object.Destroy(root.gameObject); }

        // ------------------------------------------------------------ where

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Far(Vector3 a, Vector3 b) => (Flat(a) - Flat(b)).magnitude;
        static float Angle(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

        /// <summary>Its place on the round it paces in front of the door.</summary>
        Vector3 Round(Lion l) => farm.Scene(new Vector3(-4.6f + Mathf.Sin(l.round) * l.wide, 0f, Mathf.Cos(l.round) * l.wide * 1.15f));

        float Floor(Vector3 p) { float h = planet.Height(p.x, p.z); return Mathf.Max(h, town.Top(p.x, p.z, h + 0.6f)); }
        Vector3 OnGround(Vector3 p) { p.y = Floor(p); return p; }

        /// <summary>One step towards somewhere, round whatever stands in between.</summary>
        void Go(Lion l, Vector3 to, float pace, float dt, float turn = 260f, float? face = null)
        {
            var c = l.body;
            var gap = Flat(to) - Flat(c.at);
            float far = gap.magnitude;
            c.speed = Mathf.MoveTowards(c.speed, far > 0.15f ? pace : 0f, dt * 14f);
            if (far > 0.15f)
            {
                var step = gap / far * Mathf.Min(far, c.speed * dt);
                var next = new Vector3(c.at.x + step.x, c.at.y, c.at.z + step.y);
                if (l.does != Does.Flees) next = town.Around(next + new Vector3(0f, 0.1f, 0f), 0.55f);
                c.at.x = next.x; c.at.z = next.z;
            }
            c.heading = Mathf.MoveTowardsAngle(c.heading, face ?? (far > 0.15f ? Angle(gap) : c.heading), turn * dt);
            c.at.y = Mathf.Lerp(c.at.y, Floor(c.at), 1f - Mathf.Exp(-dt * 16f));
        }

        // ------------------------------------------------------------ every frame

        /// <param name="prey">Whom they are after. Null while there is nobody for them.</param>
        public void Tick(float dt, Explorer prey)
        {
            pause -= dt;
            bool busy = false;
            foreach (var l in all) busy |= l.does == Does.Creeps || l.does == Does.Gathers || l.does == Does.Leaps;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var l = all[i];
                var c = l.body;
                l.time += dt;
                c.climb = 0f; c.bowing = 0f; c.raising = 0f; c.sitting = 0f; c.looking = 0f;
                float far = prey != null ? Far(prey.at, c.at) : 999f;
                bool reachable = prey != null && !prey.swimming && prey.at.y - c.at.y < 2.4f;
                float towards = prey != null ? Angle(Flat(prey.at) - Flat(c.at)) : c.heading;
                switch (l.does)
                {
                    case Does.Paces:
                        if (prey == null || far > Notice)
                        {
                            l.round += l.way * dt * 1.25f / l.wide;
                            Go(l, Round(l), 1.5f, dt, 150f);
                            c.looking = Mathf.Sin(c.stance.clock * 0.7f) * 30f;
                            if ((l.growl -= dt) <= 0f) { l.growl = Random.Range(5f, 10f); if (prey != null && far < 70f) sound(growl, 0.35f * (1f - far / 80f)); }
                            break;
                        }
                        // They keep their eyes on whoever came, and take turns.
                        if (reachable && !busy && pause <= 0f) { busy = true; Set(l, Does.Creeps); break; }
                        l.round += l.way * dt * 0.42f;
                        var ring = prey.at + new Vector3(Mathf.Sin(l.round), 0f, Mathf.Cos(l.round)) * 7.2f;
                        Go(l, ring, far < 5f ? 4.2f : 2.4f, dt, 200f);
                        c.looking = Mathf.Clamp(Mathf.DeltaAngle(c.heading, towards), -75f, 75f);
                        break;
                    case Does.Creeps:
                        if (!reachable || far > Notice * 1.5f || l.time > 7f) { Set(l, Does.Paces); break; }
                        c.bowing = 0.30f;
                        Go(l, prey.at, far > 9f ? 6f : 3.1f, dt);
                        if (far < Spring && Mathf.Abs(Mathf.DeltaAngle(c.heading, towards)) < 25f) { Set(l, Does.Gathers); sound(growl, 0.85f); }
                        break;
                    case Does.Gathers:
                        // Low on its haunches: now is the time to roll.
                        c.bowing = 0.42f; c.climb = -7f;
                        Go(l, c.at, 0f, dt, 200f, towards);
                        if (l.time < Gathering) break;
                        Set(l, Does.Leaps);
                        l.from = c.at;
                        var ahead = new Vector3(Mathf.Sin(c.heading * Mathf.Deg2Rad), 0f, Mathf.Cos(c.heading * Mathf.Deg2Rad));
                        l.to = c.at + ahead * Mathf.Clamp(far + 0.9f, 3f, Spring + 1.4f);
                        l.bitten = false;
                        sound(roar, 0.9f);
                        break;
                    case Does.Leaps:
                    {
                        float u = Mathf.Clamp01(l.time / Flight);
                        var p = Vector3.Lerp(l.from, l.to, u);
                        p = town.Around(new Vector3(p.x, c.at.y + 0.1f, p.z), 0.5f);
                        p.y = Floor(p) + 4f * 0.85f * u * (1f - u);
                        c.at = p;
                        c.speed = 9f;
                        c.climb = Mathf.Lerp(-22f, 20f, u);
                        if (!l.bitten && prey != null && Far(prey.at, p) < Touch && Mathf.Abs(prey.at.y - p.y) < 1.7f) { l.bitten = true; Bites?.Invoke(Claws, p + new Vector3(0f, 0.8f, 0f)); }
                        if (u >= 1f) { Set(l, Does.Recovers); pause = Random.Range(0.5f, 1.3f); }
                        break;
                    }
                    case Does.Recovers:
                        Go(l, c.at, 0f, dt, l.time > 0.5f ? 220f : 0f, towards);
                        if (l.time > Rest) { Set(l, Does.Paces); if (prey != null) l.round = Mathf.Atan2(c.at.x - prey.at.x, c.at.z - prey.at.z); }
                        break;
                    case Does.Flees:
                        Go(l, c.at + (l.to - c.at).normalized * 5f, 10.5f, dt, 420f);
                        if (l.time > 9f || l.time > 3f && (prey == null || far > 75f)) { c.Remove(); all.RemoveAt(i); continue; }
                        break;
                }
                c.Pose(dt, true);
            }
        }

        static void Set(Lion l, Does does) { l.does = does; l.time = 0f; }

        // ------------------------------------------------------------ blows

        /// <summary>The nearest one that still has fight in it.</summary>
        public Vector3? Nearest(Vector3 p, float within)
        {
            Vector3? best = null;
            foreach (var l in all) if (l.does != Does.Flees && Far(l.body.at, p) < within) { within = Far(l.body.at, p); best = l.body.at; }
            return best;
        }

        /// <summary>Somebody swings at whatever is in front of them.</summary>
        /// <returns>Where it landed, or null.</returns>
        public Vector3? Struck(Vector3 at, float heading, float further, float hurt)
        {
            float a = heading * Mathf.Deg2Rad;
            var reach = at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (1.1f + further);
            Lion best = null;
            float least = 1.95f + further * 0.5f;
            foreach (var l in all) if (l.does != Does.Flees && Mathf.Abs(l.body.at.y - at.y) < 2.2f && Far(l.body.at, reach) < least) { least = Far(l.body.at, reach); best = l; }
            return best != null ? Hit(best, at, hurt) : (Vector3?)null;
        }

        /// <summary>A shot at the nearest one.</summary>
        public Vector3? Shot(Vector3 from, float within, float hurt)
        {
            Lion best = null;
            foreach (var l in all) if (l.does != Does.Flees && Far(l.body.at, from) < within) { within = Far(l.body.at, from); best = l; }
            return best != null ? Hit(best, from, hurt) : (Vector3?)null;
        }

        Vector3 Hit(Lion l, Vector3 from, float hurt)
        {
            var c = l.body;
            l.heart -= hurt;
            sound(yelp, 0.8f);
            var away = Flat(c.at) - Flat(from);
            away = away.sqrMagnitude > 0.01f ? away.normalized : Vector2.up;
            if (l.heart <= 0f)
            {
                // Away from whoever did that, and never back through the house.
                var q = farm.Local(c.at);
                var free = Flat(farm.Scene(new Vector3(-60f, 0f, q.z > 0f ? 45f : -45f))) - Flat(c.at);
                var way = (away + free.normalized * 1.6f).normalized;
                l.to = c.at + new Vector3(way.x, 0f, way.y) * 400f;
                Set(l, Does.Flees);
                sound(roar, 0.6f);
                pause = Mathf.Max(pause, 0.9f);
            }
            else if (l.does != Does.Leaps)
            {
                c.at = town.Around(c.at + new Vector3(away.x, 0.1f, away.y) * 0.45f, 0.55f);
                Set(l, Does.Recovers);
                l.time = 0.35f;
            }
            return c.at + new Vector3(0f, 0.75f, 0f);
        }
    }
}
