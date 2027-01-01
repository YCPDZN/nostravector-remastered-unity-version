using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>Who stays aboard the player's ship. They live there like a roommate does in a house, whichever ship it is.</summary>
    public static class Quarters
    {
        public const int Most = 12;
        public static bool Stays(ExpeditionSave save, Resident r) => save.works?.aboard?.Contains(r.id) == true;
        public static bool Full(ExpeditionSave save) => save.residents.Count(r => Stays(save, r)) >= Most;
        /// <summary>From Chapter III on there is a ship to stay on.</summary>
        public static bool Offered(ExpeditionSave save) => save.chapter >= 3 && save.works != null;
        public static string Ship(ExpeditionSave save)
        {
            var s = save.space;
            return s?.ships != null && s.ships.Count > 0 ? ShipDesign.Of(s.ships[Mathf.Clamp(s.flying, 0, s.ships.Count - 1)].number).name : "Nostra";
        }

        /// <summary>They go aboard. Whoever followed the player waits there now.</summary>
        public static void Take(ExpeditionSave save, Resident r)
        {
            save.works.aboard ??= new List<string>();
            if (!save.works.aboard.Contains(r.id)) save.works.aboard.Add(r.id);
            if (save.guild?.Of(r.id) is { } member) member.follows = false;
        }

        public static void Leave(ExpeditionSave save, Resident r) => save.works.aboard?.Remove(r.id);
    }

    /// <summary>What the map of the ship shows: where everybody is.</summary>
    public class DeckPlan
    {
        public class Face
        {
            public string name = "", where = "";
            public int deck;
            public Vector2 at;
            /// <summary>The number of where they are on their deck. 0 while they are on their way.</summary>
            public int number;
            /// <summary>One of the companions, and not a resident.</summary>
            public bool mate;
            public Color colour = Color.white;
        }
        public Decks plan;
        public int deck;
        public Vector2 me;
        /// <summary>In degrees, 0 for the bow.</summary>
        public float facing;
        public readonly List<Face> crew = new List<Face>();
        public IEnumerable<Face> At(int deck, int number) => crew.Where(f => f.deck == deck && f.number == number);
    }

    /// <summary>
    /// Aboard: the inside of whatever ship the player flies. One gets in over the ramp when she stands somewhere, or simply gets up from
    /// the pilot's seat out in space, where she keeps her place meanwhile. Whoever travels with the player has the run of the ship then,
    /// and so has everybody who was told to stay there. They all have somewhere to be, take the lift like anybody else, and the map in
    /// the corner says who is where. Decks.cs knows the rooms, DecksView.cs draws them.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>For the Editor: a ship to look at, by her number, or "jewel".</summary>
        public const string DecksOf = "Nostravector.DecksOf";

        enum Mooring { Space, Pad, Ground }
        Mooring moored;
        /// <summary>The ship they are in. Null everywhere else.</summary>
        Decks decks;
        DecksView rooms;
        int deck;
        readonly DeckPlan chartOfShip = new DeckPlan();
        float lineAt, tended = -99f;

        /// <summary>Somebody aboard, whom one can see or not.</summary>
        class Hand
        {
            public enum Does { Stays, ToLift, Rides, Comes }
            public string id, name;
            /// <summary>One of the companions, or somebody from the crowd.</summary>
            public CompanionFile file;
            public Resident who;
            public Companion mate;
            public Does does;
            public int deck, spot, told;
            public Decks.Place place, next;
            public int nextSpot;
            public Vector2 at;
            public float left, lost;
            public Vector2 been;
            /// <summary>They were told to come along, and stay beside the player on every deck.</summary>
            public bool along;
        }
        readonly List<Hand> hands_ = new List<Hand>();
        Hand HandOf(Resident r) => hands_.Find(h => h.who == r);

        /// <summary>Out in space aboard, from where she can jump as well.</summary>
        bool Adrift => decks != null && moored == Mooring.Space && doing == Doing.Walks;

        /// <summary>At the foot of her ramp, on the ground of a world.</summary>
        bool AtRamp(Vector3 up)
        {
            var foot = (Vector3)(float3)(shipAt - here) + shipTurn * SpaceStation.RampOf(ship.design);
            return height < 1f && !swims && !Driving && Vector3.ProjectOnPlane(foot - Quaternion.Inverse(transform.rotation) * feet, up).magnitude < 3.4f;
        }

        // ------------------------------------------------------------ in and out

        /// <summary>What light there is outside, for the cracks of the shutters. Out in space they are up.</summary>
        Color Outdoors(Heavens.Body world) => moored == Mooring.Space ? Color.clear
            : moored == Mooring.Pad ? Color.Lerp(heavens.station.light, Color.white, 0.3f) : Color.Lerp(world != null ? Galaxy.Colour(world.world.low, Color.gray) : Color.gray, Color.white, 0.45f);

        IEnumerator Boards(int to, string by)
        {
            moored = doing == Doing.Flies ? Mooring.Space : space.docked ? Mooring.Pad : Mooring.Ground;
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            Sound(thud, 0.4f, 0.7f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.45f)) { ui.Black = black; yield return null; }
            var light = Outdoors(on);
            if (moored == Mooring.Pad) { Unmeet(); Destroy(walker.gameObject); Empty(); }
            else if (moored == Mooring.Ground)
            {
                Unmeet();
                Destroy(walker.gameObject);
                walker = null; pack = null;
                on = null;
                here = heavens.stationAt;
            }
            else
            {
                // She holds her place out there
                speed = push = 0f; rate = Vector2.zero; rolling = 0f; pulsing = false;
                NoDust();
                foreach (var b in burning) b.Hide();
                ui.Flying(false);
            }
            if (ship != null) { ship.thrust = 0f; ship.gameObject.SetActive(false); }
            yield return null;
            decks = new Decks(Ship);
            to = to > decks.Count ? decks.Find("ramp")?.deck ?? decks.Count : Mathf.Max(to, 1);
            // The windows look where she looks
            transform.rotation = moored == Mooring.Space ? Quaternion.Inverse(heading) : Quaternion.identity;
            inside = new GameObject(Ship.name + ", inside").transform;
            inside.SetParent(transform, false);
            inside.rotation = Quaternion.identity;
            walker = PrologueActor.Cast("Wanderer", save.look, catalog, inside);
            Armoury.Dress(walker, save.look, catalog, save.belongings);
            pack = Jetpack.Wear(walker, save.look);
            walker.pace = 0f;
            outdoors = light;
            Musters();
            Onto_(to, by);
            Snapshot();
            if (Overrun) Notices_brood(true); else ui.Notice("ABOARD", Ship.name.ToUpperInvariant(), 4.5f, $"Deck {to}  \u00b7  {decks[to].name}");
            yield return null;
            doing = Doing.Walks;
            if (ToQuarrel) StartCoroutine(Quarrels(3.5f));
            if (ToDream) StartCoroutine(Dreams_(9f));
            if (Dreamt) StartCoroutine(Comes_to());
            if (ToLesson) StartCoroutine(Learns_(7f));
        }
        Color outdoors;

        /// <summary>One deck is there, with everybody who is on it.</summary>
        void Onto_(int to, string by)
        {
            if (rooms != null) Destroy(rooms.gameObject);
            deck = space.aboard = to;
            rooms = DecksView.Begin(inside, decks, to, outdoors);
            Lit_();
            Lands();
            var place = by is "lift" or "back" ? null : decks[to].places.Find(p => p.use == by);
            var at = place != null ? place.at : decks.landing;
            feet = decks.Inside(to, new Vector3(at.x, 0f, at.y), 0.4f);
            facing = orbit = place == null ? -decks.side * 90f : by == "helm" ? 180f : by == "ramp" ? 180f : place.face;
            tilt = 9f;
            if (by == "back" && Back(Deck_(to)) is Stood was) { feet = decks.Inside(to, was.Spot, 0.4f); Faces(was); }
            placed = false;
            height = 0f;
            Meet();
            if (Overrun || brood != null) Overruns();
            foreach (var h in hands_) Embodies(h);
            crowd.Look();
            lineAt = Time.time + Random.Range(8f, 16f);
        }

        /// <summary>The light of the rooms. What comes from the star outside is no more than a glimmer.</summary>
        void Lit_()
        {
            var c = DecksView.Paint.Of(decks);
            float pale = decks.jewel ? 0.60f : 0.58f;
            Color above = Color.Lerp(new Color(pale, pale, pale * 1.06f), c.light, 0.35f), around = Color.Lerp(new Color(pale, pale, pale) * 0.78f, c.wall, 0.4f), below = Pen.Shade(Color.Lerp(c.floor, c.glow, 0.25f), 0.42f);
            above *= pale; around *= pale; below.a = above.a = around.a = 1f;
            RenderSettings.ambientSkyColor = above; RenderSettings.ambientEquatorColor = around; RenderSettings.ambientGroundColor = below;
            SpaceSkins.Mirror(above.linear * 1.6f, around.linear * 1.2f, below.linear, Vector3.up, c.light.linear * 0.5f, true);
            key.intensity = moored == Mooring.Space ? 0.16f : 0.04f;
            engine.volume = 0.035f * GameSettings.Master * GameSettings.Effects;
            engine.pitch = 0.42f;
        }

        /// <summary>All of it is gone again, and the scene is dark until something else stands there.</summary>
        void Unboard()
        {
            ui.Unroll(false);
            ui.Plan(null);
            Unmeet();
            hands_.Clear();
            if (walker != null) Destroy(walker.gameObject);
            walker = null; pack = null;
            rooms = null;
            decks = null;
            if (brood != null || Overrun)
            {
                brood?.Remove(); brood = null;
                alarm_ = null;
                if (barred) { barred = false; folk.EndDuel(); }
                if (party != null) party.Absent = false;
                if (impacts != null) Destroy(impacts.gameObject);
                impacts = null;
            }
            if (inside != null) Destroy(inside.gameObject);
            inside = null;
            space.aboard = 0;
            transform.rotation = Quaternion.identity;
            engine.volume = 0f;
            key.intensity = Sunlight;
            key.color = heavens.light;
            heavens.Lit();
        }

        /// <summary>Out over the ramp, or into the pilot's seat and away. From out in space there is only the seat.</summary>
        /// <param name="jump">Where she goes from there at once.</param>
        IEnumerator Unboards(bool flies, StarSystem jump = null)
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            Sound(thud, 0.4f, flies ? 1f : 0.6f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.45f)) { ui.Black = black; yield return null; }
            Unboard();
            if (moored == Mooring.Space)
            {
                ship.gameObject.SetActive(true);
                speed = push = 0f;
                Settle();
                ui.Flying(true);
                doing = Doing.Flies;
                Snapshot();
                if (jump != null) StartCoroutine(Jump(jump));
                yield break;
            }
            if (moored == Mooring.Pad)
            {
                Bring();
                Enter(false);
                black = 1f;
                Snapshot();
                if (flies) StartCoroutine(TakeOff());
                yield break;
            }
            ship.gameObject.SetActive(true);
            yield return WakeAshore(heavens.bodies.Find(b => b.world.id == space.ground.world));
            Snapshot();
            if (flies) StartCoroutine(Rise());
        }

        /// <summary>They went to bed aboard, and wake up there.</summary>
        IEnumerator WakesAboard(int on_, string by = "lift")
        {
            while (!(doing is Doing.Flies or Doing.Walks or Doing.Ashore)) yield return null;
            black = 1f;
            yield return Boards(on_, by);
        }

        // ------------------------------------------------------------ the lift

        void LiftSheet()
        {
            var p = new SheetPage { title = "LIFT", sub = Ship.name, foot = "Esc to stay on this deck" };
            foreach (var d in decks.decks)
            {
                int to = d.number;
                if (!LiftGoes(to)) continue;
                var here_ = hands_.Where(h => h.deck == to && !h.along).ToList();
                p.rows.Add(new SheetRow
                {
                    label = $"{to}  \u00b7  {d.name}", side = to == deck ? "You are here" : here_.Count == 0 ? "" : here_.Count == 1 ? here_[0].name : $"{here_.Count} aboard here", title = d.name.ToUpperInvariant(), dim = to == deck,
                    about = string.Join("\n", d.places.Where(q => q.use != "lift").Select(q => $"{q.number}  {q.name}" + (Names(to, q) is string who && who.Length > 0 ? $"  \u2014  {who}" : ""))),
                    chosen = () => { ui.CloseSheet(); StartCoroutine(Rides(to)); }
                });
            }
            if (Ship.number == Decks.Cygnus && moored == Mooring.Space) p.rows.Add(new SheetRow { label = "The lower decks", side = save.station.cygnusTaken ? "Yours" : "Terra Imperia", title = "THE LOWER DECKS", about = save.station.cygnusTaken ? "The five decks where her soldiers were, and the bridge above them. Nobody is left down there." : "The five decks where her soldiers are, and the bridge above them. Not all of them have heard who gives the orders now.", chosen = () => { ui.CloseSheet(); DeckSheet(); } });
            ui.Open(p, deck < decks.Count ? deck : deck - 2);
        }

        string Names(int on_, Decks.Place at) => string.Join(", ", hands_.Where(h => h.deck == on_ && h.does == Hand.Does.Stays && h.place == at).Select(h => h.name));

        IEnumerator Rides(int to)
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            Sound(motor, 0.22f, to < deck ? 1.5f : 1.3f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.35f)) { ui.Black = black; yield return null; }
            Unmeet();
            foreach (var h in hands_) if (h.along) { h.deck = to; h.at = decks.landing; }
            Onto_(to, "lift");
            Sound(ping, 0.3f, 1.2f);
            if (brood != null) Notices_brood(false); else ui.Notice($"DECK {to}", decks[to].name.ToUpperInvariant(), 3f);
            yield return null;
            doing = Doing.Walks;
        }

        // ------------------------------------------------------------ who is aboard

        /// <summary>Everybody finds something to do when the player comes aboard.</summary>
        void Musters()
        {
            hands_.Clear();
            if (Overrun) return;
            foreach (var f in Mates) if (f.Look(catalog) != null) hands_.Add(new Hand { id = f.id, name = f.First, file = f });
            // Those who fled with them are always near the ship, and in it when there is somebody to talk to
            if (save.station.fled || !real)
                foreach (string id in new[] { "orion", "nico" })
                    if (!hands_.Exists(h => h.id == id) && !save.station.Ahead(id) && !(id == "orion" && save.station.orionGone) && Fled(id) is Dweller d) hands_.Add(new Hand { id = id, name = CompanionFile.Get(id).First, who = d.who });
            foreach (var r in save.residents) if (Quarters.Stays(save, r) && !lives.Follows(r)) hands_.Add(new Hand { id = r.id, name = Speech.Name(r.look.callsign), who = r });
            foreach (var h in hands_)
            {
                (h.place, h.spot) = Fancies(h);
                h.deck = h.place.deck;
                h.at = h.place.spots[h.spot].at;
                h.left = Random.Range(12f, 80f);
                // Cut off below, and nobody comes up
                if (!sealed_ || h.deck != 1) continue;
                h.place = decks[2].places.First(q => q.spots.Count > 0);
                (h.deck, h.spot, h.at) = (2, 0, h.place.spots[0].at);
            }
        }

        /// <summary>Orion or Nico, for those who do not travel with them.</summary>
        Dweller Fled(string id)
        {
            var file = CompanionFile.Get(id);
            if (!(file?.Look(catalog) is WandererLook look)) return null;
            look.callsign = file.name.ToUpperInvariant();
            return new Dweller
            {
                who = new Stranger { id = id, look = look, trade = id == "orion" ? "a veteran of the Federation" : "a sharpshooter from Ad-Nostra", rank = file.level, held = string.IsNullOrEmpty(file.arms) ? null : file.arms },
                roam = 0.05f, post = 0f, lines = id == "orion" ? save.station.OrionAway ? new[] { Siege.Waits } : OrionSays : NicoSays, cape = id == "orion"
            };
        }

        /// <summary>Where the companions like to be best.</summary>
        static readonly Dictionary<string, Quarter[]> Haunts = new Dictionary<string, Quarter[]>
        {
            ["james"] = new[] { Quarter.Cockpit, Quarter.Lounge }, ["orion"] = new[] { Quarter.War, Quarter.Charts, Quarter.Comms }, ["nico"] = new[] { Quarter.Armoury, Quarter.Battery, Quarter.Lounge }, ["irie"] = new[] { Quarter.Mess, Quarter.Lounge },
            ["khazglar"] = new[] { Quarter.Core, Quarter.Light, Quarter.Garden }, ["charon"] = new[] { Quarter.Core, Quarter.Workshop }, ["kizna"] = new[] { Quarter.Hold, Quarter.Armoury }, ["james-ti"] = new[] { Quarter.Hold, Quarter.Battery }, ["nyrexia"] = new[] { Quarter.Garden, Quarter.Lounge, Quarter.Lab },
            ["croxian"] = new[] { Quarter.Battery, Quarter.Armoury, Quarter.Hold }, ["malia"] = new[] { Quarter.War, Quarter.Medical }, ["javek"] = new[] { Quarter.Core, Quarter.Lab }, ["tyrotaronus"] = new[] { Quarter.Light, Quarter.Garden, Quarter.Charts }, ["sevirrus"] = new[] { Quarter.Lounge, Quarter.Charts },
            ["orion-thomas"] = new[] { Quarter.Lab, Quarter.Medical }, ["tigris"] = new[] { Quarter.Comms, Quarter.Charts, Quarter.Lounge }, ["silas"] = new[] { Quarter.War, Quarter.Armoury, Quarter.Hold }
        };

        static Quarter[] Likes(Hand h)
        {
            if (Haunts.TryGetValue(h.id, out var known)) return known;
            if (h.who == null) return new[] { Quarter.Mess, Quarter.Lounge };
            var mind = new Personality(h.who);
            var all = new List<Quarter>();
            if (mind.Loves("flying")) all.Add(Quarter.Cockpit);
            if (mind.Loves("exploring") || mind.Is("curious")) { all.Add(Quarter.Charts); all.Add(Quarter.Lab); }
            if (mind.Loves("mining") || mind.Loves("building")) { all.Add(Quarter.Workshop); all.Add(Quarter.Core); }
            if (mind.Loves("trading")) all.Add(Quarter.Hold);
            if (mind.Loves("fighting")) { all.Add(Quarter.Armoury); all.Add(Quarter.Battery); }
            if (mind.Loves("cooking")) all.Add(Quarter.Mess);
            if (mind.Loves("nature")) all.Add(Quarter.Garden);
            if (mind.Loves("dancing")) all.Add(Quarter.Lounge);
            if (mind.Is("lazy") || mind.Is("shy")) all.Add(Quarter.Bunks);
            return all.Count > 0 ? all.ToArray() : new[] { Quarter.Mess, Quarter.Lounge, Quarter.Bunks };
        }

        /// <summary>Somewhere to be, where nobody else stands. More often than not it is somewhere they like.</summary>
        (Decks.Place, int) Fancies(Hand h)
        {
            var likes = Likes(h);
            (Decks.Place, int) best = default;
            float most = -1f;
            foreach (var p in decks.Places)
            {
                // The captain's cabin is the captain's
                if (p.spots.Count == 0 || p.kind == Quarter.Cabin || p.use == "ramp" || p == h.place) continue;
                float weight = Array.IndexOf(likes, p.kind) >= 0 ? 4.5f : 1f;
                for (int i = 0; i < p.spots.Count; i++)
                {
                    if (hands_.Exists(o => o != h && !o.along && (o.place == p && o.spot == i || o.next == p && o.nextSpot == i))) continue;
                    float worth = Mathf.Pow(Random.value, 1f / weight);
                    if (worth > most) { most = worth; best = (p, i); }
                }
            }
            // Every spot taken: they stay where they are, or wait by the lift
            return best.Item1 != null ? best : h.place != null ? (h.place, h.spot) : (decks.Places.First(p => p.spots.Count > 0), 0);
        }

        /// <summary>On the deck the player is on, and not in the lift.</summary>
        bool Seen_(Hand h) => h.along || h.deck == deck && h.does != Hand.Does.Rides;

        /// <summary>A body for whoever is on this deck, and none for the others.</summary>
        void Embodies(Hand h)
        {
            if (h.file != null)
            {
                var c = party?.Mate(h.file.id);
                if (c == null) return;
                if (h.mate != c)
                {
                    h.mate = c;
                    h.told = c.told;
                    c.led = () => decks != null && !c.sparring ? Paces(h) : (Wish?)null;
                    c.whereabouts = () => decks != null ? Whereto(h) : null;
                }
                bool seen = Seen_(h);
                if (seen)
                {
                    var at = h.along ? decks.Inside(deck, feet - Quaternion.Euler(0f, facing, 0f) * new Vector3(-0.9f * c.side, 0f, 0.6f), 0.4f) : new Vector3(h.at.x, 0f, h.at.y);
                    c.who.Put(decks.Inside(deck, at, 0.34f), h.does == Hand.Does.Stays && h.place != null ? h.place.spots[h.spot].face : -decks.side * 90f);
                    c.pack.Jumped();
                }
                c.elsewhere = !seen;
                return;
            }
            if (!Seen_(h)) crowd.Vanish(h.who); else crowd.Look();
        }

        /// <summary>In words, for the map and the orders.</summary>
        string Whereto(Hand h) => h.along ? "coming along" : h.does switch
        {
            Hand.Does.Stays => $"at {Named(h.place)}, deck {h.deck}", Hand.Does.Comes => $"on the way to {Named(h.place)}", _ => $"on the way to {Named(h.next)}, deck {h.next.deck}"
        };
        static string Named(Decks.Place p) => p.name.StartsWith("The ") ? "the " + p.name.Substring(4) : "the " + char.ToLowerInvariant(p.name[0]) + p.name.Substring(1);

        /// <summary>Where somebody is off to on this deck, and which way they look there.</summary>
        (Vector2 at, float face) Goes(Hand h) => h.does is Hand.Does.ToLift or Hand.Does.Rides ? (decks.lift, -decks.side * 90f) : h.place.spots[h.spot];

        /// <summary>One more for the ship, who finds something to do from where they stand.</summary>
        void Settles(Resident r, Vector2 at)
        {
            var h = new Hand { id = r.id, name = Speech.Name(r.look.callsign), who = r, deck = deck, at = at, does = Hand.Does.Comes, left = 45f };
            (h.place, h.spot) = Fancies(h);
            if (h.place.deck != deck) { h.next = h.place; h.nextSpot = h.spot; h.does = Hand.Does.ToLift; }
            hands_.Add(h);
        }

        /// <summary>Whoever is told to follow leaves their post, and goes back to it when that is over.</summary>
        void Musters_()
        {
            hands_.RemoveAll(h => h.who != null && !(h.who is Stranger) && (lives.Follows(h.who) || !Quarters.Stays(save, h.who) && talkingTo?.who != h.who));
            foreach (var r in save.residents)
                if (Quarters.Stays(save, r) && !lives.Follows(r) && HandOf(r) == null)
                    Settles(r, band.Around.Find(a => a.who == r) is ResidentAgent a ? Flat(a.actor.ground) : decks.landing);
        }

        /// <summary>Everybody's day aboard, whether anybody sees them or not.</summary>
        void Crews(float dt)
        {
            if (sealed_) return;
            Musters_();
            foreach (var h in hands_)
            {
                if (h.mate != null && h.mate.told != h.told)
                {
                    // An order: to come along, or to get on with what they were doing
                    h.told = h.mate.told;
                    bool now = h.mate.Now == Order.Follow;
                    if (now != h.along)
                    {
                        h.along = now;
                        h.deck = deck;
                        h.does = Hand.Does.Stays;
                        if (!now) { h.next = null; (h.place, h.spot) = Fancies(h); if (h.place.deck != deck) { h.next = h.place; h.nextSpot = h.spot; h.does = Hand.Does.ToLift; h.left = 45f; } else { h.does = Hand.Does.Comes; h.left = 45f; } }
                    }
                }
                bool seen = Seen_(h);
                if (seen) h.at = h.mate != null ? Flat(h.mate.who.at) : h.who != null && Body(h) is ResidentAgent a ? a.at : h.at;
                if (h.along) { h.deck = deck; continue; }
                h.left -= dt;
                var goal = Goes(h).at;
                float far = (goal - h.at).magnitude;
                switch (h.does)
                {
                    case Hand.Does.Stays:
                        if (h.left > 0f || talkingTo?.who == h.who && h.who != null) break;
                        var (to, spot) = Fancies(h);
                        if (to == h.place) { h.left = Random.Range(20f, 50f); break; }
                        if (to.deck == h.deck) { h.place = to; h.spot = spot; h.does = Hand.Does.Comes; h.left = seen ? 45f : 9f; }
                        else { h.next = to; h.nextSpot = spot; h.does = Hand.Does.ToLift; h.left = seen ? 45f : 9f; }
                        break;
                    case Hand.Does.ToLift:
                        if (seen ? far > 0.75f && h.left > 0f : h.left > 0f) break;
                        h.does = Hand.Does.Rides;
                        h.left = 3f + 1.5f * Mathf.Abs(h.next.deck - h.deck);
                        Embodies(h);
                        break;
                    case Hand.Does.Rides:
                        if (h.left > 0f) break;
                        h.place = h.next; h.spot = h.nextSpot; h.next = null;
                        h.deck = h.place.deck;
                        h.at = decks.lift;
                        h.does = Hand.Does.Comes;
                        h.left = h.deck == deck ? 45f : 9f;
                        Embodies(h);
                        break;
                    default:
                        if (seen ? far > 0.5f && h.left > 0f : h.left > 0f) break;
                        h.does = Hand.Does.Stays;
                        h.left = Random.Range(45f, 120f);
                        if (!seen || far > 0.9f) { h.at = goal; if (seen && h.mate != null) { h.mate.who.Put(new Vector3(goal.x, 0f, goal.y), h.place.spots[h.spot].face); h.mate.pack.Jumped(); } }
                        break;
                }
            }
        }

        ResidentAgent Body(Hand h) => crowd.Around.Find(a => a.who == h.who);

        /// <summary>Those of the crowd who are on this deck.</summary>
        List<(Resident, Vector2, float)> Crowding() =>
            hands_.Where(h => h.who != null && Seen_(h)).Select(h => (h.who, Body(h) is ResidentAgent a ? a.centre : h.at, 0.05f)).ToList();

        /// <summary>One of the crowd on their way through the ship. False once they are where they want to be, and stand about like anybody.</summary>
        bool Strolls(ResidentAgent a, float dt)
        {
            if (decks == null || !(HandOf(a.who) is Hand h)) return false;
            var (to, _) = Goes(h);
            a.centre = to;
            float far = (to - a.at).magnitude;
            if (far < (a.pace > 0.1f ? 0.25f : 0.8f)) { a.actor.stray = 0f; return false; }
            var next = Flat(decks.Toward(deck, a.actor.ground, new Vector3(to.x, 0f, to.y))) - a.at;
            var way = next.sqrMagnitude > 0.0004f ? next.normalized : Vector2.zero;
            crowd.Step(a, way * Mathf.Min(1.4f, far / Mathf.Max(dt, 0.001f)), false, way.sqrMagnitude > 0f ? Direction(way) : a.yaw, dt);
            return true;
        }

        /// <summary>What one of the companions does with their legs.</summary>
        Wish? Paces(Hand h)
        {
            var c = h.mate.who;
            var body = c.actor;
            body.hunch = 0f;
            body.Wield(h.mate.sparring || walker.Grip > Grip.Pick ? h.mate.Weapon : null);
            float look = Direction(Flat(feet) - Flat(c.at)), near = (Flat(feet) - Flat(c.at)).magnitude;
            void Glances() => body.headYaw = c.Pace < 0.3f && near < 5f ? Mathf.Clamp(Mathf.DeltaAngle(c.heading, look), -55f, 55f) : 0f;
            if (h.along) { Glances(); return Heels(h); }
            var (to, face) = Goes(h);
            // Whoever is spoken to stops, and looks at the one who does
            if (near < 2.6f && party.Facing(orbit) == h.mate) { h.left = Mathf.Max(h.left, 4f); body.headYaw = 0f; return new Wish { face = look }; }
            Glances();
            float far = (to - Flat(c.at)).magnitude;
            if (far < (c.Pace > 0.3f ? 0.3f : 0.6f)) return new Wish { face = face };
            var way = Flat(decks.Toward(deck, c.at, new Vector3(to.x, 0f, to.y))) - Flat(c.at);
            return new Wish { way = Around__(h, way.sqrMagnitude > 0.0004f ? way.normalized : Vector2.zero), stroll = true };
        }

        /// <summary>Not through somebody who stands there.</summary>
        Vector2 Around__(Hand h, Vector2 line)
        {
            foreach (var o in hands_) if (o != h && Seen_(o)) line += Apart(h.mate.who.at, new Vector3(o.at.x, 0f, o.at.y), 0.8f);
            line += Apart(h.mate.who.at, feet, 0.8f);
            return Vector2.ClampMagnitude(line, 1f);
        }

        /// <summary>Beside the player, through the doors.</summary>
        Wish Heels(Hand h)
        {
            var c = h.mate.who;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            var beside = decks.Inside(deck, feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(Mathf.Clamp(h.mate.side * 0.8f, -1.6f, 1.6f), 0f, -0.9f), 0.4f);
            float walk = decks.Walked(deck, c.at, beside), pace = going.magnitude;
            h.lost = walk > 4f && (Flat(c.at) - h.been).magnitude < 0.6f * dt ? h.lost + dt : 0f;
            h.been = Flat(c.at);
            if (walk > 40f || h.lost > 2.5f) { h.lost = 0f; c.Put(beside, facing); h.mate.pack.Jumped(); return new Wish(); }
            if (walk < (c.Pace > 0.5f ? 0.5f : pace > 0.5f ? 0.9f : 1.9f)) return new Wish();
            var way = Flat(decks.Toward(deck, c.at, beside)) - Flat(c.at);
            return new Wish { way = Around__(h, way.sqrMagnitude > 0.0025f ? way.normalized : Vector2.zero), stroll = walk < 3f && pace < 2.2f, sprint = walk > 7f || pace > 6f && walk > 2f };
        }

        // ------------------------------------------------------------ every frame

        void Aboard_(Keys keys, float dt)
        {
            if (quarrel != null) { Quarrelled(keys, dt); return; }
            if (lesson != null) { Taught_(dt); return; }
            if (dozes) keys = default;
            Works_(ref keys);
            Turns(keys, dt);
            Leaps(keys, Mathf.Max(0.4f, decks.Roof(deck, feet) - 2.7f), dt);
            height = Mathf.Min(height, Mathf.Max(0f, decks.Roof(deck, feet) - 1.95f * walker.Body.Height / 1.85f));
            var step = Moves(keys, null, 0f, dt);
            feet = decks.Inside(deck, feet + new Vector3(step.x, 0f, step.y), 0.36f);
            Poses(height, dt);
            if (walker.Stepped && !airborne) Sound(thud, 0.05f, 2.1f);
            Crews(dt);
            Around_(dt);
            People(dt);
            stand.Clear();
            stand.Add(feet);
            foreach (var h in hands_) if (Seen_(h)) stand.Add(new Vector3(h.at.x, 0f, h.at.y));
            foreach (var a in band.Around) stand.Add(a.actor.ground);
            if (intruder != null) stand.Add(intruder.ground);
            if (rooms.Tick(stand, dt)) Sound(swing, 0.07f, 0.55f);
            Peers(dt);
            if (sealed_) { Stalks(dt); ui.Prompt(null); return; }
            if (Overrun) { keys_used = keys.use; Clears_deck(dt); return; }
            Mutters();
            if (bout.On || talkingTo != null || dozes || airborne || Pocketed || ui.SheetOpen || ui.MapOpen || ui.PlanOpen) { ui.Prompt(null); return; }

            string offer = null;
            Action does = null;
            float best = float.PositiveInfinity;
            void Can(Vector2 at, float within, string what, Action then)
            {
                float far = (at - Flat(feet)).magnitude;
                if (what == null || far > within || far / within > best || !decks.Clear(deck, Flat(feet), at)) return;
                best = far / within;
                offer = what; does = then;
            }
            foreach (var p in decks[deck].places) { var q = p; Can(p.at, 1.7f, Use(p), () => Uses(q)); }
            if (Beside() is ResidentAgent near) Can(Flat(near.actor.ground), Reach, $"Talk to {Speech.Name(near.who.look.callsign)}", () => StartTalking(near));
            if (party?.Facing(orbit) is Companion mate) Can(Flat(mate.who.at), 2.4f, $"Talk to {mate.file.First}", () => { page = Page.Orders; party.Toggle(mate); });
            ui.Prompt(offer);
            if (keys.use && does != null) { ui.Prompt(null); does(); }
        }
        readonly List<Vector3> stand = new List<Vector3>();

        /// <summary>The camera: behind the player, and on this side of every wall.</summary>
        void Peers(float dt)
        {
            var (focus, wanted, blend, angle) = Shot(dt);
            float roof = decks.Roof(deck, feet) - 0.3f;
            wanted.y = Mathf.Clamp(wanted.y, 0.35f, roof);
            focus.y = Mathf.Min(focus.y, roof);
            Films(focus, Vector3.Lerp(focus, wanted, decks.Sees(deck, focus, wanted)), blend, angle, dt);
        }

        /// <summary>Now and then somebody says how they like it here.</summary>
        void Mutters()
        {
            if (Time.time < lineAt || talkingTo != null || bout.On) return;
            lineAt = Time.time + Random.Range(18f, 34f);
            var near = crowd.Around.Where(a => a.saying == null && (a.at - Flat(feet)).magnitude < 9f && !(a.who is Stranger)).ToList();
            if (near.Count == 0) return;
            var one = near[Random.Range(0, near.Count)];
            crowd.Say(one, own.Say("aboard.life", one.who, one.mind));
        }

        // ------------------------------------------------------------ what one does there

        string Use(Decks.Place p) => p.use switch
        {
            "lift" => decks.Count > 1 ? "Take the lift" : null,
            "helm" => moored == Mooring.Space ? "Take the helm" : "Take off",
            "ramp" => moored == Mooring.Space ? null : moored == Mooring.Pad ? $"Go down the ramp to {heavens.station.name}" : $"Go down the ramp to {World_()}",
            "chart" => "Look at the galaxy map", "guild" => "Call your guild", "table" => "Plan with your companions", "rest" => p.kind == Quarter.Cabin ? "Go to bed" : "Lie down for a while",
            "eat" => "Have something hot", "mend" => "Have yourself looked at", "craft" => "Craft", "arms" => "Look through your weapons", "cargo" => "Look through what you carry", "core" => "Look after the core",
            "guns" => "Check the guns", "log" => "Read the log", "study" => "Read about the worlds here", "gaze" => "Look outside", "candle" => "Light a candle to Archamus", _ => null
        };

        string World_() => heavens.bodies.Find(b => b.world.id == space.ground.world)?.world.name ?? "the ground";

        void Uses(Decks.Place p)
        {
            switch (p.use)
            {
                case "lift": LiftSheet(); break;
                case "helm": StartCoroutine(Unboards(true)); break;
                case "ramp": StartCoroutine(Unboards(false)); break;
                case "chart": OpenMap(); break;
                case "guild": OpenGuild(); break;
                case "table": OpenOrders(); break;
                case "rest": if (!dozes) StartCoroutine(Nap(p.kind == Quarter.Cabin ? "YOU SLEPT IN YOUR CABIN" : "YOU SLEPT IN A BUNK")); break;
                case "craft": page = Page.Bag; camping.Opens(1); break;
                case "arms": page = Page.Bag; camping.Opens(3); break;
                case "cargo": page = Page.Bag; camping.Opens(0); break;
                case "log": ui.Open(Log()); break;
                case "study": ui.Open(Studies()); break;
                case "guns": ui.Open(GunSheet()); break;
                case "gaze": Gazes(); break;
                case "eat": Tends("SOMETHING HOT", Meals[Random.Range(0, Meals.Length)]); break;
                case "mend": Tends("FIT TO FLY", "The scanner found nothing that a warm bed will not fix"); break;
                case "candle": Tends("A CANDLE FOR ARCHAMUS", "Its light joins the others around the pool"); break;
                case "core":
                    bool worn = whole < 0.995f || guard < hangar.Shield - 0.5f;
                    whole = 1f;
                    guard = hangar.Shield;
                    Sound(ping, 0.3f, 0.8f);
                    ui.Notice(p.name.ToUpperInvariant(), worn ? "HULL AND SHIELD ARE WHOLE AGAIN" : "SHE RUNS AS SHE SHOULD", 3.5f);
                    break;
            }
        }

        static readonly string[] Meals = { "Noodles, and nobody asks what the green ones are", "Soup from a tin that has seen more stars than you", "Black tea and bread, still warm", "Beans. There are always beans", "Somebody has left you the last piece of cake" };

        /// <summary>Something that does them good.</summary>
        void Tends(string small, string line)
        {
            Sound(beep, 0.25f, 1.1f);
            save.belongings.heat = Belongings.FullHeat;
            ui.Notice(small, line, 4f);
            if (Time.time - tended > 300f) { tended = Time.time; Teach(5f); }
        }

        void Gazes()
        {
            if (moored != Mooring.Space) { ui.Notice("THE SHUTTERS ARE DOWN", moored == Mooring.Pad ? heavens.station.name.ToUpperInvariant() : World_().ToUpperInvariant(), 3.5f, "They go up when she is out in space"); return; }
            var near = heavens.bodies.OrderBy(b => math.length(b.at - here) - b.radius).First();
            double far = math.max(0.0, math.length(near.at - here) - near.radius) / 1000.0;
            ui.Notice(heavens.system.name.ToUpperInvariant(), near.world.name.ToUpperInvariant(), 4.5f, $"{far:N0} km away  \u00b7  {string.Join("  \u00b7  ", new[] { near.world.type, near.world.weather }.Where(t => !string.IsNullOrEmpty(t)))}");
        }

        SheetPage Log()
        {
            var d = Ship;
            var p = new SheetPage { title = "SHIP\u2019S LOG", sub = d.name, foot = "Esc to close" };
            p.rows.Add(new SheetRow { label = d.name, side = $"Class {d.Grade}", title = d.name.ToUpperInvariant(), about = $"{d.kind}\n\n{decks.Count} decks  \u00b7  jumps up to {d.range:N0} light years, {d.perCell:N0} to a warp cell\n{hands_.Count} aboard besides you" });
            p.rows.Add(new SheetRow { label = "Systems you have been to", side = $"{space.visited.Count}", title = "THE ROAD SO FAR", about = space.visited.Count == 0 ? "None yet." : string.Join(", ", space.visited.Select(Galaxy.Get).Where(s => s != null).Select(s => s.name).Reverse().Take(24)) });
            p.rows.Add(new SheetRow { label = "Pirates shot down", side = $"{space.kills}", title = "TROUBLE", about = $"{space.cleared.Count} dens have given up." });
            p.rows.Add(new SheetRow { heading = true, label = "WHO IS ABOARD" });
            foreach (var h in hands_) p.rows.Add(new SheetRow { label = h.name, side = h.along ? "With you" : $"Deck {h.deck}", title = h.name.ToUpperInvariant(), about = char.ToUpperInvariant(Whereto(h)[0]) + Whereto(h).Substring(1) + "." });
            if (hands_.Count == 0) p.rows.Add(new SheetRow { label = "Nobody", dim = true, title = "AN EMPTY SHIP", about = "Tell your residents to stay on the ship, and they will." });
            p.rows.Add(new SheetRow { heading = true, label = "YOUR SHIPS" });
            for (int i = 0; i < hangar.Count; i++) { var o = hangar.At(i); p.rows.Add(new SheetRow { label = o.name, side = o == d ? "This one" : $"Class {o.Grade}", title = o.name.ToUpperInvariant(), about = $"{o.kind}\n\nThere is a model of her over your desk." }); }
            return p;
        }

        SheetPage Studies()
        {
            var p = new SheetPage { title = "LABORATORY", sub = heavens.system.name, foot = "Esc to close" };
            foreach (var b in heavens.bodies)
            {
                var w = b.world;
                p.rows.Add(new SheetRow { label = w.name, side = w.type, title = w.name.ToUpperInvariant(), about = string.Join("\n", new[] { w.type, w.weather, w.Temperature, Landable(b) ? "She can land there" : "Nothing to land on" }.Where(t => !string.IsNullOrEmpty(t))) });
            }
            return p;
        }

        SheetPage GunSheet()
        {
            var p = new SheetPage { title = "MAIN BATTERY", sub = Ship.name, foot = "A station makes them better" };
            p.rows.Add(new SheetRow { label = "Guns", side = $"Mark {space.guns + 1}", title = "GUNS", about = "They are loaded, and they are pointed away from us.", stats = new[] { ("Mark", (space.guns + 1) / 4f, $"{space.guns + 1} of 4") } });
            p.rows.Add(new SheetRow { label = "Shields", side = $"Mark {space.shields + 1}", title = "SHIELDS", about = "What does not get through does not have to be mended.", stats = new[] { ("Mark", (space.shields + 1) / 4f, $"{space.shields + 1} of 4"), ("Charge", guard / Mathf.Max(1f, hangar.Shield), $"{guard:0}") } });
            p.rows.Add(new SheetRow { label = "Rockets", side = $"{space.rockets}", title = "ROCKETS", about = "In their racks. Nobody smokes in here." });
            return p;
        }

        // ------------------------------------------------------------ the map of the ship

        /// <summary>For the corner, and for the large one.</summary>
        void Charts_()
        {
            if (decks == null) return;
            var p = chartOfShip;
            p.plan = decks; p.deck = deck; p.me = Flat(feet); p.facing = facing;
            p.crew.Clear();
            foreach (var h in hands_)
                p.crew.Add(new DeckPlan.Face
                {
                    name = h.name, mate = h.file != null || h.who is Stranger, deck = h.deck, at = h.at, number = h.does == Hand.Does.Stays && !h.along ? h.place.number : 0, where = Whereto(h),
                    colour = h.who != null && !(h.who is Stranger) ? Residents.Colour(h.who.alignment) : new Color(1f, 0.78f, 0.34f)
                });
            foreach (var a in band.Around) p.crew.Add(new DeckPlan.Face { name = Speech.Name(a.who.look.callsign), deck = deck, at = a.at + band.Origin, where = "with you", colour = Residents.Colour(a.who.alignment) });
            ui.Plan(ui.Films || doing != Doing.Walks ? null : p);
        }

        // ------------------------------------------------------------ "Stay on the ship for now"

        /// <summary>In a conversation with one of the player's own residents.</summary>
        (string, Action)? StayChoice()
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            if (r is Stranger || Ours.IsRecruit(r.id) || !Quarters.Offered(save)) return null;
            if (Quarters.Stays(save, r) && !lives.Follows(r)) return ("You can go home now.", () => SendHome(r, mind));
            return ("Stay on the ship for now.", () => KeepAboard(r, mind));
        }

        void KeepAboard(Resident r, Personality mind)
        {
            if (Quarters.Full(save) && !Quarters.Stays(save, r)) { Offer(own.Say("aboard.full", r, mind)); folk.Gain($"All {Quarters.Most} bunks on your ship are taken", false); return; }
            if (Helps(r)) Release(crew.Find(h => h.who == r));
            var stood = talkingTo;
            bool ours = band.Around.Contains(stood);
            Quarters.Take(save, r);
            Rearranged();
            contacts = null;
            tenantsAt = -99f;
            if (decks != null && HandOf(r) == null) Settles(r, Flat(stood.actor.ground));
            folk.Gain($"{Speech.Name(r.look.callsign)} stays on the {Ship.name} now");
            Farewell(own.Say("aboard.yes", r, mind));
            if (decks != null && ours) { band.Vanish(r); crowd.Look(); }
            Snapshot();
        }

        void SendHome(Resident r, Personality mind)
        {
            Quarters.Leave(save, r);
            contacts = null;
            tenantsAt = -99f;
            folk.Gain($"{Speech.Name(r.look.callsign)} goes home");
            Farewell(own.Say("aboard.out", r, mind));
            hands_.RemoveAll(h => h.who == r);
            Snapshot();
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>For a look at one of them from the Editor, or without Unity.</summary>
        void ShowsDecks(string which)
        {
            string[] w = which.Split(' ');
            int number = w[0] == "jewel" ? Decks.Jewel : w[0] == "cygnus" ? Decks.Cygnus : int.TryParse(w[0], out int n) ? n : ShipDesign.Nostra;
            if (number != ShipDesign.Nostra) { space.ships.Add(new OwnedShip { number = number }); space.flying = space.ships.Count - 1; }
            Arrive(false);
            StartCoroutine(WakesAboard(w.Length > 1 && int.TryParse(w[1], out int d) ? d : 1));
        }
#endif
    }
}
