using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The fight with Orion Mascar outside his house, after the browser game's. First on foot, with a rifle and with what Thomas Hawthorne has given him: ten
    /// attacks, each of them once in a shuffled order before any comes again. Then the Mascar Frame comes down out of the sky, he climbs in, and there are ten more.
    /// Beaten in that as well he leaves for orbit, which is SpaceMascar.cs. The wanderer has a blade and no rifle here, so whatever brings him near
    /// or down to the ground leaves him open for a moment afterwards. This knows nothing of the place it happens in: whoever begins it says what the ground is like and
    /// what a blow does.
    /// </summary>
    public class MascarFight
    {
        public enum Does
        {
            Waits, Rests,
            Stalks, Holds, Fires, Charges, Butts, Lobs, Conjures, Leaps, Stamps, Pulls, Rains,
            Summons,
            Circles, Punches, Sweeps, Stomps, Barrages, Shoots, Dashes, Strafes, Dives, Spins, Hammers,
            Lifts, Gone
        }

        /// <summary>How near they come before it begins, and how far they can go before he turns back.</summary>
        public const float Near = 22f, Far = 130f;
        /// <summary>What there is to take away from him, and from the Frame.</summary>
        const float Afoot_ = 4800f, Hull_ = 5800f;
        const float Hull = 2.6f, Tau = Mathf.PI * 2f;
        static readonly Color Crimson = new Color(1f, 0.12f, 0.16f), Ember = new Color(1f, 0.44f, 0.24f), Amber = new Color(1f, 0.70f, 0.28f), Teal = new Color(0.50f, 0.94f, 0.88f);

        // ---- the place, and what becomes of it all
        /// <summary>The floor under a spot, and the top of whatever stands there.</summary>
        public Func<Vector3, Vector3> On, Over;
        /// <summary>The nearest spot with room for somebody so wide.</summary>
        public Func<Vector3, float, Vector3> Room;
        /// <summary>Nothing stands between two spots.</summary>
        public Func<Vector3, Vector3, bool> Sees;
        /// <summary>A blow meets the player: how hard, from where, and whether it is one of several quick ones.</summary>
        public Action<float, Vector3, bool> Hits;
        /// <summary>Moves the player.</summary>
        public Action<Vector3> Pulls;
        public Action<AudioClip, float> Sound;
        /// <summary>He says a line of this phase; the last one is whether he must.</summary>
        public Action<int, bool> Says;
        /// <summary>He is beaten on foot, or in the Frame. What is saved is saved here.</summary>
        public Action<int> Beaten;
        /// <summary>He has climbed into the Frame; the yellow has come off it; he has left.</summary>
        public Action Boards, Strips, Leaves;

        // ---- he
        public readonly PrologueActor man;
        readonly Transform rifle, under;
        public MascarFrame frame;
        public int phase;
        public Does does = Does.Waits;
        public float time, health, most, yaw;
        /// <summary>Where his feet are, or those of the Frame.</summary>
        public Vector3 at;
        /// <summary>Where he waits.</summary>
        public Vector3 post;
        /// <summary>Seconds for which the player cannot move.</summary>
        public float Held { get; private set; }
        /// <summary>For the camera. It is told once.</summary>
        public float TakeJolt() { float j = jolt; jolt = 0f; return j; }
        float jolt;

        /// <summary>From the first shot until he is gone.</summary>
        public bool On_ => does != Does.Waits && does != Does.Gone;
        /// <summary>They can hurt each other.</summary>
        public bool Fights => On_ && does != Does.Summons && does != Does.Lifts;
        public bool Open => does == Does.Rests;
        public float Left => most > 0f ? Mathf.Clamp01(health / most) : 1f;
        public int Level => Ranks(phase);
        /// <summary>His level in a phase. Below the one he has in Chapter IV he hits less hard and lasts less long, by the browser game's measure.</summary>
        public Func<int, int> Ranks = p => Taunts.Level[p];
        float Lasts => phase == 1 ? Afoot_ * (5000f + 150f * Level) / (5000f + 150f * Taunts.Level[1]) : Hull_ * (6500f + 190f * Level) / (6500f + 190f * Taunts.Level[2]);
        /// <summary>Metres between the Frame and the ground.</summary>
        public float Above => at.y - On(at).y;
        public Vector3 Heart => at + new Vector3(0f, phase == 1 ? 1.25f : MascarFrame.Chest, 0f);

        static readonly Does[][] Patterns =
        {
            null,
            new[] { Does.Holds, Does.Fires, Does.Charges, Does.Butts, Does.Lobs, Does.Conjures, Does.Leaps, Does.Stamps, Does.Pulls, Does.Rains },
            new[] { Does.Punches, Does.Sweeps, Does.Stomps, Does.Barrages, Does.Shoots, Does.Dashes, Does.Strafes, Does.Dives, Does.Spins, Does.Hammers }
        };
        /// <summary>What the Frame does with each of them, how long that takes, and the line that goes with it.</summary>
        static (string move, float seconds, int line) Move(Does what) => what switch
        {
            Does.Punches => (MascarFrame.Punch, 1.8f, 1), Does.Sweeps => (MascarFrame.Sweep, 2f, 7), Does.Stomps => (MascarFrame.Stomp, 2.4f, 11), Does.Barrages => (MascarFrame.Barrage, 2.6f, -1),
            Does.Shoots => (MascarFrame.Cannon, 2.6f, -1), Does.Dashes => (MascarFrame.Dash, 2f, 6), Does.Strafes => (MascarFrame.Strafe, 2.8f, 3), Does.Dives => (MascarFrame.Dive, 2.6f, 3),
            Does.Spins => (MascarFrame.Spin, 2.6f, -1), _ => (MascarFrame.Hammer, 2.4f, 7)
        };

        // Each is made here once, and that takes a moment
        readonly AudioClip alarm = Sounds.Alarm(), blast = Sounds.Blast(), clash = Sounds.Clash(), gunshot = Sounds.Gunshot(), hums = Sounds.Hum(), roars = Sounds.Jet(), flares = Sounds.Kindle(true), rings = Sounds.Parry(), swish = Sounds.Swing(), thud = Sounds.Thud(), warp = Sounds.Warp(), zap = Sounds.Zap();
        readonly List<Does> bag = new List<Does>();
        Does last;
        float next, up, pace, lasts, round, spun, folded, aim, seed;
        int struck, hurts;
        bool free;
        Vector3 from, to, other, me;
        Spot tell;
        readonly List<(Vector3 at, Spot tell)> falls = new List<(Vector3, Spot)>();
        int fell;

        float Blow => phase == 1 ? 26f * (28f + 0.8f * Level) / (28f + 0.8f * Taunts.Level[1]) : 30f * (34f + 0.8f * Level) / (34f + 0.8f * Taunts.Level[2]);
        float Shot => (phase == 1 ? 10f : 13f) * (12f + 0.5f * Level) / (12f + 0.5f * Taunts.Level[phase]);
        float Swift => Left < 0.35f ? 1.2f : 1f;

        public MascarFight(Transform under, PrologueActor man, Transform rifle)
        {
            this.under = under; this.man = man; this.rifle = rifle;
            wave = Streak.Begin(under, Crimson, Streak.Kind.Stripe, "Ring", Around);
            beacon = Streak.Begin(under, Crimson, Streak.Kind.Stripe, "Beacon");
            glow = Streak.Begin(under, Crimson, Streak.Kind.Ball, "Beacon light");
            foot = Streak.Begin(under, Crimson, Streak.Kind.Ward, "Foot of the beacon");
            shackle = Streak.Begin(under, Crimson, Streak.Kind.Ward, "Stasis");
            haze = Streak.Begin(under, Crimson, Streak.Kind.Ball, "Stasis light");
            impacts = Impacts.Begin();
        }

        /// <summary>He stands under his beacon and waits, on foot or in the Frame, with nothing taken from him.</summary>
        public void Awaits(Vector3 where, int as_)
        {
            Clean();
            phase = as_;
            post = at = On(where);
            does = Does.Waits;
            time = up = pace = Held = folded = 0f;
            most = health = Lasts;
            hurts = 0;
            bag.Clear();
            man.Calm();
            man.kneel = 0f;
            if (phase == 1) { man.gameObject.SetActive(true); frame?.Shown_(false); return; }
            man.gameObject.SetActive(false);
            Climbs();
            frame.Rest();
        }

        void Climbs()
        {
            frame ??= MascarFrame.Begin(under);
            frame.Shown_(true);
        }

        /// <summary>They have come, and it begins.</summary>
        public void Begins()
        {
            Set(phase == 1 ? Does.Stalks : Does.Circles);
            next = 1.6f;
            round = Angle(at - me);
            Sound(alarm, 0.5f);
        }

        void Set(Does what) { does = what; time = 0f; struck = 0; }

        /// <summary>What is in the air goes with him.</summary>
        public void Ends()
        {
            Clean();
            foreach (var s in new[] { wave, beacon, glow, foot, shackle, haze }) UnityEngine.Object.Destroy(s.gameObject);
            foreach (var s in spots) UnityEngine.Object.Destroy(s.look.gameObject);
            foreach (var s in sparks) { UnityEngine.Object.Destroy(s.a.gameObject); UnityEngine.Object.Destroy(s.b.gameObject); }
            if (impacts != null) UnityEngine.Object.Destroy(impacts.gameObject);
            if (frame != null) UnityEngine.Object.Destroy(frame.gameObject);
            if (rifle != null) UnityEngine.Object.Destroy(rifle.gameObject);
            if (man != null) UnityEngine.Object.Destroy(man.gameObject);
        }

        void Clean()
        {
            foreach (var s in spots) { s.on = false; s.look.Hide(); }
            foreach (var s in sparks) { s.left = 0f; s.a.Hide(); s.b.Hide(); }
            falls.Clear();
            tell = null;
            ringAt = -1f;
            wave.Hide(); shackle.Hide(); haze.Hide();
        }

        /// <summary>The scene was laid against another place.</summary>
        public void Shift(Func<Vector3, Vector3> move)
        {
            at = move(at); post = move(post); from = move(from); to = move(to); other = move(other); me = move(me); ringMid = move(ringMid);
            foreach (var s in spots) s.at = move(s.at);
            foreach (var s in sparks) { s.from = move(s.from); s.to = move(s.to); }
            for (int i = 0; i < falls.Count; i++) falls[i] = (move(falls[i].at), falls[i].tell);
        }

        // ------------------------------------------------------------ small things

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Angle(Vector3 way) => Mathf.Atan2(way.x, way.z);
        static Vector3 Way(float radians) => new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians));
        Vector3 Ahead => Way(yaw * Mathf.Deg2Rad);
        float Gap => (Flat(me) - Flat(at)).magnitude;
        /// <summary>From him to the player, along the ground.</summary>
        Vector3 Towards { get { var w = me - at; w.y = 0f; return w.sqrMagnitude > 0.01f ? w.normalized : Ahead; } }

        void Face(float quick, Vector3 at_, float dt) => yaw = Mathf.LerpAngle(yaw, Angle(at_ - at) * Mathf.Rad2Deg, Mathf.Min(1f, dt * quick));

        /// <summary>On foot, as far as there is room.</summary>
        void Walks(Vector3 way, float speed, float dt)
        {
            var there = Room(at + way * (speed * dt), 0.45f);
            at = On(new Vector3(there.x, at.y, there.z));
            pace = speed;
            man.stray = Mathf.DeltaAngle(yaw, Angle(way) * Mathf.Rad2Deg);
        }

        /// <summary>The Frame goes there through the air, and never through the ground.</summary>
        void Flies(Vector3 there, float speed, float dt)
        {
            at = Vector3.MoveTowards(at, there, speed * dt);
            at.y = Mathf.Max(at.y, On(at).y);
        }

        void Booms(Vector3 where, float reach, float raw, Color colour, float loud = 0.7f)
        {
            where = On(where);
            Blasts(where, reach, colour);
            float far = (Flat(me) - Flat(where)).magnitude;
            Sound(blast, loud / (1f + far * far / 900f));
            jolt = Mathf.Max(jolt, 0.6f / (1f + far * far / 140f));
            if (far < reach && me.y - where.y < 2.4f) Hits(raw, where, false);
        }

        // ------------------------------------------------------------ what is drawn: circles on the ground, a ring that rolls out, bolts and blasts

        class Spot { public Streak look; public Vector3 at; public float reach, age; public bool on; }
        class Spark { public Streak a, b; public int kind; public Vector3 from, to; public float left, lasts, wide, high; public Action lands; }
        const int Around = 56, Line = 0, Blast = 1, Lob = 2, Beam = 3, Orb = 4;
        readonly List<Spot> spots = new List<Spot>();
        readonly List<Spark> sparks = new List<Spark>();
        readonly Streak wave, beacon, glow, foot, shackle, haze;
        readonly Vector3[] ring = new Vector3[Around + 1];
        readonly Impacts impacts;
        Vector3 ringMid;
        float ringAt = -1f;

        /// <summary>Something is going to happen there.</summary>
        Spot Warns(Vector3 where, float reach)
        {
            var s = spots.Find(o => !o.on);
            if (s == null) spots.Add(s = new Spot { look = Streak.Begin(under, Crimson, Streak.Kind.Ward, "Where it lands") });
            s.on = true; s.at = On(where); s.reach = reach; s.age = 0f;
            return s;
        }
        void Clears(ref Spot s) { if (s != null) { s.on = false; s.look.Hide(); s = null; } }
        void ClearsAll() { foreach (var s in spots) if (s.on) { s.on = false; s.look.Hide(); } falls.Clear(); tell = null; }

        Spark Throws(int kind, Color colour, Vector3 a, Vector3 b, float lasts_, float wide, Action lands = null, float high = 0f)
        {
            var s = sparks.Find(o => o.left <= 0f);
            if (s == null) sparks.Add(s = new Spark { a = Streak.Begin(under, colour, Streak.Kind.Ball, "Spark"), b = Streak.Begin(under, colour, Streak.Kind.Stripe, "Trail") });
            s.a.Colour(colour); s.b.Colour(colour);
            s.kind = kind; s.from = a; s.to = b; s.left = s.lasts = lasts_; s.wide = wide; s.lands = lands; s.high = high;
            return s;
        }

        void Blasts(Vector3 where, float reach, Color colour)
        {
            Throws(Blast, colour, where + Vector3.up * 0.6f, where, 0.45f, reach);
            impacts.Break(where + Vector3.up * 0.3f);
        }

        void Draws(float dt)
        {
            foreach (var s in spots)
            {
                if (!s.on) continue;
                s.age += dt;
                // Along the ground, also where that is not level
                Vector3 e = On(s.at + new Vector3(s.reach, 0f, 0f)), w = On(s.at - new Vector3(s.reach, 0f, 0f)), n = On(s.at + new Vector3(0f, 0f, s.reach)), z = On(s.at - new Vector3(0f, 0f, s.reach));
                var normal = Vector3.Cross(n - z, e - w).normalized;
                float light = Mathf.Clamp01(s.age * 5f) * (0.75f + 0.35f * Mathf.Sin(Time.time * 18f));
                var mid = s.at + normal * 0.11f;
                if (normal.y > 0.9995f || normal.y < 0.6f) s.look.Flat(mid, s.reach * 2.3f, Time.time * 24f, light); else s.look.Facing(mid, normal, s.reach * 2.3f, Time.time * 24f, light);
            }
            foreach (var s in sparks)
            {
                if (s.left <= 0f) continue;
                s.left -= dt;
                float u = Mathf.Clamp01(1f - s.left / s.lasts);
                switch (s.kind)
                {
                    case Line: s.b.Between(s.from, s.to, s.wide, 2.4f * (1f - u)); break;
                    case Blast: s.a.Around(s.from, s.wide * (1f + 1.1f * u), 2.2f * (1f - u) * (1f - u)); break;
                    case Beam: s.b.Between(s.from, s.to, s.wide * (1f - 0.6f * u), 2.8f * (1f - u)); break;
                    case Lob:
                        var p = Vector3.Lerp(s.from, s.to, u) + Vector3.up * (s.high * 4f * u * (1f - u));
                        var q = Vector3.Lerp(s.from, s.to, u - 0.09f) + Vector3.up * (s.high * 4f * (u - 0.09f) * (1.09f - u));
                        s.a.Around(p, s.wide, 1.8f); s.b.Between(q, p, s.wide * 0.4f, 1.1f);
                        break;
                    case Orb:
                        // It follows whoever it is meant for, but not quickly
                        s.from = Vector3.MoveTowards(s.from, me + new Vector3(0f, 1f, 0f), 6.5f * dt);
                        s.a.Around(s.from, s.wide * (1f + 0.12f * Mathf.Sin(Time.time * 21f)), 1.7f);
                        if ((me + new Vector3(0f, 1f, 0f) - s.from).magnitude < 1.2f) { s.left = 0f; if (Fights) Hits(Shot, s.from, false); }
                        else if (On(s.from).y > s.from.y + 0.2f) s.left = 0f;
                        if (s.left <= 0f) { impacts.Hit(s.from, Vector3.up, Crimson, 0.8f); Throws(Blast, Crimson, s.from, s.from, 0.3f, 1.4f); }
                        break;
                }
                if (s.left > 0f) continue;
                s.a.Hide(); s.b.Hide();
                var lands = s.lands; s.lands = null;
                lands?.Invoke();
                break;      // whatever came of it may have changed the list; the others go on in the next frame
            }
            impacts.Tick(dt);

            // Where he waits, for everybody to see
            float beats = 0.75f + 0.30f * Mathf.Sin(Time.time * 3f), lit = Mathf.MoveTowards(beaconed, does is Does.Gone ? 0f : 1f, dt);
            beaconed = lit;
            beacon.Between(post, post + Vector3.up * 70f, 1.5f, lit * beats);
            glow.Around(post + Vector3.up * 0.8f, 5f, lit * 0.32f * beats);
            foot.Flat(post + Vector3.up * 0.12f, 6.4f, Time.time * 14f, lit * 0.55f * beats);

            // The stasis around the player
            if (Held > 0f)
            {
                float k = Mathf.Clamp01(Held * 3f);
                shackle.Flat(me + Vector3.up * (0.2f + 1.5f * Mathf.PingPong(Time.time * 1.3f, 1f)), 2.4f, Time.time * 160f, 1.2f * k);
                haze.Around(me + Vector3.up * 1f, 3f, 0.35f * k);
            }
            else { shackle.Hide(); haze.Hide(); }
        }
        float beaconed;

        /// <summary>A ring on the ground, so far out.</summary>
        void Rolls(Vector3 mid, float reach, Color colour, float bright)
        {
            for (int i = 0; i <= Around; i++) ring[i] = On(mid + Way(i * Tau / Around) * reach) + Vector3.up * 0.25f;
            wave.Colour(colour);
            wave.Along(ring, 0.9f, bright);
        }

        // ------------------------------------------------------------ every frame

        /// <param name="where">The player's feet.</param>
        /// <param name="rolls">They are rolling or hopping out of the way.</param>
        /// <param name="live">They can do as they like, so time may run against them.</param>
        public void Tick(float dt, Vector3 where, bool rolls, bool live)
        {
            me = where;
            if (does == Does.Gone) { Draws(dt); return; }
            time += dt;
            pace = 0f;
            man.stray = 0f;
            Held = Mathf.Max(0f, Held - dt);
            switch (does)
            {
                case Does.Waits: Face(3f, me, dt); if (phase == 2) frame.jets = 0.12f; break;
                case Does.Summons: Summoned(dt); break;
                case Does.Lifts: Lifted(dt); break;
                default:
                    // Whoever has just opened a map is left alone
                    if (!live) { time -= dt; break; }
                    next -= dt;
                    if (phase == 1) Afoot(dt, rolls); else Armoured(dt);
                    break;
            }
            Stands(dt);
            Draws(dt);
        }

        void Stands(float dt)
        {
            if (man.gameObject.activeSelf)
            {
                bool arms = does is Does.Waits or Does.Holds && folded >= 0f && !(does == Does.Holds && time > 2.3f);
                man.ground = at + new Vector3(0f, up, 0f);
                man.yaw = yaw;
                man.pace = pace;
                man.airborne = up > 0.05f;
                man.climb = does == Does.Leaps ? time < 1.1f ? 3f : -3f : 0f;
                man.huddle = Mathf.MoveTowards(man.huddle, arms ? 1f : 0f, dt * 5f);
                aim = Mathf.MoveTowards(aim, arms || does is Does.Summons or Does.Butts ? 0f : does is Does.Fires or Does.Pulls or Does.Conjures ? 1f : 0.45f, dt * 5f);
                man.raise = aim;
                man.leftArm = does is Does.Pulls or Does.Conjures ? (new Vector3(-84f, 0f, 6f), new Vector3(-8f, 0f, 0f), Mathf.MoveTowards(man.leftArm.much, 1f, dt * 6f))
                    : (new Vector3(-64f, 0f, 26f), new Vector3(-40f, 0f, 0f), Mathf.MoveTowards(man.leftArm.much, arms || does is Does.Summons or Does.Butts ? 0f : 0.8f, dt * 6f));
                man.Pose(dt);
                if (man.Stepped) Sound(thud, 0.05f);
                if (rifle != null)
                {
                    bool shown = man.huddle < 0.4f;
                    if (rifle.gameObject.activeSelf != shown) rifle.gameObject.SetActive(shown);
                    if (shown) rifle.SetPositionAndRotation(man.Palm, Quaternion.Euler(0f, yaw, 0f) * Quaternion.Slerp(Quaternion.Euler(28f, -40f, 0f), Quaternion.Euler(-3f, 0f, 0f), Mathf.InverseLerp(0.45f, 1f, aim)));
                }
            }
            else if (rifle != null && rifle.gameObject.activeSelf) rifle.gameObject.SetActive(false);
            if (frame == null || !frame.gameObject.activeSelf) return;
            frame.transform.SetPositionAndRotation(does == Does.Summons ? other : at, Quaternion.Euler(0f, yaw, does == Does.Circles ? Mathf.Sin(Time.time * 1.3f) * 3.5f : 0f));
            frame.Tick(dt);
        }

        /// <summary>The next attack: each once, in an order nobody knows, before any comes again; and never the same twice running.</summary>
        Does Draw()
        {
            if (bag.Count == 0)
            {
                foreach (var d in Patterns[phase]) bag.Insert(Random.Range(0, bag.Count + 1), d);
                if (bag[0] == last) { bag.RemoveAt(0); bag.Add(last); }
            }
            last = bag[0];
            bag.RemoveAt(0);
            return last;
        }

        /// <summary>Back to walking or flying round them. After what brought him near he has to get his breath back first.</summary>
        void Back(float pause, float open = 0f)
        {
            ClearsAll();
            ringAt = -1f;
            wave.Hide();
            frame?.Rest();
            up = 0f;
            next = pause / Swift;
            lasts = open;
            round = Angle(at - me);
            Set(open > 0f ? Does.Rests : phase == 1 ? Does.Stalks : Does.Circles);
        }

        // ------------------------------------------------------------ on foot

        void Afoot(float dt, bool rolls)
        {
            float d = Gap, swift = Swift;
            var way = Towards;
            switch (does)
            {
                case Does.Rests:
                    Face(2f, me, dt);
                    man.hunch = Mathf.MoveTowards(man.hunch, time < lasts - 0.25f ? 16f : 0f, dt * 90f);
                    if (time > lasts) { man.hunch = 0f; Set(Does.Stalks); }
                    break;

                case Does.Stalks:   // nine metres is where a rifle is at its best
                    Face(7f, me, dt);
                    if (d > 12f) Walks(way, 4.6f * swift, dt);
                    else if (d < 5f) Walks(-way, 3.6f, dt);
                    else Walks(Vector3.Cross(Vector3.up, way) * (Mathf.Sin(time * 0.9f + seed) > 0f ? 1f : -1f), 2.4f, dt);
                    if (next <= 0f) Attacks(Draw());
                    break;

                case Does.Holds:    // his arms folded: a red ring rolls out, and whoever is still inside at the end cannot move
                {
                    Face(4f, me, dt);
                    float k = Mathf.Clamp01((time - 0.5f) / 1.1f);
                    if (struck == 0) Rolls(at, 0.5f + 11f * k, Crimson, 1.5f * Mathf.Clamp01(time * 3f));
                    if (struck == 0 && k >= 1f)
                    {
                        struck = 1;
                        wave.Hide();
                        Blasts(at + Vector3.up * 1.2f, 3f, Crimson);
                        Sound(zap, 0.8f);
                        if (d < 11.5f && !rolls && Mathf.Abs(me.y - at.y) < 4f) { Held = 1.9f; Hits(3f, at, true); Sound(hums, 0.7f); }
                    }
                    if (time > 2.3f) { if (Held > 0f) { free = true; Set(Does.Fires); } else Back(0.8f); }
                    break;
                }

                case Does.Fires:    // four shots, or six that cannot miss
                {
                    Face(10f, me, dt);
                    int n = free ? 6 : 4;
                    if (struck < n && time > 0.35f + struck * 0.16f)
                    {
                        struck++;
                        Vector3 muzzle = man.Palm + Ahead * 0.55f + Vector3.up * 0.04f, goal = me + new Vector3(0f, 1.1f, 0f);
                        bool clear = Sees(muzzle, goal), meets = clear && (free || Random.value < 0.35f && !rolls);
                        if (!meets) goal += Vector3.Cross(Vector3.up, way) * (Random.value < 0.5f ? 1f : -1f) * Random.Range(0.5f, 1.1f) + way * 9f + Vector3.up * Random.Range(-0.2f, 0.6f);
                        Throws(Line, Crimson, muzzle, goal, 0.12f, 0.10f);
                        impacts.Hit(muzzle, Ahead, Ember, 0.35f);
                        Sound(gunshot, 0.45f);
                        if (meets) Hits(Shot, at, true);
                    }
                    if (time > 0.9f + n * 0.16f) Back(Random.Range(1.6f, 2.4f));
                    break;
                }

                case Does.Charges:  // shoulder first, down the line he has marked
                    if (time < 0.8f) { Face(6f, to, dt); break; }
                    Walks((to - from).normalized, 22f, dt);
                    pace = 9f;
                    if (struck == 0 && d < 2.3f) { struck = 1; Hits(Blow, at, false); Sound(thud, 0.9f); jolt = 0.5f; }
                    if (time > 1.6f) Back(Random.Range(1.4f, 2f), 1.1f);
                    break;

                case Does.Butts:    // the butt of the rifle
                    Face(9f, me, dt);
                    if (tell == null && struck == 0) { tell = Warns(at + way * 1.8f, 2.4f); man.Attack(0.7f / swift - 0.25f); }
                    if (struck == 0 && time > 0.7f / swift) { struck = 1; Clears(ref tell); Sound(swish, 0.7f); if (d < 3.8f) { Hits(Blow, at, false); Sound(thud, 0.8f); } }
                    if (time > 1.3f / swift) Back(Random.Range(1.2f, 1.7f), 0.8f);
                    break;

                case Does.Lobs:     // a grenade, to where they stood
                    Face(8f, me, dt);
                    if (struck == 0 && time > 0.45f) { struck = 1; Throws(Lob, Ember, man.Palm, to + Vector3.up * 0.2f, 1.15f, 0.55f, () => { ClearsAll(); Booms(to, 4f, Blow, Ember); }, 3.4f); Sound(swish, 0.5f); }
                    if (time > 2f) Back(Random.Range(1.3f, 1.9f));
                    break;

                case Does.Conjures: // three red lights that follow them
                    Face(6f, me, dt);
                    if (struck < 3 && time > 0.15f + struck * 0.22f)
                    {
                        var out_ = Way(yaw * Mathf.Deg2Rad + (struck - 1) * 0.7f);
                        Throws(Orb, Crimson, at + out_ * 1.2f + Vector3.up * 1.6f, at, 4.2f, 1.1f);
                        struck++;
                        Sound(flares, 0.45f);
                    }
                    if (time > 1.4f) Back(Random.Range(2f, 2.8f));
                    break;

                case Does.Leaps:    // onto them
                {
                    float k = Mathf.Clamp01((time - 0.8f) / 0.6f);
                    if (time < 0.8f) { Face(7f, to, dt); man.squash = Mathf.Max(man.squash, 0.5f); }
                    else if (k < 1f) { at = On(new Vector3(Mathf.Lerp(from.x, to.x, k), Mathf.Max(from.y, to.y), Mathf.Lerp(from.z, to.z, k))); up = Mathf.Sin(k * Mathf.PI) * 5f; }
                    else if (struck == 0) { struck = 1; up = 0f; man.squash = 1f; ClearsAll(); Booms(at, 4f, Blow * 1.1f, Crimson, 0.5f); Sound(thud, 1f); }
                    if (time > 2f) Back(Random.Range(1.4f, 2f), 1.1f);
                    break;
                }

                case Does.Stamps:   // a ring of force across the ground; one can roll through it
                    Face(4f, me, dt);
                    if (time < 0.6f) man.squash = Mathf.Max(man.squash, time);
                    Quakes(0.6f, 11f, 1.1f, Blow * 0.8f, Ember, d);
                    if (time > 2.3f) Back(Random.Range(1.3f, 1.8f), 0.9f);
                    break;

                case Does.Pulls:    // he reaches out, and they come to him
                    Face(8f, me, dt);
                    if (time > 0.4f && time < 1.5f && d > 2.6f && Sees(at + Vector3.up * 1.3f, me + Vector3.up * 1.1f))
                    {
                        Pulls(-way * (7.5f * dt));
                        if ((spun -= dt) <= 0f) { spun = 0.12f; Throws(Line, Crimson, at + Vector3.up * 1.4f, me + Vector3.up * 1.1f, 0.2f, 0.35f); }
                    }
                    if (struck == 0 && time > 0.4f) { struck = 1; Sound(warp, 0.5f); }
                    if (time > 1.5f) Set(Does.Butts);
                    break;

                case Does.Rains:    // Terra Imperia's guns, from orbit
                    Face(4f, me, dt);
                    if (Falls(1.3f, 0.22f, 2.6f, Blow * 0.8f) && time > 1.3f + 6 * 0.22f + 0.3f) Back(Random.Range(1.6f, 2.2f));
                    break;
            }
        }

        void Attacks(Does what)
        {
            var way = Towards;
            float d = Gap;
            if (what == Does.Butts && d > 5f) what = Does.Charges;
            Set(what);
            free = false;
            seed = Random.value * 6f;
            from = at;
            to = me;
            switch (what)
            {
                case Does.Charges: to = at + way * 18f; for (int k = 1; k <= 5; k++) Warns(at + way * (k * 3.4f), 1.6f); break;
                case Does.Lobs: Warns(to, 4f); break;
                case Does.Leaps: to = On(Room(me, 0.6f)); Warns(to, 4f); Sound(swish, 0.6f); break;
                case Does.Rains: Scatters(6, i => i == 0 ? 0f : Random.Range(3f, 8f), 2.6f); Says(6, false); break;
            }
            if (what == Does.Holds) Says(7, false); else if (what is Does.Charges or Does.Stamps) Says(1, false);
        }

        /// <summary>So many places around the player where something is going to come down.</summary>
        void Scatters(int many, Func<int, float> far, float reach)
        {
            falls.Clear();
            fell = 0;
            for (int i = 0; i < many; i++)
            {
                var p = On(me + Way(i * Tau / many + Random.value) * far(i));
                falls.Add((p, Warns(p, reach)));
            }
        }

        /// <summary>It comes down, one place after another. True once all of it has.</summary>
        bool Falls(float begins, float each, float reach, float raw, bool beams = true)
        {
            if (fell < falls.Count && time > begins + fell * each)
            {
                var (p, s) = falls[fell++];
                s.on = false; s.look.Hide();
                if (beams) Throws(Beam, Crimson, p + new Vector3(6f, 80f, 3f), p, 0.35f, 1.6f);
                Booms(p, reach, raw, Ember, 0.55f);
            }
            return fell >= falls.Count;
        }

        /// <summary>He stamps, and a ring rolls out from him.</summary>
        void Quakes(float when, float speed, float band, float raw, Color colour, float d)
        {
            if (ringAt < 0f)
            {
                if (time < when) return;
                ringAt = time;
                ringMid = On(at);
                Blasts(ringMid, phase == 1 ? 1.8f : 3.4f, colour);
                Sound(thud, 1f); Sound(blast, 0.4f);
                jolt = Mathf.Max(jolt, 0.6f);
            }
            float reach = (time - ringAt) * speed;
            Rolls(ringMid, Mathf.Max(0.3f, reach), colour, 1.6f * Mathf.Clamp01((26f - reach) / 6f));
            if (struck == 0 && Mathf.Abs((Flat(me) - Flat(ringMid)).magnitude - reach) < band * 0.5f && me.y - ringMid.y < 2.2f) { struck = 1; Hits(raw, ringMid, false); }
        }

        // ------------------------------------------------------------ in the Frame

        /// <summary>Down at the ground beside them, so far off.</summary>
        Vector3 Beside(float far, float high) => On(Room(me - Towards * far, 1.6f)) + Vector3.up * high;
        Vector3 Ring(float reach, float high) { var p = me + Way(round) * reach; return Over(p) + Vector3.up * high; }

        void Armoured(float dt)
        {
            float d = Gap, swift = Swift, k = lasts > 0f ? time / lasts : 0f;
            frame.jets = Mathf.Clamp01(0.3f + Above / 6f * 0.7f);
            switch (does)
            {
                case Does.Rests:    // down on its feet, with its jets gone cold
                    Flies(On(at), 14f, dt);
                    Face(1.2f, me, dt);
                    frame.jets = 0f;
                    if (time > lasts) Set(Does.Circles);
                    return;

                case Does.Circles:
                    round += dt * 0.55f * swift;
                    Flies(Ring(14f, 4.5f), 16f * swift, dt);
                    Face(4f, me, dt);
                    if (next <= 0f) Launches(Draw());
                    return;

                case Does.Punches:  // straight in, fist first
                    Face(8f, to, dt);
                    if (k < 0.5f) Flies(On(to - (to - from).normalized * 2.2f) + Vector3.up * 0.6f, 26f, dt);
                    if (struck == 0 && k > 0.5f) { struck = 1; ClearsAll(); Booms(to, 2.8f, Blow, Amber); }
                    break;

                case Does.Sweeps:   // both claws, all the way round in front of it
                    Face(6f, me, dt);
                    Flies(to + Vector3.up, 22f, dt);
                    if (tell == null && struck == 0 && k > 0.25f) tell = Warns(at + Ahead * 3.5f, 5.5f);
                    if (tell != null) tell.at = On(at + Ahead * 3.5f);
                    if (struck == 0 && k > 0.55f)
                    {
                        struck = 1;
                        Clears(ref tell);
                        Sound(swish, 1f); Sound(clash, 0.5f);
                        Blasts(On(at + Ahead * 3.5f) + Vector3.up, 3.2f, Amber);
                        if (d < 7f && Vector3.Dot(Towards, Ahead) > -0.2f) Hits(Blow, at, false);
                    }
                    break;

                case Does.Stomps:
                    Face(4f, me, dt);
                    if (k < 0.4f) Flies(to, 24f, dt); else Flies(On(at), 24f, dt);
                    Quakes(0.45f * lasts, 13f, 1.2f, Blow * 0.9f, Amber, d);
                    break;

                case Does.Barrages: // eight missiles from its shoulders
                    round += dt * 0.55f * swift;
                    Flies(Ring(15f, 6f), 12f, dt);
                    Face(6f, me, dt);
                    if (struck < falls.Count && k > 0.18f + struck * 0.045f)
                    {
                        var goal = falls[struck].at;
                        var out_ = frame.Shoulder(struck % 2 == 0 ? -1 : 1);
                        Throws(Lob, Amber, out_, goal, Mathf.Max(0.12f, (0.35f + struck * 0.07f - k) * lasts), 0.7f, null, 7f);
                        struck++;
                        Sound(roars, 0.3f);
                    }
                    Falls(0.35f * lasts, 0.07f * lasts, 2.2f, Shot * 1.6f, false);
                    break;

                case Does.Shoots:   // five bolts, each to where they are
                    round += dt * 0.55f * swift;
                    Flies(Ring(16f, 5f), 10f, dt);
                    Face(8f, me, dt);
                    if (struck < 5 && k > 0.3f + struck * 0.1f)
                    {
                        var hand = frame.Hand(struck % 2 == 0 ? -1 : 1);
                        var goal = me + new Vector3(0f, 0.9f, 0f);
                        struck++;
                        bool clear = Sees(hand, goal);
                        var mark = Warns(me, 1.7f);
                        Throws(Lob, Teal, hand, goal, Mathf.Max(0.28f, (goal - hand).magnitude / 42f), 0.9f, () =>
                        {
                            mark.on = false; mark.look.Hide();
                            Blasts(goal, 1.7f, Teal);
                            Sound(blast, 0.3f);
                            if (Fights && clear && (Flat(me) - Flat(goal)).magnitude < 1.7f && Mathf.Abs(me.y + 0.9f - goal.y) < 2f) Hits(Shot * 1.2f, at, false);
                        });
                        Sound(zap, 0.6f);
                    }
                    break;

                case Does.Dashes:   // straight through where they were
                    Face(10f, to, dt);
                    if (k < 0.35f) { Flies(On(from) + Vector3.up * 1.2f, 10f, dt); break; }
                    frame.jets = 1f;
                    Flies(Over(to) + Vector3.up * 1.2f, 34f, dt);
                    if (struck == 0 && d < 2.8f && Above < 3f) { struck = 1; Hits(Blow, at, false); jolt = 0.5f; Sound(thud, 1f); }
                    break;

                case Does.Strafes:  // across them, and the ground goes up behind it
                {
                    frame.jets = 1f;
                    if (k < 0.3f) { Face(6f, to, dt); Flies(Over(from) + Vector3.up * 7f, 30f, dt); break; }
                    float u = Mathf.Clamp01((k - 0.3f) / 0.6f);
                    var on = Over(Vector3.Lerp(from, to, u)) + Vector3.up * 6f;
                    at = new Vector3(on.x, Mathf.Max(at.y - dt * 4f, on.y), on.z);
                    Face(8f, to + (to - from), dt);
                    if (fell < falls.Count && u > (fell + 0.5f) / falls.Count) { int was = fell; Throws(Line, Teal, Heart, falls[was].at, 0.16f, 0.5f); Falls(0f, 0f, 2.4f, Shot * 1.7f, false); }
                    break;
                }

                case Does.Dives:    // up, and down on top of them
                    Face(5f, to, dt);
                    frame.jets = 1f;
                    if (k < 0.45f) Flies(On(to) + Vector3.up * 20f, 30f, dt); else Flies(On(to), 48f, dt);
                    if (struck == 0 && k > 0.62f) { struck = 1; at = On(to); ClearsAll(); Booms(to, 4.6f, Blow * 1.2f, Amber, 0.9f); Sound(thud, 1f); jolt = 1f; }
                    break;

                case Does.Spins:    // in close, and everything within its reach is thrown back
                    if (k < 0.3f) { Flies(to + Vector3.up * 1.2f, 22f, dt); Face(6f, me, dt); break; }
                    yaw += dt * 800f;
                    tell ??= Warns(at, 5f);
                    if ((spun -= dt) <= 0f && k < 0.9f) { spun = 0.4f; Sound(swish, 0.8f); Blasts(On(at) + Vector3.up * 2f, 2.4f, Amber); if (d < 5f) Hits(Shot, at, true); }
                    break;

                case Does.Hammers:  // both fists, twice
                {
                    if (k < 0.3f) { Flies(to, 22f, dt); Face(6f, me, dt); break; }
                    if (tell == null && struck < 2) tell = Warns(at + Ahead * 3.2f, 3.2f);
                    if (struck < 2) { Face(3f, me, dt); tell.at = On(at + Ahead * 3.2f); }
                    if (struck < 2 && k > (struck == 0 ? 0.5f : 0.78f)) { struck++; Sound(thud, 1f); jolt = Mathf.Max(jolt, 0.6f); Booms(tell.at, 3.2f, Blow * 0.8f, Amber); if (struck == 2) Clears(ref tell); }
                    break;
                }
            }
            if (k < 1f) return;
            // Whatever has brought it down to them leaves it standing there
            float open = does switch { Does.Punches => 2.4f, Does.Sweeps => 2f, Does.Stomps => 2.2f, Does.Dashes => 1.5f, Does.Dives => 3f, Does.Spins => 2.8f, Does.Hammers => 2.4f, _ => 0f };
            Back(Random.Range(1.5f, 2.3f), open);
        }

        void Launches(Does what)
        {
            var way = Towards;
            var (move, seconds, line) = Move(what);
            Set(what);
            from = at;
            to = me;
            spun = 0f;
            lasts = seconds / Swift;
            frame.Play(move, lasts);
            if (line >= 0) Says(line, false);
            switch (what)
            {
                case Does.Punches: Warns(to, 2.6f); break;
                case Does.Dives: Warns(to, 4.6f); break;
                case Does.Sweeps: to = Beside(4.5f, 0f); break;
                case Does.Stomps: to = Beside(8f, 0f); break;
                case Does.Spins: to = Beside(3f, 0f); break;
                case Does.Hammers: to = Beside(5f, 0f); break;
                case Does.Barrages: Scatters(8, i => i < 2 ? Random.value * 1.5f : Random.Range(2f, 9f), 2.2f); break;
                case Does.Dashes:
                    to = me + way * 14f;
                    for (int i = 0; i <= 6; i++) Warns(Vector3.Lerp(at, to, i / 6f), 1.8f);
                    break;
                case Does.Strafes:
                    var side = Vector3.Cross(Vector3.up, way) * (Random.value < 0.5f ? 2f : -2f);
                    from = me - way * 16f + side; to = me + way * 16f;
                    falls.Clear(); fell = 0;
                    for (int i = 0; i < 7; i++) { var p = On(Vector3.Lerp(from, to, (i + 0.5f) / 7f)); falls.Add((p, Warns(p, 2.4f))); }
                    break;
            }
        }

        // ------------------------------------------------------------ from one to the next

        /// <summary>The player strikes at him.</summary>
        /// <param name="reach">How far their weapon reaches beyond their arm.</param>
        /// <returns>Where it met him, or null.</returns>
        public Vector3? Struck(Vector3 by, float heading, float reach, float much)
        {
            if (!Fights || health <= 0f || up > 1.4f) return null;
            float a = heading * Mathf.Deg2Rad;
            var hand = Flat(by) + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (1.1f + reach);
            float within = (phase == 1 ? 1.7f : Hull + 0.9f) + reach * 0.5f, high = phase == 1 ? 2.2f : 3.2f;
            if ((Flat(at) - hand).magnitude > within || Mathf.Abs(at.y - by.y) > high) return null;
            var met = phase == 1 ? at + Vector3.up * 1.2f : at + (by - at).normalized * 1.3f + Vector3.up * 1.6f;
            Hurts(much, met);
            return met;
        }

        public void Hurts(float much, Vector3 met)
        {
            if (!Fights || health <= 0f) return;
            health -= much * (Open ? 1.25f : 1f);
            var out_ = (me - at).normalized;
            impacts.Hit(met, out_, phase == 1 ? Crimson : Amber, 1f);
            if (phase == 1 && does is Does.Stalks or Does.Rests) man.Flinch();
            if (health <= 0f) { Falls_(); return; }
            // It hurts
            if (Left >= 0.75f - 0.25f * hurts || hurts > 2) return;
            Says(phase == 1 ? hurts == 0 ? 5 : 2 : new[] { 5, 12, 14 }[hurts], false);
            hurts++;
        }

        /// <summary>Somebody else's bolt, from a rifle. It does not stagger him, and nobody shoots him down in the middle of a leap.</summary>
        public void Shot_at(Vector3 from_, Vector3 goal, Color colour, float much)
        {
            Throws(Line, colour, from_, goal, 0.12f, 0.08f);
            impacts.Hit(from_, (goal - from_).normalized, colour, 0.3f);
            if (much <= 0f || !Fights || health <= 0f) return;
            impacts.Hit(goal, (from_ - goal).normalized, colour, 0.5f);
            health = Mathf.Max(up > 1.4f ? 1f : 0f, health - much * (Open ? 1.25f : 1f));
            if (health <= 0f) Falls_();
        }

        /// <summary>He has brought the player down, but there are others: he goes on with what he has left.</summary>
        public void Goes_on()
        {
            if (!Fights) return;
            Clean();
            Held = 0f;
            Back(1.2f);
        }

        void Falls_()
        {
            health = 0f;
            Clean();
            frame?.Rest();
            Held = up = 0f;
            Sound(thud, 1f);
            jolt = 0.6f;
            man.hunch = 0f;
            man.Calm();
            if (phase == 1)
            {
                Set(Does.Summons);
                // It comes down beside him
                from = On(Room(at + Quaternion.Euler(0f, yaw, 0f) * new Vector3(3.4f, 0f, -1f), 2.2f));
                other = from + Vector3.up * 90f;
                Climbs();
                frame.jets = 1f;
                Beaten?.Invoke(1);
            }
            else { Set(Does.Lifts); Beaten?.Invoke(2); }
        }

        /// <summary>Beaten on foot, he goes down on one knee; and the Mascar Frame comes down out of the sky.</summary>
        void Summoned(float dt)
        {
            man.kneel = Mathf.MoveTowards(man.kneel, time < 1.7f ? 1f : 0f, dt * 3f);
            float k = Mathf.Clamp01(time / 1.2f);
            other = from + Vector3.up * (90f * (1f - k) * (1f - k));
            if (struck == 0 && k >= 1f)
            {
                struck = 1;
                Blasts(from, 6f, Amber);
                Sound(blast, 1f);
                jolt = 1.4f;
                frame.jets = 0.1f;
                frame.Play(MascarFrame.Stomp, 2f);
            }
            if (time > 1.7f && struck == 1) { up = Mathf.Sin(Mathf.Clamp01((time - 1.7f) / 0.6f) * Mathf.PI * 0.5f) * 3.4f; at = On(Vector3.MoveTowards(at, new Vector3(from.x, at.y, from.z), dt * 7f)); }
            if (struck == 1 && time > 2.3f)
            {
                struck = 2;
                Blasts(from + Vector3.up * MascarFrame.Chest, 2f, Amber);
                Sound(flares, 0.9f);
                man.gameObject.SetActive(false);
                up = 0f;
                at = post = from;
                Boards?.Invoke();
            }
            if (time <= 3.9f) return;
            phase = 2;
            most = health = Lasts;
            hurts = 0;
            bag.Clear();
            Begins();
        }

        /// <summary>Beaten in the Frame, he stands still for a moment while the yellow comes off. Then he leaves the Earth.</summary>
        void Lifted(float dt)
        {
            if (time < 3f) { Flies(On(at), 12f, dt); frame.jets = Mathf.Clamp01(time - 2.2f); }
            else
            {
                at.y += (4f + (time - 3f) * 60f) * dt;
                frame.jets = 1f;
                if ((spun -= dt) <= 0f) { spun = 0.09f; Throws(Blast, Teal, at + Vector3.up * 0.5f, at, 0.5f, 2.2f); }
            }
            if (struck == 0 && time > 1.6f) { struck = 1; frame.Strip(); Blasts(at + Vector3.up * 4f, 6f, new Color(0.8f, 0.9f, 1f)); Sound(rings, 0.8f); jolt = 0.8f; Strips?.Invoke(); }
            if (struck == 1 && time > 3f) { struck = 2; frame.Play(MascarFrame.Dash, 3f, true); Sound(roars, 1f); }
            if (time < 6f) return;
            does = Does.Gone;
            frame.Shown_(false);
            Leaves?.Invoke();
        }
    }
}
