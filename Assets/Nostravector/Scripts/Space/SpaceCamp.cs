using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Inside Terra Imperia's base on Janira Prime: ten soldiers, then Croxian Mascar and Malia de Toro at the same time, with everybody who came
    /// along beside the player. Whoever of the two is beaten stays down until the other is as well. Then the wanderer decides about each of
    /// them, and that will be remembered. Croxian fights like James Brown (SpaceJames.cs), and Malia like a soldier (MarsBeasts.cs).
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly Rival Reaper = new Rival
        {
            id = "croxian", name = "Croxian Mascar", title = "Commander of Terra Imperia", arms = "weapon.scythe.mascar", hint = "He leaps to where you stand: roll out of the ring. The others keep Malia busy",
            second = "HE HAS STOPPED HOLDING BACK", third = "HE HAS NOTHING LEFT TO LOSE", waits = "They are waiting for you to get up", light = new Color(1f, 0.24f, 0.18f),
            begins = Siege.CroxianHello, speaks2 = new Crypt.Line { text = "You cut me. Good. Now I can stop holding back.", at = "Companions/Croxian_Villain_3" }, speaks3 = new Crypt.Line { text = "Run if you like. It\u2019s more fun when I catch you.", at = "Companions/Croxian_Villain_1" },
            beaten = Siege.CroxianBeaten, slow = 1f, mends = 0.35f, reaps = 1.2f, charges = 0.9f, leaps = 2.2f, volleys = 0f, blinks = 0f, spirals = 0f, drags = 0f
        };

        /// <summary>One who is on their knees, and waits for what becomes of them.</summary>
        class Kneeler
        {
            public string id, name, title;
            public PrologueActor actor;
            public Vector3 at;
            public float yaw, kneel, fall;
            public bool up;
            public Crypt.Line line;
            public string Caps => name.ToUpperInvariant();
            public void Tick(float dt)
            {
                if (actor == null) return;
                kneel = Mathf.MoveTowards(kneel, up || fall > 0.5f ? 0f : 1f, dt * 1.7f);
                actor.kneel = kneel; actor.headPitch = 18f * kneel; actor.hunch = 14f * kneel;
                actor.pace = fall > 0f ? -1f : 0f;
                actor.collapse = fall > 0f ? Mathf.Lerp(0.45f, 1f, fall) : 0f;
                actor.ground = at; actor.yaw = yaw;
                actor.Pose(dt);
            }
        }
        readonly List<Kneeler> yields = new List<Kneeler>();
        /// <summary>Malia de Toro, for as long as she fights.</summary>
        MarsBeasts.One consort;
        /// <summary>They have come out; and somebody in here is talking.</summary>
        bool faced, parley, swore;
        float quietFor;

        string Raiding => cave.bastion != Bastion.Janira ? Storming_ : save.station.siegeDecided ? "Leave the base" : !faced ? $"Beat the soldiers of the base{(beasts != null && beasts.Left > 0 ? $"  \u00b7  {beasts.Left} left" : "")}" : Fights || pont != null ? consort != null ? "Beat Croxian Mascar and Malia de Toro" : "Beat Croxian Mascar" : consort != null ? "Beat Malia de Toro" : "Decide what becomes of them";

        // ------------------------------------------------------------ in, and out again

        IEnumerator Raids_in(Bastion where = null)
        {
            where ??= Bastion.Janira;
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            if (where == Bastion.Venus) Sound(thud, 0.5f, 0.7f); else { Sound(Sounds.Alarm(), 0.35f, 0.9f); Sound(blast, 0.6f, 0.7f); }
            // On Venus the gate stands open for them: they walk through it, and nothing goes dark
            if (where != Bastion.Venus) for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            Unmeet();
            Destroy(walker.gameObject);
            walker = null; pack = null;
            vigour = MostVigour;
            yield return null;
            Delves(where.floor, false);
            Snapshot();
            if (where == Bastion.Venus) ui.Notice("YOU ARE STANDING IN", "THE BASE OF NOX IMPERIA", 4.6f, save.station.noxAllied ? "They know you here" : "Somebody is waiting for you in the middle of it");
            else ui.Notice("THE GATE IS DOWN", "TAKE THEIR BASE", 4.6f, where == Bastion.Janira ? "Ten soldiers, and whoever commands them" : "Silas Brennan and two of his soldiers come with you");
            yield return null;
            doing = Doing.Walks;
        }

        /// <summary>The base has been put up, and its soldiers stand in it.</summary>
        void Encamps()
        {
            Kindles();
            faced = parley = swore = false;
            quietFor = 0f;
            if (cave.bastion != Bastion.Janira) { Stations(); return; }
            if (save.station.siegeDecided) return;
            beasts.Garrisons();
        }

        /// <summary>And is gone again.</summary>
        void Decamps()
        {
            yields.Clear(); consort = null; faced = parley = false;
            if (cave.bastion != Bastion.Janira) foreach (string id in Night_.Append("vishara")) party?.Leaves(id);
        }

        /// <summary>Out of the gate, or back to the bridge once there is nothing left to besiege.</summary>
        IEnumerator Retreats()
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            var was = cave.bastion;
            Crumble();
            if (impacts != null) Destroy(impacts.gameObject);
            impacts = null;
            key.intensity = Sunlight;
            key.color = heavens.light;
            heavens.Lit();
            ship.gameObject.SetActive(true);
            var b = World(was);
            if (was != Bastion.Janira)
            {
                if (!space.ground.Any || space.ground.world != was.world) { var stand = was.At(Bastion.Pad); space.ground = new Grounded { world = b.world.id, x = stand.x, y = stand.y, z = stand.z, yaw = was.turn }; }
                doorstep = was.At(Siege.Ring + 12f);
                yield return WakeAshore(b);
                facing = orbit = facing + was.turn;
                Snapshot();
                yield break;
            }
            if (!space.ground.Any || space.ground.world != Karribassa.World) { var pad = Karribassa.At(Karribassa.Pad); space.ground = new Grounded { world = b.world.id, x = pad.x, y = pad.y, z = pad.z, yaw = 180f }; }
            doorstep = save.station.siegeWon ? Karribassa.At(17f) : Siege.At(Siege.Ring + 12f);
            yield return WakeAshore(b);
            if (save.station.siegeWon) facing = orbit = facing + 180f;
            Snapshot();
            if (save.station.siegeWon) ui.Notice("YOU ARE STANDING IN", "KARRIBASSA", 5f, "The sky over it is empty again");
        }

        // ------------------------------------------------------------ every frame

        void Raids(float dt)
        {
            if (cave.bastion != Bastion.Janira) { Storms_(dt); return; }
            Volleyed(dt);
            foreach (var k in yields) k.Tick(dt);
            if (pont != null) { if (pont.fights) Wars(dt); Stood_(dt); }
            if (scripted || save.station.siegeDecided || vigour <= 0f) return;
            if (!faced)
            {
                quietFor = beasts.Left == 0 ? quietFor + dt : 0f;
                if (quietFor > 1.8f) StartCoroutine(Steps_out());
                return;
            }
            if (pont == null && consort == null) { if (yields.Count > 0 && (quietFor += dt) > 0.9f) StartCoroutine(Verdicts()); return; }
            quietFor = 0f;
            if (!cave.shut && feet.z > Cavern.HallLong + 6.5f) Resumes_fight();
            if (consort != null && !swore && consort.health < consort.most * 0.45f && voice_?.isPlaying != true) { swore = true; Shouts("MALIA DE TORO", CompanionFile.Get("malia").villain[2], "Companions/Malia_Villain_3", (consort.body as Trooper)?.actor); }
        }

        /// <summary>In a scene she stands there as well.</summary>
        void Poses_camp(float dt)
        {
            foreach (var k in yields) k.Tick(dt);
            if (consort?.body is Trooper t) { t.Does(consort, dt); t.actor.poised = false; t.Pose(dt, true); }
        }

        void Shouts(string who, string text, string at, PrologueActor body)
        {
            var clip = Resources.Load<AudioClip>(at);
            party?.Hush();
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            body?.Body.Speak(voice_, text, clip != null ? clip.length : 3f);
            ui.Speak(who, text, clip != null ? clip.length : 0f);
        }

        /// <summary>A line of somebody in here, whoever it is.</summary>
        IEnumerator Says(string id, Crypt.Line line, int shot)
        {
            var c = party?.Mate(id);
            var k = yields.Find(y => y.id == id);
            var body = k?.actor ?? c?.who.actor;
            if (body == null) yield break;
            var at = k?.at ?? c.who.at;
            regards = at;
            yield return Growls(line, Rounds(at, shot), CompanionFile.Get(id).name.ToUpperInvariant(), body);
        }

        /// <summary>The camera round somebody: over the shoulder, close, and up at them.</summary>
        Action<float, float> Rounds(Vector3 him, int shot)
        {
            Vector3 me_ = feet, out_ = new Vector3(me_.x - him.x, 0f, me_.z - him.z);
            out_ = out_.sqrMagnitude > 0.01f ? out_.normalized : Vector3.back;
            var side = Vector3.Cross(Vector3.up, -out_);
            return shot switch
            {
                0 => (t, _) => Shoots(him + out_ * (2.3f - 0.05f * t) + side * 0.8f + new Vector3(0f, 1.45f, 0f), him + new Vector3(0f, 1.5f, 0f), 38f),
                1 => (t, _) => Shoots(me_ + out_ * 1.4f + side * (0.95f - 0.03f * t) + new Vector3(0f, 1.75f, 0f), him + new Vector3(0f, 0.95f, 0f), 38f),
                2 => (t, _) => Shoots(him + out_ * (1.45f - 0.03f * t) + side * 0.65f + new Vector3(0f, 0.95f, 0f), him + new Vector3(0f, 1.15f, 0f), 34f),
                3 => (t, _) => Shoots(him - out_ * 1.7f + side * (1.1f - 0.03f * t) + new Vector3(0f, 1.05f, 0f), me_ + new Vector3(0f, 1.45f, 0f), 42f),
                _ => (t, _) => Shoots(him + out_ * (5.2f - 0.12f * t) - side * 2.6f + new Vector3(0f, 1.1f, 0f), him + new Vector3(0f, 1.35f, 0f), 44f)
            };
        }

        // ------------------------------------------------------------ they come out

        IEnumerator Steps_out()
        {
            scripted = staged = faced = true;
            skipped_ = false;
            cave.shut = true;
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.Letterbox(true);
            folk.EndDuel();
            party?.Hush(true);
            int level = Mathf.Max(24, save.growth.Level + 2);
            pont = new Pont { who = Reaper, level = level, hard = 1f + 0.012f * (level - 18), most = 4300f * Levels.Might(level - 15) };
            pont.health = pont.most;
            pont.actor = PrologueActor.Cast(Reaper.name, CompanionFile.Get("croxian").Look(catalog), catalog, inside);
            pont.actor.pace = 0f;
            pont.actor.Wield(Reaper.arms);
            pont.Set(Pont.Does.Waits);
            Vector3 his = new Vector3(-2.2f, 0f, 73.5f), hers = new Vector3(2.2f, 0f, 73.5f);
            pont.at = his; pont.yaw = 180f;
            var her = PrologueActor.Cast("Malia de Toro", CompanionFile.Get("malia").Look(catalog), catalog, inside);
            her.Wield("weapon.sword.toledo");
            consort = beasts.Leads(her, hers, 3000f * Levels.Might(level - 15), level);
            var stand = new Vector3(Mathf.Clamp(feet.x, -3f, 3f), 0f, Mathf.Clamp(feet.z, Cavern.HallLong + 8f, 52f));
            feet = stand;
            Gathers(stand);
            Behind_(stand, Vector3.back);
            walker.Wield(null);
            regards = pont.at;
            Sound(Sounds.Alarm(), 0.35f, 0.7f); Sound(thud, 0.8f, 0.5f);
            ui.Notice("TERRA IMPERIA", "CROXIAN MASCAR  \u00b7  MALIA DE TORO", 4f, "");
            Vector3 hisGoal = stand + new Vector3(-1.5f, 0f, 7.6f), hersGoal = stand + new Vector3(1.5f, 0f, 8.4f);
            const float Long = 4.8f;
            for (float t = 0f; t < Long && !skipped_; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f), u = Mathf.SmoothStep(0f, 1f, t / (Long - 0.4f));
                if (Skips_()) skipped_ = true;
                var was = pont.at;
                pont.at = Vector3.Lerp(his, hisGoal, u);
                pont.pace = dt > 0f ? Mathf.Min(4.4f, (pont.at - was).magnitude / dt) : 0f;
                var p = Vector3.Lerp(hers, hersGoal, u);
                consort.body.speed = pont.pace;
                consort.body.at = p; consort.body.heading = 180f;
                regards = (pont.at + p) * 0.5f;
                Holds(dt);
                if (t < 2.2f) Shoots(regards + new Vector3(0.6f, 0.9f, -4.6f + 0.2f * t), regards + new Vector3(0f, 1.5f, 0f), 42f);
                else Shoots(feet + new Vector3(1.7f, 1.9f, -2.8f), regards + new Vector3(0f, 1.3f, 0f), 42f);
                yield return null;
                if (cave == null) yield break;
            }
            pont.at = hisGoal; pont.yaw = 180f; pont.pace = 0f;
            consort.body.at = consort.home = hersGoal; consort.body.heading = 180f; consort.body.speed = 0f;
            parley = true;
            if (!skipped_)
            {
                folk.Skip(true);
                regards = pont.at;
                yield return Growls(Siege.CroxianHello, Rounds(pont.at, 0), Reaper.Caps, pont.actor);
                regards = hersGoal;
                if (!skipped_ && consort?.body is Trooper t) yield return Growls(Siege.MaliaHello, Rounds(hersGoal, 0), "MALIA DE TORO", t.actor);
                if (!skipped_ && party?.Mate("hak") is Companion hak)
                {
                    regards = hisGoal;
                    var at = hak.who.at;
                    yield return Growls(Siege.HakHello, (t2, _) => Shoots(at + new Vector3(0.9f, 1.35f, 2.2f - 0.05f * t2), at + new Vector3(0f, 1.45f, 0f), 36f), "HAK CHOMPJAK V", hak.who.actor);
                }
            }
            parley = false;
            if (cave == null || pont == null) yield break;
            hisSaid = true;
            Squares();
            beasts.Rouses(consort);
            ui.Notice("CROXIAN MASCAR", "MALIA DE TORO", 4f, Reaper.hint);
        }

        /// <summary>One of the two has had enough. The other goes on.</summary>
        void Bends(string id)
        {
            Kneeler k;
            if (id == "croxian")
            {
                Stills();
                pont.actor.Calm();
                k = new Kneeler { id = id, name = Reaper.name, title = Reaper.title, actor = pont.actor, at = pont.at, yaw = pont.yaw, line = Siege.CroxianBeaten };
                pont = null;
                cavern.anger = 0f;
                foreach (var r in rocks_) { Destroy(r.rock.gameObject); Destroy(r.ring.gameObject); }
                rocks_.Clear();
            }
            else
            {
                if (!(consort?.body is Trooper t)) return;
                k = new Kneeler { id = id, name = "Malia de Toro", title = "Terra Imperia", actor = t.actor, at = new Vector3(t.at.x, 0f, t.at.z), yaw = t.heading, line = Siege.MaliaBeaten };
                beasts.Frees(consort);
                if (facingOff == consort) facingOff = null;
                consort = null;
            }
            k.actor.Calm();
            k.actor.poised = false;
            k.actor.Wield(null);
            yields.Add(k);
            quietFor = 0f;
            Sound(blast, 0.5f, 0.6f); Sound(thud, 0.9f, 0.7f);
            cavern.flash = 0.9f;
            ui.Notice("TERRA IMPERIA", k.Caps + " IS BEATEN", 3.4f, pont != null || consort != null ? "One of them is still standing" : "");
        }

        /// <summary>They were too much for them. What was done to them counts, and whoever is on their knees stays there.</summary>
        void Regroups()
        {
            foreach (var r in rocks_) { if (r.rock != null) Destroy(r.rock.gameObject); if (r.ring != null) Destroy(r.ring.gameObject); }
            rocks_.Clear();
            if (pont != null) { RetriesJames(); pont.at = Cavern.Centre + new Vector3(-2.2f, 0f, 9f); pont.yaw = 180f; }
            if (consort != null) { consort.home = Cavern.Centre + new Vector3(2.2f, 0f, 9f); beasts.Rests_(consort, 0.35f); }
            cavern.anger = 0f;
            cave.shut = false;
            feet = new Vector3(0f, 0f, 17f);
            facing = orbit = 0f;
        }

        /// <summary>And in again. Nobody has anything to say this time.</summary>
        void Resumes_fight()
        {
            cave.shut = true;
            Sound(warp, 0.4f, 0.6f);
            if (pont != null) { pont.fights = true; pont.phase = 1; pont.next = 1f; pont.Set(Pont.Does.Stalks); }
            if (consort != null) beasts.Rouses(consort);
            foreach (var a in allies) a.next = Random.Range(0.4f, 1.4f);
            ui.Notice("TERRA IMPERIA", pont != null && consort != null ? "BOTH OF THEM AGAIN" : pont != null ? pont.who.Caps : "MALIA DE TORO", 3f, "");
        }

        // ------------------------------------------------------------ and what becomes of them

        IEnumerator Verdicts()
        {
            scripted = staged = parley = true;
            skipped_ = false;
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.Letterbox(true);
            folk.EndDuel();
            party?.Hush(true);
            walker.Calm();
            walker.Wield(null);
            foreach (var m in allies) { m.down = 0f; m.who.who.actor.hunch = 0f; }
            yields.Sort((a, b) => string.CompareOrdinal(a.id, b.id));
            bool counts = false, dead = false;
            foreach (var k in yields.ToArray())
            {
                skipped_ = false;
                Vector3 way = Kneels_before(k), side = Vector3.Cross(Vector3.up, -way);
                for (float t = 0f; t < 1.5f; t += Time.deltaTime)
                {
                    Holds(Mathf.Min(Time.deltaTime, 0.05f));
                    Shoots(k.at + way * (4.2f - 0.3f * t) + side * 2f + new Vector3(0f, 0.95f, 0f), k.at + new Vector3(0f, 0.9f, 0f), 44f);
                    yield return null;
                    if (cave == null) yield break;
                }
                folk.Skip(true);
                yield return Growls(k.line, Rounds(k.at, 2), k.Caps, k.actor);
                if (cave == null) yield break;
                folk.Hush();
                folk.Skip(false);
                skipped_ = false;
                bool she = k.id == "malia";
                answer = null;
                folk.Ask($"Decide {(she ? "her" : "his")} fate", Reaper.light, $"{k.name}  \u00b7  {k.title}", k.line.text, (she ? "Spare her." : "Spare him.", () => answer = true), (she ? "Finish her." : "Finish him.", () => answer = false));
                var film = Rounds(k.at, 1);
                for (float t = 0f; answer == null; t += Time.deltaTime) { Holds(Mathf.Min(Time.deltaTime, 0.05f)); film(Mathf.Min(t, 12f), 12f); yield return null; if (cave == null) yield break; }
                folk.StopTalking();
                yield return null;
                bool mercy = answer == true;
                counts |= Fate.Choose(save.station, she ? Fate.Malia : Fate.Croxian, mercy);
                Snapshot();
                if (mercy)
                {
                    k.up = true;
                    Sound(ping, 0.5f, 0.6f);
                    for (float t = 0f; t < 1.1f; t += Time.deltaTime) { Holds(Mathf.Min(Time.deltaTime, 0.05f)); Shoots(k.at + way * 3.2f + side * 1.6f + new Vector3(0f, 1.2f, 0f), k.at + new Vector3(0f, 1.15f, 0f), 42f); yield return null; if (cave == null) yield break; }
                    continue;
                }
                folk.Skip(true);
                yield return Growls(she ? dead ? Siege.MaliaAfter : Siege.MaliaLast : Siege.CroxianLast, Rounds(k.at, 2), k.Caps, k.actor);
                folk.Hush();
                folk.Skip(false);
                if (cave == null) yield break;
                yield return Ends_(k, way, side);
                if (cave == null) yield break;
                dead |= !she;
                ui.Notice("TERRA IMPERIA", k.Caps + " IS DEAD", 3.6f, "");
                for (float t = 0f; t < 1.4f; t += Time.deltaTime) { Holds(Mathf.Min(Time.deltaTime, 0.05f)); yield return null; if (cave == null) yield break; }
            }

            // Both of them know now
            skipped_ = false;
            folk.Skip(true);
            Kneeler him = yields.Find(y => y.id == "croxian" && y.up), her_ = yields.Find(y => y.id == "malia" && y.up);
            var says = him != null && her_ != null ? Siege.Both : him != null ? Siege.CroxianAlone : her_ != null ? Siege.MaliaAlone : new (string who, Crypt.Line line)[0];
            for (int i = 0; i < says.Length && !skipped_; i++) { yield return Says(says[i].who, says[i].line, new[] { 0, 0, 4, 0 }[i]); if (cave == null) yield break; }

            foreach (var k in new[] { him, her_ }) if (k != null) Enrols(k);
            save.station.siegeDecided = true;
            Snapshot();

            // And those who came to help go home
            skipped_ = false;
            for (int i = 0; i < Siege.Goodbyes.Length && !skipped_; i++)
            {
                var (who, line) = Siege.Goodbyes[i];
                if (!(party?.Mate(who) is Companion c)) continue;
                var at = c.who.at;
                regards = at;
                var to = Direction(Flat(feet) - Flat(at));
                c.who.Put(at, to);
                yield return Says(who, line, 0);
                if (cave == null) yield break;
            }
            folk.Hush();
            folk.Skip(false);
            foreach (string id in Siege.Leaders)
            {
                allies.RemoveAll(a => a.who.file.id == id);
                party?.Leaves(id);
            }
            parley = false;
            save.station.siegeWon = true;
            Settles_();
            Told_("siege", 1500f);
            Snapshot();
            ui.Notice("MAIN QUEST COMPLETE", "THE BLOCKADE OF JANIRA PRIME IS BROKEN", 5.6f, "Hak, Darius and Vishara return to Karribassa");
            StartCoroutine(Aftermath(counts));
        }

        IEnumerator Aftermath(bool counts)
        {
            for (float t = 0f; t < 6f; t += Time.deltaTime) yield return null;
            if (counts) yield return Remembers(0.4f);
            if (ToGrief) yield return Grieves(4.5f);
            else if (ToWar) yield return Rouses_all(4.5f);
        }

        /// <summary>Everybody stands in front of whoever it is about.</summary>
        /// <returns>From them to the player.</returns>
        Vector3 Kneels_before(Kneeler k)
        {
            var gap = Flat(feet) - Flat(k.at);
            var way = gap.sqrMagnitude > 0.01f ? new Vector3(gap.x, 0f, gap.y).normalized : Vector3.back;
            // Not with their backs against a wall, and not in front of the other one
            foreach (var o in yields) if (o != k && (Flat(o.at) - Flat(k.at + way * 2.5f)).magnitude < 1.6f) way = Quaternion.Euler(0f, 70f, 0f) * way;
            feet = cave.Inside(k.at + way * 2.5f, 0.4f);
            facing = Direction(Flat(k.at) - Flat(feet));
            k.yaw = Direction(new Vector2(way.x, way.z));
            regards = k.at;
            var side = Vector3.Cross(Vector3.up, -way);
            int n = 0;
            foreach (var m in allies)
            {
                float s = (n % 2 == 0 ? -1f : 1f) * (1.7f + n / 2 * 1.2f);
                n++;
                m.who.who.Put(cave.Inside(feet + side * s + way * (0.8f + 0.25f * (n / 2)), 0.4f), facing);
                m.who.who.actor.Wield(null);
                m.who.pack.Jumped();
            }
            Behind_(feet, way);
            return way;
        }

        /// <summary>One blow, and nobody says anything.</summary>
        IEnumerator Ends_(Kneeler k, Vector3 way, Vector3 side)
        {
            voice_.Stop();
            cavern.hush = 1f;
            walker.Wield(camping?.InHand);
            bool struck = false, hit = false;
            for (float t = 0f; t < 4.6f; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                if (t > 0.5f && !walker.Attacking && !struck) { struck = true; walker.Attack(); Sound(swing, 0.8f, 0.8f); }
                if (!hit && t > 1.05f) { hit = true; folk.Flare(); Sound(thud, 1f, 0.5f); impacts.Hit(k.at + new Vector3(0f, 1.1f, 0f), -way, Reaper.light, 0.8f); }
                if (hit) k.fall = Mathf.Clamp01((t - 1.05f) / 1.3f);
                Holds(dt);
                if (!hit) Shoots(k.at + way * 1.9f + side * 1.4f + new Vector3(0f, 0.85f, 0f), k.at + new Vector3(0f, 1.15f, 0f), 38f);
                else Shoots(k.at - way * (0.4f + 0.25f * (t - 1f)) + side * 3.1f + new Vector3(0f, 1.0f + 0.25f * (t - 1f), 0f), k.at + way * 0.7f + new Vector3(0f, 0.3f, 0f), 42f);
                yield return null;
                if (cave == null) yield break;
            }
            walker.Wield(null);
            cavern.hush = 0f;
        }

        /// <summary>They walk out of here with everybody else.</summary>
        void Enrols(Kneeler k)
        {
            var had = allies.Select(a => (a.who, a.who.who.at, a.who.who.heading)).ToList();
            yields.Remove(k);
            Destroy(k.actor.gameObject);
            var who = party.Join(k.id, k.at, k.yaw);
            Allies();
            foreach (var (c, at, heading) in had) c.who.Put(at, heading);
            who?.who.Put(k.at, k.yaw);
            ui.Gain($"{k.name} joins your crew");
        }
    }

    // What the base needs beside what the decks of the Cygnus have.
    public partial class MarsBeasts
    {
        static readonly Sort Captain = new Sort
        {
            person = true, arms = "weapon.sword.toledo", name = "Malia de Toro", health = 1000f, harm = 12f, run = 5.8f, reach = 2.9f, gathers = 0.52f, rests = 0.85f, leap = 3.4f, thick = 0.48f, chest = 1.25f, worth = 260,
            ember = new Color(1f, 0.32f, 0.22f), kind = Man("captain", 1.6f, 5.8f)
        };

        /// <summary>Four on the way in, and six among the tents.</summary>
        public void Garrisons()
        {
            enlisted = 360;
            foreach (var (x, z, sort) in new[]
            {
                (-3.6f, 14f, Legionary), (3.6f, 14.5f, Lancer), (-3.2f, 24f, Lancer), (3.4f, 25f, Legionary),
                (-9f, 48f, Legionary), (9f, 48f, Legionary), (-11f, 60f, Lancer), (11f, 60f, Lancer), (-4f, 68f, Praetorian), (4f, 68f, Praetorian)
            })
                Soldier(sort, cave.Inside(new Vector3(x, 0f, z), 0.5f), false, false);
        }

        /// <summary>Somebody with a name of their own, who fights like the others and can take a great deal more.</summary>
        public One Leads(PrologueActor body, Vector3 at, float health, int level)
        {
            var one = Add(Captain, at, false, body);
            one.name = Captain.name; one.woman = one.elite = one.held = true; one.level = level;
            one.health = one.most = health;
            return one;
        }

        /// <summary>A resident who stands there with their back to nobody, until it is their turn. They kneel when they have had enough, and live.</summary>
        public One Stands(Vector3 at, PrologueActor body, string name, bool woman, int level)
        {
            var one = Defends(at, body, name, woman, level);
            one.held = true; one.body.heading = 180f;
            Set(one, Does.Rests);
            return one;
        }

        public void Rouses(One o) { o.held = false; Set(o, Does.Hunts); }
        /// <summary>Back to where they wait, with some of their strength.</summary>
        public void Rests_(One o, float mends)
        {
            o.held = true;
            o.health = Mathf.Min(o.most, o.health + o.most * mends);
            o.body.at = o.home; o.body.heading = 180f; o.body.speed = 0f;
            if (o.body is Trooper t) t.actor.Calm();
            Set(o, Does.Rests);
        }
        /// <summary>They are not one of these any more, and still there.</summary>
        public void Frees(One o) => all.Remove(o);
    }
}
