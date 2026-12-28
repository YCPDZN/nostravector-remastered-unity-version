using System;
using System.Collections;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The War of Restoration, from the moment that Janira Prime is free: Hak Chompjak calls it, Hawthorne rages, Silas Brennan leaves him and
    /// holds Venus as Nox Imperia, Charon and Kizna come along, and then the sieges of Eris and of Mercury, in that order. What is said is in
    /// War.cs, where the bases stand in Bastion.cs, and what happens inside of them in SpaceSol.cs.
    /// </summary>
    public partial class SpaceDirector
    {
        bool ToWar => save.station.siegeWon && !save.station.warCalled && !ToGrief;
        bool ToFracture => save.station.warCalled && !save.station.fractured;
        /// <summary>Silas Brennan wants to be found.</summary>
        bool ToNox => save.station.fractured && !save.station.noxAllied;
        bool ToRobots => save.station.noxAllied && !save.station.robotsAlong;
        bool ToUsurper => save.station.robotsAlong && !save.station.erisFree;
        bool ToMercury => save.station.erisFree && !save.station.hawthorneBeaten;
        bool ToPeace => save.station.hawthorneBeaten && save.station.warCalled && !save.station.solFree;

        static readonly Color Ice_ = new Color(0.36f, 0.78f, 1f);

        /// <summary>There is a base there to be seen.</summary>
        bool Stands(Bastion p) => p == Bastion.Janira ? ToBase
            : save.chapter == 3 && (p == Bastion.Venus ? save.station.fractured : p == Bastion.Eris ? ToUsurper : save.station.robotsAlong && !save.station.hawthorneBeaten);
        /// <summary>Somebody holds it whom they are at war with.</summary>
        bool Hostile(Bastion p) => p != null && p != Bastion.Venus && Stands(p);
        Heavens.Body World(Bastion p) => p == Bastion.Janira ? Janira : InSol(p.world);
        /// <summary>The one that is next, or null.</summary>
        Bastion Next_ => ToNox ? Bastion.Venus : ToUsurper ? Bastion.Eris : ToMercury ? Bastion.Mercury : null;
        static Color Hue(Bastion p) => p == Bastion.Venus ? Ice_ : p == Bastion.Eris ? Violet : Blood_;

        /// <summary>What there is to do in this war, or null.</summary>
        string Restoring
        {
            get
            {
                if (Lost_ is string lost) return lost;
                if (ToWar || ToFracture) return "Something is coming";
                if (ToRobots) return Moon == null ? "Go back to Sol, and head to Charon" : on != null && on == Moon ? "Talk to Charon and Kizna, beside your ship" : "Head to Charon: the alignment is over, and Charon and Kizna are ready";
                if (!(Next_ is Bastion p)) return null;
                if (World(p) == null) return p == Bastion.Venus ? "Go back to Sol: Silas Brennan holds Venus" : p == Bastion.Eris ? "Go back to Sol, and lay siege to Eris" : "Go back to Sol, and lay siege to Mercury";
                bool there = on != null && on == World(p);
                return p == Bastion.Venus ? there ? "Meet Silas Brennan in the base of Nox Imperia" : "Fly to Venus, and find Silas Brennan"
                    : p == Bastion.Eris ? there ? "Storm Alexia\u2019s base, and take Eris back from her" : "Lay siege to Eris: Alexia Erisconos holds it for Hawthorne"
                    : there ? "Storm Hawthorne\u2019s base, and end this" : "Lay siege to Mercury: Thomas Hawthorne makes his last stand there";
            }
        }

        // ------------------------------------------------------------ the call

        /// <summary>Hak Chompjak calls on everybody whose empire was broken. Two of them rise at once.</summary>
        IEnumerator Rouses_all(float after)
        {
            yield return Quiet_(after);
            if (leaving || !ToWar) yield break;
            IEnumerator Tells(string small, string big, string below, float long_)
            {
                Sound(thud, 0.8f, 0.6f);
                ui.Notice(small, big, long_ - 0.4f, below);
                for (float t = 0f; t < long_; t += Time.deltaTime) yield return null;
            }
            Sound(beep, 0.6f, 0.8f);
            yield return Tells("THE CHOMPY EMPIRE", "CALLS A WAR OF RESTORATION", "Hak Chompjak V calls on every free people to bring back the empires that Terra Imperia broke", 5.4f);
            yield return Tells("VISHARA ERISCONOS", "THE ERISIAN RESISTANCE RISES", "Those who never knelt to Alexia", 4.8f);
            yield return Tells("DARIUS ANCIN", "THE HUMAN RESISTANCE RISES", "What is left of the Federation, and it fights on", 4.8f);
            if (leaving) yield break;
            save.station.warCalled = true;
            diplomacy?.Flies();
            Snapshot();
            yield return Rolls(NightmareDirector.Fracture, 1.2f, () => ToFracture);
        }

        /// <summary>Leaves for a film, and comes back to wherever they were. Without one it has simply happened.</summary>
        IEnumerator Rolls(string film, float after, Func<bool> due)
        {
            yield return Quiet_(after);
            if (leaving || !due()) yield break;
#if UNITY_EDITOR
            // Somebody who only looks at the end of the Nostra sees its films as well, and is back in the menu then
            if (!real && film is NightmareDirector.Betrayal or NightmareDirector.Landfall && Filmed(film))
            {
                UnityEditor.SessionState.SetInt(NightmareDirector.Preview, (int)save.look.species);
                UnityEditor.SessionState.SetString(NightmareDirector.PreviewFrom, "");
                UnityEditor.SessionState.SetString(NightmareDirector.PreviewFilm, film);
                yield return To(NightmareDirector.Here);
                yield break;
            }
#endif
            if (!real || !Filmed(film))
            {
                if (film == NightmareDirector.Fracture) save.station.fractured = save.station.noxImperia = true;
                else if (film == NightmareDirector.Sister) save.station.erisFree = true;
                else if (film == NightmareDirector.Betrayal) save.station.betrayed = true;
                else if (film == NightmareDirector.Landfall) save.station.landfall = true;
                else if (film == NightmareDirector.Slept) save.station.timeSkip = true;
                else save.station.hawthorneBeaten = true;
                Resumes_();
                yield break;
            }
            Snapshot();
            leaving = true;
            party?.Hush(true);
            ui.Prompt(null);
            AudioDirector.Instance?.FadeMusic(0f, 1.2f);
            Sound(thud, 0.9f, 0.5f);
            NightmareDirector.Showing = film;
            yield return To(NightmareDirector.Here);
        }

        /// <summary>What is still to be told or shown of the war when the scene begins. False for nothing.</summary>
        bool Wages()
        {
            var s = save.station;
            bool Told(string what) => save.growth.told.Contains(what);
            if (Loses_()) return true;
            if (ToWar) StartCoroutine(Rouses_all(5f));
            else if (ToFracture) StartCoroutine(Rolls(NightmareDirector.Fracture, 3f, () => ToFracture));
            else if (ToNox && !Told("nox.rises")) StartCoroutine(Breaks_away());
            else if (s.alexiaBeaten && !s.erisFree) StartCoroutine(Rolls(NightmareDirector.Sister, 2f, () => s.alexiaBeaten && !s.erisFree));
            else if (s.erisFree && !Told("eris.free")) StartCoroutine(Restores());
            else if (s.hawthorneDown && !s.hawthorneBeaten) StartCoroutine(Rolls(NightmareDirector.End, 2f, () => s.hawthorneDown && !s.hawthorneBeaten));
            else if (ToPeace) StartCoroutine(Frees());
            else if (s.AtWar) StartCoroutine(Reminds(4.5f));
            else return false;
            return true;
        }

        IEnumerator Breaks_away()
        {
            yield return Quiet_(2.4f);
            if (leaving) yield break;
            diplomacy?.Flies();
            Told_("nox.rises", 100f);
            Sound(thud, 0.9f, 0.5f);
            ui.Notice("TERRA IMPERIA IS BREAKING", "NOX IMPERIA RISES", 5.6f, "Silas Brennan has left Hawthorne, and Venus is his. Nobody knows yet whose side he is on");
            Snapshot();
            yield return Reminds(6.4f);
        }

        /// <summary>What to do next, on the screen.</summary>
        void Orders_()
        {
            Sound(ping, 0.4f, 0.8f);
            if (ToRobots) ui.Notice("MAIN QUEST", "GO TO CHARON", 6f, "The alignment is over: Charon and Kizna are ready to join you. The moon of Pluto is marked in gold");
            else if (ToNox) ui.Notice("MAIN QUEST", "FIND SILAS BRENNAN ON VENUS", 6f, "His base is marked in blue. Come with your hands where he can see them");
            else if (ToUsurper) ui.Notice("MAIN QUEST", "LAY SIEGE TO ERIS", 6f, "Break Terra Imperia\u2019s base there, and face Alexia at its heart. Nox Imperia flies with you");
            else if (ToMercury) ui.Notice("MAIN QUEST", "LAY SIEGE TO MERCURY", 6f, "Hawthorne makes his last stand in his base there. This time it is him");
        }

        // ------------------------------------------------------------ Charon and Kizna

        /// <summary>The reactor can run without them.</summary>
        IEnumerator Recruits_()
        {
            Attends(true);
            speaks = Who_("charon");
            Faces(speaks);
            bool again = save.growth.told.Contains("robots.asked");
            if (!again) for (int i = 0; i < War.Robots.Length; i++) yield return Utters(War.Robots[i], new[] { 0, 1, 2, 1, 0 }[i]);
            if (!attends) yield break;
            save.growth.told.Add("robots.asked");
            folk.Hush();
            folk.Skip(false);
            answer = null;
            speaks = Who_("charon");
            angleOf = 0; saidFor = 0f;
            folk.Ask("Charon and Kizna", Gold, "The robots of Charon", "Point us at Mercury and Eris.", ("Welcome aboard, both of you.", () => answer = true), ("Not yet.", () => answer = false));
            while (answer == null && attends) yield return null;
            folk.StopTalking();
            skipped_ = false;
            folk.Skip(true);
            // The press that chose is over
            yield return null;
            bool come = answer == true;
            yield return Utters(come ? War.Aboard : War.Later_, 1);
            Figure c = Who_("charon"), k = Who_("kizna");
            Attends(false);
            if (!come || c == null || k == null) yield break;
            foreach (var f in new[] { c, k })
            {
                var at = f.actor.ground;
                float yaw = f.yaw;
                Dismisses(f);
                party.Join(f.id, at, yaw);
            }
            save.station.robotsAlong = true;
            Told_("robots", 400f);
            Sound(ping, 0.5f, 0.6f);
            ui.Notice("CHARON AND KIZNA", "JOIN YOUR CREW", 5f, "He lifts things. She keeps people alive. The rock comes along as well");
            Snapshot();
            StartCoroutine(Reminds(6f));
        }

        // ------------------------------------------------------------ their bases, from outside

        /// <summary>The base that is nearest of those that stand in this system, and how far it is.</summary>
        (Bastion post, float far) Nearest_()
        {
            Bastion best = null;
            float least = 1e9f;
            foreach (var p in Bastion.All)
            {
                if (!Stands(p) || !(World(p) is Heavens.Body b)) continue;
                float far = (float)math.length(PostAt(p, b) - here);
                if (far < least) { least = far; best = p; }
            }
            return (best, least);
        }
        static double3 PostAt(Bastion p, Heavens.Body b) => b.at + (double3)(float3)p.way * (double)(b.radius + p.ground);

        /// <summary>Low over one of them she can come down in front of its gate.</summary>
        Bastion OverPost(Heavens.Body near) => near != null && post != null && post != Bastion.Janira && World(post) == near && math.length(PostAt(post, near) - here) < 1100.0 ? post : null;

        /// <summary>
        /// Whoever comes down on a world with one of those bases finds a rover of Nox Imperia beside their ship, and drives there. It is the
        /// player's own to steer: over open ground, all the way to the gate.
        /// </summary>
        void Lends(Heavens.Body b)
        {
            const string Lent = "lent.nox";
            if (haunt?.town == null || on != b || !(Bastion.On(b.world.id) is Bastion p) || p == Bastion.Janira || !Stands(p)) return;
            if (p == Bastion.Mercury && !save.station.erisFree) return;
            var had = haunt.town.Rovers.Find(r => r.Record.id == Lent);
            if (haunt.town.NearestRover(feet, 45f) != null) return;
            if (had != null) haunt.town.Remove(had);
            // Near where they step out, on ground that is not too steep, clear of the ship and of the houses
            var to = Flat(transform.rotation * (Vector3)(float3)(PostAt(p, b) - here));
            float far = to.magnitude, way = Direction(to);
            Vector3 best = feet; float least = 1e9f;
            for (int i = 0; i < 24; i++)
            {
                float a = way + (i % 2 == 0 ? 1f : -1f) * (i / 2) * 15f, off = 9f + i % 3 * 2.5f;
                var at = Onto(feet + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, off)).at;
                if (Flat(at - ship.transform.position).magnitude < 13f) continue;
                float rough = Mathf.Abs(at.y - feet.y) + (Clear(at, false) - at).magnitude * 3f + i * 0.05f;
                foreach (var d in new[] { new Vector3(2.4f, 0f, 0f), new Vector3(-2.4f, 0f, 0f), new Vector3(0f, 0f, 2.4f), new Vector3(0f, 0f, -2.4f) }) rough += Mathf.Abs(Onto(at + d).at.y - at.y) * 1.5f;
                if (rough < least) { least = rough; best = at; }
            }
            var rover = haunt.town.Park(best, way);
            rover.Record.id = Lent;
            if (p == Next_ && far > 60f) folk.Gain($"Silas Brennan has sent you a rover. {p.mark} is {Metres(far)} away: follow the marker", true);
        }

        /// <summary>What there is to do in front of one of those in Sol.</summary>
        bool Posts_(ref string offer, ref Action does)
        {
            if (post == null || post == Bastion.Janira || fort == null || on != World(post) || Flat(fort.TransformPoint(GateAt) - feet).magnitude > 5.5f) return false;
            var p = post;
            if (p == Bastion.Mercury && !save.station.erisFree)
            {
                offer = "Storm Hawthorne\u2019s base";
                does = () => { Sound(thud, 0.6f, 0.6f); ui.Notice("THOMAS HAWTHORNE", "WILL NOT FACE YOU WHILE ALEXIA HOLDS ERIS", 4.4f, "Break the siege of Eris first"); };
                return true;
            }
            offer = p == Bastion.Venus ? "Enter the base of Nox Imperia" : p == Bastion.Eris ? "Storm Alexia\u2019s base" : "Storm Hawthorne\u2019s base";
            does = () => StartCoroutine(Raids_in(p));
            return true;
        }

        /// <summary>In flight: where the war goes on.</summary>
        void WarMark(Action<double3, float, string, Color> mark)
        {
            if (ToRobots && Moon is Heavens.Body c) mark(c.at, c.radius, "Charon  \u00b7  Main quest", Gold);
            foreach (var p in Bastion.All)
            {
                if (p == Bastion.Janira || !Stands(p) || !(World(p) is Heavens.Body b)) continue;
                bool next = p == Next_, near = math.length(PostAt(p, b) - here) < 4000.0;
                if (!next && !near) continue;
                bool seen = Vector3.Dot((Vector3)(float3)math.normalize(here - b.at), p.way) > b.radius / (float)math.length(here - b.at) * 0.96f;
                if (seen) mark(PostAt(p, b), 0f, p.mark, next ? Gold : Hue(p));
                else mark(b.at, b.radius, p == Bastion.Venus ? "Venus  \u00b7  Nox Imperia" : p == Bastion.Eris ? "Eris  \u00b7  The siege" : "Mercury  \u00b7  The siege", Gold);
            }
        }

        /// <summary>On foot.</summary>
        void PostMark(Vector3 from)
        {
            if (post == null || post == Bastion.Janira || on == null || on != World(post)) return;
            var at = fort != null ? fort.TransformPoint(GateAt + new Vector3(0f, 4f, 0f)) : transform.rotation * (Vector3)(float3)(PostAt(post, on) - here);
            float far = (at - from).magnitude;
            if (far > 9f) ui.Mark(view, at + new Vector3(0f, far > 150f ? 26f : 3.5f, 0f), post.mark.ToUpperInvariant(), Metres(far), post == Next_ ? Gold : Hue(post));
        }

        /// <summary>What plays while there is a war, or null for what always does.</summary>
        string Anthem()
        {
            if (leaving) return null;
            bool camped = cave != null && cave.camp;
            if (camped && pont != null && pont.fights && pont.who == Imperarch) return "War/Terra_Imperium";
            if (camped && pont != null && pont.fights && pont.who == Usurper) return "Nightmare/ChildOfEris";
            if (ToBase && (camped || doing == Doing.Ashore && on != null && on == Janira)) return "Siege/Siege_of_Janira_Prime";
            if (!save.station.AtWar || !save.station.fractured || heavens.system.id != "sol") return null;
            bool front = doing == Doing.Ashore && on != null && Bastion.On(on.world.id) is Bastion p && Stands(p);
            return camped || front || doing == Doing.Flies && inside == null ? "War/Siege_of_Mercury" : null;
        }

        // ------------------------------------------------------------ what it was for

        IEnumerator Restores()
        {
            yield return Quiet_(2.2f);
            if (leaving) yield break;
            diplomacy?.Flies();
            Told_("eris.free", 1300f);
            Sound(thud, 0.8f, 0.5f);
            ui.Notice("ALEXIA ERISCONOS", "IS TAKEN TO A CELL", 4.6f, "No throne, and no pardon");
            for (float t = 0f; t < 5f; t += Time.deltaTime) yield return null;
            Sound(ping, 0.5f, 0.7f);
            ui.Notice("THE SIEGE OF ERIS IS WON", "VISHARA RETAKES ERIS", 5.4f, "She is Matriarch again, and the Erisian Resistance is the Erisian Empire once more");
            Snapshot();
            yield return Reminds(6.6f);
        }

        IEnumerator Frees()
        {
            yield return Quiet_(2.2f);
            if (leaving || !ToPeace) yield break;
            save.station.solFree = true;
            diplomacy?.Flies();
            Snapshot();
            IEnumerator Tells(string small, string big, string below, float long_)
            {
                Sound(thud, 0.8f, 0.5f);
                ui.Notice(small, big, long_ - 0.4f, below);
                for (float t = 0f; t < long_; t += Time.deltaTime) yield return null;
            }
            yield return Tells("THOMAS HAWTHORNE", "IS DEAD", "Hak Chompjak executed him on Mercury, and Terra Imperia is breaking apart without him", 5.4f);
            yield return Tells("THE WAR OF RESTORATION", "THE FEDERATION IS RESTORED", "Darius Ancin returns to Earth. What Terra Imperia held in Sol is the Federation\u2019s again, and Venus is Nox Imperia\u2019s", 5.8f);
            Sound(ping, 0.6f, 0.6f);
            Told_("war", 2000f);
            ui.Notice("MAIN QUEST COMPLETE", "SOL IS FREE", 6f, "\u201c" + War.Won + "\u201d  Hak Chompjak V");
            Snapshot();
            yield return Sets_out(7.4f);
        }

        // ------------------------------------------------------------ for whoever only wants to see it

        /// <summary>Tools > Nostravector > The siege of Sol: "call", "venus", "silas", "charon", "eris", "alexia", "mercury", "hawthorne" or "peace".</summary>
        void Rehearses_war(string part)
        {
            var story = save.station;
            story.khazglar = story.imperarch = story.charon = story.charonMet = story.jamesRisen = story.jamesBeaten = story.jamesSpared = story.charonBack = story.hakCalled = story.hakMet = story.erisFallen = story.erisTold = story.cygnusFake = story.cygnusTaken = true;
            story.hakBack = story.karrVision = story.hakPrayed = story.orionStepped = story.siegeOn = story.siegeWave = story.thomasAsked = story.siegeDecided = story.siegeWon = true;
            story.climbed = Olympus.Floors;
            story.cygnusDecks = Cygnus.Decks;
            foreach (string id in new[] { "khazglar", "croxian", "malia" }) if (!story.company.Contains(id)) story.company.Add(id);
            foreach (string id in new[] { Fate.Croxian, Fate.Malia }) Fate.Choose(story, id, true);
            if (!save.party.Exists(c => c.id == "orion-thomas")) save.party.Add(new Comrade { id = "orion-thomas" });
            if (save.belongings.InHand == null) { save.belongings.Add("weapon.sword.obsidian", 1); save.belongings.HoldNext(1); }
            int step = Array.IndexOf(new[] { "call", "venus", "silas", "charon", "eris", "alexia", "mercury", "hawthorne", "peace" }, part);
            story.warCalled = story.fractured = story.noxImperia = step >= 1;
            if (step >= 1) save.growth.told.Add("nox.rises");
            story.noxAllied = step >= 3;
            story.robotsAlong = step >= 4;
            if (step >= 4) foreach (string id in new[] { "charon", "kizna" }) if (!story.company.Contains(id)) story.company.Add(id);
            story.alexiaBeaten = story.erisFree = step >= 6;
            if (step >= 6) save.growth.told.Add("eris.free");
            story.hawthorneDown = story.hawthorneBeaten = step >= 8;
            space.system = "sol"; space.docked = false;
            var p = step is 1 or 2 ? Bastion.Venus : step is 4 or 5 ? Bastion.Eris : Bastion.Mercury;
            var to = step == 3 ? Erisconos.Landing : p.At(Bastion.Pad);
            space.ground = new Grounded { world = step == 3 ? "charon" : p.world, x = to.x, y = to.y, z = to.z, yaw = 180f };
            if (step == 0) { space.system = "janira"; var pad = Karribassa.At(Karribassa.Pad); space.ground = new Grounded { world = Karribassa.World, x = pad.x, y = pad.y, z = pad.z, yaw = 180f }; }
            Arrive(false);
            if (step is not (2 or 5 or 7)) return;
            StopAllCoroutines();
            vigour = MostVigour;
            ui.Flying(false);
            Delves(p.floor, false);
            if (step != 2) { foreach (var one in beasts.all.ToArray()) beasts.Vanish(one); feet = new Vector3(0f, 0f, 41f); }
            doing = Doing.Walks;
            black = 0f;
        }
    }
}
