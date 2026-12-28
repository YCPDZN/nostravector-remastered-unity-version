using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Chapter II, "The Lion of Harbin", begins with a night of lions. Orion has nursed the wanderer for two weeks and comes along for some air. A woman calls
    /// him: lions at her door, and a child on the way. The two of them run to the farmhouse east of town and drive the lions off. What
    /// happens behind the second door is in Birth.cs. Words and recordings up to there are from the browser game.
    /// </summary>
    public partial class Escape
    {
        const string Mascar = "ORION MASCAR", Caller = "WOMAN ON THE PHONE", Behind = "WOMAN BEHIND THE DOOR";

        static readonly string[] Waking =
        {
            "You\u2019re awake. Good. For a while there I wasn\u2019t sure you were coming back to us.",
            "Two weeks you\u2019ve been in that bed. Fever, mostly. You said a lot of things. Most of them didn\u2019t make sense.",
            "One of them did. But that can wait.",
            "Get some air. Stretch your legs. Just don\u2019t wander too far, and if anyone asks, you\u2019re my cousin from the coast."
        };
        static readonly (string who, string text)[] Called =
        {
            (Mascar, "Hold on. That\u2019s my phone."),
            (Mascar, "Hello? Slow down, slow down. I can\u2019t understand you. Who is this?"),
            (Caller, "Please, you have to help me! Lions. They came over the fence and broke the door in. I locked myself in the back room."),
            (Mascar, "Lions? Where are you? Are you hurt?"),
            (Caller, "The farmhouse east of town, past the dry riverbed. I\u2019m not hurt, but\u2026 the baby. I\u2019m expecting, and it\u2019s coming. It\u2019s coming now, and I can\u2019t get out!"),
            (Mascar, "Listen to me. Stay in that room, keep the door shut and keep breathing. We\u2019re coming."),
            (Mascar, "You heard that. A woman alone, lions at her door and a baby on the way. Grab whatever you can and follow me. We go now.")
        };
        static readonly (string who, string text)[] Knocked =
        {
            (Mascar, "It\u2019s safe now. The lions are gone. Ma\u2019am? It\u2019s Orion Mascar, the man you spoke to on the phone. Can you hear me?"),
            (Behind, "I\u2026 I hear you. Please. Please come in.")
        };

        const int Pride = 3;
        /// <summary>Metres from the middle of the farm within which the lions are what matters, and within which it is all there.</summary>
        const float Yard = 27f, There = 130f;
        /// <summary>Seconds of a walk with Orion before his phone rings.</summary>
        const float Air = 9f;

        /// <summary>A deed everybody hears about: how good, and what it was.</summary>
        public Action<int, string> Good;

        SightView farm;
        Lions lions;
        int left = Pride;
        float strolled, clawed;
        bool fought;
        AudioClip kindle, quench, sweep, swing, sear, bell;

        Companion Friend => party.Mate("orion");

        // ------------------------------------------------------------ where things are

        Vector3 Farm(float x, float y, float z) => farm.Scene(new Vector3(x, y, z));
        double Off(SightView v) => Planet.Between(planet.DirectionAt(player.at), v.sight.Direction);
        bool Standing(SightView v) => v.root != null && v.root.gameObject.activeSelf;

        /// <summary>Down onto whatever floor is there.</summary>
        Vector3 On(Vector3 p)
        {
            float h = planet.Height(p.x, p.z);
            p.y = Mathf.Max(h, town.Top(p.x, p.z, Mathf.Max(h, p.y) + 0.35f));
            return p;
        }

        /// <summary>The player, for as long as a scene has them.</summary>
        void Pose(Vector3 at, float heading)
        {
            player.at = player.actor.ground = at;
            player.heading = player.actor.yaw = heading;
        }

        void Pose(PrologueActor who, string name, Vector3 at, float heading)
        {
            who.ground = at;
            who.yaw = heading;
            Nod(who, speaking && speaker == name);
            who.Pose(Time.deltaTime);
        }

        /// <summary>No scene is filmed through a wall or out of the ground.</summary>
        void Film(Vector3 eye, Vector3 focus, float angle)
        {
            eye = town.Clear(focus, eye);
            eye.y = Mathf.Max(eye.y, planet.Height(eye.x, eye.z) + 0.25f);
            Shot = (eye, focus, angle);
        }
        void Mind() { if (Shot is (Vector3 eye, Vector3 focus, float angle)) Film(eye, focus, angle); }

        /// <summary>One line, with something to see in every frame of it.</summary>
        IEnumerator Line(string who, string text, string file, Action<float> each)
        {
            var line = StartCoroutine(Say(who, text, file));
            for (float t = 0f; t == 0f || speaking; t += Time.deltaTime) { each(t); yield return null; }
            yield return line;
        }

        // ------------------------------------------------------------ what to do next

        /// <summary>Nico has called, and needs them now.</summary>
        public bool Urgent => Told.landed && Told.called && !Told.nico && Off(harbour) < 40000.0;

        string FarmGoal
        {
            get
            {
                if (Told.nico) return TownGoal;
                bool far = Off(harbour) > 40000.0;
                if (far) return Told.inside ? "Return to Nico\u2019s farmhouse in South Africa" : "Return to Ad-Nostra in South Africa";
                if (!Told.joined) return "Speak to Orion Mascar";
                if (!Told.called) return "Take a walk with Orion";
                if (!Told.farm) return "Hurry to the farmhouse east of town";
                if (!Told.lions) return "Drive off the lions";
                if (!Told.inside) return "Call out at the farmhouse door";
                return !linen ? "Fetch the clean sheets from the chest" : !water ? "Fetch the kettle from the stove" : "Deliver the baby";
            }
        }

        (Vector3 at, string name)? FarmMark
        {
            get
            {
                if (Told.nico) return TownMark;
                if (Told.joined && !Told.called || playing != null || Off(harbour) > 40000.0) return null;
                if (!Told.joined) return (Road(5.6f, 0f, 145.6f), "ORION");
                if (!Told.inside) return (Farm(Told.lions ? 0f : -8f, 0f, 0f), "FARMHOUSE");
                return !linen ? (Chest, "SHEETS") : !water ? (Stove, "KETTLE") : (Farm(11.2f, 0f, -2.4f), "NICO");
            }
        }

        string FarmOffer
        {
            get
            {
                if (playing != null) return null;
                if (FerryOffer is string sails) return sails;
                if (Told.nico && (Told.summoned || !(Standing(farm) && Off(farm) < There))) return TownOffer;
                if (!Told.joined) return Standing(harbour) && Near(Road(5.6f, 0f, 145.6f), 3f) ? "Speak to Orion" : null;
                if (!Told.lions || !Standing(farm)) return null;
                if (Told.inside) return IndoorOffer;
                var q = farm.Local(player.at);
                return q.x > -1.4f && q.x < Farmhouse.Between && Mathf.Abs(q.z) < Farmhouse.Side && q.y < 1.5f ? "Call out at the door" : null;
            }
        }
        bool Near(Vector3 p, float within) => (Flat(p) - Flat(player.at)).sqrMagnitude < within * within && Mathf.Abs(p.y - player.at.y) < 2f;

        void FarmUse()
        {
            if (FarmOffer == null) return;
            if (FerryOffer != null) playing = StartCoroutine(Crossover());
            else if (Told.nico && (Told.summoned || !(Standing(farm) && Off(farm) < There))) TownUse();
            else if (!Told.joined) playing = StartCoroutine(Woken());
            else if (!Told.inside) playing = StartCoroutine(Knock());
            else IndoorUse();
        }

        // ------------------------------------------------------------ every frame

        void FarmTick(float dt, bool free)
        {
            if (save.chapter < 2) { save.chapter = 2; Changed?.Invoke(); }

            if (playing == null)
            {
                // Until somebody speaks to him he waits by his bench.
                bool waits = !Told.joined && Standing(harbour) && Off(harbour) < 300.0;
                if (waits)
                {
                    var o = Orion();
                    var at = On(Road(5.6f, 0f, 145.6f));
                    o.pace = 0f;
                    Pose(o, Mascar, at, Near(at, 9f) ? Look(at, player.at) : Along(-1f, -0.35f));
                }
                if (orion != null && !Told.Bedside && orion.gameObject.activeSelf != waits) orion.gameObject.SetActive(waits);
            }
            if (Told.joined && !Told.called && playing == null && free && Friend is Companion mate)
            {
                bool walk = !camp.Driving && !player.airborne && !player.swimming && mate.Follows && mate.Shown && !mate.who.airborne && !mate.who.swimming && (mate.who.at - player.at).magnitude < 9f && Off(harbour) < 3000.0 && !party.Speaking && !ui.Sheet.Open;
                if (walk && (strolled += dt) > Air) playing = StartCoroutine(Ringing());
            }
            if (Told.called && !Told.farm && Off(farm) < 55.0) { Told.farm = true; ui.Notice("LIONS IN THE YARD", "DRIVE THEM OFF", 4.5f); Changed?.Invoke(); }
            Prowl(dt);
            Indoors(dt);
            Haunted(dt, free);
            TownTick(dt, free);
        }

        // ------------------------------------------------------------ awake

        IEnumerator Woken()
        {
            party.Absent = Mine = true;
            skipped = false;
            Film(true);
            var o = Orion();
            o.gameObject.SetActive(true);
            o.pace = 0f; o.kneel = 0f; o.hunch = 0f; o.lunge = 0f;
            Vector3 his = On(Road(5.6f, 0f, 145.6f)), mine = On(Road(5.2f, 0.1f, 143.3f));
            var w = player.actor;
            w.Wield(null);
            for (int i = 0; i < Waking.Length && !skipped; i++)
            {
                int n = i;
                yield return Line(Mascar, Waking[i], "Wake_" + (i + 1), t =>
                {
                    Pose(mine, Look(mine, his));
                    Pose(o, Mascar, his, Look(his, mine));
                    if (n == 0 && t < 2.2f) Shot = (Road(0.6f, 1.9f, 140.6f + t * 0.1f), Vector3.Lerp(w.Head.position, o.Head.position, 0.6f), 38f);
                    else if (n == 1) Close(o, 1.5f, 0.35f);
                    else if (n == 2) Over(o, w, -1f, 28f);
                    else Over(o, w, 1f);
                    Mind();
                });
            }
            var turned = Look(his, mine);
            Told.joined = true;
            strolled = 0f;
            o.gameObject.SetActive(false);
            party.Join("orion", his, turned);
            party.Absent = false;
            Release();
            Film(false);
            Face?.Invoke(player.heading);
            ui.Notice("ORION MASCAR", "JOINED YOUR PARTY", 5f);
            Changed?.Invoke();
            playing = null;
        }

        // ------------------------------------------------------------ the call

        IEnumerator Ringing()
        {
            bell ??= Sounds.Ring();
            ui.Notice("ORION\u2019S PHONE IS RINGING", "INCOMING CALL", 3.5f);
            sound(bell, 0.75f);
            yield return new WaitForSeconds(2.2f);
            var mate = Friend;
            // Whoever has taken off in the meantime, or sat down in a rover, comes back to it.
            if (mate == null || camp.Driving || player.airborne || player.swimming || mate.who.swimming) { strolled = Air * 0.5f; playing = null; yield break; }
            sound(bell, 0.75f);
            party.Absent = Mine = true;
            skipped = false;
            Film(true);
            var o = Orion();
            var w = player.actor;
            w.Wield(null);
            o.gameObject.SetActive(true);
            o.pace = 0f; o.kneel = 0f; o.hunch = 0f; o.lunge = 0f;
            Vector3 mine = On(player.at), his = mate.who.at;
            float apart = (Flat(his) - Flat(mine)).magnitude;
            if (apart < 1.7f || apart > 5f || Mathf.Abs(his.y - mine.y) > 1f) his = town.Around(mine + Quaternion.Euler(0f, player.heading, 0f) * new Vector3(1.5f, 0.2f, 1.9f), 0.35f);
            his = On(his);
            for (int i = 0; i < Called.Length && !skipped; i++)
            {
                int n = i;
                var (who, text) = Called[i];
                yield return Line(who, text, "Call_" + (i + 1), t =>
                {
                    // He turns away with the phone, and back to them once he has hung up.
                    o.onCall = n > 0 && n < 6 || n == 0 && t > 1.1f;
                    float towards = Look(his, mine), away = towards + 62f;
                    float now = n == 0 ? towards : n == 6 ? Mathf.LerpAngle(away, towards, Smooth(t / 0.6f)) : Mathf.LerpAngle(towards, away, n == 1 ? Smooth(t / 0.8f) : 1f);
                    Pose(mine, Look(mine, his));
                    Pose(o, Mascar, his, now);
                    var between = Vector3.Lerp(w.Head.position, o.Head.position, 0.65f);
                    var side = Vector3.Cross(Vector3.up, (his - mine).normalized);
                    if (n == 0) Shot = (between + side * 3.6f + new Vector3(0f, 0.1f, 0f), between - new Vector3(0f, 0.15f, 0f), 40f);
                    else if (n == 2) Close(o, 1.35f - t * 0.02f, 0.75f, 0.05f, 28f);
                    else if (n == 4) Over(o, w, 1f, 34f, 1.6f);
                    else if (n == 6) Over(o, w, -1f, 30f);
                    else Close(o, n == 5 ? 1.15f : 1.6f, n == 3 ? 0.55f : -0.3f);
                    Mind();
                });
            }
            float last = Look(his, mine);
            o.onCall = false;
            o.gameObject.SetActive(false);
            Told.called = true;
            mate.who.Put(his, last);
            party.Absent = false;
            Release();
            Film(false);
            Face?.Invoke(Look(player.at, farm.at));
            ui.Notice("A FARMHOUSE EAST OF TOWN", "LIONS AT THE DOOR", 5.5f);
            Changed?.Invoke();
            playing = null;
        }

        // ------------------------------------------------------------ the lions

        /// <summary>There are lions around the player, and they are on the ground among them.</summary>
        public bool Fights => Among || Cornered || Avenging;
        bool Among => lions != null && lions.Left > 0 && playing == null && !Mine && !camp.Driving && Off(farm) < Yard && player.Above < 2.5f;

        void Prowl(float dt)
        {
            double off = Off(farm);
            if (Told.called && !Told.lions && lions == null && Standing(farm) && off < 170.0) lions = Hungry();
            if (lions == null) { party.Battle(false, 1f, dt); return; }
            if (!Standing(farm) || off > 420.0) { party.Hush(true); lions.Remove(); lions = null; EndFight(); Sheathe(); return; }

            bool fights = Among;
            lions.Tick(dt, fights ? player : null);
            left = Mathf.Max(lions.Left, Told.lions ? 0 : 1);
            clawed -= dt;
            if (fights)
            {
                if (!fought) { fought = true; health = Full; hurt = 0f; }
                health = Mathf.Min(Full, health + 1.6f * dt);
                hurt = Mathf.MoveTowards(hurt, health < 35f ? 0.30f : 0f, dt * 0.8f);
                ui.Red = hurt + beat * (health < 35f ? 0.16f : 0f);
                heartRate = health < 35f ? 1.7f : 0f; heartLoud = 0.6f;
                ui.Duel(lions.Left == 1 ? "THE LAST LION" : "THE LIONS", lions.Fight, 1f, Mathf.Clamp01(health / Full), 1f, Vector3.zero, false, false, false, null);
            }
            else if (fought) EndFight();
            Cover();
            party.Battle(fights && lions.Left > 0, Mathf.Clamp01(health / Full), dt);

            if (lions.Left == 0 && !Told.lions)
            {
                Told.lions = true;
                EndFight();
                ui.Notice("THE LIONS ARE GONE", "CHECK ON THE WOMAN", 5f);
                Good?.Invoke(3, "Saved a stranger from the lions");
                Changed?.Invoke();
            }
            if (lions.Gone) { lions.Remove(); lions = null; }
        }

        Lions Hungry()
        {
            kindle ??= Sounds.Kindle(true); quench ??= Sounds.Kindle(false); sweep ??= Sounds.Hum(); swing ??= Sounds.Swing(); sear ??= Sounds.Sear();
            return new Lions(planet, town, farm, transform, left, sound) { Bites = Bitten };
        }

        void EndFight()
        {
            if (!fought) return;
            fought = false;
            hurt = heartRate = 0f;
            ui.Red = 0f;
            ui.EndDuel();
        }

        void Bitten(float raw, Vector3 from)
        {
            if (!Among || clawed > 0f) return;
            if (player.actor.Untouchable) { ui.Word("DODGED", 0.7f); return; }
            clawed = 0.9f;
            if (Wound(raw, from)) playing = StartCoroutine(Mauled());
        }

        /// <summary>The player swings at them.</summary>
        /// <returns>False when there was no lion in the way.</returns>
        public bool Struck(float further)
        {
            if (Avenging) return Avenged_(further);
            if (Cornered) return Strikes_(further);
            if (!Among) return false;
            var (grip, matter) = Arms.Of(camp.InHand);
            float hurt = Difficulties.DamageDealt(8f + Arms.Bite(grip, matter) * (1f + 1.15f * player.actor.Charged) * (player.actor.Combo == 2 ? 1.35f : 1f) * Levels.Might(save.growth.Level - 1));
            int were = lions.Left;
            if (!(lions.Struck(player.at, player.heading, further, hurt) is Vector3 at)) return false;
            if (lions.Left < were) party.Felled(null);
            sound(player.actor.Burning ? sear : thud, 0.9f);
            life.Burst(at, 0.25f, 5);
            jolt = Mathf.Max(jolt, 0.5f);
            return true;
        }

        /// <summary>It begins again at the gate, with those lions that are left.</summary>
        IEnumerator Mauled()
        {
            Mine = true;
            party.Hush(true);
            ui.EndDuel();
            heartRate = 0f;
            ui.Letterbox(true);
            var w = player.actor;
            w.Calm();
            var eye = player.at + Quaternion.Euler(0f, player.heading + 28f, 0f) * new Vector3(0f, 1.4f, 3.4f);
            for (float t = 0f; t < 2.4f; t += Time.deltaTime)
            {
                w.collapse = Mathf.Clamp01(t / 1.3f);
                Film(eye, w.Head.position, 44f);
                Dark(Part(t, 1.1f, 2.3f));
                yield return null;
            }
            ui.Notice("THE LIONS BROUGHT YOU DOWN", "AGAIN", 3f);
            blood.Clean();
            lions?.Remove();
            lions = null;
            yield return new WaitForSeconds(1.2f);
            Release();
            Shot = null;
            ui.Letterbox(false);
            ui.Red = 0f;
            fought = false;
            Sheathe();
            player.Put(On(Farm(-31f, 0.1f, 0f)), farm.turn + 90f);
            Face?.Invoke(player.heading);
            Friend?.who.Put(On(Farm(-33f, 0.1f, 1.8f)), farm.turn + 90f);
            playing = null;
            yield return Darken(0f, 0.8f);
        }

        // ------------------------------------------------------------ those who came along

        /// <summary>How somebody who travels with the wanderer is getting on with the lions.</summary>
        class Ally
        {
            public Companion who;
            public int cuts;
            public float next;
            public bool drawn;
        }

        readonly List<Ally> allies = new List<Ally>();

        /// <summary>
        /// While there are lions everybody goes for the nearest of them with the weapon they carry, strikes once or twice, and steps back.
        /// Set as what leads them.
        /// </summary>
        Wish? Covering(Ally ally)
        {
            if (!fought || lions == null) return null;
            var c = ally.who.who;
            var body = c.actor;
            if (c.airborne || c.swimming || (Flat(c.at) - Flat(player.at)).magnitude > 15f || !(lions.Nearest(c.at, 20f) is Vector3 lion)) return null;
            body.Wield(ally.who.Weapon);
            if (!ally.drawn) { ally.drawn = true; ally.cuts = 0; ally.next = Random.Range(0.2f, 0.8f); if (body.Burning) sound(kindle, 0.7f); }
            var (grip, matter) = Arms.Of(ally.who.Weapon);
            float reach = Arms.Reach(grip), close = 1.8f + reach;

            // The blow of the last frame.
            int were = lions.Left;
            if (body.Struck && lions.Struck(c.at, c.heading, reach, (6f + 0.48f * Arms.Bite(grip, matter)) * (body.Combo == 2 ? 1.35f : 1f) * Levels.Might(ally.who.Gained)) is Vector3 hit)
            {
                sound(body.Burning ? sear : thud, 0.7f);
                life.Burst(hit, 0.2f, 4);
                if (lions.Left < were) party.Felled(ally.who);
                if (!(lions.Nearest(c.at, 20f) is Vector3 other)) return new Wish();
                lion = other;
            }

            ally.next -= Time.deltaTime;
            var gap = Flat(lion) - Flat(c.at);
            float far = gap.magnitude, face = Look(c.at, lion);
            var way = far > 0.05f ? gap / far : Vector2.up;
            if (body.Attacking)
            {
                if (ally.cuts > 0 && far < close + 0.9f && body.Attack()) { ally.cuts--; sound(body.Burning ? sweep : swing, 0.5f); }
                float rush = body.Rush;
                return new Wish { face = face, dashing = rush > 0f && far > 1.5f, dash = way * rush };
            }
            // Never through the wanderer, or through each other.
            var aside = Clear(c.at, player.at, 1.4f);
            foreach (var a in allies) if (a != ally && a.who.Shown) aside += Clear(c.at, a.who.who.at, 1.2f);
            if (ally.next > 0f)
            {
                float keep = Mathf.Abs(far - 3.4f) < 0.4f ? 0f : Mathf.Clamp(far - 3.4f, -0.5f, 0.5f);
                return new Wish { way = Vector2.ClampMagnitude(way * keep + aside, 1f), face = face };
            }
            if (far > close) return new Wish { way = Vector2.ClampMagnitude(way + aside, 1f), sprint = far > 6f, face = far < 4f ? face : (float?)null };
            if (Mathf.Abs(Mathf.DeltaAngle(c.heading, face)) < 25f && body.Attack())
            {
                ally.cuts = Random.Range(0, 2);
                ally.next = Random.Range(1.9f, 2.8f);
                sound(body.Burning ? sweep : swing, 0.5f);
            }
            return new Wish { face = face };
        }

        /// <summary>A step away from somebody who is too close.</summary>
        static Vector2 Clear(Vector3 me, Vector3 other, float room)
        {
            var off = Flat(me) - Flat(other);
            float far = off.magnitude;
            return far >= room ? Vector2.zero : (far > 0.1f ? off / far : Vector2.right) * (room - far) * 1.6f;
        }

        void Cover()
        {
            foreach (var c in party.All)
            {
                if (allies.Exists(a => a.who == c)) continue;
                var ally = new Ally { who = c };
                allies.Add(ally);
                c.led = () => Covering(ally);
            }
            if (!fought) Sheathe(false);
        }

        /// <param name="now">Otherwise they finish their blow first.</param>
        void Sheathe(bool now = true)
        {
            foreach (var a in allies)
            {
                if (!a.drawn || !now && a.who.who.actor.Attacking) continue;
                a.drawn = false;
                a.cuts = 0;
                // Companion.cs decides from here on whether they still show it.
                if (a.who.who.actor.Burning && !party.Drawn(a.who)) sound(quench, 0.5f);
            }
        }

        // ------------------------------------------------------------ at the door

        IEnumerator Knock()
        {
            party.Absent = Mine = true;
            skipped = false;
            Sheathe();
            Film(true);
            var o = Orion();
            var w = player.actor;
            w.Wield(null);
            o.gameObject.SetActive(true);
            o.pace = 0f; o.kneel = 0f; o.hunch = 0f; o.lunge = 0f; o.raise = 0f;
            Vector3 his = On(Farm(5.4f, 0.2f, 1.45f)), mine = On(Farm(3.9f, 0.2f, 0.7f));
            var inner = Farm(Farmhouse.Between, 1.45f, 1.55f);
            for (int i = 0; i < Knocked.Length && !skipped; i++)
            {
                int n = i;
                var (who, text) = Knocked[i];
                yield return Line(who, text, "Door_" + (i + 1), t =>
                {
                    Pose(mine, Look(mine, his));
                    Pose(o, Mascar, his, farm.turn + 90f);
                    if (n == 0 && t < 3.2f) Film(Farm(2.9f, 1.75f, -0.4f), o.Head.position, 46f);
                    else if (n == 0) Film(Farm(5.95f, 1.62f, 0.35f), o.Head.position, 36f);
                    else Film(Farm(3.7f - t * 0.05f, 1.6f, 2.3f), Vector3.Lerp(inner, o.Head.position, 0.3f), 38f);
                });
            }
            ui.Hush();
            sound(thud, 0.4f);
            yield return Darken(1f, 0.9f);
            yield return Labour();
            playing = null;
        }
    }
}
