using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Inside the three bases of the war in Sol. On Venus Silas Brennan is waiting, and Hawthorne's loyal soldiers come through the gate
    /// before anybody has shaken hands. On Eris it is Alexia Erisconos, and in the middle of it her sister comes. On Mercury it is Thomas
    /// Hawthorne himself. They fight like James Brown (SpaceJames.cs), each in their own way, and both end on their knees.
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly Rival Usurper = new Rival
        {
            id = "alexia", name = "Alexia Erisconos", title = "Usurper of Eris", arms = "weapon.sword.obsidian", her = "her", hint = "When she is gone she is behind you. Roll before you turn round", light = new Color(1f, 0.46f, 0.86f),
            second = "SHE WILL NOT KNEEL", third = "SHE HAS NOTHING LEFT BUT A THRONE", waits = "Alexia Erisconos is waiting for you to get up", begins = War.AlexiaBegins, speaks2 = War.AlexiaSecond, speaks3 = War.AlexiaThird, beaten = War.AlexiaBeaten,
            slow = 0.98f, mends = 0.30f, reaps = 1f, charges = 0.7f, leaps = 0.3f, volleys = 1.5f, blinks = 1.6f, spirals = 0.7f, drags = 0f, grand = false
        },
        Imperarch = new Rival
        {
            id = "hawthorne", name = "Thomas Hawthorne", title = "Grand Imperarch of Terra Imperia", arms = "weapon.sword.service", hint = "He leaps to where you stand, and he shoots when you run. Stay close, and roll out of the ring", light = new Color(1f, 0.22f, 0.14f),
            second = "HE CALLS HIS PRAETORIANS", third = "TERRA IMPERIA IS ETERNAL", waits = "Thomas Hawthorne has all the time in the world", begins = War.HawthorneBegins, speaks2 = War.HawthorneSecond, speaks3 = War.HawthorneThird, beaten = War.HawthorneBeaten,
            slow = 0.92f, mends = 0.30f, reaps = 1.1f, charges = 1.2f, leaps = 1.7f, volleys = 1.1f, blinks = 0f, spirals = 0f, drags = 0f, grand = false
        };

        /// <summary>Those of Nox Imperia who fight beside the player for as long as a siege lasts.</summary>
        static readonly string[] Night_ = { "silas", "nox-1", "nox-2" };
        /// <summary>Hawthorne's loyal ones are in the yard; somebody has been spoken to; and a sister, or two Praetorians, have come.</summary>
        bool assault, heard_, reinforced;
        float sinceFight;
        int waves_;

        /// <summary>One of the three has been put up, and whoever holds it stands in it.</summary>
        void Stations()
        {
            var b = cave.bastion;
            assault = heard_ = reinforced = false;
            sinceFight = 0f; waves_ = 0;
            if (b == Bastion.Venus)
            {
                if (!save.station.noxAllied) { Posts__("nox-1", new Vector3(-5.4f, 0f, 63f), 160f); Posts__("nox-2", new Vector3(5.4f, 0f, 63f), 200f); }
                Posts__("silas", new Vector3(0f, 0f, 65.5f), 180f);
                return;
            }
            beasts.Garrisons();
            foreach (var id in Night_) if (party != null && party.Mate(id) == null) party.Visit(id, cave.Inside(feet + new Vector3((Array.IndexOf(Night_, id) - 1) * 1.6f, 0f, -1.2f), 0.4f), facing);
            Allies();
        }

        /// <summary>Somebody who stands there, and is on nobody's side yet.</summary>
        void Posts__(string id, Vector3 at, float yaw)
        {
            var file = CompanionFile.Get(id);
            var k = new Kneeler { id = id, name = file.name, title = file.title, actor = PrologueActor.Cast(file.name, file.Look(catalog), catalog, inside), at = at, yaw = yaw, up = true };
            k.actor.pace = 0f;
            k.actor.Wield(file.arms);
            yields.Add(k);
        }

        string Storming_ => cave.bastion == Bastion.Venus ? save.station.noxAllied ? "Leave the base" : assault ? $"Hold Venus against Hawthorne\u2019s soldiers{(beasts != null && beasts.Left > 0 ? $"  \u00b7  {beasts.Left} left" : "")}" : "Meet Silas Brennan"
            : !faced ? $"Beat the soldiers of the base{(beasts != null && beasts.Left > 0 ? $"  \u00b7  {beasts.Left} left" : "")}" : cave.bastion == Bastion.Eris ? "Beat Alexia Erisconos" : "Beat Thomas Hawthorne";

        /// <summary>Every frame, in one of the three.</summary>
        void Storms_(float dt)
        {
            Volleyed(dt);
            foreach (var k in yields) k.Tick(dt);
            if (pont != null) { if (pont.fights) Wars(dt); Stood_(dt); }
            if (scripted || vigour <= 0f) return;
            if (cave.bastion == Bastion.Venus)
            {
                if (save.station.noxAllied) return;
                if (!assault) { if (!heard_ && yields.Find(y => y.id == "silas") is Kneeler s && Flat(s.at - feet).magnitude < 7.5f) StartCoroutine(Meets_Silas()); return; }
                quietFor = beasts.Left == 0 ? quietFor + dt : 0f;
                if (waves_ == 1 && beasts.Left <= 2) { waves_ = 2; Breaches(5); ui.Notice("TERRA IMPERIA", "MORE OF THEM", 3f, ""); }
                if (quietFor > 1.6f) StartCoroutine(Agrees_());
                return;
            }
            if (!faced)
            {
                quietFor = beasts.Left == 0 ? quietFor + dt : 0f;
                if (quietFor > 1.8f) StartCoroutine(Confronts());
                return;
            }
            if (pont == null) return;
            if (!pont.fights) { if (heard_ && sinceFight > 0f && !cave.shut && feet.z > Cavern.HallLong + 6.5f) Resumes_fight(); return; }
            sinceFight += dt;
            if (reinforced) return;
            if (cave.bastion == Bastion.Eris && sinceFight > 3f) { reinforced = true; StartCoroutine(Sister_comes()); }
            else if (cave.bastion == Bastion.Mercury && pont.phase >= 2)
            {
                reinforced = true;
                foreach (float x in new[] { -7f, 7f }) beasts.Sends(cave.Inside(Cavern.Centre + new Vector3(x, 0f, 14f), 0.5f), true);
                Sound(Sounds.Alarm(), 0.35f, 0.8f);
            }
        }

        /// <summary>What somebody on foot can do in there.</summary>
        void Offers_post(ref string offer, ref Action does)
        {
            if (cave.bastion == Bastion.Venus && save.station.noxAllied && yields.Find(y => y.id == "silas") is Kneeler s && Flat(s.at - feet).magnitude < 3.6f) { offer = "Talk to Silas Brennan"; does = () => StartCoroutine(Chats_Silas()); }
            else if (pont != null && !pont.fights && sinceFight <= 0f && faced && Flat(pont.at - feet).magnitude < 5.2f) { offer = $"Face {pont.who.name}"; does = () => StartCoroutine(Asks_(false)); }
        }

        // ------------------------------------------------------------ Venus

        void Quiets()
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
        }

        /// <summary>Back to them. Nobody fights.</summary>
        void Stirs()
        {
            folk.Hush();
            folk.Skip(false);
            parley = staged = scripted = false;
            ui.Letterbox(false);
            doing = Doing.Walks;
            placed = false;
            orbit = facing;
            tilt = 10f;
        }

        /// <summary>The player and everybody with them in front of somebody.</summary>
        void Before_(Vector3 him, float far)
        {
            feet = cave.Inside(him + new Vector3(Mathf.Clamp((feet.x - him.x) * 0.2f, -0.6f, 0.6f), 0f, -far), 0.4f);
            facing = Direction(Flat(him - feet));
            Gathers(feet);
            Behind_(feet, Vector3.back);
            regards = him;
        }

        IEnumerator Meets_Silas()
        {
            heard_ = true;
            Quiets();
            var s = yields.Find(y => y.id == "silas");
            Before_(s.at, 3.1f);
            folk.Skip(true);
            var shots = new[] { 4, 0, 2 };
            for (int i = 0; i < War.Silas.Length; i++) { yield return Growls(War.Silas[i], Rounds(s.at, shots[i]), "SILAS BRENNAN", s.actor); if (cave == null) yield break; }
            folk.Hush();
            folk.Skip(false);
            int said = 2;
            yield return Asks_what("Silas Brennan", "Founder of Nox Imperia", War.Silas[War.Silas.Length - 1].text, s.at, n => said = n, War.Doubts.Select(d => d.say).ToArray());
            if (cave == null) yield break;
            folk.Skip(true);
            yield return Growls(War.Doubts[said].back, Rounds(s.at, 0), "SILAS BRENNAN", s.actor);
            if (cave == null) yield break;
            // And then nobody has the time to finish it
            Sound(Sounds.Alarm(), 0.45f, 0.8f); Sound(blast, 0.7f, 0.6f);
            jolted = Mathf.Max(jolted, 0.8f);
            skipped_ = false;
            yield return Growls(War.Found, Rounds(s.at, 2), "SILAS BRENNAN", s.actor);
            if (cave == null) yield break;
            Allies_with();
            assault = true;
            waves_ = 1;
            quietFor = 0f;
            Breaches(6);
            Stirs();
            orbit = facing = 180f;
            vigour = MostVigour;
            Sound(Sounds.Alarm(), 0.35f, 0.7f);
            ui.Notice("TERRA IMPERIA", "HAWTHORNE\u2019S LOYAL ONES ARE AT THE GATE", 4.6f, "Hold Venus, beside Silas Brennan");
        }

        /// <summary>Whoever stood there is with them now.</summary>
        void Allies_with()
        {
            var had = allies.Select(a => (a.who, a.who.who.at, a.who.who.heading)).ToList();
            foreach (var k in yields.ToArray())
            {
                yields.Remove(k);
                Destroy(k.actor.gameObject);
                party?.Visit(k.id, k.at, 180f);
            }
            Allies();
            foreach (var (c, at, heading) in had) c.who.Put(at, heading);
        }

        /// <summary>Through the gate, all at once, and at a run.</summary>
        void Breaches(int many)
        {
            for (int i = 0; i < many; i++) beasts.Sends(cave.Inside(new Vector3((i % 3 - 1) * 2.6f, 0f, 3.4f + i / 3 * 2.4f), 0.5f), false);
        }

        IEnumerator Agrees_()
        {
            Quiets();
            var c = party?.Mate("silas");
            if (c != null)
            {
                var at = cave.Inside(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(0f, 0f, 2.6f), 0.5f);
                c.who.Put(at, Direction(Flat(feet - at)));
                facing = Direction(Flat(at - feet));
                regards = at;
                folk.Skip(true);
                yield return Growls(War.Held, Rounds(at, 0), "SILAS BRENNAN", c.who.actor);
                if (cave == null) yield break;
                folk.Hush();
                folk.Skip(false);
                yield return Asks_what("Silas Brennan", "Founder of Nox Imperia", War.Held.text, at, _ => { }, War.Agrees, War.Wary);
                if (cave == null) yield break;
                folk.Skip(true);
                skipped_ = false;
                yield return Growls(War.Pact, Rounds(at, 4), "SILAS BRENNAN", c.who.actor);
                if (cave == null) yield break;
            }
            save.station.noxAllied = true;
            Dismiss_night();
            Posts__("silas", new Vector3(0f, 0f, 65.5f), 180f);
            diplomacy?.Flies();
            Settles_();
            Stirs();
            Told_("nox", 700f);
            ui.Notice("MAIN QUEST COMPLETE", "NOX IMPERIA STANDS WITH YOU", 5.6f, "With the Federation, the Erisians and the Chompy, against Terra Imperia");
            Snapshot();
            StartCoroutine(Reminds_here(6.4f));
        }

        IEnumerator Reminds_here(float after)
        {
            for (float t = 0f; t < after; t += Time.deltaTime) yield return null;
            if (!leaving) Orders_();
        }

        /// <summary>They go back to their own.</summary>
        void Dismiss_night()
        {
            foreach (string id in Night_)
            {
                allies.RemoveAll(a => a.who.file.id == id);
                party?.Leaves(id);
            }
        }

        int chattered_;
        IEnumerator Chats_Silas()
        {
            Quiets();
            var s = yields.Find(y => y.id == "silas");
            Before_(s.at, 2.8f);
            folk.Skip(true);
            var says = save.station.solFree ? War.After : War.Later;
            yield return Growls(says[chattered_++ % says.Length], Rounds(s.at, 0), "SILAS BRENNAN", s.actor);
            if (cave != null) Stirs();
        }

        /// <summary>A question to the player in there.</summary>
        IEnumerator Asks_what(string who, string about, string line, Vector3 at, Action<int> chosen, params string[] says)
        {
            int picked = -1;
            folk.Ask(who, cave.bastion == Bastion.Venus ? Ice_ : pont?.who.light ?? Gold, about, line, says.Select((s, n) => (s, (Action)(() => picked = n))).ToArray());
            var film = Rounds(at, 1);
            for (float t = 0f; picked < 0; t += Time.deltaTime) { Holds(Mathf.Min(Time.deltaTime, 0.05f)); film(Mathf.Min(t, 12f), 12f); yield return null; if (cave == null) yield break; }
            folk.StopTalking();
            yield return null;
            chosen(picked);
        }

        // ------------------------------------------------------------ Eris and Mercury

        /// <summary>Their soldiers are beaten, and whoever commands them comes out.</summary>
        IEnumerator Confronts()
        {
            faced = true;
            Quiets();
            cave.shut = true;
            bool her = cave.bastion == Bastion.Eris;
            var who = her ? Usurper : Imperarch;
            int level = Mathf.Max(her ? 26 : 30, save.growth.Level + (her ? 2 : 4));
            pont = new Pont { who = who, level = level, hard = 1f + 0.012f * (level - 18), most = (her ? 6400f : 8600f) * Levels.Might(level - 15) * (1f + 0.09f * Mathf.Clamp(Friends - 3, 0, 7)) };
            pont.health = pont.most;
            var look = her ? Of_(Species.Erisian, "Alexia") : Person_("ThomasHawthorne", 2, "THOMAS HAWTHORNE");
            pont.actor = PrologueActor.Cast(who.name, look, catalog, inside);
            pont.actor.pace = 0f;
            pont.actor.Wield(who.arms);
            pont.Set(Pont.Does.Waits);
            Vector3 from = new Vector3(0f, 0f, 73.5f), stand = new Vector3(Mathf.Clamp(feet.x, -3f, 3f), 0f, Mathf.Clamp(feet.z, Cavern.HallLong + 9f, 52f)), goal = stand + new Vector3(0f, 0f, 6.4f);
            pont.at = from; pont.yaw = 180f;
            feet = stand;
            Gathers(stand);
            Behind_(stand, Vector3.back);
            regards = pont.at;
            Sound(Sounds.Alarm(), 0.35f, 0.7f); Sound(thud, 0.8f, 0.5f);
            ui.Notice(her ? "THE USURPER OF ERIS" : "THE GRAND IMPERARCH", who.Caps, 4f, "");
            const float Long = 4.6f;
            for (float t = 0f; t < Long && !skipped_; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f), u = Mathf.SmoothStep(0f, 1f, t / (Long - 0.4f));
                if (Skips_()) skipped_ = true;
                var was = pont.at;
                pont.at = Vector3.Lerp(from, goal, u);
                pont.pace = dt > 0f ? Mathf.Min(3.6f, (pont.at - was).magnitude / dt) : 0f;
                regards = pont.at;
                Holds(dt);
                if (t < 2.4f) Shoots(pont.at + new Vector3(0.7f, 0.7f, -4.2f + 0.2f * t), pont.at + new Vector3(0f, 1.45f, 0f), 40f);
                else Shoots(feet + new Vector3(1.5f, 1.9f, -2.6f), pont.at + new Vector3(0f, 1.3f, 0f), 42f);
                yield return null;
                if (cave == null) yield break;
            }
            pont.at = goal; pont.yaw = 180f; pont.pace = 0f;
            regards = goal;
            yield return Asks_(true);
        }

        /// <summary>What they have to say, and whether the player is ready for it.</summary>
        IEnumerator Asks_(bool fresh)
        {
            if (!fresh) { Quiets(); regards = pont.at; facing = Direction(Flat(pont.at - feet)); pont.yaw = Direction(Flat(feet - pont.at)); }
            bool her = pont.who == Usurper;
            heard_ = parley = true;
            folk.Skip(true);
            var line = her ? War.Alexia[War.Alexia.Length - 1] : War.Finish;
            if (fresh)
            {
                skipped_ = false;
                if (her)
                {
                    var shots = new[] { 4, 0, 2, 0, 1, 0, 2, 4, 0 };
                    for (int i = 0; i < War.Alexia.Length && !skipped_; i++) { yield return Growls(War.Alexia[i], Rounds(pont.at, shots[i]), pont.who.Caps, pont.actor); if (cave == null) yield break; }
                }
                else
                {
                    yield return Growls(War.Comes, Rounds(pont.at, 4), pont.who.Caps, pont.actor);
                    if (cave == null) yield break;
                    if (!skipped_ && party?.Mate("silas") is Companion silas)
                    {
                        yield return Growls(War.Traitor, Rounds(pont.at, 0), pont.who.Caps, pont.actor);
                        if (cave == null) yield break;
                        var at = silas.who.at;
                        if (!skipped_) yield return Growls(War.SilasSays, (t2, _) => Shoots(at + new Vector3(0.8f, 1.35f, 2.1f - 0.05f * t2), at + new Vector3(0f, 1.5f, 0f), 36f), "SILAS BRENNAN", silas.who.actor);
                        if (cave == null) yield break;
                    }
                    if (!skipped_) yield return Growls(save.station.orionGone && !save.station.mascar.dead ? War.Orion : War.Ashes, Rounds(pont.at, 2), pont.who.Caps, pont.actor);
                    if (cave == null) yield break;
                    if (!skipped_) yield return Growls(War.Finish, Rounds(pont.at, 0), pont.who.Caps, pont.actor);
                    if (cave == null) yield break;
                }
            }
            folk.Hush();
            folk.Skip(false);
            int said = 0;
            yield return Asks_what(pont.who.name, $"{pont.who.title}  \u00b7  Level {pont.level}", line.text, pont.at, n => said = n, $"Face {pont.who.name}.", "Not yet.");
            if (cave == null || pont == null) yield break;
            if (said == 1)
            {
                Shouts(pont.who.Caps, (her ? War.AlexiaWaits : War.HawthorneWaits).text, (her ? War.AlexiaWaits : War.HawthorneWaits).Recording, pont.actor);
                cave.shut = false;
                Stirs();
                yield break;
            }
            cave.shut = true;
            parley = false;
            hisSaid = true;
            Squares();
            var hello = pont.who.begins;
            Shouts(pont.who.Caps, hello.text, hello.Recording, pont.actor);
            ui.Notice(pont.who.title.ToUpperInvariant(), pont.who.Caps, 4f, pont.who.hint);
        }

        /// <summary>She said that she would hunt her down.</summary>
        IEnumerator Sister_comes()
        {
            if (party == null || party.Mate("vishara") != null) yield break;
            var had = allies.Select(a => (a.who, a.who.who.at, a.who.who.heading)).ToList();
            var at = cave.Inside(feet + new Vector3(feet.x > 0f ? -3.4f : 3.4f, 0f, -1.4f), 0.5f);
            var her = party.Visit("vishara", at, Direction(Flat(pont.at - at)));
            Allies();
            foreach (var (c, was, heading) in had) c.who.Put(was, heading);
            her?.who.Put(at, Direction(Flat(pont.at - at)));
            Sound(warp, 0.6f, 1.3f);
            cavern.flash = 1.1f;
            Beam.Flash(inside.TransformPoint(at));
            ui.Notice("ERIS", "VISHARA ERISCONOS JOINS THE FIGHT", 3.8f, "");
            if (her != null) Shouts("VISHARA ERISCONOS", War.Vishara.text, War.Vishara.Recording, her.who.actor);
            for (float t = 0f; t < 4.2f; t += Time.deltaTime) yield return null;
            if (cave != null && pont != null && pont.fights && !scripted) Shouts(Usurper.Caps, War.AlexiaAnswers.text, War.AlexiaAnswers.Recording, pont.actor);
        }

        /// <summary>That was all they had. Their soldiers throw down their arms.</summary>
        void Submits()
        {
            Stills();
            pont.actor.Calm();
            foreach (var r in rocks_) { Destroy(r.rock.gameObject); Destroy(r.ring.gameObject); }
            rocks_.Clear();
            foreach (var b in bolts_) { Destroy(b.ball.gameObject); Destroy(b.tail.gameObject); }
            bolts_.Clear();
            cavern.anger = 0f;
            var k = new Kneeler { id = pont.who.id, name = pont.who.name, title = pont.who.title, actor = pont.actor, at = cave.Inside(new Vector3(pont.at.x, 0f, pont.at.z), 0.5f), yaw = pont.yaw, line = pont.who.beaten };
            pont = null;
            k.actor.poised = false;
            k.actor.Wield(null);
            yields.Add(k);
            foreach (var one in beasts.all.ToArray()) beasts.Vanish(one);
            facingOff = null;
            Sound(blast, 0.5f, 0.6f); Sound(thud, 0.9f, 0.7f);
            cavern.flash = 0.9f;
            StartCoroutine(Yields_(k));
        }

        IEnumerator Yields_(Kneeler k)
        {
            Quiets();
            Vector3 way = Kneels_before(k), side = Vector3.Cross(Vector3.up, -way);
            ui.Notice("MAIN QUEST", k.Caps + " IS BEATEN", 3.6f, cave.bastion == Bastion.Eris ? "Her guard throws down its arms" : "His Praetorians throw down their arms");
            for (float t = 0f; t < 2.4f; t += Time.deltaTime)
            {
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(k.at + way * (4.4f - 0.3f * t) + side * 2f + new Vector3(0f, 0.95f, 0f), k.at + new Vector3(0f, 0.9f, 0f), 44f);
                yield return null;
                if (cave == null) yield break;
            }
            folk.Skip(true);
            yield return Growls(k.line, Rounds(k.at, 2), k.Caps, k.actor);
            if (cave == null) yield break;
            bool her = cave.bastion == Bastion.Eris;
            if (her) save.station.alexiaBeaten = true; else save.station.hawthorneDown = true;
            foreach (string id in Night_.Append("vishara")) { allies.RemoveAll(a => a.who.file.id == id); party?.Leaves(id); }
            folk.Hush();
            folk.Skip(false);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.9f)) { ui.Black = black; Holds(Mathf.Min(Time.deltaTime, 0.05f)); yield return null; if (cave == null) yield break; }
            parley = staged = scripted = false;
            ui.Letterbox(false);
            Snapshot();
            // They are outside again, and the film comes first
            StartCoroutine(Retreats());
            for (float t = 0f; t < 20f && !(cave == null && doing == Doing.Ashore); t += Time.deltaTime) yield return null;
            yield return Rolls(her ? NightmareDirector.Sister : NightmareDirector.End, 0f, () => her ? !save.station.erisFree : !save.station.hawthorneBeaten);
        }
    }

    // What these three need beside what the one on Janira Prime has.
    public partial class MarsBeasts
    {
        /// <summary>One more of them, who knows where to go.</summary>
        public One Sends(Vector3 at, bool guard)
        {
            if (enlisted < 400) enlisted = 400;
            var one = Soldier(guard ? Praetorian : all.Count % 2 == 0 ? Legionary : Lancer, at, false, false);
            Set(one, Does.Hunts);
            return one;
        }
    }
}
