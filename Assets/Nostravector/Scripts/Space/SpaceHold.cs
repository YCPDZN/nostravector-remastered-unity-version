using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, after the House of Commons: the hold under the needle of Ulmira (Gaol.cs). A door was left open for them. They go in alone and unseen, past
    /// two of the Catharsis (Brood.cs) that nothing they carry can hurt; find the true Darius Ancin behind bars; and take the rifle that goes through a
    /// shell. In that moment the Catharsis speak, the door shuts, and now they have to shoot their way out. By then others of them are aboard the ship
    /// (SpaceBrood.cs). The rifle, the round, the words and the recordings are those of the browser game, and the plot is the user's.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>The weapon and the true Darius Ancin are still down there.</summary>
        bool ToHold => Awake4 && save.station.ancinFake && !save.station.ancinFreed;
        /// <summary>They have been down there, and the ship is not theirs any more.</summary>
        bool Overrun => Awake4 && save.station.ancinFreed && !save.station.jewelRetaken;

        /// <summary>What there is to do from the voice in the House of Commons on.</summary>
        string Ulmira_
        {
            get
            {
                var s = save.station;
                if (Hatching) return Hatching_goal;
                if (s.jewelRetaken) return s.zarkDream ? Palace_ : decks != null ? $"The {Ship.name} is yours  \u00b7  catch your breath" : $"Catch your breath aboard the {Ship.name}";
                if (cave != null && cave.hold) return Holding;
                if (Overrun) return decks != null ? brood != null && brood.Left > 0 ? $"Clear the Catharsis from the {Ship.name}  \u00b7  {brood.Left} on this deck" : "Take the lift to the next deck" : $"Get back aboard the {Ship.name}: the Catharsis are inside";
                if (heavens.system.id != Gaol.System_) return "Jump to Ulmira Hollow: the weapon and the real Darius Ancin are on Ulmira I";
                if (on == null || on.world.id != Gaol.World) return "Land at the spaceport of Ulmira, on Ulmira I";
                return Strolls_in != null ? "A door was left open, at the foot of the needle" : "Go into Ulmira. A door was left open there";
            }
        }
        string Holding
        {
            get
            {
                var s = save.station;
                if (Hatching) return Hatching_goal;
                if (s.holdCleared) return s.ancinFreed ? "Get out, with Darius Ancin" : "Break the lock of his cell";
                if (s.shellBreaker) return brood != null && brood.Left > 0 ? $"Shoot your way out  \u00b7  {brood.Left} of them" : "Shoot your way out";
                return s.holdMet ? "Take the rifle from its stand. Stay out of their sight" : "Sneak in. Find Darius Ancin, and the weapon";
            }
        }

        // ------------------------------------------------------------ the door in the city

        Transform mouth;
        static readonly Vector3 MouthAt = new Vector3(0f, 0f, 18.2f), BeforeMouth = new Vector3(0f, 0f, 21.4f);

        /// <summary>It is there from the moment the voice has told them.</summary>
        void Opens_mouth()
        {
            bool wants = metroRoot != null && metro != null && metro.id == Gaol.City && Awake4 && save.station.ancinFake;
            if (wants == (mouth != null)) return;
            if (!wants) { Destroy(mouth.gameObject); mouth = null; return; }
            mouth = new GameObject("The open door").transform;
            mouth.SetParent(metroRoot, false);
            mouth.localPosition = MouthAt;
            var pen = new Pen().Seed(41);
            Gaol.Mouth(pen);
            Shown.Under(mouth, pen, "Mouth");
            Glows(mouth, new Vector3(0f, 2.4f, 1.6f), new Color(1f, 0.16f, 0.12f), 12f, 16f);
            if (Beneath_ && !SpawnServes && Once("spawn.below")) { Sound(ping, 0.4f, 0.7f); ui.Notice("SIDE QUEST  \u00b7  OPTIONAL", "SOMETHING STILL LIVES UNDER ULMIRA", 6f, "By the open door at the foot of the needle. Beat one of the Spawn, and anoint it"); }
        }

        bool Mouth_(ref string offer, ref Action does)
        {
            if (mouth == null || !ToHold && !Beneath_ || airborne || Flat(metroRoot.TransformPoint(BeforeMouth) - feet).magnitude > 3.4f) return false;
            offer = Beneath_ ? "Go down to the Spawn" : save.station.shellBreaker ? "Go back in for Darius Ancin" : "Go in by the open door";
            does = () => StartCoroutine(Sneaks_in());
            return true;
        }

        /// <summary>On the glass, on foot.</summary>
        void HoldMark(Vector3 from)
        {
            if (Overrun && on != null)
            {
                var ship_ = (Vector3)(float3)(shipAt - here);
                float to = (ship_ - from).magnitude;
                if (to > 12f) ui.Mark(view, ship_ + transform.rotation * on_way * 5f, Ship.name.ToUpperInvariant(), $"The Catharsis are aboard  \u00b7  {Metres(to)}", Gold);
                return;
            }
            if (mouth == null || !ToHold && !(Beneath_ && !SpawnServes)) return;
            var at = mouth.position + mouth.up * 7.6f;
            float far = (at - from).magnitude;
            if (far > 9f) ui.Mark(view, at, Beneath_ ? "THE SPAWN UNDER ULMIRA" : "A DOOR WAS LEFT OPEN", Metres(far), Gold);
        }
        Vector3 on_way => on == null ? Vector3.up : (Vector3)(float3)math.normalize(here - on.at);

        /// <summary>In flight.</summary>
        void HoldMark(Action<double3, float, string, Color> mark)
        {
            if (!ToHold || heavens.system.id != Gaol.System_) return;
            var (m, b, _) = GreatCity();
            if (m == null || m.id != Gaol.City) return;
            Leads(mark, b, m.way, MiddleOf(m, b), "Ulmira  \u00b7  the weapon, and Darius Ancin", Gold);
        }

        // ------------------------------------------------------------ in, and out again

        IEnumerator Sneaks_in()
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            Sound(thud, 0.4f, 0.55f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.6f)) { ui.Black = black; yield return null; }
            Unmeet();
            Destroy(walker.gameObject);
            walker = null; pack = null;
            vigour = MostVigour;
            yield return null;
            Goes_down();
            Snapshot();
            if (Hatching) Says_below();
            else ui.Notice("UNDER ULMIRA", "THE HOLD", 4.6f, "Your companions wait outside. This only works if nobody sees you");
            yield return null;
            doing = Doing.Walks;
        }

        void Goes_down()
        {
            // The city over it would stand in the middle of it. It is drawn again when they come out
            if (metroRoot != null) Destroy(metroRoot.gameObject);
            metro = null; metroRoot = null; metroDrawn = null; metroOn = null; metroBeam = null; mouth = null;
            metroCars.Clear();
            Delves(Gaol.Floor, false);
            // They are met anew down there, so only now
            if (party != null) { party.Absent = true; party.Tick(0f, false, false); }
            allies.Clear();
        }

        /// <summary>By the door they came in by, into the city.</summary>
        IEnumerator Slips_out()
        {
            doing = Doing.Delves;
            ui.Prompt(null);
            Sound(thud, 0.4f, 0.55f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            Crumble();
            if (impacts != null) Destroy(impacts.gameObject);
            impacts = null;
            if (party != null) party.Absent = false;
            key.intensity = Sunlight;
            key.color = heavens.light;
            heavens.Lit();
            ship.gameObject.SetActive(true);
            var b = heavens.bodies.Find(q => q.world.id == Gaol.World);
            if (b == null) { yield return To("Space"); yield break; }
            var m = Metropolis.All.First(q => q.id == Gaol.City);
            if (!space.ground.Any || space.ground.world != Gaol.World) { var pad = m.At(m.Pad); space.ground = new Grounded { world = Gaol.World, x = pad.x, y = pad.y, z = pad.z, yaw = 180f }; }
            doorstep = m.At(BeforeMouth.z + 1f);
            yield return WakeAshore(b);
            Snapshot();
            if (!Overrun) yield break;
            // As the browser game has it
            yield return Quiet_(1.2f);
            if (!Overrun || leaving || decks != null) yield break;
            Sound(Sounds.Alarm(), 0.4f, 0.8f);
            ui.Notice("YOUR SHIP HAS FALLEN QUIET", "ITS DOORS ARE OPEN", 6f, $"The Catharsis are aboard the {Ship.name}. Darius Ancin hides in the city until she is yours again");
        }

        // ------------------------------------------------------------ what is down there

        Brood brood;
        Transform prize, lock_, shutter;
        PrologueActor captive;
        Vector3 captiveAt;
        float captiveYaw, shuts, opens_, comesIn, lastGlance;
        int waves;
        bool caught_, told_;
        /// <summary>The rifle is off its stand, and all of them know.</summary>
        bool Alarmed => save.station.shellBreaker && !save.station.holdCleared;
        /// <summary>How many more come in by the gate.</summary>
        const int More = 3;

        void Keeps()
        {
            Kindles();
            foreach (var c in curtain) if (c != null) Destroy(c.gameObject);
            curtain = null;
            var s = save.station;
            brood = new Brood(inside, catalog, impacts)
            {
                Inside = (p, wide) => Gaol.Inside(p, wide, false), Toward = Gaol.Toward, Ray = Gaol.Ray, Mauls = Claws_, Spots = Spotted_, Breaks = Broken_, Sound = (clip, loud, pitch) => Sound(clip, loud, pitch)
            };
            if (!s.holdCleared) for (int i = 0; i < Gaol.Rounds.Length; i++) { var r = Gaol.Rounds[i]; var at = r[4]; at.y = 0f; brood.Add(at, i == 0 ? -90f : 200f, 4.2f, false, r, 5); }
            if (Hatching) Hatches();
            waves = s.holdCleared ? More : 0; comesIn = 2.2f; shuts = opens_ = 0f; caught_ = told_ = false;
            Pen pen;
            if (!s.shellBreaker)
            {
                prize = new GameObject("The rifle").transform;
                prize.SetParent(inside, false);
                prize.localPosition = Gaol.Stand + new Vector3(0f, 1.42f, 0f);
                prize.localScale = Vector3.one * 1.25f;
                pen = new Pen();
                Arms.Draw(pen, Grip.Rifle, Arms.Carapace);
                Shown.Under(prize, pen, "Rifle");
            }
            lock_ = new GameObject("The door of the cell").transform;
            lock_.SetParent(inside, false);
            lock_.localPosition = Gaol.DoorAt;
            pen = new Pen(); Gaol.Door(pen); Shown.Under(lock_, pen, "Door");
            shutter = new GameObject("The gate").transform;
            shutter.SetParent(inside, false);
            pen = new Pen(); Gaol.Shutter(pen); Shown.Under(shutter, pen, "Gate");
            Moves_doors(0f);
            if (s.ancinFreed) return;
            captive = PrologueActor.Cast("Darius Ancin", CompanionFile.Get("darius").Look(catalog), catalog, inside);
            captive.pace = 0f;
            captiveAt = Gaol.His; captiveYaw = 90f;
            if (Alarmed) { brood.Rouse(); cavern.anger = 0.6f; }
        }

        void Leaves_hold() { brood?.Remove(); brood = null; prize = lock_ = shutter = null; captive = null; }

        /// <summary>The teeth over the gate, and the door of the cell.</summary>
        void Moves_doors(float dt)
        {
            shuts = Mathf.MoveTowards(shuts, Alarmed && waves >= More ? 1f : 0f, dt * 2.4f);
            opens_ = Mathf.MoveTowards(opens_, save.station.ancinFreed ? 1f : 0f, dt * 1.4f);
            if (shutter != null) shutter.localPosition = Gaol.Gate + new Vector3(0f, 3.4f * (1f - shuts * shuts), -0.45f);
            if (lock_ != null) lock_.localPosition = Gaol.DoorAt + new Vector3(0f, 0f, -2.7f * Mathf.SmoothStep(0f, 1f, opens_));
        }

        // ------------------------------------------------------------ every frame

        void Watches_hold(float dt)
        {
            if (brood == null) return;
            Moves_doors(dt);
            Turns_prize(dt);
            clawed -= 0f;
            bool loud = !airborne ? going.magnitude > 2.9f : power > 0.2f || going.magnitude > 2.9f;
            brood.Tick(feet, vigour > 0f && !scripted && !caught_, loud, dt);
            Captive_(dt);
            if (scripted || caught_) return;
            if (Alarmed && waves < More && (comesIn -= dt) <= 0f)
            {
                // Those from outside come in before it closes
                comesIn = 3.4f; waves++;
                brood.Add(new Vector3(waves % 2 == 0 ? -1.2f : 1.2f, 0f, Gaol.Near + 0.7f), 0f, 4.2f, false).wakes = 0.2f;
                Sound(thud, 0.8f, 0.55f); Sound(Sounds.Roar(0), 0.45f, 0.6f);
                if (waves == More) { Sound(smash, 0.8f, 0.5f); shake = Mathf.Max(shake, 0.4f); }
            }
            if (Alarmed && waves >= More && brood.Left == 0) Clears_hold();
            if (Hatching) Creeps_up(dt);
            Bars_brood();
        }

        void Turns_prize(float dt)
        {
            if (prize == null) return;
            prize.localRotation = Quaternion.Euler(0f, Time.time * 24f, 0f) * Quaternion.Euler(-14f, 0f, 0f);
            prize.localPosition = Gaol.Stand + new Vector3(0f, 1.42f + 0.04f * Mathf.Sin(Time.time * 1.7f), 0f);
        }

        /// <summary>The bars of the fight, for the nearest of them that knows about the player.</summary>
        void Bars_brood()
        {
            var o = brood.Aimed(feet, orbit, 26f, 50f) ?? brood.Nearest(feet, 14f);
            if (o == null || o.does is Brood.Does.Walks or Brood.Does.Looks) { if (barred) { barred = false; folk.EndDuel(); } return; }
            barred = true;
            folk.Duel(o.Name, o.health / o.most, 1f, vigour / MostVigour, 1f, o.at + new Vector3(0f, 1.9f * o.size, 0f), false, o.does == Brood.Does.Claws && o.time < 0.3f, o.does == Brood.Does.Reels, view, 0, 0);
            folk.Hold(Weapon_, Mathf.CeilToInt(vigour), Mathf.RoundToInt(MostVigour));
            folk.Rest(Mathf.Max(0, brood.Left - 1));
        }
        bool barred;

        void Captive_(float dt)
        {
            if (captive == null) return;
            var a = captive;
            var to = Flat(feet) - Flat(captiveAt);
            float far = to.magnitude, speed = 0f;
            if (save.station.ancinFreed && !scripted)
            {
                // Three steps behind them, all the way out
                var way = Flat(Gaol.Toward(captiveAt, feet)) - Flat(captiveAt);
                if (far > 2.4f && way.sqrMagnitude > 0.001f)
                {
                    way.Normalize();
                    speed = far > 6f ? 5.6f : far > 3.4f ? 4.2f : 1.7f;
                    captiveAt = Gaol.Inside(captiveAt + new Vector3(way.x, 0f, way.y) * (speed * dt), 0.4f, true);
                    captiveYaw = Mathf.MoveTowardsAngle(captiveYaw, Direction(way), 420f * dt);
                }
                else if (far < 1f && far > 0.01f) captiveAt = Gaol.Inside(captiveAt - new Vector3(to.x, 0f, to.y) / far * (dt * 1.6f), 0.4f, true);
            }
            else if (far < 9f || scripted) captiveYaw = Mathf.MoveTowardsAngle(captiveYaw, Direction(to), 150f * dt);
            a.headYaw = Mathf.Clamp(Mathf.DeltaAngle(captiveYaw, Direction(to)), -55f, 55f);
            a.ground = captiveAt; a.yaw = captiveYaw; a.pace = speed;
            a.Pose(dt);
        }

        /// <summary>In a scene everybody stands where they are.</summary>
        void Attends_hold(float dt)
        {
            Moves_doors(dt); Turns_prize(dt);
            brood?.Tick(feet, false, false, brood.all.Exists(o => o.does == Brood.Does.Hunts) ? 0f : dt);
            Captive_(dt);
        }

        void Offers_hold(ref string offer, ref Action does)
        {
            var s = save.station;
            if (brood == null || caught_) return;
            float Off(Vector3 at) => (Flat(at) - Flat(feet)).magnitude;
            if (Hatching)
            {
                if (brood.Beaten(feet) is Brood.One it) { offer = it.hunter ? $"Decide what becomes of {it.Name}" : "Decide what becomes of it"; does = () => StartCoroutine(Judges_spawn(it)); }
                else if (Off(Gaol.Gate) < 3f) { offer = "Go back out to Ulmira"; does = () => StartCoroutine(Slips_out()); }
                return;
            }
            if (!s.shellBreaker && Off(Gaol.Stand) < 2.3f) { offer = "Take the rifle"; does = () => StartCoroutine(Lifts_it()); }
            else if (s.holdCleared && !s.ancinFreed && Off(Gaol.DoorAt) < 3.2f) { offer = "Break the lock"; does = () => StartCoroutine(Frees_him()); }
            else if (!s.ancinFreed && !Alarmed && Off(Gaol.DoorAt) < 3.2f && feet.x > Gaol.DoorAt.x) { offer = "Talk to Darius Ancin"; does = () => StartCoroutine(Finds_him()); }
            else if (Off(Gaol.Gate) < 3f)
            {
                if (Alarmed) return;
                if (s.holdCleared && !s.ancinFreed) { offer = "Not without Darius Ancin"; does = () => ui.Notice("HE IS STILL IN HIS CELL", "DARIUS ANCIN", 3f, "At the far end, behind the bars"); }
                else { offer = "Go back out to Ulmira"; does = () => StartCoroutine(Slips_out()); }
            }
        }

        // ------------------------------------------------------------ seen

        void Spotted_(Brood.One by)
        {
            if (save.station.shellBreaker || caught_ || scripted) { if (save.station.shellBreaker) brood.Rouse(); return; }
            caught_ = true;
            StartCoroutine(Wakes_outside());
        }

        IEnumerator Wakes_outside()
        {
            Sound(Sounds.Roar(0), 0.8f, 0.7f); Sound(thud, 0.9f, 0.6f);
            jolted = Mathf.Max(jolted, 0.9f);
            ui.Prompt(null);
            ui.Notice("SPOTTED", "THE CATHARSIS SAW YOU", 2.6f, "");
            for (float t = 0f; t < 0.75f; t += Time.deltaTime) { black = Mathf.Clamp01((t - 0.25f) / 0.45f); ui.Black = black; yield return null; if (cave == null) yield break; }
            black = 1f; ui.Black = 1f;
            brood.Forget(4);
            feet = Gaol.In; facing = orbit = 0f; going = Vector2.zero; placed = false;
            Lands();
            vigour = MostVigour;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime) { ui.Black = black = 1f; yield return null; if (cave == null) yield break; }
            caught_ = false;
            for (; black > 0f; black = Mathf.MoveTowards(black, 0f, Time.deltaTime / 0.6f)) { ui.Black = black; yield return null; if (cave == null) yield break; }
            ui.Black = 0f;
            folk.Gain(Mobile.On ? "Push the stick lightly to walk quietly, and keep crates between you and their light" : "Hold Ctrl to walk quietly, and keep crates between you and their light", false);
        }

        /// <summary>The claws of one of them, down there and on the decks.</summary>
        void Claws_(Brood.One by)
        {
            if (clawed > 0f || vigour <= 0f || scripted) return;
            if (walker.Untouchable) { folk.Word("DODGED", 0.7f, null); return; }
            clawed = 0.35f; unhurt = 0f;
            bool held = walker.Guarded;
            float armour = Mathf.Clamp01(save.belongings.Guard / 100f), taken = Difficulties.DamageTaken(MostVigour * Random.Range(0.10f, 0.135f) * (by.commander ? 1.4f : by.fierce) * (1f - 0.40f * armour)) * (held ? 0.35f : 1f);
            vigour = Mathf.Max(0f, vigour - taken);
            jolted = Mathf.Max(jolted, held ? 0.5f : 1f);
            var chest = walker.ground + new Vector3(0f, 1.15f, 0f);
            var off = feet - by.at; off.y = 0f; off = off.sqrMagnitude > 0.001f ? off.normalized : Vector3.back;
            if (held) { Sound(Sounds.Clash(), 0.8f); walker.Jar(1f); impacts.Block(chest, off, 0.4f); }
            else { Sound(thud, 0.9f); walker.Flinch(0f, 0.7f); folk.Pain(taken / MostVigour); impacts.Hit(chest, off, Impacts.Red, 0.8f); }
            going += new Vector2(off.x, off.z) * 4f;
            if (vigour <= 0f) StartCoroutine(decks != null ? Drops_aboard() : Fallen_());
        }

        /// <summary>The player has struck, or shot, while the Catharsis are about.</summary>
        void Strikes_brood()
        {
            var (grip, matter) = Arms.Of(camping.InHand);
            bool pierces = Arms.Pierces(camping.InHand);
            if (walker.Shoots && aims.HasValue) facing = aims.Value;
            // Somebody whom Orion has taught hits with more than rounds, and all of it breaks a shell
            float shots = walker.drilled ? walker.Force : 1f + 1.15f * walker.Charged;
            var hit = brood.Struck(feet, facing, walker.Reaches, walker.Sweeps, pierces ? shots : 0f, walker.Drill == Drill.Leap ? 8 : 3);
            if (!(hit is (Brood.One one, Vector3 at))) return;
            jolted = Mathf.Max(jolted, 0.3f);
            if (pierces)
            {
                folk.Hurt(at, Mathf.RoundToInt(walker.drilled ? Wounding(grip, matter, shots) : Difficulties.DamageDealt((8f + Arms.Bite(grip, matter) * (1f + 1.15f * walker.Charged)) * Levels.Might(save.growth.Level - 1))), walker.Hardness > 0.5f ? Blow.Heavy : Blow.Plain);
                return;
            }
            if (Time.time - lastGlance < 2.6f) return;
            lastGlance = Time.time;
            folk.Word(save.station.shellBreaker ? "ONLY THE CARAPACE RIFLE BREAKS IT" : Useless[Random.Range(0, Useless.Length)], 1.5f, new Color(1f, 0.60f, 0.60f));
        }

        void Broken_(Brood.One one)
        {
            save.station.Meets("spawn");
            Teach(one.commander ? 900f : 180f);
            jolted = Mathf.Max(jolted, one.commander ? 1.2f : 0.6f);
            if (one.commander || told_) return;
            told_ = true;
            if (Once("shell")) ui.Notice("THE CARAPACE BREAKS", "THE CATHARSIS CAN DIE", 4.2f, "");
        }

        /// <summary>They were too many. Whoever is down stays down, and the others wait at the far end.</summary>
        void Drops_back()
        {
            if (Hatching) { Outgrown(); brood.Forget(4); feet = Gaol.In; facing = orbit = 0f; return; }
            foreach (var o in brood.all) { if (!o.Up) continue; o.at = Gaol.Inside(new Vector3(Random.Range(-9f, 9f), 0f, Random.Range(36f, 58f)), 0.6f, false); o.does = Brood.Does.Hunts; o.time = -2.4f; o.actor.Calm(); }
            feet = Gaol.In; facing = orbit = 0f;
        }

        // ------------------------------------------------------------ what happens there

        /// <summary>The two of them at the bars.</summary>
        Action<float, float> AtBars(int shot)
        {
            Vector3 his = captiveAt, mine = feet;
            return shot switch
            {
                0 => (t, _) => Shoots(his + new Vector3(1.75f - 0.03f * t, 1.55f, -1.2f), his + new Vector3(0f, 1.42f, 0f), 44f),
                1 => (t, _) => Shoots(his + new Vector3(1.5f, 1.52f, 0.8f - 0.03f * t), his + new Vector3(0f, 1.56f, 0f), 36f),
                2 => (t, _) => Shoots(his + new Vector3(-1.5f, 1.65f, -0.9f + 0.03f * t), mine + new Vector3(0f, 1.45f, 0f), 42f),
                _ => (t, _) => Shoots(mine + new Vector3(1.4f, 1.7f, 1.1f - 0.03f * t), his + new Vector3(0f, 1.3f, 0f), 40f)
            };
        }

        IEnumerator Finds_him()
        {
            Quiets();
            feet = Gaol.Before; facing = -90f; regards = captiveAt;
            folk.Skip(true);
            if (save.station.holdMet) yield return Growls(Gaol.Waits, AtBars(0), "DARIUS ANCIN", captive);
            else
            {
                int[] shots = { 0, 1, 2, 3, 1 };
                for (int i = 0; i < Gaol.Finds.Length && !skipped_; i++)
                {
                    // At the fourth he looks past them, at the stand
                    yield return Growls(Gaol.Finds[i], i == 3 ? (t, l) => { if (t > l * 0.45f) Shoots(Gaol.Stand + new Vector3(-1.7f + 0.05f * t, 1.75f, -1.9f), Gaol.Stand + new Vector3(0f, 1.35f, 0f), 36f); else AtBars(3)(t, l); } : AtBars(shots[i]), "DARIUS ANCIN", captive);
                    if (cave == null) yield break;
                }
                save.station.holdMet = true;
                Snapshot();
            }
            if (cave == null) yield break;
            Stirs();
        }

        /// <summary>Off its stand, and into their hands. Then it gets dark, and they speak.</summary>
        IEnumerator Lifts_it()
        {
            Quiets();
            var s = save.station;
            s.shellBreaker = true;
            if (save.belongings.Count(Arms.ShellBreaker) == 0) save.belongings.Add(Arms.ShellBreaker, 1);
            Takes_rifle();
            if (prize != null) Destroy(prize.gameObject);
            prize = null;
            Sound(ping, 0.5f, 0.7f); Sound(warp, 0.5f, 0.5f);
            Told_("shellbreaker", 700f);
            Snapshot();
            var stand = feet;
            regards = Gaol.Stand;
            ui.Notice("YOU HAVE IT", "THE CARAPACE RIFLE", 3.4f, "It goes through their shell. Nothing else does");
            for (float t = 0f; t < 2.6f && !skipped_; t += Time.deltaTime)
            {
                if (Skips_()) skipped_ = true;
                walker.Wield(Arms.ShellBreaker);
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(stand + Quaternion.Euler(0f, facing, 0f) * new Vector3(1.5f, 1.4f, 2.1f - 0.1f * t), stand + new Vector3(0f, 1.15f, 0f), 38f);
                yield return null;
                if (cave == null) yield break;
            }
            yield return Darkly(true);
            if (cave == null) yield break;
            Stirs();
            Takes_rifle();
            cavern.anger = 0.6f;
            brood.Rouse();
            Sound(Sounds.Alarm(), 0.45f, 0.7f); Sound(Sounds.Roar(0), 0.8f, 0.55f);
            shake = Mathf.Max(shake, 0.5f);
            comesIn = 2.2f;
            ui.Notice("THEY KNOW", "SHOOT YOUR WAY OUT", 4f, Mobile.On ? "ATTACK fires the rifle" : "The rifle fires like any weapon strikes. Hold the button for a stronger round");
        }

        void Takes_rifle() { for (int i = 0; i < 40 && save.belongings.InHand != Arms.ShellBreaker; i++) save.belongings.HoldNext(1); }

        /// <summary>The Catharsis speak out of the dark: ten lines, in their tongue down there and in ours aboard.</summary>
        IEnumerator Darkly(bool theirs)
        {
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
            folk.Hush();
            folk.Skip(true);
            AudioDirector.Instance?.FadeMusic(0.12f, 1f);
            for (float t = 0f; t < 0.9f; t += Time.deltaTime) { black = 0.86f * t / 0.9f; ui.Black = black; Still_(); yield return null; }
            int many = theirs ? Gaol.Says.Length : Gaol.Wins.Length;
            for (int i = 0; i < many && !skipped_; i++)
            {
                string text = theirs ? $"{Gaol.Says[i].theirs}  [{Gaol.Says[i].ours}]" : Gaol.Wins[i];
                yield return Utters("THE CATHARSIS", text, $"Catharsis/{(theirs ? "Hold" : "Win")}_{i + 1}", null, null);
                if (cave == null && decks == null) yield break;
            }
            folk.Hush();
            folk.Skip(false);
            for (float t = 0f; t < 0.7f; t += Time.deltaTime) { black = 0.86f * (1f - t / 0.7f); ui.Black = black; Still_(); yield return null; }
            black = 0f; ui.Black = 0f;
            AudioDirector.Instance?.FadeMusic(0.72f, 2f);
        }

        /// <summary>One line, wherever they are: down there or on a deck.</summary>
        IEnumerator Utters(string name, string text, string at, PrologueActor who, Action<float> film)
        {
            var clip = Resources.Load<AudioClip>(at);
            float length = clip != null ? clip.length : text.Length * 0.062f + 1.2f, rate = Mathf.Clamp(length * 0.82f / text.Length, 0.012f, 0.075f);
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            who?.Body.Speak(voice_, text, length);
            folk.Speak(name);
            folk.Type("", 0);
            yield return null;
            bool whole_ = false;
            for (float t = 0f; t < length + 0.4f; t += Time.deltaTime)
            {
                if (cave == null && decks == null) yield break;
                if (Skips_()) { skipped_ = true; break; }
                if (Onward_()) { if (whole_ || t >= text.Length * rate) break; whole_ = true; }
                folk.Type(text, whole_ ? text.Length : (int)(t / rate));
                Still_();
                film?.Invoke(t);
                yield return null;
            }
            voice_.Stop();
            if (who != null) who.Body.Hush();
        }

        /// <summary>Nobody moves, wherever they are.</summary>
        void Still_()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (cave != null) { Holds(dt); return; }
            going = Vector2.zero;
            walker.pace = 0f; walker.guarding = walker.holding = false;
            Lands();
            Poses(0f, dt);
            impacts?.Tick(dt);
            if (captive != null) Stands_aboard(dt);
        }

        void Clears_hold()
        {
            save.station.holdCleared = true;
            cavern.anger = 0f;
            folk.EndDuel(); barred = false;
            Sound(ping, 0.5f, 0.6f); Sound(smash, 0.5f, 0.6f);
            ui.Notice("THE HOLD IS QUIET", "THE GATE IS OPEN AGAIN", 4.4f, "Darius Ancin is still in his cell. The rifle breaks the lock");
            Snapshot();
        }

        IEnumerator Frees_him()
        {
            Quiets();
            feet = Gaol.Before + new Vector3(1.2f, 0f, 0f); facing = -90f; regards = Gaol.DoorAt;
            bool shot = false;
            for (float t = 0f; t < 1.7f; t += Time.deltaTime)
            {
                walker.Wield(Arms.ShellBreaker);
                if (t > 0.35f && !shot) { shot = true; walker.Attack(); }
                if (shot && walker.Struck) { impacts.Hit(inside.TransformPoint(Gaol.DoorAt + new Vector3(0f, 1.25f, 0.9f)), Vector3.right, Brood.Hunting, 1f); Sound(smash, 0.9f, 0.9f); jolted = Mathf.Max(jolted, 0.6f); save.station.ancinFreed = true; }
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(feet + new Vector3(1.9f, 1.8f, 1.5f), Gaol.DoorAt + new Vector3(0f, 1.25f, 0f), 42f);
                yield return null;
                if (cave == null) yield break;
            }
            save.station.ancinFreed = true;
            regards = captiveAt;
            folk.Skip(true);
            // He comes out, for the first time in two years
            var from = captiveAt;
            for (float t = 0f; t < 1.9f && !skipped_; t += Time.deltaTime)
            {
                if (Skips_()) skipped_ = true;
                captiveAt = Vector3.Lerp(from, new Vector3(-12.4f, 0f, 55f), Mathf.SmoothStep(0f, 1f, t / 1.9f));
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                captive.pace = 1.5f;
                Shoots(new Vector3(-9.0f, 1.5f, 52.4f), captiveAt + new Vector3(0f, 1.35f, 0f), 40f);
                yield return null;
                if (cave == null) yield break;
            }
            captiveAt = new Vector3(-12.4f, 0f, 55f);
            if (!skipped_) yield return Growls(Gaol.Freed, AtBars(1), "DARIUS ANCIN", captive);
            if (cave == null) yield break;
            if (!skipped_) yield return Growls(Gaol.Home, AtBars(3), "DARIUS ANCIN", captive);
            if (cave == null) yield break;
            Told_("ancin.freed", 1800f);
            Snapshot();
            Stirs();
            ui.Notice("DARIUS ANCIN", "HE IS FREE", 4f, "The real one. Get him out of here");
        }
    }
}
