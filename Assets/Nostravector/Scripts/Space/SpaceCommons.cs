using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV: MC Irie's plan is ready, and they go in to Darius Ancin. The door is in New London (Ferry/Affairs.cs), the room is in Commons.cs,
    /// and he fights as the others with a name do (SpaceJames.cs). Three times he calls the guard of the House, and soldiers of the Federation come in by the
    /// doors. In the end he goes down on one knee, and a voice without a name puts an end to him: he was a fake, and the real one is in Ulmira I.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>New London loads this scene to take them in to him. It sets this first, and it is asked once.</summary>
        public static bool InHouse;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void NotInHouse() => InHouse = InThrone = false;

        static readonly Rival President = new Rival
        {
            id = "darius", name = "Darius Ancin", title = "President of the Federation", arms = "weapon.sword.service", hint = "He goes for you in a straight line. Step off it, and strike while he gets his breath back", light = new Color(0.42f, 0.78f, 1f),
            second = "THE GUARD IS COMING", third = "HE HAS RAISED HIS VOICE", waits = "Darius Ancin has sat down again",
            begins = Commons.Begins, speaks2 = Commons.Second, speaks3 = Commons.Third, beaten = Commons.Beaten,
            slow = 0.90f, mends = 0.12f, reaps = 1.25f, charges = 1.5f, leaps = 0.35f, volleys = 0f, blinks = 0f, spirals = 0f, drags = 0f, grand = false
        };
        /// <summary>How many come each time that he calls, and no more than so many at once.</summary>
        static readonly int[] Guard_ = { 3, 4, 5 };
        const int Crowded = 7;

        /// <summary>He has told them what he thinks of it; how often he has called; and for how long they have been at it.</summary>
        bool addressed;
        int called_;
        float session;

        /// <summary>Residents who are friends of the Federation, by what was written about them, and are still to come in by the doors.</summary>
        readonly List<Resident> sworn_ = new List<Resident>();
        float sworeAt;
        int came_;

        string Sitting => throned ? pont == null ? "The chair is empty" : Fights ? beasts != null && beasts.Left > 0 ? $"Beat {emperor.name}  \u00b7  {beasts.Left} on {emperor.her} side" : $"Beat {emperor.name}" : $"Face {emperor.name}" : save.station.ancinFake ? "The real Darius Ancin is in Ulmira I" : Fights ? beasts != null && beasts.Left > 0 ? $"Beat Darius Ancin  \u00b7  {beasts.Left} on his side" : "Beat Darius Ancin" : addressed ? "Face Darius Ancin" : "Go in to Darius Ancin";

        // ------------------------------------------------------------ in

        /// <summary>From the door in New London. The save still says that they stand before it.</summary>
        void ComesIn()
        {
            throned = InThrone; InThrone = false;
            space.system = "sol";
            space.ground = new Grounded();
            space.docked = false;
            Arrive(false);
            StopAllCoroutines();
            vigour = MostVigour;
            ui.Flying(false);
            addressed = false;
            Delves(Commons.Floor, false);
            doing = Doing.Walks;
            AudioDirector.Instance?.FadeMusic(0f, 1f);
            if (throned) ui.Notice("THE TERRAN EMPIRE", "THE HOUSE OF COMMONS", 5.5f, "New London, Earth"); else ui.Notice("A DOOR WAS LEFT OPEN", "THE HOUSE OF COMMONS", 5.5f, "The garrison has been called away. For now");
        }

        /// <summary>The House has been put up, and he sits in the chair of it.</summary>
        void Sits_()
        {
            Kindles();
            // Nothing burns between them here
            foreach (var c in curtain) if (c != null) Destroy(c.gameObject);
            curtain = null;
            if (throned) { Sits_emperor(); return; }
            if (save.station.ancinFake) return;
            var file = CompanionFile.Get("darius");
            pont = new Pont { who = President, level = Commons.Level, hard = 1f + 0.012f * (Commons.Level - 18), most = 6600f * Levels.Might(Commons.Level - 15) * (1f + (Friends < 3 ? 0.10f : 0.08f) * Mathf.Clamp(Friends - 3, -3, 7)) };
            pont.health = pont.most;
            pont.actor = PrologueActor.Cast(President.name, file.Look(catalog), catalog, inside);
            Sits_down();
            if (!save.station.ancinBeaten) return;
            // A save from before the voice: he is on his knee as they left him, and they hear it now
            pont.health = 0f;
            pont.at = new Vector3(0f, 0f, 58f);
            pont.actor.seated = 0f; pont.actor.kneel = 1f;
        }

        void Sits_down()
        {
            called_ = 0; session = 0f;
            sworn_.Clear();
            pont.Set(Pont.Does.Waits);
            pont.at = Commons.Chair; pont.yaw = 180f; pont.up = pont.pace = 0f;
            pont.actor.Wield(null);
            pont.actor.poised = false;
            pont.actor.seated = 1f;
        }

        /// <summary>He was too much for them this time. The soldiers have gone back out, and the doors are closed again.</summary>
        void Sits_again()
        {
            foreach (var one in beasts.all.ToArray()) beasts.Vanish(one);
            facingOff = null;
            cave.ajar = false;
            cavern.portal.Shut();
            RetriesJames();
            Sits_down();
            called_ = -1;
            feet = cave.Inside(cave.down + cave.downWay * 2.4f, 0.4f);
        }

        // ------------------------------------------------------------ every frame

        void Presides(float dt)
        {
            if (pont == null) return;
            if (pont.fights) { Wars(dt); if (pont != null && pont.fights) { Calls_(dt); Rallies_(dt); } }
            else if (pont.does == Pont.Does.Waits && !scripted)
            {
                pont.actor.headYaw = Mathf.Clamp(Mathf.DeltaAngle(pont.yaw, Direction(Flat(feet) - Flat(pont.at))), -50f, 50f);
                if (throned) { if (!addressed && feet.z > 48.5f) StartCoroutine(Receives_(true)); }
                else if (save.station.ancinBeaten) { if (feet.z > 50f) StartCoroutine(Adjourns()); }
                else if (!addressed && feet.z > 48.5f) StartCoroutine(Rises_());
            }
            Stood_(dt);
        }

        /// <summary>First when it goes badly for him or has gone on for a while, and then with every part of the fight.</summary>
        void Calls_(float dt)
        {
            session += dt;
            int by = pont.phase >= 3 ? 3 : pont.phase == 2 ? 2 : pont.health < pont.most * 0.88f || session > 13f ? 1 : 0;
            Gloats_(dt);
            // He opens the House before he calls anybody into it
            if (session < 5f && (by == 1 || by == resumed)) return;
            if (by <= called_ || pont.does is not (Pont.Does.Stalks or Pont.Does.Rests or Pont.Does.Howls)) return;
            called_ = by;
            holds_ = Mathf.Max(holds_, 6f);
            // The other two times he has said so already, and stands there shouting. Not when they have come back for more
            if (by == 1 || by == resumed) { Stills(); Roars(throned ? by == 1 ? Calls_throne : by == 2 ? Second_throne : Third_throne : by == 1 ? Commons.Calls : by == 2 ? Commons.Second : Commons.Third); pont.sudden = false; pont.Set(Pont.Does.Howls); }
            resumed = 0;
            sworeAt = 3.4f;
            StartCoroutine(Answers(Guard_[by - 1], by));
        }

        /// <summary>
        /// Friends of the Federation among the residents defend him, whoever else they have sworn themselves to: once the doors are open, one at a
        /// time as long as there is room. The strongest come first. They fall to their knees, and nobody kills them.
        /// </summary>
        void Rallies_(float dt)
        {
            if (sworn_.Count == 0 || called_ < 1 || !cave.ajar || (sworeAt -= dt) > 0f || beasts.Left >= Crowded) return;
            sworeAt = 3.2f;
            var r = sworn_[0];
            sworn_.RemoveAt(0);
            string name = Speech.Name(r.look.callsign);
            var body = PrologueActor.Cast(name, r.look, catalog, inside);
            if (r.worn != null && r.worn.Exists(w => !string.IsNullOrEmpty(w))) Armoury.Dress(body, r.look, catalog, r.worn);
            int level = Residents.Level(r, DateTime.UtcNow);
            string arms = Arms.For(r, new Personality(r), level);
            body.Wield(string.IsNullOrEmpty(arms) ? "weapon.sword.service" : arms);
            beasts.Defends(new Vector3((came_ % 2 == 0 ? -1f : 1f) * 0.75f, 0f, Commons.Lobby + 0.8f), body, name, r.look.gender == Gender.Female, level);
            Sound(thud, 0.4f, 0.8f);
            if (came_ == 0) ui.Notice(throned ? "SWORN TO THE EMPIRE" : "SWORN TO THE HFOS", $"{name.ToUpperInvariant()} DEFENDS {(throned ? "THE THRONE" : "ANCIN")}", 3.4f, sworn_.Count == 0 ? "" : sworn_.Count == 1 ? "And one more of your residents is on the way" : $"And {sworn_.Count} more of your residents are on the way");
            else folk.Gain($"{name} defends {(throned ? emperor.name : "Darius Ancin")}", false);
            // Not over him
            if (!voice_.isPlaying && gloating <= 0f) { party?.Hush(); ui.Speak(name.ToUpperInvariant(), throned ? Loyalists.Shout(Cause.Terran) : Loyalists.Defends(came_)); }
            came_++;
        }

        /// <summary>Who of them comes this time.</summary>
        void Musters_house()
        {
            came_ = 0;
            sworeAt = 3.4f;
            sworn_.Clear();
            if (save.residents == null) return;
            var now = DateTime.UtcNow;
            sworn_.AddRange(save.residents.Where(r => Loyalists.Friend(r.personality, Cause.Sol)).OrderByDescending(r => Residents.Level(r, now)).ThenBy(r => r.id, StringComparer.Ordinal).Take(Ambush.Limit));
        }

        /// <summary>The player's realm goes to war with the Federation, and says so. Once, and not when the two have settled it between them already.</summary>
        IEnumerator Warns_()
        {
            var sol = Faction.Get("sol");
            if (save.station.houseWar || diplomacy == null || diplomacy.War(sol) != null || !(diplomacy.Of(sol) is Terms.None or Terms.Restored)) yield break;
            save.station.houseWar = true;
            ui.Notice(diplomacy.Realm.ToUpperInvariant(), "CALLED A WAR OF VASSALISATION ON THE HFOS", 5.2f, sworn_.Count == 0 ? "" : sworn_.Count == 1 ? "One of your residents stands with Darius Ancin" : $"{sworn_.Count} of your residents stand with Darius Ancin");
            for (float t = 0f; t < 5.4f; t += Time.deltaTime) yield return null;
            // And then how he fights, if nothing has come in between
            if (pont != null && pont.fights && called_ < 1) ui.Notice(President.title.ToUpperInvariant(), President.Caps, 3.5f, President.hint);
        }

        /// <summary>What is left of what he has to shout, how long the last one still takes, and how long until the next.</summary>
        readonly List<int> unsaid = new List<int>();
        float gloating, holds_;
        bool gloated;
        /// <summary>The part of the fight that they came back to, until he has called for the guard in it. 0 for none.</summary>
        int resumed;

        /// <summary>Between the calls for the guard he does not keep his mouth shut either.</summary>
        void Gloats_(float dt)
        {
            gloating = Mathf.Max(0f, gloating - dt);
            // Not before the first call, and not over himself
            if (called_ < 1 || resumed > 0 || gloating > 0f || voice_.isPlaying) return;
            holds_ -= dt;
            if (holds_ > 0f || pont.does is not (Pont.Does.Stalks or Pont.Does.Rests)) return;
            if (throned) { Roars(Boasts[vowed_++ % (Boasts.Length - (save.station.usurper ? 1 : 0))]); gloating = 4f; holds_ = Random.Range(9f, 14f); return; }
            if (unsaid.Count == 0)
            {
                for (int i = gloated ? 0 : 2; i < Commons.Gloats.Length; i++) unsaid.Add(i);
                for (int i = unsaid.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (unsaid[i], unsaid[j]) = (unsaid[j], unsaid[i]); }
                // They come from the end of the list: Carax, and then his empire
                if (!gloated) { unsaid.Add(1); unsaid.Add(0); }
                gloated = true;
            }
            var line = Commons.Gloats[unsaid[unsaid.Count - 1]];
            unsaid.RemoveAt(unsaid.Count - 1);
            Roars(line);
            gloating = voice_.isPlaying && voice_.clip != null ? voice_.clip.length : 1f + line.text.Length * 0.055f;
            holds_ = unsaid.Count == 0 ? 22f : Random.Range(8f, 12f);
        }

        /// <summary>The doors fly open, and in they come, one behind the other.</summary>
        IEnumerator Answers(int many, int time)
        {
            var house = cave;
            for (float t = 0f; t < 1.1f; t += Time.deltaTime) yield return null;
            if (cave != house || pont == null || !pont.fights) yield break;
            cave.ajar = true;
            cavern.portal.Open();
            Sound(smash, 0.5f, 0.6f); Sound(thud, 0.8f, 0.6f); Sound(Sounds.Alarm(), 0.22f, 0.9f);
            ui.Notice(throned ? $"{emperor.Caps} CALLS THE GUARD" : "DARIUS ANCIN CALLS THE GUARD", throned ? "SOLDIERS OF THE EMPIRE" : "FEDERATION SOLDIERS", 3.4f, time == 1 ? "Not all of them were called away" : time == 2 ? "More of them" : "Every one that is left");
            for (int i = 0; i < many; i++)
            {
                if (cave != house || pont == null || !pont.fights) yield break;
                if (beasts.Left >= Crowded) break;
                beasts.Answers(new Vector3((i % 2 == 0 ? -1f : 1f) * 0.75f, 0f, Commons.Lobby + 0.8f), time == 3 && i == 0 || time == 2 && i == 0, time * 8 + i);
                for (float t = 0f; t < 0.55f; t += Time.deltaTime) yield return null;
            }
        }

        // ------------------------------------------------------------ what he has to say

        /// <summary>He gets up, and comes down to them.</summary>
        IEnumerator Rises_()
        {
            addressed = true;
            Quiets();
            var stand = new Vector3(Mathf.Clamp(feet.x, -1.6f, 1.6f), 0f, 57f);
            feet = stand; facing = 0f;
            Gathers(stand);
            Behind_(stand, Vector3.back);
            regards = pont.at;
            ui.Notice(President.title.ToUpperInvariant(), President.Caps, 4f, "");
            folk.Skip(true);
            Vector3 chair = pont.at;
            // He does not get up for the first of it
            yield return Growls(Commons.Comes[0], (t, _) => Shoots(chair + new Vector3(2.0f - 0.05f * t, 1.0f, -6.4f + 0.22f * t), chair + new Vector3(0f, 0.95f, 0f), 36f));
            if (pont == null) yield break;
            if (!skipped_) yield return Growls(Commons.Comes[1], (t, _) => { if (t < 5f) Shoots(chair + new Vector3(-0.55f, 1.25f, -2.1f + 0.04f * t), chair + new Vector3(0f, 1.15f, 0f), 34f); else Shoots(chair + new Vector3(3.4f, 3.0f, -0.3f), stand + new Vector3(0f, 0.8f, 0f), 46f); });
            if (pont == null) yield break;
            Vector3 foot = Commons.Steps, goal = stand + new Vector3(0f, 0f, 6.2f);
            const float Long = 4.6f;
            Sound(thud, 0.3f, 0.7f);
            for (float t = 0f; t < Long && !skipped_; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                if (Skips_()) skipped_ = true;
                pont.actor.seated = 1f - Mathf.SmoothStep(0f, 1f, t / 0.9f);
                var was = pont.at;
                // Down the steps, and then along the floor
                float down = Mathf.SmoothStep(0f, 1f, (t - 0.8f) / 1.9f), on = Mathf.SmoothStep(0f, 1f, (t - 2.5f) / 1.9f);
                var p = Vector3.Lerp(chair, foot, down);
                p.y = p.z > 72.4f ? 0.62f : p.z > 69.7f ? 0.32f * Mathf.InverseLerp(69.7f, 70.1f, p.z) + 0.30f * Mathf.InverseLerp(71.9f, 72.4f, p.z) : 0f;
                pont.at = Vector3.Lerp(p, goal, on);
                pont.pace = dt > 0f ? Mathf.Min(2.6f, Flat(pont.at - was).magnitude / dt) : 0f;
                regards = pont.at;
                Holds(dt);
                if (t < 2.4f) Shoots(chair + new Vector3(2.4f, 0.5f, -5.6f), pont.at + new Vector3(0f, 1.3f, 0f), 42f); else Shoots(feet + new Vector3(1.4f, 1.85f, -2.5f), pont.at + new Vector3(0f, 1.3f, 0f), 40f);
                yield return null;
                if (pont == null) yield break;
            }
            pont.actor.seated = 0f;
            pont.at = goal; pont.yaw = 180f; pont.pace = 0f;
            regards = goal;
            var lines = Commons.Comes;
            if (!skipped_) yield return Growls(lines[2], Rounds(goal, 4));
            if (!skipped_ && pont != null) yield return Growls(lines[3], Rounds(goal, 0));
            foreach (var (id, his, theirs) in new[] { (Fate.Tigris, Commons.ToTigris, Commons.Tigris), ("silas", Commons.ToSilas, Commons.Silas) })
            {
                if (pont == null) yield break;
                if (skipped_ || !(party?.Mate(id) is Companion c)) continue;
                yield return Growls(his, Portrait(goal));
                if (pont == null) yield break;
                var at = c.who.at;
                if (!skipped_) yield return Growls(theirs, (t, _) => Shoots(at + new Vector3(0.7f, 1.4f, 2.0f - 0.05f * t), at + new Vector3(0f, 1.48f, 0f), 36f), c.file.name.ToUpperInvariant(), c.who.actor);
            }
            if (pont == null) yield break;
            // And the last word is for the one who believed in him
            if (!skipped_ && save.station.CroxianSpared && party?.Mate("orion") is Companion old)
            {
                Vector3 o = old.who.at;
                float side = o.x > feet.x ? 1f : -1f;
                // Closer once he gets to what he should have done
                yield return Growls(Commons.Orion, (t, _) =>
                {
                    if (t < 7.7f) Shoots(o + new Vector3(side * 0.9f, 1.45f, 2.3f - 0.05f * t), o + new Vector3(0f, 1.45f, 0f), 36f);
                    else Shoots(o + new Vector3(side * 0.25f, 1.52f, 1.45f - 0.03f * (t - 7.7f)), o + new Vector3(0f, 1.55f, 0f), 32f);
                }, old.file.name.ToUpperInvariant(), old.who.actor);
            }
            if (pont == null) yield break;
            yield return Divides(true);
        }

        /// <summary>Him alone, at the height of his eyes, with the empty chair behind him.</summary>
        Action<float, float> Portrait(Vector3 him)
        {
            var out_ = Flat(feet - him);
            var way = out_.sqrMagnitude > 0.01f ? new Vector3(out_.x, 0f, out_.y).normalized : Vector3.back;
            var side = Vector3.Cross(Vector3.up, -way);
            return (t, _) => Shoots(him + way * (1.7f - 0.03f * t) - side * 0.6f + new Vector3(0f, 1.50f, 0f), him + new Vector3(0f, 1.50f, 0f), 34f);
        }

        /// <summary>Whether they are ready for it.</summary>
        IEnumerator Divides(bool fresh)
        {
            if (!fresh)
            {
                Quiets();
                // He waits where he stood, or in the chair
                if (pont.actor.seated > 0.5f)
                {
                    pont.actor.seated = 0f;
                    pont.at = Commons.Steps + new Vector3(0f, 0f, -1.2f);
                }
                feet = cave.Inside(new Vector3(Mathf.Clamp(feet.x, -2.5f, 2.5f), 0f, pont.at.z - 4.2f), 0.4f);
                Gathers(feet);
                Behind_(feet, Vector3.back);
                regards = pont.at; facing = Direction(Flat(pont.at - feet)); pont.yaw = Direction(Flat(feet - pont.at));
                folk.Skip(true);
                if (called_ < 0) yield return Growls(Commons.Again, Rounds(pont.at, 0));
                if (pont == null) yield break;
            }
            else if (!skipped_) yield return Growls(Commons.Asks, Portrait(pont.at));
            if (pont == null) yield break;
            folk.Hush();
            folk.Skip(false);
            int said = 0;
            yield return Asks_what(President.name, $"{President.title}  \u00b7  Level {pont.level}", Commons.Asks.text, pont.at, n => said = n, "Face Darius Ancin.", "Not yet.");
            if (pont == null) yield break;
            parley = false;
            if (said == 1)
            {
                Shouts(President.Caps, Commons.Waits.text, Commons.Waits.Recording, pont.actor);
                Stirs();
                yield break;
            }
            pont.actor.Wield(President.arms);
            Squares();
            // Somebody who has fallen goes on where they were, and does not get the first two calls on top of the third
            pont.phase = pont.health < pont.most * 0.32f ? 3 : pont.health < pont.most * 0.64f ? 2 : 1;
            called_ = pont.phase - 1; session = 0f;
            resumed = pont.phase > 1 ? pont.phase : 0;
            gloating = 0f; holds_ = 5f;
            Musters_house();
            StartCoroutine(Warns_());
            Roars(Commons.Begins);
        }

        void Offers_house(ref string offer, ref Action does)
        {
            if (Fights) return;
            if (pont != null && addressed && Flat(pont.at - feet).magnitude < 6.4f) { offer = throned ? $"Face {emperor.name}" : "Face Darius Ancin"; does = () => StartCoroutine(throned ? Receives_(false) : Divides(false)); }
            else if (Flat(cave.down - feet).magnitude < 2.6f) { offer = throned ? "Go back to your ship" : "Go back out to New London"; does = () => StartCoroutine(Goes_out()); }
        }

        /// <summary>Out by the door they came in by, where the save says that they are.</summary>
        IEnumerator Goes_out()
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            Snapshot();
            AudioDirector.Instance?.Unhaunt();
            AudioDirector.Instance?.FadeMusic(0.72f, 2f);
