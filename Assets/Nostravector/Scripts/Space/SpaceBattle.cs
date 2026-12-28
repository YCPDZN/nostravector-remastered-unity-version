using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Fights in space. Pirates jump ships that travel alone, and whoever comes near one of their dens gets a warning, a bill, and then all
    /// of them. Bolts, rockets, shields, what falls out of a ship that breaks up, and what somebody pays for it.
    /// </summary>
    public partial class SpaceDirector
    {
        class Foe
        {
            public ShipModel model;
            public double3 at;
            public Quaternion turn = Quaternion.identity;
            public Vector3 aside;
            public float speed, shield, most, hull, whole, until, cool, calm, warp;
            public int burst;
            public bool boss, off, home;
            /// <summary>The realm they fly for, and the companion of the player who does. Null for pirates.</summary>
            public Faction side;
            public string pilot;
            public ShipDesign Design => model.design;
            public Vector3 Way => turn * Vector3.forward;
            public Vector3 Moves => Way * speed;
        }

        /// <summary>One gun of a den.</summary>
        class Gun { public Transform look; public Vector3 at; public float hull = 170f, cool; public double3 Where(Heavens.Port den) => den.at + (double3)(float3)(den.turn * at); }

        class Bolt { public Streak look, glow; public double3 at; public Vector3 way; public float left, bite; public bool theirs; }
        class Rocket { public Streak flame, trail; public double3 at; public Vector3 way; public float left; public Foe at_; public Gun gun; public readonly Vector3[] tail = new Vector3[9]; public readonly double3[] was = new double3[9]; public float mark; }
        class Crate { public Transform look; public Streak glow; public double3 at; public Vector3 drift; public int credits, many; public string id; public float left; }

        readonly List<Foe> foes = new List<Foe>();
        readonly List<Gun> guns = new List<Gun>();
        readonly List<Bolt> bolts = new List<Bolt>();
        readonly List<Rocket> rockets = new List<Rocket>();
        readonly List<Crate> crates = new List<Crate>();
        Foe target;
        Blasts blasts;
        /// <summary>What is left of the shield, and when it begins to come back.</summary>
        float guard, guardAt;
        float raidIn = 150f, bark, guardShot, rocketAt, heat;
        AudioClip blast, zap, ping;

        enum Lair { Sleeps, Warned, Fights, Beaten }
        Lair lair;
        float lairUntil;
        int wave;
        /// <summary>The system whose pirates have been paid this time.</summary>
        string truce = "";

        /// <summary>Somebody is after them.</summary>
        public bool Hunted => foes.Count > 0;
        bool Peace => heavens.den == null || space.cleared.Contains(space.system) || truce == space.system;

        // ------------------------------------------------------------ who comes

        void NewSky()
        {
            foreach (var f in foes) Destroy(f.model.gameObject);
            foes.Clear();
            Parts_wings();
            OrionGoes();
            foreach (var g in guns) if (g.look != null) Destroy(g.look.gameObject);
            guns.Clear();
            foreach (var b in bolts) { b.left = 0f; b.look.Hide(); b.glow.Hide(); }
            foreach (var r in rockets) { Destroy(r.flame.gameObject); Destroy(r.trail.gameObject); }
            rockets.Clear();
            foreach (var c in crates) { Destroy(c.look.gameObject); Destroy(c.glow.gameObject); }
            crates.Clear();
            blasts.Clean();
            target = null;
            lair = Peace ? Lair.Beaten : Lair.Sleeps;
            wave = 0;
            raidIn = Random.Range(110f, 230f);
            guard = hangar.Shield;
            if (Prowling() is Faction hunter && !diplomacy.War(hunter).theirs) raidIn = Random.Range(35f, 60f);
        }

        Foe Join(double3 at, Quaternion turn, bool boss, bool home, ShipDesign design = null)
        {
            var f = new Foe { model = ShipModel.Begin(transform, design ?? Raiders.Of(Random.Range(1, 99999), boss), false), at = at, turn = turn, boss = boss, home = home, warp = home ? 0f : 1f };
            f.whole = f.hull = f.Design.armour;
            f.most = f.shield = boss ? 260f : 26f + 16f * f.Design.grade;
            f.speed = home ? 60f : 420f;
            f.cool = Time.time + Random.Range(1.2f, 2.6f);
            f.aside = Random.onUnitSphere;
            f.model.thrust = 1f;
            foes.Add(f);
            blasts.Glint(at, home ? 60f : 240f, f.Design.engine, 2f, 0.6f);
            return f;
        }

        static readonly string[] Hail =
        {
            "Nice ship. Would be nicer with us in it.", "Cut your engines and nobody gets a hole in them.", "You are a long way from anybody who would miss you.", "I count one of you. I am very good at counting.", "Is that the Nostra? Boys, that is the actual Nostra."
        };
        static readonly string[] Dying = { "I am hit! I am hit!", "Tell my mother it was heroic!", "That was my good engine!", "Break off, break off!", "Oh, for the love of..." };
        static readonly string[] Winning = { "She is bleeding air!", "One more like that!", "Mind the cargo, you idiots!" };

        /// <summary>They have been following for a while, and now they come out of it all around.</summary>
        void Raid()
        {
            int many = Mathf.Clamp(1 + heavens.station.Danger / 2 + (Ship.grade > 1 ? 1 : 0) + (space.kills > 25 ? 1 : 0) + (Random.value < 0.35f ? 1 : 0), 1, 4);
            if (space.kills < 2) many = Mathf.Min(many, 2);
            var ahead = heading * Vector3.forward;
            for (int i = 0; i < many; i++)
            {
                var side = Quaternion.AngleAxis(i * 360f / many + Random.Range(-20f, 20f), ahead) * (heading * Vector3.up);
                var at = here + (double3)(float3)(ahead * Random.Range(900f, 1500f) + side * Random.Range(260f, 620f));
                Join(at, Quaternion.LookRotation((Vector3)(float3)(here - at)), false, false);
            }
            if (pulsing) { pulsing = false; speed = Mathf.Min(speed, Ship.speed); }
            Sound(warp, 0.7f, 0.7f);
            shake = 0.7f;
            ui.Notice("PULSE DRIVE JAMMED", many == 1 ? "A PIRATE" : "PIRATES", 4f, Mobile.On ? "FIRE shoots, and PULSE is a short burst of speed" : "Left mouse fires.  R sends a rocket.  T picks another target.  Shift is a short burst of speed");
            Say("RAIDER", Hail);
            raidIn = Random.Range(170f, 330f);
        }

        void Say(string who, string[] of)
        {
            if (Time.time < bark) return;
            bark = Time.time + 7f;
            ui.Speak(who, of[Random.Range(0, of.Length)]);
            Sound(beep, 0.18f, 0.6f);
        }

        // ------------------------------------------------------------ the den

        /// <summary>A warning, a bill, and three lots of them. The last comes with whoever is in charge.</summary>
        void Den(Keys keys, ref string offer, ref System.Action does)
        {
            var den = heavens.den;
            if (den == null) return;
            float far = (float)math.length(den.at - here);
            if (lair == Lair.Sleeps && far < 9500f)
            {
                lair = Lair.Warned;
                lairUntil = Time.time + 17f;
                pulsing = false;
                speed = Mathf.Min(speed, Ship.speed);
                ui.Notice("PIRATE STATION", den.station.name.ToUpperInvariant(), 6f, $"{Raiders.Boss(den.station.seed)} runs it. Pay, turn round, or fight");
                ui.Speak(Raiders.Boss(den.station.seed).ToUpperInvariant(), $"You are in my sky. That is {Toll:N0} credits, or your ship. I am not fussy.");
                Sound(beep, 0.4f, 0.55f);
            }
            if (lair == Lair.Warned)
            {
                if (space.credits >= Toll) { offer = $"Pay {Toll:N0} credits to be left alone"; does = () => { hangar.Pay(Toll); truce = space.system; lair = Lair.Beaten; ui.Speak(Raiders.Boss(den.station.seed).ToUpperInvariant(), "Pleasure. Come in, have a drink, touch nothing."); Sound(beep, 0.4f, 1.3f); Snapshot(); }; }
                if (far > 13000f) lair = Lair.Sleeps;
                else if (Time.time > lairUntil || far < 3600f || heat > 0f && far < 7000f) { lair = Lair.Fights; wave = 0; Arm(den); }
            }
            if (lair != Lair.Fights) return;
            if (far > 17000f)
            {
                // They let them run. The next time it begins again
                lair = Lair.Sleeps;
                foreach (var f in foes) f.off = true;
                Disarm();
                return;
            }
            if (foes.Count > 0) return;
            if (wave >= 3) { Beaten(den); return; }
            wave++;
            int many = wave == 3 ? 2 : 2 + (den.station.wealth + 1) / 2;
            for (int i = 0; i < many; i++) Join(den.at + (double3)(float3)(den.turn * new Vector3((i - (many - 1) * 0.5f) * 70f, 30f * (i % 2), SpaceStation.Mouth + 90f + 40f * i)), den.turn, false, true);
            if (wave == 3)
            {
                var boss = Join(den.at + (double3)(float3)(den.turn * new Vector3(0f, 0f, SpaceStation.Mouth + 150f)), den.turn, true, true);
                boss.model.gameObject.name = Raiders.Boss(den.station.seed);
                ui.Notice("THE LAST OF THEM", Raiders.Boss(den.station.seed).ToUpperInvariant(), 4.5f);
                ui.Speak(Raiders.Boss(den.station.seed).ToUpperInvariant(), "Do I have to do everything myself?");
            }
            else ui.Notice($"WAVE {wave} OF 3", den.station.name.ToUpperInvariant(), 3f);
            Sound(warp, 0.5f, 0.6f);
        }
        int Toll => 2500 + 1000 * heavens.den.station.wealth;

        void Arm(Heavens.Port den)
        {
            Disarm();
            foreach (var g in SpaceStation.Guns)
            {
                var pen = new Pen();
                Color dark = Items.Hex(0x2A2624), rust = Items.Hex(0x7A4A34);
                pen.Paint(rust).Dome(Vector3.zero, new Vector3(11f, 9f, 11f), 0f, 1f, 16, 6).Paint(dark);
                foreach (int s in new[] { -1, 1 }) pen.Tube(new Vector3(s * 4f, 4f, 4f), new Vector3(s * 4f, 4f, 27f), 1.6f, 1.2f, 10).Shine(den.station.light).Tube(new Vector3(s * 4f, 4f, 27f), new Vector3(s * 4f, 4f, 28f), 1.3f, 1.3f, 10).Paint(dark);
                var o = new GameObject("Gun").transform;
                o.SetParent(transform, false);
                Shown.Under(o, pen, "Gun", false);
                guns.Add(new Gun { look = o, at = g, cool = Time.time + Random.Range(1f, 3f) });
            }
        }
        void Disarm() { foreach (var g in guns) if (g.look != null) Destroy(g.look.gameObject); guns.Clear(); }

        void Beaten(Heavens.Port den)
        {
            lair = Lair.Beaten;
            Disarm();
            space.cleared.Add(space.system);
            int prize = 14000 + 6000 * den.station.wealth;
            hangar.Earn(prize);
            ui.Notice("THE DEN GIVES UP", $"{prize:N0} CREDITS", 7f, $"{den.station.name} is yours to visit. They pay well there, and ask nothing");
            Sound(warp, 0.5f, 1.4f);
            Snapshot();
        }

        // ------------------------------------------------------------ every frame

        void Fight(Keys keys, float dt)
        {
            heat = Mathf.MoveTowards(heat, 0f, dt);
            if (Time.time > guardAt) guard = Mathf.MoveTowards(guard, hangar.Shield, hangar.Shield * 0.11f * dt);

            // Alone out there for long enough, and somebody notices. Not on a world, not beside a station, and not before the first nightmare
            bool alone = heavens.Depth < 0.02f && foes.Count == 0 && lair != Lair.Fights && lair != Lair.Warned && math.length(heavens.stationAt - here) > 6000.0 && (!real || save.station.nightmare) && !leaving;
            if (alone) raidIn -= Stalked ? dt : dt * (0.35f + 0.42f * heavens.ports[0].station.Danger + (heavens.den != null && !space.cleared.Contains(space.system) ? 0.4f : 0f));
            if (alone && raidIn <= 0f)
            {
                // Where a realm lives that they are at war with, its ships come more often than pirates, and pay no heed to what was paid to those
                if (Prowling() is Faction hunter && (truce == space.system || !diplomacy.War(hunter).theirs || Random.value < 0.6f)) { Patrol(hunter); raidIn = diplomacy.War(hunter).theirs ? Random.Range(170f, 330f) : Random.Range(60f, 120f); }
                else if (Contested) Raids_red();
                else if (truce != space.system) Raid();
            }

            if (target != null && !foes.Contains(target)) target = null;
            if (keys.pick || target == null) Pick(keys.pick);
            if (keys.rocket) Send();

            for (int i = foes.Count - 1; i >= 0; i--) Steer(foes[i], dt);
            Wings(dt);
            Orion(dt);
            foreach (var g in guns) Aim(g, dt);
            Guard();
            Rockets(dt);
            Crates(dt);
        }

        /// <summary>The one nearest to where the nose points, or the next one after that.</summary>
        void Pick(bool next)
        {
            Foe best = null;
            float most = float.NegativeInfinity;
            var way = heading * Vector3.forward;
            foreach (var f in foes)
            {
                if (next && f == target && foes.Count > 1) continue;
                var to = (Vector3)(float3)(f.at - here);
                float k = Vector3.Dot(to.normalized, way) - to.magnitude / 9000f;
                if (k > most) { most = k; best = f; }
            }
            if (next && best != null) Sound(ping, 0.25f, 1.2f);
            target = best;
        }

        /// <summary>Where to shoot so that it is there when the bolt is.</summary>
        static Vector3 Lead(Vector3 to, Vector3 moves, float fast)
        {
            float t = to.magnitude / fast;
            for (int i = 0; i < 3; i++) t = (to + moves * t).magnitude / fast;
            return to + moves * t;
        }

        Vector3 Moving => heading * Vector3.forward * speed;
        const float Fast = 1450f, TheirFast = 780f;

        void Steer(Foe f, float dt)
        {
            var to = (Vector3)(float3)(here - f.at);
            float far = to.magnitude;
            f.warp = Mathf.MoveTowards(f.warp, 0f, dt * 1.2f);
            if (f.off || far > 9000f)
            {
                // Gone, or not worth it any more
                blasts.Glint(f.at, 160f, f.Design.engine, 1.6f, 0.5f);
                Leave(f);
                return;
            }
            // At them, past them, round again
            var goal = Lead(to, Moving, TheirFast);
            if (Time.time < f.until) goal = f.aside * 600f;
            else if (far < (f.boss ? 320f : 210f)) { f.until = Time.time + Random.Range(1.6f, 3.1f); f.aside = (Vector3.Cross(to, Random.onUnitSphere).normalized * 1.2f - to.normalized * 0.4f + f.Way * 0.8f).normalized; }
            else if (f.calm > 0f && f.shield <= 0f && Random.value < dt * 0.5f) { f.until = Time.time + Random.Range(0.8f, 1.6f); f.aside = Vector3.Cross(f.Way, Random.onUnitSphere).normalized; }
            // Not into each other, not into a world
            foreach (var o in foes) if (o != f) { var gap = (Vector3)(float3)(f.at - o.at); if (gap.sqrMagnitude < 90f * 90f) goal += gap.normalized * 500f; }
            foreach (var b in heavens.bodies)
            {
                var off = (Vector3)(float3)(f.at - b.at);
                float room = off.magnitude - b.radius * 1.05f;
                if (room < 700f) goal += off.normalized * (900f - room);
                if (room < 20f) f.at += (double3)(float3)(off.normalized * (20f - room));
            }
            if (heavens.port != null)
            {
                var off = (Vector3)(float3)(f.at - heavens.stationAt);
                if (off.magnitude < heavens.station.Reach && !f.home) goal += off.normalized * 900f;
            }
            f.home = f.home && math.length(f.at - heavens.den.at) < 700.0;
            var look = Quaternion.LookRotation(goal.normalized, Vector3.Slerp(f.turn * Vector3.up, goal.normalized - f.Way * Vector3.Dot(goal.normalized, f.Way) + f.turn * Vector3.up * 0.6f, 0.5f));
            f.turn = Quaternion.RotateTowards(f.turn, look, f.Design.turn * dt * (Time.time < f.until ? 1.25f : 1f));
            float want = f.Design.speed * (Time.time < f.until ? 1.25f : far > 1400f ? 1.5f : far < 420f ? 0.72f : 1f);
            f.speed = Mathf.Lerp(f.speed, want, 1f - Mathf.Exp(-dt * 1.5f));
            f.at += (double3)(float3)(f.Moves * dt);
            f.calm = Mathf.Max(0f, f.calm - dt);
            if (f.calm <= 0f) f.shield = Mathf.MoveTowards(f.shield, f.most, f.most * 0.09f * dt);

            var (at, small) = Heavens.Drawn(f.at, here);
            f.model.transform.localPosition = at - f.turn * f.model.Heart * small;
            f.model.transform.localRotation = f.turn;
            f.model.transform.localScale = new Vector3(1f, 1f, 1f + 5f * f.warp * f.warp) * small;
            f.model.thrust = 0.6f + 0.4f * f.speed / f.Design.speed;

            // Short bursts, and time to get out of the way between them
            float off_ = Vector3.Angle(f.Way, Lead(to, Moving, TheirFast));
            if (Time.time < f.cool || far > 1500f || off_ > (f.boss ? 16f : 6f) || doing != Doing.Flies) return;
            if (f.burst <= 0) f.burst = f.boss ? 9 : Random.Range(3, 6);
            f.burst--;
            f.cool = Time.time + (f.burst > 0 ? 0.13f : Random.Range(1.3f, 2.5f) * (space.kills < 4 ? 1.35f : 1f));
            float loose = f.boss ? 1.2f : 1.7f;
            var way = Quaternion.Euler(Random.Range(-loose, loose), Random.Range(-loose, loose), 0f) * Lead(to, Moving, TheirFast).normalized;
            int side_ = f.burst % 2 == 0 ? 1 : -1;
            Shoot(f.at + (double3)(float3)(f.turn * new Vector3(side_ * 3.2f * f.Design.shape.x, 0f, 6f)), way * TheirFast, f.boss ? 7.5f : 4.6f + 0.7f * f.Design.grade, f.Design.engine, true);
            Near(zap, f.at, 0.20f, f.boss ? 0.7f : Random.Range(0.95f, 1.1f));
        }

        void Leave(Foe f) { Destroy(f.model.gameObject); foes.Remove(f); if (target == f) target = null; }

        void Aim(Gun g, float dt)
        {
            if (g.look == null) return;
            var at = g.Where(heavens.den);
            var to = (Vector3)(float3)(here - at);
            var (p, small) = Heavens.Drawn(at, here);
            g.look.localPosition = p;
            g.look.localScale = Vector3.one * small;
            var up = heavens.den.turn * new Vector3(0f, Mathf.Sign(g.at.y), 0f);
            var way = Vector3.ProjectOnPlane(to, up);
            g.look.localRotation = Quaternion.RotateTowards(g.look.localRotation, Quaternion.LookRotation(way.sqrMagnitude > 1f ? way : heavens.den.turn * Vector3.forward, up), 70f * dt);
            if (lair != Lair.Fights || Time.time < g.cool || to.magnitude > 2700f || Vector3.Dot(to.normalized, up) < -0.25f) return;
            g.cool = Time.time + Random.Range(1.1f, 1.9f);
            Shoot(at + (double3)(float3)(to.normalized * 20f), Quaternion.Euler(Random.Range(-1.4f, 1.4f), Random.Range(-1.4f, 1.4f), 0f) * Lead(to, Moving, TheirFast).normalized * TheirFast, 6f, heavens.den.station.light, true);
            Near(zap, at, 0.25f, 0.6f);
        }

        /// <summary>Beside a decent station nobody fights alone.</summary>
        void Guard()
        {
            var p = heavens.port;
            if (foes.Count == 0 || p == heavens.den || foes[0].side is Faction side && diplomacy.Refuses(p.station.system, p.station.world) == side || Time.time < guardShot || math.length(p.at - here) > 3600.0) return;
            guardShot = Time.time + 0.32f;
            var f = foes[Random.Range(0, foes.Count)];
            var from = p.at + (double3)(float3)(p.turn * new Vector3(Random.value < 0.5f ? 60f : -60f, 40f, 200f));
            var to = (Vector3)(float3)(f.at - from);
            if (to.magnitude > 3800f) return;
            Shoot(from, Lead(to, f.Moves, Fast).normalized * Fast, 9f, new Color(0.45f, 1f, 0.62f), false);
            Near(zap, from, 0.16f, 1.25f);
        }

        // ------------------------------------------------------------ bolts

        void Shoot(double3 at, Vector3 way, float bite, Color c, bool theirs)
        {
            var b = bolts.Find(q => q.left <= 0f && q.theirs == theirs);
            if (b == null || b.look == null)
            {
                b = new Bolt { look = Streak.Begin(transform, Color.Lerp(c, Color.white, 0.45f), Streak.Kind.Stripe, "Bolt"), glow = Streak.Begin(transform, c, Streak.Kind.Stripe, "Bolt glow"), theirs = theirs };
                bolts.Add(b);
            }
            b.at = at; b.way = way; b.bite = bite; b.left = theirs ? 2.6f : 1.5f;
        }

        int side;
        void Fire()
        {
            coolUntil = Time.time + (Ship.make == ShipDesign.Make.Interceptor ? 0.10f : 0.145f);
            heat = 2f;
            side = side == 1 ? -1 : 1;
            var from = ship.transform.TransformPoint(new Vector3(side * 0.112f * Ship.shape.x, 0.058f * Ship.shape.y, 0.2f * Ship.shape.z) * ShipModel.Length);
            // They meet far ahead, where the ship points, and help a little if that is nearly where somebody will be
            var goal = heading * new Vector3(0f, 0f, 1500f);
            if (Quarry is (double3, Vector3) quarry)
            {
                var lead = Lead((Vector3)(float3)(quarry.Item1 - here), quarry.Item2 - Moving, Fast);
                float off = Vector3.Angle(lead, heading * Vector3.forward);
                if (off < 4.5f && lead.magnitude < 2100f) goal = Vector3.Slerp(goal.normalized, lead.normalized, Mathf.InverseLerp(4.5f, 2f, off)) * lead.magnitude;
            }
            else
                foreach (var g in guns) { if (g.look == null) continue; var to = (Vector3)(float3)(g.Where(heavens.den) - here); if (Vector3.Angle(to, heading * Vector3.forward) < 2.5f) goal = to; }
            Shoot(here + (double3)(float3)from, (goal - from).normalized * Fast + Moving, hangar.Bolt, Ship.engine, false);
            Sound(zap, 0.24f, Random.Range(1.25f, 1.4f));
        }

        void Shots(float dt)
        {
            foreach (var b in bolts)
            {
                if (b.left <= 0f) continue;
                b.left -= dt;
                var step = b.way * dt;
                if (Strikes(b, step)) { b.left = 0f; b.look.Hide(); b.glow.Hide(); continue; }
                b.at += (double3)(float3)step;
                if (b.left <= 0f) { b.look.Hide(); b.glow.Hide(); continue; }
                var (at, s) = Heavens.Drawn(b.at, here);
                Vector3 p = transform.TransformPoint(at), way = transform.rotation * b.way.normalized;
                b.look.Between(p - way * (15f * s), p + way * (15f * s), 0.85f, 2.6f);
                b.glow.Between(p - way * (22f * s), p + way * (20f * s), 3.4f, 0.75f);
            }
            blasts.Tick(here, dt);
        }

        /// <summary>How near a point comes to a line, and how far along that is.</summary>
        static bool Passes(Vector3 to, Vector3 step, float within, out float along)
        {
            float long_ = step.magnitude;
            var way = step / Mathf.Max(long_, 0.001f);
            along = Mathf.Clamp(Vector3.Dot(to, way), 0f, long_);
            return (to - way * along).sqrMagnitude < within * within;
        }

        bool Strikes(Bolt b, Vector3 step)
        {
            var way = b.way.normalized;
            if (b.theirs)
            {
                if (doing != Doing.Flies) return false;
                // They are quick, but so is whoever flies: what counts is how the two move against each other
                var to = (Vector3)(float3)(here - b.at) + heading * ship.Heart;
                if (!Passes(to, step - Moving * Time.deltaTime, ship.Reach * 0.62f, out _)) return false;
                Hurt(b.bite, true, -way);
                return true;
            }
            foreach (var f in foes)
            {
                var to = (Vector3)(float3)(f.at - b.at);
                if (!Passes(to, step, f.model.Reach * 0.85f + 3f, out float along)) continue;
                Wound(f, b.bite, b.at + (double3)(float3)(way * along), -way);
                return true;
            }
            if (StrikesOrion(b, step, way)) return true;
            foreach (var g in guns)
            {
                if (g.look == null) continue;
                var at = g.Where(heavens.den);
                if (!Passes((Vector3)(float3)(at - b.at), step, 17f, out float along)) continue;
                blasts.Hit(b.at + (double3)(float3)(way * along), -way, new Color(1f, 0.7f, 0.4f));
                Knock(g, b.bite);
                return true;
            }
            if (MeetsStation(b, way, step.magnitude)) return true;
            var rock = heavens.Hit(b.at, way, step.magnitude, out float far);
            if (rock == null) return false;
            var where = b.at + (double3)(float3)(way * far);
            rock.heart -= b.bite;
            if (rock.heart <= 0f) Broken(rock, true); else { blasts.Hit(where, -way, Heavens.OreColour(rock), 4, 0.8f); Near(thud, where, 0.16f, 1.6f); }
            return true;
        }

        void Knock(Gun g, float bite)
        {
            g.hull -= bite;
            if (g.hull > 0f) return;
            var at = g.Where(heavens.den);
            blasts.Boom(at, 20f, Vector3.zero, Color.gray, 5);
            Near(blast, at, 0.8f, 1.1f);
            Destroy(g.look.gameObject);
            g.look = null;
            hangar.Earn(600);
            ui.Gain("+600 credits  \u00b7  gun destroyed");
        }

        void Wound(Foe f, float bite, double3 at, Vector3 off)
        {
            f.calm = 4.5f;
            ui.Struck();
            if (f.shield > 0f)
            {
                f.shield -= bite;
                f.model.Struck(f.model.transform.position + off * 30f);
                Near(ping, at, 0.22f, 0.8f);
                return;
            }
            f.hull -= bite;
            blasts.Hit(at, off, new Color(1f, 0.72f, 0.38f));
            Near(thud, at, 0.22f, 1.5f);
            if (f.hull > 0f) return;
            // The end of it
            blasts.Boom(f.at, f.boss ? 60f : 24f, f.Moves, f.Design.hull, f.boss ? 18 : 8);
            Near(blast, f.at, 1f, f.boss ? 0.6f : Random.Range(0.9f, 1.05f));
            if (math.length(f.at - here) < 700.0) shake = Mathf.Max(shake, 0.6f);
            space.kills++;
            int bounty = f.boss ? 9000 : 900 + 450 * f.Design.grade;
            hangar.Earn(bounty);
            ui.Gain($"+{bounty:N0} credits  \u00b7  bounty");
            int many = f.boss ? 5 : 1 + (Random.value < 0.4f ? 1 : 0);
            for (int i = 0; i < many; i++) Drop(f.at, f.Moves * 0.25f + Random.insideUnitSphere * 26f, f.boss);
            bool last = foes.Count == 1;
            Leave(f);
            if (f.side != null) Sunk(f);
            if (!last) { if (f.side != null) Say(f.side.fleet.ToUpperInvariant(), Sinking); else Say("RAIDER", Dying); }
            else if (lair != Lair.Fights) { ui.Notice("THEY ARE GONE", "ALL CLEAR", 3f, "Fly near what is left of them to pick it up"); Snapshot(); }
        }

        // ------------------------------------------------------------ rockets

        void Send()
        {
            if (Time.time < rocketAt || pulsing) return;
            if (space.rockets <= 0) { ui.Gain("No rockets left. Stations sell them"); Sound(thud, 0.3f, 1.5f); rocketAt = Time.time + 0.6f; return; }
            if (Quarry == null && !guns.Exists(g => g.look != null)) { ui.Gain("Nothing to lock on to"); rocketAt = Time.time + 0.6f; return; }
            space.rockets--;
            rocketAt = Time.time + 0.9f;
            heat = 2f;
            var r = new Rocket { at_ = target, left = 7f, way = heading * new Vector3(0f, -0.25f, 1f).normalized * 260f + Moving, flame = Streak.Begin(transform, new Color(1f, 0.75f, 0.45f), Streak.Kind.Ball, "Rocket"), trail = Streak.Begin(transform, new Color(0.75f, 0.80f, 0.90f), Streak.Kind.Stripe, "Trail", 8) };
            if (r.at_ == null && orion == null) r.gun = guns.Find(g => g.look != null);
            r.at = here + (double3)(float3)(heading * new Vector3(0f, -1f, 6f));
            for (int i = 0; i < r.was.Length; i++) r.was[i] = r.at;
            rockets.Add(r);
            Sound(motor, 0.5f, 1.9f);
        }

        void Rockets(float dt)
        {
            for (int i = rockets.Count - 1; i >= 0; i--)
            {
                var r = rockets[i];
                r.left -= dt;
                if (r.at_ != null && !foes.Contains(r.at_)) r.at_ = target;
                bool him = r.at_ == null && r.gun == null && orion != null;
                double3? goal = r.at_ != null ? r.at_.at : r.gun?.look != null ? r.gun.Where(heavens.den) : him ? orionAt : (double3?)null;
                bool gone = r.left <= 0f, hit = false;
                float fast = Mathf.MoveTowards(r.way.magnitude, 900f, dt * 700f);
                if (goal is double3 g)
                {
                    var to = (Vector3)(float3)(g - r.at);
                    var way = Vector3.RotateTowards(r.way.normalized, to.normalized, 2.6f * dt * Mathf.Clamp01((7f - r.left) * 2.5f), 0f);
                    r.way = way * fast;
                    hit = Passes(to, r.way * dt, 24f, out _);
                }
                else r.way = r.way.normalized * fast;
                r.at += (double3)(float3)(r.way * dt);
                if (hit || gone)
                {
                    if (hit && r.at_ != null) { var f = r.at_; float through = Mathf.Max(0f, 95f - f.shield); f.shield = Mathf.Max(0f, f.shield - 95f); f.model.Struck(f.model.transform.position - r.way); Wound(f, 0.01f, r.at, -r.way.normalized); if (foes.Contains(f)) { f.hull -= through; if (f.hull <= 0f) { f.shield = 0f; Wound(f, 1f, r.at, -r.way.normalized); } } }
                    else if (hit && r.gun != null) Knock(r.gun, 120f);
                    else if (hit && him) WoundOrion(120f, r.at, -r.way.normalized);
                    blasts.Boom(r.at, 11f, Vector3.zero, Color.gray, 0);
                    Near(blast, r.at, 0.6f, 1.35f);
                    Destroy(r.flame.gameObject); Destroy(r.trail.gameObject);
                    rockets.RemoveAt(i);
                    continue;
                }
                r.mark -= dt;
                if (r.mark <= 0f) { r.mark = 0.045f; for (int k = r.was.Length - 1; k > 0; k--) r.was[k] = r.was[k - 1]; }
                r.was[0] = r.at;
                for (int k = 0; k < r.tail.Length; k++) r.tail[k] = transform.TransformPoint((Vector3)(float3)(r.was[k] - here));
                r.trail.Along(r.tail, 1.8f, 0.45f);
                r.flame.Around(r.tail[0], 9f, 1.8f);
            }
        }

        // ------------------------------------------------------------ what falls out of them

        void Drop(double3 at, Vector3 drift, bool rich)
        {
            var pen = new Pen();
            pen.Paint(Items.Hex(0x4A5058)).Box(0f, 0f, 0f, 3f, 3f, 4.4f, 0.94f).Paint(Items.Hex(0xC79A50)).Box(0f, 0f, 1.2f, 3.2f, 3.2f, 0.5f).Box(0f, 0f, -1.2f, 3.2f, 3.2f, 0.5f).Shine(Items.Hex(0x7CFFC0)).Box(0f, 1.6f, 0f, 1.2f, 0.2f, 1.2f).Box(0f, -1.6f, 0f, 1.2f, 0.2f, 1.2f);
            var o = new GameObject("Crate").transform;
            o.SetParent(transform, false);
            Shown.Under(o, pen, "Crate", false);
            var goods = new[] { "scrap", "scrap", "iron", "crystal", "gold", "lapis", "emerald", "ruby", "sapphire", "diamond" };
            string id = goods[Random.Range(rich ? 4 : 0, goods.Length - (rich ? 0 : 2))];
            crates.Add(new Crate { look = o, glow = Streak.Begin(transform, Items.Hex(0x7CFFC0), Streak.Kind.Ball, "Crate light"), at = at, drift = drift, credits = Random.Range(3, rich ? 30 : 9) * 100, id = id, many = Random.Range(1, id == "scrap" ? 7 : 4), left = 90f });
        }

        void Crates(float dt)
        {
            for (int i = crates.Count - 1; i >= 0; i--)
            {
                var c = crates[i];
                c.left -= dt;
                var to = (Vector3)(float3)(here - c.at) + heading * ship.Heart;
                float far = to.magnitude;
                c.drift = Vector3.Lerp(c.drift, far < 420f ? to.normalized * Mathf.Max(160f, speed * 1.25f) : Vector3.zero, 1f - Mathf.Exp(-dt * (far < 420f ? 3f : 0.5f)));
                c.at += (double3)(float3)(c.drift * dt);
                if (far < 26f)
                {
                    hangar.Earn(c.credits);
                    save.belongings.Add(c.id, c.many);
                    ui.Gain($"+{c.credits:N0} credits  \u00b7  +{c.many} {Items.Called(c.id)}");
                    Sound(ping, 0.4f, 1.5f);
                }
                else if (c.left > 0f)
                {
                    var (at, s) = Heavens.Drawn(c.at, here);
                    c.look.localPosition = at; c.look.localScale = Vector3.one * s;
                    c.look.localRotation = Quaternion.Euler(Time.time * 40f + i * 50f, Time.time * 27f, 0f);
                    c.glow.Around(transform.TransformPoint(at), 14f * s, 0.55f + 0.25f * Mathf.Sin(Time.time * 5f + i));
                    continue;
                }
                Destroy(c.look.gameObject); Destroy(c.glow.gameObject);
                crates.RemoveAt(i);
            }
        }

        // ------------------------------------------------------------ what it does to them

        /// <param name="from">Which way it came from, in the scene.</param>
        void Hurt(float much, bool loud, Vector3 from = default)
        {
            guardAt = Time.time + 4.2f;
            if (guard > 0f && loud)
            {
                guard -= much;
                if (from != default) ship.Struck(ship.transform.position + from * 40f);
                Sound(ping, 0.35f, 0.55f);
                shake = Mathf.Max(shake, 0.22f);
                if (guard > 0f) return;
                much = -guard;
                guard = 0f;
                ui.Notice("SHIELD DOWN", "", 1.6f);
                Sound(warp, 0.4f, 1.8f);
            }
            whole -= much / Ship.armour;
            ui.Hurt(Mathf.Clamp01(much / 12f));
            if (!loud) return;
            Sound(smash, Mathf.Clamp(much / 18f, 0.3f, 0.9f), 0.7f);
            shake = Mathf.Max(shake, Mathf.Clamp(much / 14f, 0.3f, 1f));
            if (from != default) blasts.Hit(here + (double3)(float3)(heading * ship.Heart), from, new Color(1f, 0.7f, 0.4f), 4);
            if (whole < 0.4f && foes.Count > 0) Say("RAIDER", Winning);
        }

        /// <summary>The further away, the less of it.</summary>
        void Near(AudioClip clip, double3 at, float loud, float pitch)
        {
            float far = (float)math.length(at - here), k = 1f / (1f + far * far / (520f * 520f));
            if (k * loud > 0.012f) Sound(clip, loud * k, pitch);
        }

        // ------------------------------------------------------------ what the glass shows

        void Glass()
        {
            var g = ui.Glass;
            g.Clear_();
            g.Nose(view, heading * new Vector3(0f, 7f, 1500f), pulsing);
            foreach (var f in foes)
            {
                var (at, _) = Heavens.Drawn(f.at, here);
                float far = (float)math.length(f.at - here);
                g.Foe(view, at, f.boss ? new Color(1f, 0.62f, 0.20f) : new Color(1f, 0.33f, 0.26f), f == target, f.shield / f.most, f.hull / f.whole, f == target ? $"{(f.boss ? f.Design.name : "Raider")}\n{far:N0} m" : $"{far:N0} m");
            }
            foreach (var q in guns) if (q.look != null && lair == Lair.Fights) g.Foe(view, Heavens.Drawn(q.Where(heavens.den), here).at, new Color(1f, 0.45f, 0.30f, 0.8f), false, 0f, q.hull / 170f, "");
            foreach (var c in crates) g.Thing(view, Heavens.Drawn(c.at, here).at, new Color(0.49f, 1f, 0.75f));
            if (orion != null)
            {
                float far = (float)math.length(orionAt - here);
                g.Foe(view, Heavens.Drawn(orionAt, here).at, Vengeful, target == null, 0f, Mascar_.hull < 0f ? 1f : Mascar_.hull / RampageHull, target == null ? $"ORION MASCAR  \u00b7  LV {Taunts.Level[3]}\nTHE ORBITAL RAMPAGE\n{far:N0} m" : $"{far:N0} m");
            }
            if (Quarry is (double3, Vector3) quarry)
            {
                var to = (Vector3)(float3)(quarry.Item1 - here);
                if (to.magnitude < 2300f) g.Aim(view, Lead(to, quarry.Item2 - Moving, Fast));
            }
            g.Show_();
        }
    }
}
