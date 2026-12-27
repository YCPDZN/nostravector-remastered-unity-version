using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Nico's husband never came home, so the wanderer and Orion ask for him in Ad-Nostra: three people have seen him, the harbour clerk has seen his
    /// cart, and he himself is in The Salt Lantern (Cantina.cs). It ends in New London (London.cs). Here is what to do next, who knows what,
    /// and the ferry, which from now on goes back and forth between Ad-Nostra and the Ross Sea. The story is the browser game's.
    /// </summary>
    public partial class Escape
    {
        const string Daniel = "DANIEL BROWN", Spy = "WOMAN", Irie = "MC IRIE", Officer = "HFOS OFFICER", Hawthorne = "THOMAS HAWTHORNE";

        /// <summary>The three who have seen Daniel Brown. Once all of them have been asked, the harbour clerk remembers his cart.</summary>
        public static readonly string[] Witnesses = { "GATE WARDEN", "SHOPKEEPER", "OLD MAN" };
        const string InTheBook = "Daniel Brown. Let me see\u2026 no. He never boarded anything. But that cart of his has been sitting outside The Salt Lantern since last night. Try the cantina.";

        /// <summary>There is somebody to ask about.</summary>
        public bool Seeking => Told.nico && !Told.daniel;
        int Heard => Array.FindAll(Witnesses, w => Told.asked.Contains(w)).Length;
        public bool Clued => Heard >= Witnesses.Length;

        /// <summary>What somebody in Ad-Nostra knows about Daniel Brown.</summary>
        public string Ask(Local who)
        {
            if (who.name == Local.Clerk && Clued)
            {
                if (!Told.clue)
                {
                    Told.clue = true;
                    Tell?.Invoke("HIS CART IS OUTSIDE THE SALT LANTERN", "TRY THE CANTINA");
                    Changed?.Invoke();
                }
                return InTheBook;
            }
            if (Array.IndexOf(Witnesses, who.name) >= 0 && !Told.asked.Contains(who.name))
            {
                Told.asked.Add(who.name);
                Tell?.Invoke($"{Heard} OF {Witnesses.Length} HAVE SEEN HIM", Clued ? "ASK AT THE HARBOUR OFFICE" : "KEEP ASKING");
                Changed?.Invoke();
            }
            return who.husband(save.look.species);
        }

        // ------------------------------------------------------------ what to do next

        /// <summary>Metres from which on a place counts as far away.</summary>
        const double Abroad = 40000.0;

        string TownGoal
        {
            get
            {
                if (Told.summoned) return FlightGoal;
                if (Told.daniel)
                {
                    if (Off(london) > Abroad) return "Return to New London";
                    return !Told.reported ? "Report to the Houses of Parliament" : "Wait at Parliament for the Council";
                }
                if (Off(harbour) > Abroad) return "Return to Ad-Nostra in South Africa";
                if (Told.clue) return "Find Daniel Brown in The Salt Lantern";
                if (Clued) return "Ask at the harbour office";
                return Told.town ? $"Ask about Daniel Brown  \u00b7  {Heard} of {Witnesses.Length}" : "Go to Ad-Nostra and find Nico\u2019s husband";
            }
        }

        (Vector3 at, string name)? TownMark
        {
            get
            {
                if (Told.summoned) return FlightMark;
                if (playing != null) return null;
                if (Told.daniel) return Off(london) > Abroad ? ((Vector3, string)?)null : (Westminster(Cities.Parliament.x, Cities.Parliament.y), "PARLIAMENT");
                if (Off(harbour) > Abroad) return null;
                if (Told.clue) return (Town(AdNostra.RoomDoor, AdNostra.RoomFront), "THE SALT LANTERN");
                if (Clued) return (Town(AdNostra.Office.x, AdNostra.Office.y), "HARBOUR OFFICE");
                // Whoever is nearest of those who have not been asked.
                (Vector3, string)? best = null;
                float least = float.PositiveInfinity;
                foreach (var who in Local.AdNostra)
                {
                    if (Array.IndexOf(Witnesses, who.name) < 0 || Told.asked.Contains(who.name)) continue;
                    var at = Town(who.at.x, who.at.y);
                    float far = (Flat(at) - Flat(player.at)).sqrMagnitude;
                    if (far < least) { least = far; best = (at, who.name); }
                }
                return best;
            }
        }

        Vector3 Town(float x, float z, float y = AdNostra.RoomFloor) => AdNostra.Scene(harbour, x, y, z);

        // ------------------------------------------------------------ every frame

        void TownTick(float dt, bool free)
        {
            if (Told.summoned) { FlightTick(dt, free); return; }
            if (!Told.nico) return;
            if (Told.arrested) { LondonTick(dt, free); return; }
            // Saved, or thrown out of the game, between the fight and the arrest.
            if (Told.daniel) { if (playing == null && free) playing = StartCoroutine(Transported()); return; }
            bool here = Standing(harbour) && Off(harbour) < 400.0;
            var q = here ? AdNostra.Local(harbour, player.at) : Vector3.zero;
            if (here && !Told.town && q.x < AdNostra.Gate + 6f && q.x > AdNostra.West && Mathf.Abs(q.z) < AdNostra.Side)
            {
                Told.town = true;
                Tell?.Invoke("AD-NOSTRA", "ASK ABOUT DANIEL BROWN");
                Changed?.Invoke();
            }
            if (Told.clue) Lantern(dt, free, here, q);
        }

        string TownOffer => Told.summoned ? FlightOffer : Told.arrested ? LondonOffer : null;
        void TownUse() { if (Told.summoned) FlightUse(); else if (TownOffer != null) playing = StartCoroutine(Reports()); }

        // ------------------------------------------------------------ people who are only here for a scene

        readonly Dictionary<string, PrologueActor> cast = new Dictionary<string, PrologueActor>();
        /// <summary>Whoever plays that part at the moment.</summary>
        PrologueActor Extra(string who) => cast.TryGetValue(who, out var body) ? body : null;

        /// <summary>Somebody new, out of sight for now.</summary>
        PrologueActor Enter(string who, WandererLook look, Color? armour = null, Color? trim = null, bool cape = false)
        {
            if (Extra(who) is PrologueActor known && known != null) return known;
            look.callsign = who;
            var body = PrologueActor.Cast(who, look, catalog, transform);
            if (armour.HasValue) body.Body.Dye(armour.Value, trim ?? armour.Value);
            if (!cape && look?.cloak == null) body.Body.WearCape(false);
            body.pace = 0f;
            body.gameObject.SetActive(false);
            return cast[who] = body;
        }

        /// <summary>Somebody as the Nostrapedia shows them, colours, cape and all. Null when the project has not been set up with them.</summary>
        PrologueActor EnterKnown(string who, string person)
        {
            if (Extra(who) is PrologueActor known && known != null) return known;
            var model = catalog.Person(person);
            if (model == null) return null;
            var body = PrologueActor.Cast(who, model, transform, b => b.EmptyHands());
            if (body.Body.Painted) body.Body.LetLimbsPart();
            body.pace = 0f;
            body.gameObject.SetActive(false);
            return cast[who] = body;
        }

        /// <summary>A soldier of the Federation.</summary>
        PrologueActor Soldier(string who)
        {
            if (Extra(who) is PrologueActor known && known != null) return known;
            // Whoever does the talking shows their eyes. One guard in three is a woman.
            bool speaks = who == Officer || who == Porter;
            return Enter(who, catalog.Soldier(who, SpeciesCatalog.Federation, !speaks, !speaks && Residents.Hash("she|" + who) < 0.34f ? Gender.Female : Gender.Male));
        }

        /// <summary>They go home. Without a name everybody does.</summary>
        void Leaves(string who = null)
        {
            foreach (string name in who != null ? new[] { who } : new List<string>(cast.Keys).ToArray())
                if (cast.TryGetValue(name, out var body)) { if (body != null) Destroy(body.gameObject); cast.Remove(name); }
        }

        /// <summary>Upright again, with nothing in their hands and nothing on their mind.</summary>
        static void Fresh(PrologueActor who)
        {
            who.Wield(null);
            who.Calm();
            who.pace = who.stray = 0f;
            who.kneel = who.hunch = who.sway = who.supine = who.collapse = who.raise = who.lunge = who.cheer = who.clutch = who.headPitch = who.headYaw = who.walk = 0f;
            who.leftArm.much = who.rightArm.much = 0f;
            who.airborne = who.swimming = who.onCall = false;
        }

        /// <summary>Both arms the same way, or mirrored: how far they are raised in front of them and to the side, and how the elbows are bent.</summary>
        static void Arms_(PrologueActor who, float raise, float side, float bend, float much = 1f)
        {
            who.leftArm = (new Vector3(-raise, 0f, -side), new Vector3(-bend, 0f, 0f), much);
            who.rightArm = (new Vector3(-raise, 0f, side), new Vector3(-bend, 0f, 0f), much);
        }

        /// <summary>One frame of walking somewhere and then standing there. True once there.</summary>
        /// <param name="face">Which way to look on arrival.</param>
        bool Walks(PrologueActor who, string name, Vector3 to, float speed, float face, bool outdoors)
        {
            float dt = Time.deltaTime;
            var gap = to - who.ground;
            gap.y = 0f;
            bool there = gap.magnitude < 0.12f;
            who.pace = Mathf.MoveTowards(who.pace, there ? 0f : Mathf.Min(speed, gap.magnitude * 4f + 0.5f), dt * 12f);
            var at = who.ground;
            if (!there) at += gap.normalized * Mathf.Min(who.pace * dt, gap.magnitude);
            at.y = to.y;
            who.ground = outdoors ? On(at) : at;
            who.yaw = Mathf.MoveTowardsAngle(who.yaw, there ? face : Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg, 460f * dt);
            Nod(who, speaking && speaker == name);
            who.Pose(dt);
            if (who.Stepped) sound(step, 0.12f);
            return there;
        }

        /// <summary>What a soldier carries, to be laid into their hands.</summary>
        Transform Rifle()
        {
            var o = new GameObject("Rifle").transform;
            o.SetParent(transform, false);
            if (catalog.Rifle(SpeciesCatalog.Federation) is GameObject real)
            {
                Instantiate(real, o, false);
                return o;
            }
            var pen = new Pen();
            pen.Paint(new Color(0.09f, 0.10f, 0.12f)).Box(0f, 0.02f, 0.10f, 0.045f, 0.085f, 0.46f).Box(0f, -0.075f, -0.02f, 0.032f, 0.12f, 0.045f).Box(0f, -0.09f, 0.16f, 0.028f, 0.15f, 0.055f).Box(0f, 0.005f, -0.24f, 0.038f, 0.10f, 0.24f);
            pen.Paint(new Color(0.22f, 0.24f, 0.27f)).Tube(new Vector3(0f, 0.03f, 0.32f), new Vector3(0f, 0.03f, 0.56f), 0.013f, 0.013f, 8).Box(0f, 0.085f, 0.08f, 0.02f, 0.03f, 0.18f);
            pen.Shine(new Color(0.40f, 0.72f, 1f)).Box(0f, 0.035f, 0.10f, 0.048f, 0.012f, 0.30f);
            Shown.Under(o, pen, "Rifle");
            return o;
        }

        // ------------------------------------------------------------ the ferry, back and forth

        /// <summary>The ferry lies at the pier with her gangway down, and the player stands at it, or aboard.</summary>
        string FerryOffer
        {
            get
            {
                if (playing != null || !Told.landed || !Told.joined || Urgent || Told.Bedside || !ship.Here || !ship.Tied || sailing) return null;
                if (!ship.Aboard(player.at) && (Flat(ship.Scene(new Vector3(-9.6f, 0f, Ship.Gate))) - Flat(player.at)).magnitude > 3.2f) return null;
                return Off(harbour) < Off(ferry) ? "Take the ferry to the Ross Sea" : "Take the ferry to Ad-Nostra";
            }
        }

        IEnumerator Crossover()
        {
            bool south = Off(harbour) < Off(ferry);
            var goal = south ? ferry : harbour;
            party.Absent = Quiet = Mine = true;
            skipped = false;
            Sheathe();
            Film(true);
            var w = player.actor;
            var o = Orion();
            Fresh(w);
            Fresh(o);
            o.gameObject.SetActive(true);
            ship.Tied = false;
            sound(horn, 0.7f);
            sailing = true;
            course = ship.at;
            bow = ship.turn;
            ship.pace = 0f;
            hum.volume = 0f;
            hum.Play();
            Vector3 mine = new Vector3(-4.9f, Ship.Deck, -9.6f), his = new Vector3(-4.7f, Ship.Deck, -11.2f);
            void Aboard()
            {
                float dt = Time.deltaTime;
                ship.pace = Mathf.MoveTowards(ship.pace, 6f, dt * 0.9f);
                ship.swell = Mathf.MoveTowards(ship.swell, 0.35f, dt * 0.05f);
                Under(dt);
                // At the rail, side by side.
                Stand(mine, -82f);
                w.headYaw = Mathf.Sin(Time.time * 0.5f) * 6f;
                o.deckway = Way;
                o.ground = ship.Rocked(his);
                o.yaw = ship.turn - 70f;
                Nod(o, false);
                o.Pose(dt);
            }
            yield return For(5.5f, t => { Aboard(); Shot = (ship.Scene(new Vector3(-21f, 8f, -27f - t * 1.2f)), ship.Scene(new Vector3(0f, 4f, 0f)), 44f); });
            yield return For(4.2f, t => { Aboard(); Shot = (ship.Rocked(new Vector3(-9.6f, Ship.Deck + 1.7f, -7.4f + t * 0.15f)), ship.Rocked(new Vector3(-4.6f, Ship.Deck + 1.3f, -10.4f)), 38f); Dark(Part(t, 3f, 4.1f)); });
            yield return Darken(1f, 0.5f);
            ui.Card(south ? "THE FERRY SAILS SOUTH" : "THE FERRY SAILS NORTH", south ? "BACK TO THE ROSS SEA" : "BACK TO AD-NOSTRA");
            hum.Stop();
            o.deckway = w.deckway = Vector3.zero;
            o.gameObject.SetActive(false);
            sailing = false;
            Carry(goal.sight.latitude, goal.sight.longitude);
            PlanetSky.Seconds = PlanetSky.SecondsFor(goal.sight.Direction, south ? 9.0 : 22.0, true);
            save.works.rested = PlanetSky.Seconds;
            Moor();
            for (float t = 0f; t < 9f && !(planet.Ready && t > 2.6f); t += Time.unscaledDeltaTime) { Shot = (ship.Scene(new Vector3(-14f, 6f, -24f)), ship.Scene(new Vector3(0f, 4f, 0f)), 44f); yield return null; }
            Moor();
            // Down the gangway and onto the planks.
            Release();
            Vector3 foot = ship.Scene(new Vector3(-10.6f, Ship.Deck - 0.6f, Ship.Gate)), behind = ship.Scene(new Vector3(-10.4f, Ship.Deck - 0.6f, Ship.Gate - 1.7f));
            float ashore = ship.turn + 180f;
            player.Put(On(foot), ashore);
            Friend?.who.Put(On(behind), ashore);
            Face?.Invoke(ashore);
            ui.Card(null);
            party.Absent = Quiet = false;
            Film(false);
            ui.Notice(south ? "ANTARCTICA" : "SOUTH AFRICA", south ? "THE ROSS SEA" : "AD-NOSTRA", 5f);
            Changed?.Invoke();
            playing = null;
            yield return Darken(0f, 1.4f);
        }
    }
}
