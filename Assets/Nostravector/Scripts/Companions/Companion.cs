using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Somebody who travels with the player and does what they are told: dig, look around, wait at the base, wander, follow or build a
    /// house. James and whoever was imported all work in the same way. What they find goes into the player's bag. Party.cs gives the
    /// orders and does the talking.
    /// </summary>
    public class Companion
    {
        /// <summary>Metres from the player at which somebody is left behind and catches up, and the farthest they look for something to dig.</summary>
        const float Search = 62f;
        float Behind => planet.Wide;
        /// <summary>They dig with metal, so they can break most of what lies around, but not the rarest things.</summary>
        const int Pick = 2;
        static readonly string Tool = Items.Picks[Pick];

        public readonly CompanionFile file;
        public readonly Explorer who;
        public readonly Jetpack pack;
        /// <summary>What they have become beside whoever is played now. Null before they have seen anything.</summary>
        public Func<Bond> bond;
        public Alignment Nature => file.unread ? Alignment.Neutral : Morals.Of(bond?.Invoke()?.at ?? 0f);
        public float Dusk => file.unread ? 0f : Morals.Dusk(bond?.Invoke()?.at ?? 0f);
        /// <summary>1 walks on the player's right, -1 on the left, further out for whoever comes later.</summary>
        public float side = 1f;
        /// <summary>In the rover beside the player.</summary>
        public bool aboard;
        /// <summary>Has a bout with the player, and Foe.cs moves them.</summary>
        public bool sparring;
        /// <summary>The story moves them for as long as this gives an answer.</summary>
        public Func<Wish?> led;
        /// <summary>The player has a bout with somebody else. Whoever follows stands back and watches.</summary>
        public bool watching;

        public Order Now { get; private set; } = Order.Follow;
        /// <summary>They wait at the base, too far away to be seen.</summary>
        public bool Away { get; private set; }

        readonly Planet planet;
        readonly Explorer player;
        readonly PlanetLife life;
        readonly Party party;
        readonly List<(string item, int count)> found = new List<(string, int)>();
        readonly Dictionary<string, float> shunned = new Dictionary<string, float>();

        /// <summary>Where they are off to, the middle of where they wander, and the tree or stone they work on.</summary>
        Vector3 goal, anchor, foot;
        bool going, there, tree, stoned;
        OreField.Node node;
        float girth, wait, swing, hop, lost, kneel, walked;
        /// <summary>The closest they have come to where they are going. Without getting closer they are stuck, however fast their legs move.</summary>
        float closest;
        Vector3 heading;
        int tries, blows, misses;
        (double latitude, double longitude, float height) home;

        public Companion(CompanionFile file, Explorer who, Jetpack pack, Planet planet, PlanetLife life, Explorer player, Party party)
        {
            this.file = file; this.who = who; this.pack = pack; this.planet = planet; this.life = life; this.player = player; this.party = party;
        }

        // ------------------------------------------------------------ for whoever asks

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Far(Vector3 a, Vector3 b) => (Flat(a) - Flat(b)).magnitude;
        static float Angle(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

        /// <summary>There to be seen and spoken to.</summary>
        public bool Shown => !Away && !aboard && !elsewhere;
        /// <summary>In the same ship, but on another deck of it.</summary>
        public bool elsewhere;
        /// <summary>What they are at, where the orders have nothing to do with it. Null for the orders.</summary>
        public Func<string> whereabouts;
        /// <summary>How many orders they have been given.</summary>
        public int told;
        public bool Follows => Now == Order.Follow;
        /// <summary>The weapon they carry, their own or one they traded for. Null for none.</summary>
        public string Weapon => party.WeaponOf(this);
        public int Level => party.LevelOf(this);
        /// <summary>The levels they have gained beside the wanderer.</summary>
        public int Gained => party.Gained(this);
        /// <summary>Close enough to be spoken to.</summary>
        public bool Close => Shown && !sparring && Far(player.at, who.at) < 3.6f && Mathf.Abs(player.at.y - who.at.y) < 1.5f && !who.airborne;
        /// <summary>Near enough to see what the player is doing and to be heard.</summary>
        public bool Near => Shown && (who.at - player.at).sqrMagnitude < 45f * 45f;

        public string Doing => whereabouts?.Invoke() ?? Now switch
        {
            Order.Mine => "digging", Order.Explore => "exploring", Order.Base => Away || there ? "at the base" : "on the way to the base",
            Order.Wander => "wandering", Order.Build => "building a house", _ => "following you"
        };

        /// <summary>The scene was laid against another part of the planet.</summary>
        public void Shift(Func<Vector3, Vector3> move)
        {
            who.Shift(move);
            goal = move(goal); anchor = move(anchor); foot = move(foot); heading = move(heading);
            pack.Jumped();
        }

        // ------------------------------------------------------------ orders

        public void Take(Order order)
        {
            var before = Now;
            told++;
            if (order == Order.Base && before == order) return;
            Now = order;
            Drop();
            going = there = false;
            wait = 0f;
            walked = 0f;
            shunned.Clear();
            anchor = who.at;
            who.actor.kneel = kneel = 0f;
            if (order == Order.Base) home = party.BaseFor(this);
            // Whoever is far away is quick about it when nobody looks.
            if (before == Order.Base && order != Order.Base && (Away || Far(who.at, player.at) > 60f)) Return();
            Away = false;
        }

        /// <summary>Puts them a little behind the player, out of sight.</summary>
        public void Return()
        {
            Away = false;
            who.Put(player.at - Quaternion.Euler(0f, player.heading, 0f) * new Vector3(-3f * side, 0f, 9f), player.heading);
            pack.Jumped();
            anchor = who.at;
            going = false;
            Drop();
        }

        void Drop() { node = null; tree = stoned = false; blows = misses = tries = 0; lost = hop = swing = 0f; }

        // ------------------------------------------------------------ every frame

        public void Tick(float dt)
        {
            if (aboard) { who.at = player.at; return; }
            if (elsewhere) return;
            if (Away) { Wait(); return; }
            who.actor.kneel = Mathf.MoveTowards(who.actor.kneel, kneel, dt * 2.2f);
            kneel = 0f;
            who.actor.headPitch = who.actor.headYaw = 0f;
            if (led?.Invoke() is Wish lead) { who.Tick(lead, dt); return; }
            // The pickaxe is for work. Otherwise it is their weapon, whenever the wanderer has one in hand.
            if (Now != Order.Mine && Now != Order.Build) who.actor.Wield(party.Drawn(this) ? Weapon : null);
            if (Now != Order.Follow && Now != Order.Base && Far(who.at, player.at) > Behind) Return();
            switch (Now)
            {
                case Order.Mine: Mine(dt); break;
                case Order.Explore: Explore(dt); break;
                case Order.Base: Leave(dt); break;
                case Order.Wander: Wander(dt); break;
                case Order.Build: Build(dt); break;
                default: if (watching && Far(player.at, who.at) < 18f) StandBack(dt); else Follow(dt); break;
            }
        }

        /// <summary>Walks somewhere and looks after obstacles. True once they are there.</summary>
        bool Go(Vector3 to, float near, bool stroll, float dt)
        {
            var gap = Flat(to) - Flat(who.at);
            float far = gap.magnitude;
            bool inside = who.town != null && who.town.Covered(who.at);
            if (far <= near && !who.airborne) { lost = 0f; return true; }
            var wish = new Wish { way = far > near * 0.6f ? gap / Mathf.Max(far, 0.01f) : Vector2.zero, stroll = stroll && !who.swimming, sprint = !stroll && far > 16f };
            // Whoever is stuck hops over it with the jetpack.
            if (Far(to, heading) > 0.6f) { heading = to; closest = far; lost = 0f; }
            if (far < closest - 0.3f) { closest = far; lost = 0f; }
            else if (!who.airborne) lost += dt;
            if (lost > (who.swimming ? 4f : 1.3f)) { lost = 0f; closest = far; tries++; hop = inside ? 0f : 1.0f; }
            if ((hop -= dt) > 0f) { wish.jump = !who.airborne; wish.holdJump = who.airborne; wish.stroll = false; }
            who.Tick(wish, dt);
            return false;
        }

        void Stand(float dt, float? face = null) => who.Tick(new Wish { face = face }, dt);

        /// <summary>Looks at the player while there is nothing else to look at.</summary>
        void Glance()
        {
            who.actor.headYaw = who.Pace < 0.3f && Far(who.at, player.at) < 12f ? Mathf.Clamp(Mathf.DeltaAngle(who.heading, Angle(Flat(player.at) - Flat(who.at))), -55f, 55f) : 0f;
        }

        // ------------------------------------------------------------ digging

        void Mine(float dt)
        {
            if (node != null && node.shown == null) Drop();
            if (node == null && !tree && !stoned)
            {
                if ((wait -= dt) > 0f) { Stand(dt); Glance(); return; }
                if (!Seek(player.at, Search, true, true, true))
                {
                    if (party.Once(this, "nothing")) party.Tell($"{file.name} finds nothing to dig around here", false);
                    wait = 6f;
                    if (Far(who.at, player.at) > 14f) { Follow(dt); wait = 0.5f; } else Stand(dt);
                    return;
                }
            }
            Work(dt);
        }

        /// <summary>Picks the nearest thing to dig that nobody else works on. False when there is none.</summary>
        bool Seek(Vector3 about, float within, bool ores, bool trees, bool stones)
        {
            Drop();
            float best = within;
            if (ores)
                foreach (var n in who.ore.Near)
                {
                    if (n.lode.tier > Pick || Far(n.at, about) > within || shunned.TryGetValue(n.id, out float until) && until > Time.time || party.Busy(this, n.at)) continue;
                    float far = Far(n.at, who.at);
                    if (far >= best) continue;
                    best = far;
                    node = n;
                }
            if (node != null) { girth = 0.72f * node.size; foot = node.at; return true; }
            if (!trees && !stones) return false;
            var loose = life.Nearest(who.at, within, trees, stones, p => Far(p, about) < within && !party.Busy(this, p) && !(shunned.TryGetValue(Key(p), out float until) && until > Time.time));
            if (loose == null) return false;
            (foot, girth, tree) = loose.Value;
            stoned = !tree;
            return true;
        }

        static string Key(Vector3 p) => $"{Mathf.RoundToInt(p.x)}|{Mathf.RoundToInt(p.z)}";

        /// <summary>What they stand at, or are on the way to. Null for nothing.</summary>
        public Vector3? Target => node != null || tree || stoned ? foot : (Vector3?)null;

        /// <summary>Gives this one up for a while.</summary>
        void Shun()
        {
            shunned[node != null ? node.id : Key(foot)] = Time.time + 90f;
            Drop();
        }

        /// <summary>Goes to what they picked and strikes it until it breaks.</summary>
        void Work(float dt)
        {
            who.actor.Wield(Tool);
            if (tries > 4) { Shun(); Stand(dt); return; }
            if (!Go(foot, girth + 0.52f, false, dt)) return;
            float face = Angle(Flat(foot) - Flat(who.at));
            Stand(dt, face);
            if (who.actor.Struck) Hit();
            else if (!who.actor.Attacking && (swing -= dt) <= 0f && Mathf.Abs(Mathf.DeltaAngle(who.heading, face)) < 14f) { swing = 0.35f; who.actor.Attack(); }
        }

        void Hit()
        {
            party.Struck(who.at);
            if (node != null)
            {
                var blow = who.ore.Strike(who.at, who.heading, Pick);
                if (blow.node == null || blow.tooHard) { if (++misses > 2) Shun(); return; }
                misses = 0;
                if (blow.broke) { party.Bring(this, blow.found); Drop(); wait = 0.5f; }
                return;
            }
            // A tree takes three blows, a stone one.
            if (tree && ++blows < 3) { life.Burst(foot + new Vector3(0f, 0.9f, 0f), 0.35f, 5); return; }
            found.Clear();
            bool broke = life.Smash(foot + new Vector3(0f, tree ? 0.9f : 0.3f, 0f), 0.45f, found, 1);
            if (broke && found.Count > 0) { party.Bring(this, found); Drop(); wait = 0.5f; }
            else Shun();
        }

        // ------------------------------------------------------------ looking around

        /// <summary>Somewhere on dry land around a spot.</summary>
        Vector3 Somewhere(Vector3 about, float least, float most)
        {
            for (int i = 0; i < 10; i++)
            {
                float a = Random.Range(0f, Mathf.PI * 2f), r = Random.Range(least, most);
                var p = about + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r);
                p.y = planet.Height(p.x, p.z);
                if (p.y > planet.Sea(p.x, p.z) - 0.3f && !(who.town != null && who.town.Built(p))) return p;
            }
            return about;
        }

        void Explore(float dt)
        {
            if (!going) { goal = Somewhere(player.at, 26f * Part, 85f * Part); going = true; there = false; tries = 0; }
            if (!there)
            {
                if (tries > 3) { going = false; Stand(dt); return; }
                if (!Go(goal, 1.5f, false, dt)) return;
                there = true;
                wait = Random.Range(2.4f, 4f);
            }
            // Down on one knee, to see what is under the snow.
            kneel = wait > 0.7f ? 1f : 0f;
            Stand(dt);
            if ((wait -= dt) > 0f) return;
            going = false;
            if (Random.value > 0.55f) return;
            var soil = planet.SoilAt(who.at);
            string item = soil.snow > 0.5f ? new[] { "stone", "scrap", "cloth" }[Random.Range(0, 3)] : new[] { "stone", "wood", "cloth", "wood" }[Random.Range(0, 4)];
            found.Clear();
            found.Add((item, Random.Range(1, 4)));
            party.Bring(this, found);
        }

        void Wander(float dt)
        {
            if (Far(anchor, player.at) > Mathf.Min(80f, Behind * 0.6f)) { anchor = player.at; going = false; }
            if (!going)
            {
                if ((wait -= dt) > 0f) { Stand(dt); Glance(); return; }
                goal = Somewhere(anchor, 3f, 13f);
                going = true;
                tries = 0;
            }
            if (tries <= 1 && !Go(goal, 0.8f, Far(goal, who.at) < 25f, dt)) return;
            if (tries > 1) Stand(dt);
            going = false;
            wait = Random.Range(2f, 7f);
        }

        // ------------------------------------------------------------ the base

        Vector3 Home => planet.At(home.latitude, home.longitude, home.height);
        /// <summary>On a small world everything is closer.</summary>
        float Part => planet.Wide / 170f;

        void Leave(float dt)
        {
            var at = Home;
            if (!there)
            {
                float far = Far(who.at, player.at);
                walked += dt;
                // A long way off: they set out, and are there once they are out of sight.
                if (planet.Apart(at, player.at) > 230f * Part && (far > 95f * Part || walked > 16f) || tries > 5) { Away = true; return; }
                if (!Go(at, 1.4f, false, dt)) return;
                there = true;
            }
            if (planet.Apart(at, player.at) > 300f * Part) { Away = true; return; }
            Stand(dt);
            Glance();
        }

        /// <summary>At the base with nobody there to see them.</summary>
        void Wait()
        {
            var at = Home;
            who.at = at;
            if (planet.Apart(at, player.at) > 210f * Part) return;
            Away = false;
            there = true;
            who.Put(at, Random.Range(0f, 360f));
            pack.Jumped();
        }

        // ------------------------------------------------------------ building

        void Build(float dt)
        {
            var hut = party.Hut;
            if (hut == null || hut.Done) { party.Finished(); if (Now == Order.Build) Stand(dt); return; }
            if (Target != null) { Work(dt); return; }
            var step = hut.For(this);
            if (step == null) { Stand(dt); Glance(); return; }
            if (!hut.Paid(step))
            {
                // Out of material: they dig up what is missing.
                hut.Release(this);
                bool wood = hut.matter == "wood";
                if (Seek(hut.At, 100f, false, wood, !wood)) return;
                party.RanOut(this, wood ? "wood" : "stone");
                return;
            }
            who.actor.Wield(Tool);
            var at = hut.Stand(step);
            if (tries <= 3)
            {
                // Round the corners of what stands already.
                var next = hut.Round(who.at, at);
                if (!Go(next, next == at ? 0.7f : 0.45f, false, dt) || next != at) return;
            }
            float face = Angle(Flat(hut.Spot(step)) - Flat(who.at));
            Stand(dt, face);
            if (who.actor.Struck)
            {
                party.Struck(who.at);
                if (++blows < 3) return;
                // Nobody is walled in: they wait until the player steps aside.
                if (!hut.Clear(step, player.at)) { blows = 2; return; }
                blows = tries = 0;
                party.PutUp(this, step);
            }
            else if (!who.actor.Attacking && (swing -= dt) <= 0f) { swing = 0.3f; who.actor.Attack(); }
        }

        // ------------------------------------------------------------ beside the player

        /// <summary>Out of the way of a bout, with their eyes on it.</summary>
        void StandBack(float dt)
        {
            var away = Flat(who.at) - Flat(player.at);
            var wish = new Wish { face = Angle(-away) };
            if (away.magnitude < (who.Pace > 0.3f ? 7f : 5.5f)) wish.way = (away.sqrMagnitude > 0.01f ? away.normalized : Vector2.right) * 0.6f;
            who.Tick(wish, dt);
        }

        void Follow(float dt)
        {
            // Beside the player rather than behind, where they would stand in front of the camera.
            var town = who.town;
            bool inside = town != null && town.Covered(player.at);
            var beside = player.at + Quaternion.Euler(0f, player.heading, 0f) * new Vector3((inside ? 1.35f : 2.1f) * side, 0f, inside ? 0.3f : 0.5f);
            if (town != null)
            {
                var up = new Vector3(0f, 1f, 0f);
                beside = town.Clear(player.at + up, beside + up) - up;
            }
            var gap = beside - who.at;
            float far = new Vector2(gap.x, gap.z).magnitude;
            if (far > Behind || Mathf.Abs(gap.y) > 220f) { Return(); return; }
            var wish = new Wish();
            float keep = who.Pace > 0.5f ? 0.5f : player.Pace > 0.5f ? 0.9f : 2.2f;
            if (far > keep)
            {
                wish.way = new Vector2(gap.x, gap.z) / far;
                wish.stroll = far < 4f && player.Pace < 2.2f;
                wish.sprint = far > 11f;
                if (far < 3f && !wish.sprint && !wish.stroll) wish.way *= Mathf.Clamp(player.Pace / Explorer.Run + 0.2f, 0.4f, 1f);
                if (player.Pace > 6f && far > 2f) wish.sprint = true;
            }
            // They fly when the player flies, when they fall far behind, and when they are stuck.
            bool stuck = far > (inside ? 2.6f : 7f) && who.Pace < 0.6f && !who.swimming;
            lost = stuck ? lost + dt : 0f;
            if (inside && lost > 2.5f && !player.airborne)
            {
                // The door was round the corner. They are quick about it when nobody looks.
                lost = 0f;
                who.Put(new Vector3(beside.x, player.at.y, beside.z), player.heading);
                return;
            }
            bool fly = !inside && (gap.y > 3.5f || player.airborne && player.Above > 5f || far > 26f || stuck);
            wish.jump = fly && !who.airborne;
            wish.holdJump = fly && who.airborne && (gap.y > -1f || who.Above < 3f);
            who.actor.headYaw = who.Pace < 0.3f ? Mathf.Clamp(Mathf.DeltaAngle(who.heading, Angle(Flat(player.at) - Flat(who.at))), -55f, 55f) : 0f;
            if (who.fuel < 0.05f && fly) who.fuel = 0.4f;           // they brought a bigger tank
            who.Tick(wish, dt);
        }
    }
}
