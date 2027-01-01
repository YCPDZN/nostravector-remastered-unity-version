using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The Cygnus Terra Imperius, after Hak Chompjak has been met: how she lies over Mercury, how they board her and fight their way up five
    /// decks, whom they anoint on the way and who comes back for it, the double on her bridge, the Grand Imperarch's address, Tigris, and
    /// how the ship becomes theirs. What is said is in Cygnus.cs, her decks are in Cavern.cs, and a fight on her bridge is one like James Brown's (SpaceJames.cs).
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly Color Amber = new Color(1f, 0.62f, 0.18f);

        /// <summary>He wears the face, and he has the voice. He cannot fight.</summary>
        static readonly Rival Double = new Rival
        {
            id = "fake", name = "Thomas Hawthorne", title = "Grand Imperarch of Terra Imperia", arms = "weapon.sword.service", hint = "He holds that sword as if it were somebody else\u2019s",
            second = "HE IS OUT OF BREATH", third = "HE IS SHOUTING", waits = "The Grand Imperarch is still catching his breath",
            begins = Cygnus.FakeBegins, speaks2 = Cygnus.FakeSecond, speaks3 = Cygnus.FakeThird, beaten = Cygnus.FakeBeaten,
            slow = 1.7f, reaps = 1f, charges = 0.25f, leaps = 0f, volleys = 0f, blinks = 0f, spirals = 0f, drags = 0f, grand = false, frail = 8
        };

        /// <summary>She comes when everybody thinks that it is over.</summary>
        static readonly Rival Spy = new Rival
        {
            id = "tigris", name = "Tigris", title = "Spymistress of Terra Imperia", arms = "weapon.sword.obsidian", hint = "She is never where you saw her last. Roll when a ring closes round you", her = "her",
            second = "SHE KNOWS HOW YOU FIGHT", third = "SHE IS BRINGING THE BRIDGE DOWN", waits = "Tigris is cleaning her blade", light = new Color(1f, 0.62f, 0.18f),
            begins = Cygnus.TigrisBegins, speaks2 = Cygnus.TigrisSecond, speaks3 = Cygnus.TigrisThird, beaten = Cygnus.TigrisBeaten, spared = Cygnus.TigrisSpared,
            slow = 0.97f, mends = 0.32f, reaps = 1f, charges = 0.9f, leaps = 0.6f, volleys = 1.1f, blinks = 1.9f, spirals = 0.8f, drags = 0f
        };

        // ------------------------------------------------------------ where she lies

        ShipModel cygnus;

        static Vector3 CygnusWay(Heavens.Body b)
        {
            // Beside Mercury and a little behind it, so that the Sun is on her
            var out_ = ((Vector3)(float3)math.normalize(b.at)).normalized;
            return (Vector3.Cross(Vector3.up, out_).normalized + out_ * 0.35f + Vector3.up * 0.2f).normalized;
        }
        double3 CygnusPlace(Heavens.Body b) => b.at + (double3)(float3)CygnusWay(b) * (double)(b.radius * 1.35f + 1500f);
        static Quaternion CygnusTurn(Heavens.Body b) => Quaternion.LookRotation(Vector3.Cross(CygnusWay(b), Vector3.up).normalized, Vector3.up);
        bool OverCygnus => cygnus != null && math.length(CygnusPlace(InSol(Cygnus.World)) - here) < 900.0;

        /// <summary>Every frame, once it is known where the middle of the scene is.</summary>
        void Flagship()
        {
            var b = ToCygnus && inside == null && doing == Doing.Flies ? InSol(Cygnus.World) : null;
            float far = b == null ? 1e9f : (float)math.length(CygnusPlace(b) - here);
            if (cygnus != null && (b == null && doing != Doing.Delves || far > 26000f && b != null)) { Destroy(cygnus.gameObject); cygnus = null; }
            if (b == null || far > 24000f) return;
            if (cygnus == null) { cygnus = ShipModel.Begin(transform, ShipDesign.Of(Decks.Cygnus)); cygnus.thrust = 0.12f; }
            cygnus.transform.SetPositionAndRotation((Vector3)(float3)(CygnusPlace(b) - here), CygnusTurn(b));
        }

        // ------------------------------------------------------------ on board, and off again

        /// <summary>Where their own ship was when they went aboard, and whether they came down from their own quarters: then she is theirs already.</summary>
        double3 berth_;
        bool quarters;

        /// <summary>By the hangar, or by whichever deck they have already cleared the way to.</summary>
        void Boarding() { if (save.station.cygnusDecks == 0) StartCoroutine(Storms(Cygnus.First)); else DeckSheet(); }

        void DeckSheet()
        {
            int done = save.station.cygnusDecks;
            var p = new SheetPage { title = Cygnus.Name.ToUpperInvariant(), sub = "Which deck?", foot = "Esc to stay here" };
            for (int d = Mathf.Min(done + 1, Cygnus.Decks + 1); d >= 1; d--)
            {
                int to = Crypt.Floor + d;
                if (cave != null && cave.floor == to) continue;
                var look = Cygnus.Of(to);
                p.rows.Add(new SheetRow
                {
                    label = d > Cygnus.Decks ? "The bridge" : $"Deck {d}", side = d > Cygnus.Decks ? "" : look.name, title = look.name.ToUpperInvariant(),
                    about = d > Cygnus.Decks ? save.station.cygnusTaken ? "It is quiet up there now. The chair is empty." : save.station.cygnusFake ? "Tigris is waiting on it." : "Thomas Hawthorne is on it."
                        : save.station.cygnusTaken ? "Her soldiers are gone. The deck is yours." : done >= d ? "You have beaten its officer, and the lift is open. There is another one by now, and new soldiers." : $"Soldiers around level {Cygnus.LevelOf(to)}, and an officer who holds the lift.",
                    chosen = () => { ui.CloseSheet(); StartCoroutine(Storms(to)); }
                });
            }
            if (cave != null) p.rows.Add(new SheetRow { label = quarters ? "Back to your quarters" : "Back to your ship", title = Ship.name.ToUpperInvariant(), about = quarters ? "Up to the decks where your crew lives." : "She is waiting in the hangar.", chosen = () => { ui.CloseSheet(); StartCoroutine(Departs(false)); } });
            ui.Open(p);
        }

        /// <summary>Onto one of her decks: out of their own ship, out of their quarters aboard, or from another deck.</summary>
        IEnumerator Storms(int floor)
        {
            bool fresh = cave == null;
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            Sound(motor, 0.3f, 1.3f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            if (fresh)
            {
                berth_ = here;
                quarters = decks != null;
                if (quarters) Unboard();
                else
                {
                    speed = push = 0f; rate = Vector2.zero; rolling = 0f; pulsing = false;
                    NoDust();
                    foreach (var b in burning) b.Hide();
                    ui.Flying(false);
                }
                vigour = MostVigour;
            }
            else Crumble();
            if (cygnus != null) { Destroy(cygnus.gameObject); cygnus = null; }
            yield return null;
            Delves(floor, false);
            Snapshot();
            AudioDirector.Instance?.FadeMusic(cave.throne ? 0f : 0.45f, 1.5f);
            stalked = Random.Range(30f, 60f);
            ui.Notice(cave.throne ? "ABOVE THE FIFTH DECK" : $"DECK {Cygnus.Deck(floor)} OF {Cygnus.Decks}", cave.look.name.ToUpperInvariant(), 5f, save.station.cygnusDecks == 0 ? "Whoever kneels can be anointed" : "");
            yield return null;
            doing = Doing.Walks;
        }

        /// <summary>Off her decks: to their own ship, back into their quarters, or at the helm of the Cygnus herself.</summary>
        IEnumerator Departs(bool helm)
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            Sound(thud, 0.4f, 0.8f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            Crumble();
            if (impacts != null) Destroy(impacts.gameObject);
            impacts = null;
            key.intensity = Sunlight;
            key.color = heavens.light;
            heavens.Lit();
            here = berth_;
            space.docked = false;
            space.ground = new Grounded();
            if (helm) { hangar.Grants(Decks.Cygnus); hangar.Fly(hangar.Slot(Decks.Cygnus)); }
            if (helm && !quarters && InSol(Cygnus.World) is Heavens.Body b) { here = CygnusPlace(b); heading = CygnusTurn(b); }
            Bring();
            NewSky();
            whole = 1f;
            speed = push = 0f;
            Settle();
            AudioDirector.Instance?.FadeMusic(0.72f, 2f);
            doing = Doing.Flies;
            if (quarters && !helm) { yield return Boards(1, "lift"); yield break; }
            ui.Flying(true);
            Snapshot();
            if (helm && !quarters) ui.Notice("YOU HAVE THE HELM", Cygnus.Name.ToUpperInvariant(), 5.5f, "Every station can bring you your other ships. She stays in orbit when you land");
        }

        /// <summary>What there is to do for somebody who stands about on one of her decks.</summary>
        void Aboards_(ref string offer, ref Action does, Func<Vector3, float> off, bool awake)
        {
            // Whoever kneels right beside a lift must not stand in its way
            float lift = cave.throne ? 99f : Mathf.Min(off(cave.up + cave.upWay), off(cave.down + cave.downWay));
            if (!Fights && beasts.Beaten(feet) is MarsBeasts.One one && (lift > 2.4f || (Flat(one.body.at) - Flat(feet)).magnitude < lift)) { offer = $"Decide what becomes of {one.name}"; does = () => StartCoroutine(Judges(one)); return; }
            if (cave.throne)
            {
                if (Fights) return;
                if (save.station.cygnusTaken && off(Cavern.Seat + new Vector3(0f, 0f, -1.8f)) < 2.4f) { offer = "Take the helm of the Cygnus"; does = () => StartCoroutine(Departs(true)); return; }
                if (off(cave.down + cave.downWay) < 2.4f) { offer = "Take the lift"; does = DeckSheet; return; }
                Offers(ref offer, ref does, true);
                return;
            }
            if (off(cave.up + cave.upWay) < 2.4f)
            {
                if (Cleared >= cave.floor) { int to = cave.floor + 1; offer = to == Cygnus.Bridge ? "Take the lift to the bridge" : $"Take the lift up  \u00b7  {Cygnus.Of(to).name}"; does = () => StartCoroutine(Storms(to)); }
                else { offer = "The lift is locked"; does = () => ui.Notice("THE LIFT IS LOCKED", "THE OFFICER HAS THE KEY", 3f, "Beat whoever holds this deck"); }
            }
            else if (off(cave.down + cave.downWay) < 2.4f)
            {
                if (save.station.cygnusDecks == 0) { offer = "Back to your ship"; does = () => StartCoroutine(Departs(false)); }
                else { offer = "Take the lift"; does = DeckSheet; }
            }
            else if (cave.spring is Vector3 bay && off(bay) < 2.9f)
            {
                if (Time.time - drunk >= 15f && vigour < MostVigour - 0.5f) { offer = "Use the medical station"; does = Patches; }
            }
            else if (bundle != null && off(bundle.localPosition) < 2f) { offer = "Open the supply crate"; does = Opens_; }
            else if (!awake) Offers(ref offer, ref does, true);
        }

        void Patches()
        {
            drunk = Time.time;
            vigour = MostVigour;
            Sound(ping, 0.45f, 0.7f);
            impacts.Parry(feet + new Vector3(0f, 1.1f, 0f));
            ui.Gain("Terra Imperia looks after its soldiers. You feel whole again");
        }

        /// <summary>What to do next on her decks.</summary>
        string Storming
        {
            get
            {
                if (cave.throne) return pont == null ? save.station.cygnusTaken ? "Take the helm of the Cygnus, or the lift down" : "The Grand Imperarch is speaking" : Fights ? $"Beat {pont.who.name}" : pont.who == Double ? "Thomas Hawthorne is on the bridge" : "Tigris is waiting";
                if (save.station.cygnusTaken) return "The Cygnus is yours  \u00b7  her decks are empty";
                return Cleared < cave.floor ? "Find the lift up, and beat the officer who holds it" : cave.floor + 1 == Cygnus.Bridge ? "Take the lift to the bridge" : "Take the lift up";
            }
        }

        /// <summary>A soldier for a deck, dressed and armed.</summary>
        (PrologueActor body, string name, bool woman) Enlists(MarsBeasts.Sort sort, int number)
        {
            if (cave.house)
            {
                // Of the Federation, in its blue and gold
                bool she = number % 3 == 1;
                string called = "House " + number;
                if (throned)
                {
                    var theirs = Loyalists.Soldier(number, pont?.level ?? 40, catalog);
                    var its = PrologueActor.Cast(called, theirs.look, catalog, inside);
                    its.Wield(sort.arms);
                    return (its, Speech.Name(theirs.look.callsign), theirs.look.gender == Gender.Female);
                }
                var one = PrologueActor.Cast(called, catalog.Soldier(called, SpeciesCatalog.Federation, number % 2 == 0, she ? Gender.Female : Gender.Male), catalog, inside);
                one.Wield(sort.arms);
                return (one, called, she);
            }
            var s = Loyalists.Soldier(number, cave.camp ? cave.bastion.level : Cygnus.LevelOf(cave.floor), catalog);
            string name = Speech.Name(s.look.callsign);
            var body = PrologueActor.Cast(name, s.look, catalog, inside);
            body.Wield(sort.arms);
            return (body, name, s.look.gender == Gender.Female);
        }

        // ------------------------------------------------------------ those who kneel

        float stalked;
        /// <summary>The one of a kind who was made on these decks and is still on them, or null.</summary>
        Risen Hunts_(Cygnus.Anointed who) => Reborn.Hunter(save.station, who.id) is Risen one && one.at == Reborn.Ship ? one : null;

        /// <summary>Whoever was anointed is somewhere on these decks, and picks the moment.</summary>
        void Chased(float dt)
        {
            if (scripted || beasts.Hunter != null || (stalked -= dt) > 0f) return;
            if (beasts.Nearest(feet, 14f) != null || vigour < MostVigour * 0.5f) { stalked = 5f; return; }
            stalked = 80f;
            var both = new List<Cygnus.Anointed>();
            foreach (var w in new[] { Cygnus.Pontifex, Cygnus.Sister }) if (Hunts_(w) != null) both.Add(w);
            if (both.Count == 0) return;
            var who = both[Random.Range(0, both.Count)];
            var made = Hunts_(who);
            if (!(CompanionFile.Get(made.id)?.Look(catalog) is WandererLook look)) return;
            var body = PrologueActor.Cast(who.name, look, catalog, inside);
            body.Wield(who.arms);
            var one = beasts.Hunts(body, who, made.kills, feet);
            one.name = made.name; one.level = made.level;
            facingOff = one;
            Sound(warp, 0.6f, 0.5f);
            ui.Notice("SOMEBODY YOU MADE", one.name.ToUpperInvariant(), 4f, $"{who.name}  \u00b7  LV {one.level}  \u00b7  {(made.kills > 0 ? "Stronger than the last time" : who.woman ? "She has come for you" : "He has come for you")}");
            party?.Hush();
            ui.Speak(one.name.ToUpperInvariant(), who.made);
        }

        /// <summary>The player has gone down. If one of the anointed was there, they take something from it.</summary>
        void Overcome()
        {
            if (!(beasts?.Hunter is MarsBeasts.One one) || !MarsBeasts.Awake(one)) return;
            if (Hunts_(one.hunter) is Risen made) { Reborn.Wins(made); ui.Gain($"{one.name} has grown stronger  \u00b7  level {made.level}"); }
            facingOff = null;
            beasts.Vanish(one);
            stalked = 70f;
            Snapshot();
        }

        /// <summary>Anointed, finished or let be; and one who was anointed before comes along, dies or goes.</summary>
        IEnumerator Judges(MarsBeasts.One one)
        {
            scripted = staged = true;
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.Letterbox(true);
            folk.EndDuel();
            party?.Hush(true);
            var body = one.body as Trooper;
            Vector3 at = one.body.at;
            regards = at;
            var way = new Vector3(feet.x - at.x, 0f, feet.z - at.z);
            way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.back;
            var side = Vector3.Cross(Vector3.up, way);
            one.body.heading = Direction(new Vector2(way.x, way.z));
            string him = one.woman ? "her" : "him";
            var kind = one.hunter ?? (one.woman ? Cygnus.Sister : Cygnus.Pontifex);
            var made = one.hunter != null ? Hunts_(kind) : null;
            int chosen = -1;
            if (one.hunter != null)
                folk.Ask($"Decide {(one.woman ? "her" : "his")} fate", kind.light, $"{one.name}  \u00b7  {kind.name}  \u00b7  Level {one.level}", kind.kneels, ($"Rise, and come with me.", () => chosen = 0), ($"Kill {him}.", () => chosen = 1), ($"Let {him} go.", () => chosen = 2));
            else
            {
                var other = Reborn.Hunter(save.station, kind.id);
                bool can = other == null;
                var says = new List<(string, Action)>();
                if (can) says.Add(($"Anoint {him}. ({kind.name})", () => chosen = 0));
                says.Add(($"Finish {him}.", () => chosen = 1));
                says.Add(($"Leave {him} there.", () => chosen = 2));
                folk.Ask($"Decide what becomes of {him}", kind.light, $"{one.name}  \u00b7  Terra Imperia", can ? "Whatever you are going to do, do it." : $"Whatever you are going to do, do it. ({other.name}, the {kind.name} you made, is still after you.)", says.ToArray());
            }
            for (float t = 0f; chosen < 0; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                Holds(dt);
                body?.Does(one, dt); one.body.Pose(dt, true);
                Shoots(at + way * (3.1f - 0.04f * Mathf.Min(t, 12f)) + side * 1.5f + new Vector3(0f, 1.5f, 0f), at + new Vector3(0f, 0.95f, 0f), 40f);
                yield return null;
                if (cave == null) yield break;
            }
            folk.StopTalking();
            yield return null;
            if (chosen == 0)
            {
                // Light first, and then nobody kneels there any more
                Sound(warp, 0.8f, 0.6f); Sound(ping, 0.6f, 0.5f);
                var glow = Streak.Begin(inside, kind.light, Streak.Kind.Ball, "Anointed");
                for (float t = 0f; t < 1.5f; t += Time.deltaTime)
                {
                    float dt = Mathf.Min(Time.deltaTime, 0.05f), u = t / 1.5f;
                    Holds(dt);
                    one.body.Pose(dt, true);
                    glow.Around(inside.TransformPoint(at + new Vector3(0f, 1.1f, 0f)), 0.6f + 3.4f * u * u, 0.4f + 1.4f * u);
                    Shoots(at + way * 3f + side * 1.5f + new Vector3(0f, 1.4f, 0f), at + new Vector3(0f, 1.0f, 0f), 40f - 6f * u);
                    yield return null;
                    if (cave == null) yield break;
                }
                Destroy(glow.gameObject);
                float yaw = one.body.heading;
                beasts.Vanish(one);
                folk.Flare();
                if (one.hunter != null)
                {
                    Reborn.Joins(save, made);
                    var had = new List<Vector3>();
                    foreach (var m in allies) had.Add(m.who.who.at);
                    var who = party.Join(made.id, at, yaw);
                    Allies();
                    for (int i = 0; i < allies.Count && i < had.Count; i++) allies[i].who.who.Put(had[i], 0f);
                    who?.who.Put(at, yaw);
                    ui.Notice(made.name.ToUpperInvariant(), "JOINS YOUR CREW", 5.5f, $"{kind.name}  \u00b7  As the anointing demands");
                }
                else
                {
                    // They keep the name that they had
                    made = Reborn.Makes(save, kind.id, one.name.Replace("Centurion ", "").Replace("Praetorian ", ""), Reborn.Ship);
                    stalked = Random.Range(45f, 80f);
                    ui.Notice($"{made.name.ToUpperInvariant()} GETS UP AGAIN", kind.name.ToUpperInvariant(), 5.5f, $"{(kind.woman ? "She" : "He")} will come for you, somewhere on these decks");
                }
            }
            else if (chosen == 1)
            {
                if (made != null) Reborn.Ends(save, made);
                walker.Wield(camping?.InHand);
                walker.Attack();
                Sound(swing, 0.8f, 0.8f);
                beasts.Finish(one);
            }
            else if (one.hunter != null) { if (made != null) Reborn.Ends(save, made); Sound(warp, 0.5f, 1.4f); beasts.Vanish(one); ui.Notice(one.name.ToUpperInvariant(), "GOES THEIR OWN WAY", 4.5f, "Nobody has ever let one of them go"); }
            else one.left = true;
            staged = scripted = false;
            ui.Letterbox(false);
            doing = Doing.Walks;
            placed = false;
            Snapshot();
        }

        // ------------------------------------------------------------ the bridge

        /// <summary>The Grand Imperarch as the screens show him, as tall as the window.</summary>
        PrologueActor ghost_;
        Light ghostly;
        AudioClip wrongEnemy;

        WandererLook Person_(string person, int stand, string name) => catalog.Person(person) != null ? new WandererLook { callsign = name, species = Species.Human, gender = person == "Tigris" ? Gender.Female : Gender.Male, person = person, cloak = person == "Tigris" ? (Color?)null : WandererLook.Imperial } : Loyalists.Soldier(stand, 20, catalog).look;

        /// <summary>The bridge has been put up, and whoever is on it now stands there. A deck needs nothing of this.</summary>
        void Mans()
        {
            if (!cave.throne) return;
            Kindles();
            hisSaid = false;
            if (!save.station.cygnusTaken) Stands(save.station.cygnusFake ? Spy : Double);
        }

        void Stands(Rival who)
        {
            int level = who == Double ? 1 : Mathf.Max(22, save.growth.Level);
            pont = who == Double ? new Pont { who = who, level = level, hard = 0.14f, most = 1000f }
                // A little more of everything than James Brown has
                : new Pont { who = who, level = level, hard = 0.96f + 0.012f * (level - 18), most = 4700f * Levels.Might(level - 15) };
            pont.health = pont.most;
            pont.actor = PrologueActor.Cast(who.name, who == Double ? Person_("ThomasHawthorne", 2, "THOMAS HAWTHORNE") : Person_("Tigris", 1, "TIGRIS"), catalog, inside);
            if (who == Spy) pont.actor.Body.WearCape(false);
            pont.actor.pace = 0f;
            pont.actor.Wield(who.arms);
            Awaits();
        }

        /// <summary>From the moment that they face each other on this bridge there is one piece of music.</summary>
        void Plays_()
        {
            wrongEnemy ??= Resources.Load<AudioClip>("Cygnus/The_Wrong_Enemy");
            if (wrongEnemy == null) return;
            AudioDirector.Instance?.Haunt(wrongEnemy, 0.8f);
            AudioDirector.Instance?.FadeMusic(0.72f, 0.6f);
        }

        /// <summary>That deck is gone, and with it whatever was put on the bridge.</summary>
        void Quietens()
        {
            if (!cave.throne) return;
            AudioDirector.Instance?.Unhaunt();
            ghost_ = null; ghostly = null;
        }

        /// <summary>He has a good deal to say before he draws. Once for all: the second time he is shorter.</summary>
        IEnumerator Debates()
        {
            if (hisSaid) yield break;
            if (save.station.cygnusHeard) { if (!skipped_) yield return Growls(Cygnus.Again, Around_him(0)); }
            else
            {
                bool human = save.look.species == Species.Human;
                var lines = new[] { Cygnus.Decks_, human ? Cygnus.Human : Cygnus.Alien, Cygnus.Window, save.station.jamesSpared ? Cygnus.JamesLives : Cygnus.JamesDied, Cygnus.Hak };
                for (int i = 0; i < lines.Length && !skipped_; i++) { yield return Growls(lines[i], Around_him(new[] { 0, 3, 2, 0, 1 }[i])); if (pont == null) yield break; }
                if (!skipped_)
                {
                    folk.Hush();
                    folk.Skip(false);
                    int said = -1;
                    var says = new (string, Action)[Cygnus.Replies.Length];
                    for (int i = 0; i < says.Length; i++) { int n = i; says[i] = (Cygnus.Replies[i].say, () => said = n); }
                    folk.Ask("Thomas Hawthorne", Double.light, Double.title, lines[lines.Length - 1].text, says);
                    var film = Around_him(1);
                    for (float t = 0f; said < 0; t += Time.deltaTime) { Holds(Mathf.Min(Time.deltaTime, 0.05f)); film(Mathf.Min(t, 12f), 12f); yield return null; if (pont == null) yield break; }
                    folk.StopTalking();
                    folk.Skip(true);
                    yield return null;
                    yield return Growls(Cygnus.Replies[said].back, Around_him(0));
                    if (pont != null && !skipped_) yield return Growls(Cygnus.Enough, Around_him(2));
                }
                if (pont == null) yield break;
                save.station.cygnusHeard = true;
            }
            if (pont != null) Roars(Cygnus.FakeBegins);
        }

        /// <summary>He goes down, and his face goes out. What kneels there is a soldier with a collar round his neck; and then the screens come on.</summary>
        IEnumerator Unmasked()
        {
            yield return Sinks(false);
            if (pont == null) yield break;
            Vector3 at = pont.at, way = toMe, side = Vector3.Cross(Vector3.up, -way);
            folk.Hush();
            skipped_ = false;
            // In the middle of the bar
            AudioDirector.Instance?.FadeMusic(0f, 0.01f);
            Sound(zap, 0.9f, 0.4f);
            var mask = pont.actor;
            var face = PrologueActor.Cast("The soldier", Loyalists.Soldier(2, 8, catalog).look, catalog, inside);
            face.pace = 0f; face.kneel = 1f; face.headPitch = 6f; face.hunch = 20f;
            for (float t = 0f; t < 2.2f; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                // More and more of the one below
                bool real_ = t > 1.7f || Mathf.PerlinNoise(t * 17f, 0.3f) < t / 1.7f;
                if (mask.Body.gameObject.activeSelf == real_) { mask.Body.gameObject.SetActive(!real_); if (t < 1.7f) Sound(zap, 0.25f, 1.6f); }
                face.Body.gameObject.SetActive(real_);
                face.ground = at; face.yaw = pont.yaw; face.Pose(dt);
                veil_.Around(inside.TransformPoint(at + new Vector3(0f, 1.05f, 0f)), 0.7f, real_ ? 0f : 0.7f);
                Holds(dt);
                Shoots(at + way * (1.9f - 0.15f * t) + side * 0.5f + new Vector3(0f, 1.05f, 0f), at + new Vector3(0f, 1.1f, 0f), 34f);
                yield return null;
                if (pont == null) yield break;
            }
            veil_.Hide();
            Destroy(mask.gameObject);
            pont.actor = face;
            folk.Skip(true);
            face.headPitch = -6f;
            yield return Growls(Cygnus.Soldier, Around_him(2), "THE SOLDIER", face);
            if (pont == null) yield break;

            Projects(true);
            const string Him = "THOMAS HAWTHORNE";
            int shot = 0;
            foreach (var line in Cygnus.Before) { if (skipped_) break; yield return Growls(line, Before_him(shot++, at), Him, ghost_); if (pont == null) yield break; }
            // The collar
            Sound(beep, 0.9f, 1.7f);
            corpse = face; pont = null;
            for (float t = 0f; t < (skipped_ ? 0.3f : 2.4f); t += Time.deltaTime)
            {
                if (t > 0.25f && t - Time.deltaTime <= 0.25f) { Sound(zap, 0.8f, 0.7f); Sound(thud, 0.8f, 0.6f); }
                Drops_(Mathf.Clamp01((t - 0.3f) / 1.1f));
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(at + way * 2.6f + side * 1.9f + new Vector3(0f, 0.7f, 0f), at + new Vector3(0f, 0.7f, 0f), 40f);
                yield return null;
                if (cave == null) yield break;
            }
            Drops_(1f);
            void Drops_(float u) { corpse.kneel = 1f - Mathf.Clamp01(u * 2f); corpse.pace = -1f; corpse.collapse = Mathf.Lerp(0.45f, 1f, u); corpse.hunch = corpse.headPitch = 0f; corpse.ground = at; }

            var rest = new List<Crypt.Line>(Cygnus.Address) { save.station.jamesSpared ? Cygnus.OfJames : Cygnus.OfJamesDead };
            rest.AddRange(Cygnus.After);
            foreach (var line in rest) { if (skipped_) break; yield return Growls(line, Before_him(shot++, at), Him, ghost_); if (cave == null) yield break; }
            folk.Hush();
            folk.Skip(false);
            Projects(false);
            Sound(thud, 1f, 0.4f);
            save.station.cygnusFake = true;
            Told_("cygnus.fake", 300f);
            Snapshot();
            ui.Notice("", "SOL HAS FALLEN", 3.8f, "");
            var eye = feet + way * 5f - side * 3f + new Vector3(0f, 1.2f, 0f);
            for (float t = 0f; t < 4.2f; t += Time.deltaTime)
            {
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(eye + new Vector3(0f, 0.12f * t, 0f), feet + new Vector3(0f, 1.2f, 0f), 48f);
                yield return null;
                if (cave == null) yield break;
            }
            yield return Appears();
        }

        /// <summary>The camera while the Grand Imperarch speaks: up at him, close, over his shoulder down at them, and at who lies there.</summary>
        Action<float, float> Before_him(int shot, Vector3 at)
        {
            Vector3 face = Ghost + new Vector3(0f, 5.0f, 0f), me_ = feet, back = new Vector3(me_.x - Ghost.x, 0f, me_.z - Ghost.z).normalized, side = Vector3.Cross(Vector3.up, back);
            return (shot % 4) switch
            {
                0 => (t, _) => Shoots(me_ + back * (4.6f - 0.1f * t) + side * 1.8f + new Vector3(0f, 1.1f, 0f), Ghost + new Vector3(0f, 3.6f, 0f), 50f),
                1 => (t, _) => Shoots(face + back * (6.4f - 0.12f * t) + side * 1.2f + new Vector3(0f, -0.8f, 0f), face, 36f),
                2 => (t, _) => Shoots(face - back * 0.6f + side * (2.6f - 0.04f * t) + new Vector3(0f, 1.0f, 0f), me_ + new Vector3(0f, 1.0f, 0f), 34f),
                _ => (t, _) => Shoots(face + back * (3.6f - 0.08f * t) - side * 0.7f + new Vector3(0f, -0.3f, 0f), face, 30f)
            };
        }

        static readonly Vector3 Ghost = Cavern.Seat + new Vector3(0f, 2.2f, 4.0f);

        /// <summary>All the screens at once, and he himself in front of the window; or nothing but black.</summary>
        void Projects(bool on)
        {
            cavern.Wakes(on);
            if (!on)
            {
                if (ghost_ != null) Destroy(ghost_.gameObject);
                if (ghostly != null) Destroy(ghostly.gameObject);
                ghost_ = null; ghostly = null;
                return;
            }
            Sound(warp, 0.5f, 0.4f); Sound(beep, 0.6f, 0.6f);
            ghost_ = PrologueActor.Cast("The Grand Imperarch", Person_("ThomasHawthorne", 2, "THOMAS HAWTHORNE"), catalog, inside);
            ghost_.transform.localScale = Vector3.one * 3f;
            ghost_.pace = 0f;
            ghost_.ground = Ghost;
            ghost_.yaw = 180f;
            ghostly = new GameObject("The screens").AddComponent<Light>();
            ghostly.transform.SetParent(inside, false);
            ghostly.transform.localPosition = Ghost + new Vector3(0f, 5.5f, -5f);
            ghostly.type = LightType.Point; ghostly.color = new Color(1f, 0.42f, 0.38f); ghostly.range = 22f; ghostly.intensity = 5f; ghostly.shadows = LightShadows.None;
        }

        // ------------------------------------------------------------ Tigris

        /// <summary>The screens have gone black, and somebody has been standing there all the time.</summary>
        IEnumerator Appears()
        {
            var ahead = new Vector3(Ghost.x - feet.x, 0f, Ghost.z - feet.z).normalized;
            Stands(Spy);
            // Never in the chair, and never in front of a wall
            var at = cave.Inside(feet + ahead * ((Ghost - feet).magnitude > 16f ? 6.5f : -6.5f), 0.7f);
            pont.at = at;
            pont.yaw = Direction(Flat(feet) - Flat(at));
            pont.actor.Body.gameObject.SetActive(false);
            regards = at;
            Sound(warp, 0.8f, 1.3f);
            Plays_();
            for (float t = 0f; t < 1.1f; t += Time.deltaTime)
            {
                veil_.Around(inside.TransformPoint(at + new Vector3(0f, 1.2f, 0f)), 2.6f * Mathf.Sin(Mathf.Clamp01(t / 1.1f) * Mathf.PI), 1.3f);
                if (t > 0.5f && !pont.actor.Body.gameObject.activeSelf) { pont.actor.Body.gameObject.SetActive(true); impacts.Hit(pont.Chest, Vector3.up, Void_, 1f); }
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                var back = (feet - at).normalized;
                Shoots(feet + back * 2.4f + Vector3.Cross(Vector3.up, back) * 1.1f + new Vector3(0f, 1.8f, 0f), at + new Vector3(0f, 1.2f, 0f), 44f);
                yield return null;
                if (pont == null) yield break;
            }
            veil_.Hide();
            skipped_ = false;
            folk.Skip(true);
            yield return Growls(Cygnus.TigrisBegins, Around_him(0));
            if (pont == null) yield break;
            hisSaid = true;
            Squares();
        }

        /// <summary>She is let go, and nobody sees her leave.</summary>
        IEnumerator Vanishes(Vector3 way)
        {
            var a = pont.actor;
            folk.Skip(true);
            var film = Around_him(0);
            yield return Growls(Cygnus.TigrisSpared, (t, l) => { float up = 1f - Mathf.SmoothStep(0f, 1f, (t - 1.2f) / 1.4f); a.kneel = up; a.headPitch = 18f * up; a.hunch = 14f * up; film(t, l); });
            if (pont == null) yield break;
            a.kneel = a.headPitch = a.hunch = 0f;
            folk.Hush();
            folk.Skip(false);
            Vector3 at = pont.at;
            Sound(warp, 0.7f, 1.4f);
            for (float t = 0f; t < 0.9f; t += Time.deltaTime)
            {
                if (t > 0.4f && pont != null) { Destroy(a.gameObject); pont = null; }
                veil_.Around(inside.TransformPoint(at + new Vector3(0f, 1.2f, 0f)), 2.4f * Mathf.Sin(t / 0.9f * Mathf.PI), 1.2f);
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                yield return null;
                if (cave == null) yield break;
            }
            veil_.Hide();
            Decides(true);
            ui.Notice(Spy.Caps, "IS GONE", 5.5f, "Every ear she has in Sol hears for you now");
        }

        /// <summary>She is dealt with, one way or the other, and there is nobody left aboard who could say no.</summary>
        void Decides(bool mercy)
        {
            Settles_();
            AudioDirector.Instance?.FadeMusic(0f, 3f);
            save.station.cygnusTaken = true;
            hangar.Grants(Decks.Cygnus);
            Told_("cygnus", 1200f);
            bool counts = Fate.Choose(save.station, Fate.Tigris, mercy);
            Snapshot();
            StartCoroutine(Yours_(mercy, counts));
        }

        IEnumerator Yours_(bool mercy, bool counts)
        {
            for (float t = 0f; t < 5.8f; t += Time.deltaTime) yield return null;
            if (leaving) yield break;
            Sound(ping, 0.5f, 0.6f);
            ui.Notice("MAIN QUEST COMPLETE", "THE CYGNUS TERRA IMPERIUS IS YOURS", 6f, "Take her helm, or find her in your hangar at any station");
            yield return Judged(mercy ? Cygnus.OfMercy : Cygnus.OfDeath, mercy ? 6f : 0f, counts);
            yield return Reminds(9f);
        }
    }
}