#if UNITY_EDITOR
            if (!real) { ui.Notice("THE PREVIEW", "ENDS HERE", 5f, "In the game this door leads back out to New London"); doing = Doing.Walks; yield break; }
#endif
            yield return To(throned ? "Space" : "Antarctica");
        }

        // ------------------------------------------------------------ and what becomes of him

        /// <summary>
        /// He is down on one knee, and his soldiers have seen it. There is nothing to decide: the lamps go out, and a voice that does not say who it is
        /// puts an end to him. He was a fake. The true Darius Ancin is a prisoner in Ulmira I, and that is where they go next.
        /// </summary>
        IEnumerator Adjourns()
        {
            beasts.Yields();
            facingOff = null;
            AudioDirector.Instance?.FadeMusic(0f, 1.6f);
            skipped_ = false;
            yield return Sinks(true);
            if (pont == null) yield break;
            folk.Hush();
            var a = pont.actor;
            Vector3 him = pont.at, way = toMe, side = Vector3.Cross(Vector3.up, -way);
            // Nobody says anything, and one lamp after the other goes out
            for (float t = 0f; t < 3.4f && !skipped_; t += Time.deltaTime)
            {
                if (Skips_()) skipped_ = true;
                float was = cavern.hush;
                cavern.hush = t < 0.9f ? 0f : t < 1.5f ? 0.35f : t < 2.1f ? 0.7f : 1f;
                if (cavern.hush > was) { Sound(thud, 0.5f + 0.4f * cavern.hush, 0.45f); shake = Mathf.Max(shake, 0.25f); }
                a.headPitch = Mathf.Lerp(18f, -14f, Mathf.SmoothStep(0f, 1f, (t - 1.6f) / 1.2f));
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(him + way * (4.4f + 0.3f * t) + side * 1.4f + new Vector3(0f, 1.6f + 0.35f * t, 0f), him + new Vector3(0f, 1.0f, 0f), 46f);
                yield return null;
                if (pont == null) yield break;
            }
            cavern.hush = 1f;
            a.headPitch = -14f;
            Action<float, float> high = (t, _) => Shoots(him + way * 5.6f - side * (2.2f - 0.08f * t) + new Vector3(0f, 4.4f - 0.05f * t, 0f), him + new Vector3(0f, 0.8f, 0f), 44f),
                near_ = (t, _) => Shoots(him + way * (1.5f - 0.02f * t) + side * 0.5f + new Vector3(0f, 0.80f, 0f), him + new Vector3(0f, 1.16f, 0f), 34f),
                // The chair that he sat in
                chair = (t, _) => Shoots(new Vector3(0.6f, 1.2f, Commons.Steps.z - 2.8f + 0.10f * t), Commons.Chair + new Vector3(0f, 1.3f, 0f), 40f),
                them = (t, _) => Shoots(feet - way * (2.1f - 0.03f * t) + side * 0.7f + new Vector3(0f, 1.45f, 0f), feet + new Vector3(0f, 1.52f, 0f), 38f);
            foreach (var (line, his, film) in new[] { (Commons.Enough, false, high), (Commons.Lent, false, chair), (Commons.Begs, true, near_), (Commons.Made, false, high), (Commons.Denies, true, near_), (Commons.Put, false, near_) })
            {
                if (skipped_) break;
                yield return his ? Growls(line, film) : Growls(line, film, Commons.Nobody, null);
                if (pont == null) yield break;
            }
            folk.Hush();
            yield return Undone(him, way, side);
            if (pont == null) yield break;
            for (int i = 0; i < Commons.Tells.Length && !skipped_; i++)
            {
                yield return Growls(Commons.Tells[i], i == 0 ? high : i == 1 ? them : i == 2 ? chair : them, Commons.Nobody, null);
                if (pont == null) yield break;
            }
            folk.Hush();
            folk.Skip(false);
            for (float t = 0f; t < 1.6f; t += Time.deltaTime)
            {
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                black = Mathf.Clamp01(t / 1.4f);
                ui.Black = black;
                yield return null;
                if (cave == null) yield break;
            }
            save.station.ancinBeaten = save.station.ancinFake = true;
            Told_("ancin", 2500f);
            parley = staged = scripted = false;
            ui.Letterbox(false);
            Snapshot();
            ui.Notice("THAT WAS NOT DARIUS ANCIN", "THE REAL ONE IS ALIVE", 6.4f, "Held captive in Ulmira I, where the weapon is.\nTo be continued");
            for (float t = 0f; t < 6f; t += Time.deltaTime) { black = 1f; ui.Black = 1f; yield return null; }
            cavern.hush = 0f;
#if UNITY_EDITOR
            if (!real) { Destroy(pont.actor.gameObject); pont = null; foreach (var one in beasts.all.ToArray()) beasts.Vanish(one); }
#endif
            yield return Goes_out();
        }

        /// <summary>Something that nobody sees takes hold of him, lifts him off the floor, and he comes apart: there was never anybody in there.</summary>
        IEnumerator Undone(Vector3 him, Vector3 way, Vector3 side)
        {
            var a = pont.actor;
            var red = new Color(0.95f, 0.10f, 0.08f);
            var lamp = new GameObject("What holds him").AddComponent<Light>();
            lamp.type = LightType.Point; lamp.color = red; lamp.range = 7f; lamp.intensity = 0f;
            lamp.transform.SetParent(inside, false);
            Sound(warp, 0.7f, 0.4f);
            const float Up = 3.2f, High = 0.85f;
            float next = 0f;
            for (float t = 0f; t < Up && !skipped_; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f), k = Mathf.SmoothStep(0f, 1f, t / 2.2f), shiver = Mathf.Clamp01((t - 1.4f) / 1.6f);
                if (Skips_()) skipped_ = true;
                pont.up = High * k;
                a.kneel = 1f - k;
                a.hunch = Mathf.Lerp(14f, -16f, k) + 3f * shiver * Mathf.Sin(t * 47f);
                a.headPitch = Mathf.Lerp(-14f, -34f, k) + 4f * shiver * Mathf.Sin(t * 39f);
                a.headYaw = 9f * shiver * Mathf.Sin(t * 31f);
                a.Body.Darken(shiver);
                a.leftArm = (new Vector3(-8f, 0f, 52f), new Vector3(-26f, 0f, 0f), k);
                a.rightArm = (new Vector3(-8f, 0f, -52f), new Vector3(-26f, 0f, 0f), k);
                lamp.transform.localPosition = him + way * 0.7f + new Vector3(0f, 0.5f + pont.up, 0f);
                lamp.intensity = 5f * k * (0.8f + 0.2f * Mathf.Sin(t * 23f));
                if (t > 1.4f && t > next) { next = t + 0.34f; Sound(thud, 0.35f + 0.4f * shiver, 0.9f - 0.3f * shiver); shake = Mathf.Max(shake, 0.12f + 0.2f * shiver); impacts.Hit(him + new Vector3(0f, 1.2f + pont.up, 0f), Vector3.up, red, 0.2f); }
                Holds(dt);
                // Past those who stand there, and up at him
                Shoots(him + way * (1.7f - 0.08f * t) + side * (2.7f - 0.22f * t) + new Vector3(0f, 0.55f, 0f), him + new Vector3(0f, 0.95f + pont.up, 0f), 44f);
                yield return null;
                if (pont == null) { Destroy(lamp.gameObject); yield break; }
            }
            // And there is nobody there any more, only splinters, and they go out as well
            var from = him + new Vector3(0f, High, 0f);
            a.gameObject.SetActive(false);
            Sound(smash, 0.9f, 0.55f); Sound(thud, 1f, 0.4f);
            shake = Mathf.Max(shake, 0.6f);
            impacts.Hit(from + new Vector3(0f, 1.1f, 0f), Vector3.up, red, 1f);
            var splinters = new List<(Transform it, Vector3 way, Vector3 spin, float lasts, float size)>();
            int many = PhoneGraphics.Sparing || Mobile.On ? 26 : 60;
            for (int i = 0; i < many; i++)
            {
                var pen = new Pen().Seed(i + 3);
                pen.Paint(i % 7 == 0 ? new Color(0.34f, 0.03f, 0.03f) : new Color(0.035f, 0.030f, 0.036f)).Crystal(Vector3.zero, Vector3.up, pen.Next(0.025f, 0.06f), pen.Next(0.09f, 0.24f));
                var it = new GameObject("Splinter").transform;
                it.SetParent(inside, false);
                Shown.Under(it, pen, "Splinter", false);
                float round = Random.Range(0f, Mathf.PI * 2f), wide = Random.Range(0f, 0.24f), high = Random.Range(0.1f, 1.75f);
                it.localPosition = from + new Vector3(Mathf.Sin(round) * wide, high, Mathf.Cos(round) * wide);
                it.localRotation = Random.rotation;
                splinters.Add((it, new Vector3(Mathf.Sin(round) * Random.Range(0.5f, 2.2f), Random.Range(-0.2f, 1.5f), Mathf.Cos(round) * Random.Range(0.5f, 2.2f)), Random.onUnitSphere * Random.Range(60f, 260f), Random.Range(1.4f, 3.2f), Random.Range(0.7f, 1.3f)));
            }
            for (float t = 0f; t < 3.4f && !skipped_; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f), slow = Mathf.Exp(-t * 2.4f);
                if (Skips_()) skipped_ = true;
                foreach (var (it, way_, spin, lasts, size) in splinters)
                {
                    // First apart, and then up, like ash
                    it.localPosition += (way_ * slow + new Vector3(0f, 0.55f * (1f - slow), 0f)) * dt;
                    it.localRotation = Quaternion.Euler(spin * dt) * it.localRotation;
                    it.localScale = Vector3.one * (size * Mathf.Clamp01((lasts - t) / 0.8f));
                }
                lamp.intensity = 6f * Mathf.Exp(-t * 1.6f);
                Holds(dt);
                Shoots(him + way * 1.4f + side * (2.1f + 0.35f * t) + new Vector3(0f, 0.6f + 0.15f * t, 0f), him + new Vector3(0f, 1.6f, 0f), 46f);
                yield return null;
                if (pont == null) break;
            }
            foreach (var one in splinters) Destroy(one.it.gameObject);
            Destroy(lamp.gameObject);
        }

        /// <summary>In a scene his soldiers stand there as well.</summary>
        void Attend_house(float dt)
        {
            foreach (var one in beasts.all) if (one.body is Trooper t) { one.time += dt; one.body.speed = 0f; t.Does(one, dt); t.Pose(dt, true); }
        }

        /// <summary>In flight: New London once it is on this side of the Earth, and the Earth until then.</summary>
        void HouseMark(Action<Unity.Mathematics.double3, float, string, Color> mark)
        {
            if (!Awake4 || !save.station.ToAncin || !(InSol("earth") is Heavens.Body b)) return;
            var way = HomeWorld.Way(Escape.LondonLatitude, Escape.LondonLongitude);
            Leads(mark, b, way, b.at + (Unity.Mathematics.double3)(Unity.Mathematics.float3)way * (double)b.radius, "New London  \u00b7  Darius Ancin", Gold);
        }
    }

    // The guard of the House.
    public partial class MarsBeasts
    {
        public static readonly Sort
            Federal = new Sort { person = true, arms = "weapon.sword.service", name = "Federation soldier", health = 74f, harm = 9f, run = 5.0f, reach = 2.5f, gathers = 0.55f, rests = 1.25f, leap = 1.6f, thick = 0.42f, chest = 1.2f, worth = 30, ember = new Color(0.5f, 0.78f, 1f), kind = Man("federal", 1.3f, 5.0f) },
            Sergeant = new Sort { person = true, arms = "weapon.spear.metal", name = "Sergeant-at-arms", health = 140f, harm = 13f, run = 4.8f, reach = 3.2f, gathers = 0.62f, rests = 1.15f, leap = 2.2f, thick = 0.45f, chest = 1.25f, worth = 60, ember = new Color(1f, 0.82f, 0.4f), kind = Man("sergeant", 1.2f, 4.8f) };

        /// <summary>A resident, in what they wear and with what they carry.</summary>
        public static readonly Sort Partisan = new Sort { person = true, name = "Friend of the Federation", health = 96f, harm = 10f, run = 5.0f, reach = 2.7f, gathers = 0.58f, rests = 1.25f, leap = 1.8f, thick = 0.42f, chest = 1.2f, worth = 40, ember = new Color(0.5f, 0.78f, 1f), kind = Man("partisan", 1.3f, 5.0f) };

        /// <summary>One of those comes in. They kneel when they have had enough, and are let be.</summary>
        public One Defends(Vector3 at, PrologueActor body, string name, bool woman, int level)
        {
            var one = Add(Partisan, at, false, body);
            one.name = name; one.woman = woman; one.level = level;
            one.elite = one.left = true;
            float more = Mathf.Lerp(0.7f, 1.35f, level / 50f);
            one.health = one.most = one.most * more;
            one.harm *= more;
            one.body.heading = 0f;
            Set(one, Does.Hunts);
            return one;
        }

        /// <summary>One of them comes in, and knows where to go.</summary>
        public One Answers(Vector3 at, bool sergeant, int number)
        {
            enlisted = 700 + number;
            var one = Soldier(sergeant ? Sergeant : Federal, at, false, false);
            one.body.heading = 0f;
            Set(one, Does.Hunts);
            return one;
        }

        /// <summary>Those who still stand throw down their arms and kneel.</summary>
        public void Yields()
        {
            foreach (var o in all)
            {
                if (o.does == Does.Falls) continue;
                o.left = true;
                o.body.speed = 0f;
                if (o.body is Trooper t) { t.actor.Calm(); t.actor.Wield(null); }
                Set(o, Does.Kneels);
            }
        }
    }
}
