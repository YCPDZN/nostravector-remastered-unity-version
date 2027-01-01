using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV: MC Irie's plan against Darius Ancin (he tells them about it in Ferry/Affairs.cs). Three things in any order: Tigris, or one of
    /// her people if she is dead, in the Underward of Archiostal; Silas Brennan in the old bunker of Terra Imperia in the Caloris Basin on
    /// Mercury (Caloris.cs); and five residents whom Ancin has never seen, made wherever the player is. What they say is new. It is text only until
    /// there are recordings: Resources/Plan/Tigris_1, Echo_1, Silas_1 and so on.
    /// </summary>
    public partial class SpaceDirector
    {
        const string Informant_ = "informant";
        static readonly Color Nox_ = new Color(0.45f, 0.74f, 1f);

        bool TigrisDead => save.station.chosenBadly.Contains(Fate.Tigris);
        string InformantName => TigrisDead ? "Echo" : "Tigris";
        bool Planning => Awake4 && save.station.Plans;
        bool ToInformant => Planning && !save.station.tigrisTold;
        bool ToSilas => Planning && !save.station.silasTold;

        /// <summary>What there is to do for it, a line for each that is left.</summary>
        string Three_
        {
            get
            {
                string her = Underneath ? $"Speak to {InformantName}" : InPrecincts ? $"{InformantName} is down in the Underward: take the lift" : heavens.station.Flower ? $"{InformantName} is in the Underward of Archiostal" : $"{InformantName} is in the Underward of Archiostal, above Malana: jump to Malana Prime";
                string him = within_ ? "Speak to Silas Brennan" : Hollow == null ? "Silas Brennan is in the old bunker in the Caloris Basin, on Mercury in Sol" : on != null && on == Hollow && BunkerNear < 260f ? "Silas Brennan is in the old bunker" : "Silas Brennan is in the old bunker in the Caloris Basin, on Mercury";
                return save.station.PlanLeft(her, him, Mobile.On ? "Make new residents, in the menu" : "Make new residents with J, wherever you are");
            }
        }

        /// <summary>One of the three is done.</summary>
        IEnumerator Ticks(string what, string below, float after)
        {
            yield return Quiet_(after);
            if (leaving) yield break;
            var s = save.station;
            Sound(ping, 0.4f, 0.8f);
            if (s.PlanReady) { ui.Notice("MC IRIE\u2019S PLAN IS READY", "FACE DARIUS ANCIN", 7f, below + ".\nThe House of Commons, New London"); yield break; }
            ui.Notice($"MC IRIE\u2019S PLAN  \u00b7  {s.PlanDone} OF 3", what, 5.5f, below);
        }

        // ------------------------------------------------------------ five new faces

        /// <summary>Somebody was made, and counts.</summary>
        void Faced(Resident r)
        {
            int n = save.station.faces;
            ui.Notice($"MC IRIE\u2019S PLAN  \u00b7  {n} OF {StationProgress.NewFaces} NEW FACES", Speech.Name(r.look.callsign).ToUpperInvariant(), 5f, "Somebody Darius Ancin has never seen");
            if (n >= StationProgress.NewFaces) StartCoroutine(Ticks("FIVE NEW FACES", "Not one of them is in Ancin\u2019s files", 5.5f));
        }

        // ------------------------------------------------------------ Tigris, on the second floor

        /// <summary>Out of the light, on the square before Bulkhead 4.</summary>
        static readonly Vector3 InformantAt = Precincts.Below + new Vector3(-7.4f, SpaceStation.Terrace, -70.5f);

        static readonly string[] TigrisSays =
        {
            "You still drop your left shoulder. Two years dead, and you still drop it.",
            "Irie thinks he sent you to me. I knew you were coming before he did. Sit, stand, I don\u2019t mind. Just keep out of the light.",
            "Darius Ancin. I had a file on him once, and it was thin. A hero of the Resistance. Nobody\u2019s file is that thin unless somebody has been taking pages out of it.",
            "So I went and found the pages. Your name is on most of them.",
            "He holds the House of Commons in New London. Guards on the roofs, guards on the doors, and never the same bed twice.",
            "But once a week he sends all of them out, and sits in that chamber on his own. No guns, no aides. I think he likes to hear how quiet it is. That\u2019s your way in.",
            "He knows every face that ever stood next to you. So bring him some he doesn\u2019t. My people will leave a door open, and look the other way.",
            "You let me live on the Cygnus. I said it was a mistake. \u2026Let\u2019s make it a good one.",
            "I\u2019ve been three steps behind you since Antarctica. This time I\u2019ll walk where you can see me. I\u2019m coming with you."
        }, TigrisChats =
        {
            "Everyone thinks I died on that ship. It\u2019s the best thing that ever happened to my business.",
            "I had a page on everybody you travel with. I burned most of them. Don\u2019t ask me whose I kept.",
            "In the war I couldn\u2019t be seen beside you. I\u2019d forgotten what it is like, to be seen beside anybody."
        }, EchoSays =
        {
            "Don\u2019t say her name. Not down here. I know who you are, and I know what you did to her.",
            "I was one of her ears. She had hundreds. She called me Echo, because I only ever repeat what I hear.",
            "I ought to walk away from you. But she kept a file on Darius Ancin, and she wanted him more than she ever wanted you.",
            "He holds the House of Commons in New London. Guards on the roofs, guards on the doors, and never the same bed twice.",
            "But once a week he sends all of them out, and sits in that chamber on his own. No guns, no aides. That\u2019s your way in.",
            "He knows every face that ever stood next to you. Bring him some he doesn\u2019t. We\u2019ll leave a door open, and look the other way.",
            "This isn\u2019t for you. It\u2019s the last thing she was working on, and I want to see it finished."
        }, EchoAgain =
        {
            "Once a week, on his own, in the House of Commons. I\u2019ll know the hour. You bring the faces.",
            "We\u2019re still listening. She taught us that much."
        };

        int asked_;
        IEnumerable<(string, string)> OfInformant()
        {
            bool dead = TigrisDead;
            string at = dead ? "Plan/Echo_" : "Plan/Tigris_";
            var first = dead ? EchoSays : TigrisSays;
            if (!save.station.tigrisTold) for (int i = 0; i < first.Length; i++) yield return (first[i], at + (i + 1));
            else { int n = asked_++ % EchoAgain.Length; yield return (EchoAgain[n], at + (first.Length + n + 1)); }
        }

        /// <summary>What MC Irie talks about on the road.</summary>
        static readonly string[] IrieChats =
        {
            "Mi bring di sound system inna mi head. No light bill, no neighbour a complain.",
            "Yuh know seh space nuh have no echo? A di worst venue mi ever play.",
            "Every hero need a entrance. Next door we kick down, gimme two second fi announce yuh.",
            "Mi mother seh fi find a real job. Mi tell har: mama, mi a hype man fi di end a di world.",
            "Wah yuh do pon dis road, mi a write it. One day dem a go sing it inna The Salt Lantern."
        };

        /// <summary>The recording of what Tigris, Silas Brennan or MC Irie says on the way, or null if it is not theirs.</summary>
        static string OfPlan(string text) => Array.IndexOf(TigrisChats, text) is int t and >= 0 ? "Plan/Tigris_" + (TigrisSays.Length + t + 1)
            : Array.IndexOf(IrieChats, text) is int m and >= 0 ? "Companions/Irie_Chat_" + (m + 1)
            : Array.IndexOf(SilasChats, text) is int s and >= 0 ? "Plan/Silas_" + (SilasSays.Length + s + 1) : null;

        /// <summary>One of the two who could not stay with them in Chapter III, and does now: from where they stand.</summary>
        void Comes_(string id, Vector3 at, float yaw, string below)
        {
            if (party != null) party.Join(id, at, yaw);
            else if (!save.station.company.Contains(id)) save.station.company.Add(id);
            Sound(ping, 0.5f, 0.6f);
            ui.Notice(CompanionFile.Get(id).name.ToUpperInvariant(), "JOINS YOUR CREW", 5f, below);
            Snapshot();
        }

        /// <summary>She is down there from the moment MC Irie has told them, until she comes along. Echo stays.</summary>
        void Informs()
        {
            if (!(TigrisDead ? Planning : ToInformant) || hosts.Exists(h => h.id == Informant_)) return;
            var look = TigrisDead ? Echo_() : Person_("Tigris", 0, "Tigris");
            var a = PrologueActor.Cast(Informant_, look, catalog, inside);
            a.pace = 0f; a.ground = InformantAt; a.yaw = 60f;
            hosts.Add(new Host { id = Informant_, name = InformantName.ToUpperInvariant(), actor = a, at = InformantAt, turn = 60f, yaw = 60f, says = OfInformant });
        }
        WandererLook Echo_()
        {
            var look = Stranger.Made("plan.echo", Species.Erisian, true, words.Words, catalog, 0).look;
            look.callsign = "Echo"; look.plate = Items.Hex(0x1C1E28); look.edge = Items.Hex(0x8E5FB8);
            return look;
        }

        /// <summary>They have heard her out.</summary>
        void Informed()
        {
            if (!ToInformant) return;
            save.station.tigrisTold = true;
            bool dead = TigrisDead;
            if (!dead && hosts.Find(h => h.id == Informant_) is Host her)
            {
                Destroy(her.actor.gameObject);
                hosts.Remove(her);
                Comes_(Fate.Tigris, her.at, her.yaw, "She was three steps behind you all the way. Now she walks beside you");
            }
            StartCoroutine(Ticks($"{InformantName.ToUpperInvariant()} IS IN", "Once a week Darius Ancin is on his own in the House of Commons", dead ? 0.8f : 5.6f));
        }

        void InformantMark(int level)
        {
            if (!ToInformant) return;
            if (level == 1)
            {
                var lift = Precincts.Find("down").at;
                float to = Flat(lift - feet).magnitude;
                if (to > 5f) ui.Mark(view, lift + new Vector3(0f, 4.2f, 0f), InformantName.ToUpperInvariant(), $"In the Underward, by the lift  \u00b7  {Metres(to)}", Gold);
                return;
            }
            float far = Flat(InformantAt - feet).magnitude;
            if (far > 5f) ui.Mark(view, InformantAt + new Vector3(0f, 2.5f, 0f), InformantName.ToUpperInvariant(), Metres(far), Gold);
        }

        // ------------------------------------------------------------ the bunker

        Transform bunker, shell, room_;
        Streak signal;
        /// <summary>Behind the door of it.</summary>
        bool within_;

        /// <summary>Mercury, while they are in Sol.</summary>
        Heavens.Body Hollow => InSol(Caloris.World);
        double3 BunkerAt(Heavens.Body b) => b.at + (double3)(float3)Caloris.Way * (double)(b.radius + Caloris.Level);
        float BunkerNear => bunker != null && walker != null ? (bunker.position - feet).magnitude : 99999f;
        bool OverBunker(Heavens.Body near) => near != null && near == Hollow && (save.station.solFree || Planning) && math.length(BunkerAt(near) - here) < 850.0;

        /// <summary>Every frame, once it is known where the middle of the scene is.</summary>
        void Bunkers()
        {
            var b = inside == null ? Hollow : null;
            float far = b == null ? 1e9f : (float)math.length(BunkerAt(b) - here);
            if (bunker != null && far > 5600f) { Destroy(bunker.gameObject); bunker = shell = room_ = null; signal = null; within_ = false; }
            if (far > 5000f) return;
            if (bunker == null) Digs();
            bunker.localPosition = (Vector3)(float3)(BunkerAt(b) - here);
            bool walks = doing == Doing.Ashore && walker != null;
            if (!walks) within_ = false;
            // A save from in there comes back in there
            else if (!within_ && !attends && Caloris.Holds(bunker.InverseTransformPoint(feet)) && Mathf.Abs(bunker.InverseTransformPoint(feet).y) < 3f) within_ = true;
            if (room_.gameObject.activeSelf != within_) { room_.gameObject.SetActive(within_); shell.gameObject.SetActive(!within_); }
            if (ToSilas && !within_) signal.Between(bunker.TransformPoint(new Vector3(0f, 0f, -7f)), bunker.TransformPoint(new Vector3(0f, 420f, -7f)), Mathf.Max(1.6f, far * 0.012f), 0.55f + 0.12f * Mathf.Sin(Time.time * 1.6f));
            else signal.Hide();
        }

        void Digs()
        {
            bunker = new GameObject(Caloris.Name).transform;
            bunker.SetParent(transform, false);
            bunker.localRotation = Facing(Caloris.Way, 0f);
            shell = new GameObject("Front").transform;
            shell.SetParent(bunker, false);
            var pen = new Pen().Seed(12);
            Caloris.Front(pen, 0f, 14f);
            Caloris.Floods(pen);
            Shown.Under(shell, pen, "Front");
            Glows(shell, new Vector3(0f, 2.4f, 2.6f), new Color(1f, 0.16f, 0.10f), 13f, 16f);
            foreach (int s in new[] { -1, 1 }) Glows(shell, new Vector3(s * 6.4f, 3.6f, 5.6f), new Color(0.72f, 0.84f, 1f), 20f, 46f);
            room_ = new GameObject("Room").transform;
            room_.SetParent(bunker, false);
            room_.localPosition = new Vector3(0f, 0.03f, Caloris.Back);
            pen = new Pen().Seed(5);
            Caloris.Room(pen, NightmareSets.DrawImperial);
            Caloris.Door(pen);
            Caloris.Table(pen);
            Shown.Under(room_, pen, "Room");
            Glows(room_, new Vector3(0.4f, 4.3f, -1.2f), new Color(1f, 0.80f, 0.64f), 15f, 42f);
            Glows(room_, new Vector3(-0.8f, 4.2f, -5.6f), new Color(1f, 0.72f, 0.56f), 14f, 38f);
            Glows(room_, new Vector3(3.6f, 1.7f, -1.9f), new Color(0.30f, 0.64f, 1f), 8f, 11f);
            room_.gameObject.SetActive(false);
            signal = Streak.Begin(bunker, Nox_, Streak.Kind.Stripe, "Beacon");
        }
        static void Glows(Transform root, Vector3 at, Color c, float far, float strong)
        {
            var l = new GameObject("Lamp").AddComponent<Light>();
            l.transform.SetParent(root, false);
            l.transform.localPosition = at;
            l.type = LightType.Point; l.color = c; l.range = far; l.intensity = strong; l.shadows = LightShadows.None;
        }

        /// <summary>No daylight gets in there. After whatever the sky has to say about it.</summary>
        void Lamplight()
        {
            if (!within_) return;
            key.intensity = 0f; fill.intensity = 0f;
            torch.enabled = false;
            Shader.SetGlobalVector(TorchColour, Vector4.zero);
            RenderSettings.ambientSkyColor = new Color(0.34f, 0.32f, 0.34f); RenderSettings.ambientEquatorColor = new Color(0.28f, 0.26f, 0.27f); RenderSettings.ambientGroundColor = new Color(0.18f, 0.16f, 0.16f);
        }

        /// <summary>Round it, or for whoever is in there, within its walls.</summary>
        Vector3 AroundBunker(Vector3 p, float wide)
        {
            if (bunker == null) return p;
            var local = bunker.InverseTransformPoint(p);
            if (local.x * local.x + local.z * local.z > 40f * 40f) return p;
            var q = local;
            if (!Caloris.Around(ref q, wide)) return p;
            if (within_) q = Caloris.Confined(local, wide);
            var to = bunker.TransformPoint(q);
            p.x = to.x; p.z = to.z;
            return p;
        }

        void BunkerMark(Vector3 from)
        {
            if (on == null || on != Hollow || within_ || !ToSilas) return;
            var at = transform.rotation * (Vector3)(float3)(BunkerAt(on) - here);
            float far = (at - from).magnitude;
            if (far > 9f) ui.Mark(view, at + transform.rotation * Caloris.Way * (far > 90f ? 14f : 5.4f), "SILAS BRENNAN", $"The old bunker  \u00b7  {Metres(far)}", Nox_);
        }

        /// <summary>In flight: the bunker once it is on this side of Mercury, and Mercury until then; and Archiostal.</summary>
        void PlanMark(Action<double3, float, string, Color> mark)
        {
            HouseMark(mark);
            HoldMark(mark);
            PalaceMark(mark);
            ManorMark(mark);
            if (ToInformant && heavens.station.Flower) mark(heavens.stationAt, 330f, $"Archiostal  \u00b7  {InformantName}", Gold);
            if (!ToSilas || !(Hollow is Heavens.Body b)) return;
            Leads(mark, b, Caloris.Way, BunkerAt(b), "The old bunker  \u00b7  Silas Brennan", Nox_);
        }

        void Bunker_(ref string offer, ref Action does)
        {
            if (bunker == null || on != Hollow || Driving || airborne || Mathf.Abs(height) > 1f) return;
            var local = bunker.InverseTransformPoint(feet);
            if (!within_)
            {
                if (Mathf.Abs(local.x) > 2.6f || local.z < 0f || local.z > 4.2f) return;
                offer = "Go into the old bunker"; does = () => StartCoroutine(Steps_(true));
                return;
            }
            // Nothing that is outside can be done from in here
            offer = null; does = null;
            if (Who_("silas") is Figure s && Flat(s.actor.ground - feet).magnitude < 3.6f) { offer = "Talk to Silas Brennan"; does = () => StartCoroutine(Brennan()); }
            else if ((local - Caloris.Entrance).magnitude < 2.4f) { offer = "Go outside"; does = () => StartCoroutine(Steps_(false)); }
        }

        /// <summary>Through the door, with whoever is beside them.</summary>
        IEnumerator Steps_(bool into)
        {
            Attends(true);
            Sound(thud, 0.5f, 0.7f);
            yield return Shades(1f, 0.35f);
            if (bunker == null) { shade_ = null; Attends(false); yield break; }
            within_ = into;
            Bunkers();
            var stand = bunker.TransformPoint(into ? Caloris.Entrance : Caloris.Outside);
            feet = Onto(stand).at;
            facing = orbit = Direction(Flat(into ? -bunker.forward : bunker.forward));
            if (party != null)
            {
                int n = 0;
                foreach (var c in party.All)
                {
                    if (!c.Shown || c == party.Staying || (c.who.at - feet).magnitude > 60f) continue;
                    float x = (n % 2 == 0 ? -1f : 1f) * (1.3f + n / 2 * 0.9f);
                    n++;
                    c.who.Put(Onto(bunker.TransformPoint((into ? Caloris.Entrance : Caloris.Outside) + new Vector3(x, 0f, into ? 0.1f : -0.4f))).at, facing);
                }
            }
            for (float t = 0f; t < 0.25f; t += Time.deltaTime) yield return null;
            Attends(false);
            tilt = 5f;
            if (into && Once("caloris")) ui.Notice("THE CALORIS BASIN, MERCURY", "THE OLD BUNKER", 5f, "Thomas Hawthorne came to the end of his road in here");
            yield return Shades(0f, 0.5f);
            shade_ = null;
        }

        // ------------------------------------------------------------ Silas Brennan

        static Erisconos.Line Night__(int n, string text) => new Erisconos.Line { who = "silas", text = text, recording = "Plan/Silas_" + n };
        static readonly Erisconos.Line[] SilasSays =
        {
            Night__(1, "Shut the door. There\u2019s nobody left out there to hear us, but I sleep better."),
            Night__(2, "Two years. They told me you were dead. I\u2019ve signed enough of those letters to know what they\u2019re worth."),
            Night__(3, "You know this place. Thomas Hawthorne ran until there was no Mercury left to run on. Then Hak came through that door."),
            Night__(4, "I come here when I need to remember how it ends for men like him. I wish Darius Ancin would visit."),
            Night__(5, "Half his garrison in New London is our old one. New flag, same drills, same codes. He painted over the doors and never changed the locks. I know. I wrote the locks."),
            Night__(6, "When you go in, they\u2019ll hear a recall order. My voice, my code. A quarter of an hour, perhaps, before somebody thinks to check it."),
            Night__(7, "Nox Imperia will be behind the Moon with every ship I have left. Tell Irie he has us."),
            Night__(8, "And when you\u2019re standing in front of him, wanderer, know what you came for before you lift your hand. I\u2019ve seen what this room did to Hak."),
            Night__(9, "In the war I went back to my post when it was over. My people can hold a line without me now. Lead on. I\u2019m with you.")
        };
        static readonly string[] SilasChats =
        {
            "I left the door of the bunker open. Let the ghosts have some air.",
            "Nine years, and I never asked him why. You give me an order, and I\u2019ll ask.",
            "You sleep with your back to the door. I don\u2019t. So that is settled."
        };

        IEnumerator Brennan()
        {
            Attends(true);
            speaks = Who_("silas");
            Faces(speaks);
            for (int i = 0; i < SilasSays.Length; i++) yield return Utters(SilasSays[i], new[] { 2, 1, 0, 1, 0, 1, 2, 0, 1 }[i]);
            if (!attends) yield break;
            var him = Who_("silas");
            Attends(false);
            save.station.silasTold = true;
            Vector3 at = him != null ? him.actor.ground : feet;
            float yaw = him?.yaw ?? facing;
            if (him != null) Dismisses(him);
            Comes_("silas", at, yaw, "The founder of Nox Imperia. He does not go back to his post this time");
            StartCoroutine(Ticks("NOX IMPERIA IS IN", "Silas Brennan will call the garrison of New London away", 5.6f));
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>Tools > Nostravector > MC Irie's plan: "tigris", "echo" or "silas"; and "malia" or "photo" for what happens aboard before it.</summary>
        void Rehearses_plan(string part)
        {
            var story = save.station;
            story.khazglar = story.imperarch = story.charon = story.charonMet = story.jamesRisen = story.jamesBeaten = story.jamesSpared = story.charonBack = story.hakCalled = story.hakMet = story.nyrexia = story.erisFallen = story.erisTold = story.cygnusFake = story.cygnusTaken = true;
            story.hakBack = story.karrVision = story.hakPrayed = story.orionStepped = story.siegeOn = story.siegeWave = story.thomasAsked = story.siegeDecided = story.siegeWon = true;
            story.warCalled = story.fractured = story.noxImperia = story.noxAllied = story.robotsAlong = story.alexiaBeaten = story.erisFree = story.hawthorneDown = story.hawthorneBeaten = story.solFree = true;
            story.nostraLost = story.betrayed = story.landfall = story.timeSkip = story.woken = story.archMet = story.archShown = story.jewelGiven = story.josiahMet = story.josiahLight = true;
            story.irieCalled = story.irieMet = story.danielDone = true;
            story.climbed = Olympus.Floors; story.cygnusDecks = Cygnus.Decks; story.nameless = 99;
            story.tigrisTold = story.silasTold = false; story.faces = 0;
            save.chapter = 4;
            while (save.growth.Level < 34) save.growth.experience += 500;
            bool aboard = part is "malia" or "photo" or "ship" or "zark" or "zarkorion" or "lesson";
            if (part == "ancin") { Rehearses_house(); return; }
            if (part == "spire") { StartCoroutine(Rehearses_spire()); return; }
            story.irieBack = part is not ("malia" or "photo"); story.maliaKnows = part is not ("malia" or "photo"); story.orionGone = part == "photo";
            story.chosenBadly.Remove(Fate.Croxian); story.chosenBadly.Remove(Fate.Tigris); story.chosenBadly.Remove(Fate.Malia);
            if (part == "photo") story.chosenBadly.Add(Fate.Croxian);
            if (part == "echo") story.chosenBadly.Add(Fate.Tigris);
            foreach (string id in new[] { "malia", "croxian", "khazglar" }) if (!story.company.Contains(id)) story.company.Add(id);
            if (part == "photo") story.company.Remove("croxian");
            story.company.Remove("tigris"); story.company.Remove("silas");
            foreach (string id in new[] { "nico", "malia" }) if (!save.party.Exists(c => c.id == id)) save.party.Add(new Comrade { id = id });
            foreach (string what in new[] { "war", "eris.free", "nox.rises" }) if (!save.growth.told.Contains(what)) save.growth.told.Add(what);
            hangar.Grants(Decks.Jewel); hangar.Fly(hangar.Count - 1);
            space.ground = new Grounded();
            space.docked = false;
            if (part == "silas")
            {
                space.system = "sol";
                var to = Caloris.At(Caloris.Pad);
                space.ground = new Grounded { world = Caloris.World, x = to.x, y = to.y, z = to.z, yaw = 180f };
            }
            else if (part is "hak" or "council" or "councilorion")
            {
                space.system = Alphinos.System_;
                var city_ = Metropolis.On(Alphinos.World);
                var to = city_.At(city_.Pad);
                space.ground = new Grounded { world = Alphinos.World, x = to.x, y = to.y, z = to.z, yaw = 180f };
            }
            else if (part == "tamez" || part.StartsWith("xo"))
            {
                space.system = Tamez.System_;
                var to = Tamez.At(Tamez.Pad);
                if (part == "tamez") space.ground = new Grounded { world = Tamez.World, x = to.x, y = to.y, z = to.z, yaw = 180f };
            }
            else if (part.StartsWith("siege")) space.system = part.StartsWith("siegecarax") ? Pinnacle.Next : Pinnacle.System_;
            else if (!aboard) { space.system = "malana"; space.docked = true; space.port = ""; }
            Arrive(space.docked);
            bool sieging = part.StartsWith("siege"), leaders = part.StartsWith("council") || sieging, far_ = part.StartsWith("xo") || leaders;
            if (far_ || part is "ship" or "zark" or "zarkorion" or "lesson" or "hak" or "tamez")
            {
                story.tigrisTold = story.silasTold = story.ancinBeaten = story.ancinFake = story.houseWar = story.holdMet = story.shellBreaker = story.holdCleared = story.ancinFreed = true;
                story.faces = StationProgress.NewFaces; story.broodDecks = 0; story.jewelRetaken = part != "ship"; story.zarkDream = far_ || part is "lesson" or "hak" or "tamez"; story.orionTaught = far_ || part is "hak" or "tamez"; story.hakPalace = story.taroCall = far_ || part == "tamez"; story.uplifted = far_ || part == "tamez" ? Uplifts.Goal : 0; story.taroMet = story.taken = far_;
                save.growth.told.Remove("taken");
                save.growth.told.Remove("zark.dream");
                // His son dead, and he after him: he stands beside the throne
                if (part == "zarkorion") { story.chosenBadly.Add(Fate.Croxian); story.company.Remove("croxian"); if (!story.chosenWell.Contains(Fate.Orion)) story.chosenWell.Add(Fate.Orion); story.orionGone = true; }
                else story.chosenWell.Remove(Fate.Orion);
                save.growth.told.Remove("hak.years");
                if (far_ || part is "lesson" or "hak" or "tamez")
                {
                    save.growth.told.Add("zark.dream");
                    if (!save.party.Exists(c => c.id == "orion")) save.party.Add(new Comrade { id = "orion" });
                }
                if (save.belongings.Count(Arms.ShellBreaker) == 0) save.belongings.Add(Arms.ShellBreaker, 1);
                Takes_rifle();
            }
            story.hakWar = story.hakWarned = false;
            if (leaders)
            {
                story.javekMet = story.xoFound = story.xoBeaten = story.javekHome = story.xoHome = story.taroBack = true;
                story.xoFloors = Outpost.Floors; story.outpost = 1;
                story.mascar.dead = false;
                save.growth.told.Remove("hakWar");
                foreach (string what in new[] { "xonexi.back", "taroBack" }) if (!save.growth.told.Contains(what)) save.growth.told.Add(what);
                if (!save.party.Exists(c => c.id == Tamez.Him)) save.party.Add(new Comrade { id = Tamez.Him });
                if (part == "councilorion") { story.orionGone = true; story.chosenBadly.Add(Fate.Croxian); story.company.Remove("croxian"); save.party.RemoveAll(c => c.id is "orion" or "croxian"); }
                if (part is "siegerisen" or "siegelord") { StartCoroutine(Rehearses_risen(part == "siegelord")); return; }
                if (part.StartsWith("siegespawn")) { Rehearses_spawn(part == "siegespawnhunt"); return; }
                if (part.StartsWith("siegecarax")) { Rehearses_tower(part.Substring(10)); return; }
                if (sieging) { Rehearses_siege(part); return; }
                story.noReturn = story.ulmiraSeen = story.croxianLaid = story.dravenBeaten = story.duelDone = story.ulmiraFallen = story.caraxReached = story.caraxSeen = story.hawthorneLaid = story.zarkDown = story.maliaTurned = false; story.towerFloor = 0; story.duelDead = "";
                return;
            }
            if (far_) { Rehearses_far(part); return; }
            if (aboard) StartCoroutine(Boards(1, part == "ship" ? "ramp" : "helm"));
        }

        /// <summary>The same menu: all three things are done, and Tigris, Silas Brennan and MC Irie come along.</summary>
        void Rehearses_house()
        {
            var story = save.station;
            story.irieBack = story.maliaKnows = story.tigrisTold = story.silasTold = true;
            story.faces = StationProgress.NewFaces; story.ancinBeaten = false;
            story.chosenBadly.Remove(Fate.Tigris);
            foreach (string id in new[] { "tigris", "silas", CompanionFile.Irie }) if (!story.company.Contains(id)) story.company.Add(id);
            save.party.Clear();
            foreach (string id in new[] { "tigris", "silas", CompanionFile.Irie }) save.party.Add(new Comrade { id = id });
            if (save.belongings.InHand == null) { save.belongings.Add("weapon.sword.obsidian", 1); save.belongings.HoldNext(1); }
            hangar.Grants(Decks.Jewel); hangar.Fly(hangar.Count - 1);
            ComesIn();
        }
#endif
    }
}
