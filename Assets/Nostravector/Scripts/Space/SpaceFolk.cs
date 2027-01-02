using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The people of space, in the stations and in the towns of the worlds. They are the same kind of people as on Earth, so one can talk to
    /// them about the same things, spar with them, help them or rob them; residents who have a base up here are among them. How the
    /// player fights is in SpaceFence.cs, who lives where in Populace.cs.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>How many people stand about in a hall or on a square, and on a phone.</summary>
        static int Passing => PhoneGraphics.Sparing || Mobile.On ? 3 : 8;
        static int Living => PhoneGraphics.Sparing || Mobile.On ? 4 : 9;
        const float Reach = 2.6f;

        FrontierView folk;
        FolkSpeech words;
        Speech own;
        Texting texting;
        ResidentLives lives;
        ResidentCrowd crowd;
        Bout bout;
        Ambush ambush;
        readonly Fighter me = new Fighter();
        ResidentAgent talkingTo;
        float hushed = -9f, metAt, learntAt;
        bool learnt;
        readonly Dictionary<string, float> settled = new Dictionary<string, float>();
        readonly List<ResidentAgent> everybody = new List<ResidentAgent>();
        readonly System.Random luck = new System.Random();

        /// <summary>What residents say in a station. Half of it is about living there.</summary>
        class Aloft : Speech
        {
            public Aloft(string lines, string callsign) : base(lines, callsign, "space") { }
            public override string Muse(Resident who, Personality mind) => Random.value < 0.5f ? Of("up", place, who, mind) : base.Muse(who, mind);
            public override string Say(string kind, Resident who, Personality mind, string other = null) => base.Say(kind == "toPlayer" ? "up.toPlayer" : kind, who, mind, other);
        }

        /// <summary>Somebody of this place: where they stay, and what they have to say if that is their own.</summary>
        class Dweller { public Resident who; public Vector2 at; public float roam; public float? post; public string[] lines; public int said; public Town town; public bool cape; /* dances all the time, and stays in the apartment */ public Metropolis metro; public bool dances, guest; }
        readonly List<Dweller> locals = new List<Dweller>();
        /// <summary>How many the crowd holds elsewhere. In Archiostal there are more of them.</summary>
        int busy_;
        Dweller Known(ResidentAgent a) => locals.Find(l => l.who == a.who);

        void OpenFolk(VisualElement root)
        {
            string lines = Resources.Load<TextAsset>("ResidentLines").text;
            words = new FolkSpeech(lines, Resources.Load<TextAsset>("FolkLines").text).With(Resources.Load<TextAsset>("SpaceLines").text);
            own = words.residents = new Aloft(lines, save.look.callsign);
            texting = new Texting(lines, Resources.Load<TextAsset>("PhoneLines").text, save.look.callsign);
            lives = new ResidentLives(save.residents, save.works, save.guild);
            Residents.PlayerLevel = save.growth.Level;
            var guest = root.Q("folk");
            folk = new FrontierView(guest, 0);
            folk.Guest(guest);
            folk.Cancelled += () => { if (attends) { if (answer == null && Time.unscaledTime - askedAt > 0.3f) answer = false; } else if (talkingTo != null) StopTalking(); else if (folk.Sheet.Open) Stow(); else if (folk.MapOpen) Folds(); };
            folk.MapChanged += Chart;
            // Over the picture and under the black
            if (guest.parent != null) guest.PlaceBehind(guest.parent.Q("fader"));

            bout = new Bout((_, to) => Bars(to), me, folk, save.belongings, save.growth, () => quarrel != null ? null : duels_ ? CompanionFile.Get("nico").arms : save.belongings.InHand, (clip, loud) => Sound(clip, loud));
            crowd = new GameObject("People").AddComponent<ResidentCrowd>();
            crowd.scattered = true;
            crowd.digs = false;
            crowd.lost = 200f;
            crowd.Present = _ => Present();
            crowd.Must = r => revels.Has(r) || lodging.Of(r) != null || Rents(r) || locals.Exists(l => l.who == r && l.post.HasValue);
            crowd.Post = a => decks != null && HandOf(a.who) is Hand h ? h.does == Hand.Does.Stays ? h.place.spots[h.spot].face : a.yaw : Known(a)?.post;
            crowd.Led = Strolls;
            crowd.Solid = p => Clear(p, true);
            crowd.Fire = p => haunt?.town == null || Braving || doing != Doing.Ashore ? null : haunt.town.Evening(p, 24f);
            crowd.Route = (from, to) => haunt?.town == null || doing != Doing.Ashore ? to : haunt.town.Through(from, to);
            crowd.Room = p => haunt?.town != null && doing == Doing.Ashore && haunt.town.Indoor(p);
            crowd.Open = p => (Clear(p, true) - p).sqrMagnitude < 0.01f;
            crowd.Beamed = (a, here) => { if (decks == null && Time.time - metAt > 6f) Beam.Flash(a.actor.ground); };
            crowd.Dressed = a => { if (Known(a)?.cape == true) a.actor.Body.WearCape(true); };
            crowd.Said += (a, text) => { if ((a.at - crowd.Player).magnitude < 16f) folk.Log(a, text); };
            crowd.Begin(catalog, Footing, words, Mathf.Max(Living, Passing + 10));
            busy_ = Mathf.Max(Living, Passing + 10);
            ambush = new Ambush(bout, save, catalog, own, Footing)
            {
                Player = () => feet,
                Calm = () => cave == null && decks == null && !save.station.Campaign && doing is Doing.Walks or Doing.Ashore && talkingTo == null && !attends && !leaving && !pause.Open && !ui.SheetOpen && !ui.MapOpen && !Pocketed && !airborne && !swims && black < 0.01f && Time.time - metAt > 25f,
                Busy = r => talkingTo?.who == r || lives.Follows(r),
                Find = r => crowd.Around.Find(a => a.who == r && (a.at - crowd.Player).magnitude < 60f) is ResidentAgent a ? (crowd, a) : band.Around.Find(a => a.who == r) is ResidentAgent b ? (band, b) : ((ResidentCrowd, ResidentAgent)?)null,
                // Hawthorne's people go where Humans are
                Patrolled = () => heavens.system.id == "sol" || Populace.Majority(inside != null ? heavens.station.realm : on != null ? Populace.Realm(on.world) : "") == Species.Human,
                Tell = (small, big) => ui.Notice(small, big, 5f),
                Begun = () => { wished = dodged = 0f; },
                Settled = Beaten
            };
            ambush.pack.Solid = crowd.Solid;
            ambush.pack.Open = crowd.Open;
            ambush.pack.Others = crowd;
            ambush.pack.Said += (a, text) => folk.Log(a, text);
            OpenBand();
            OpenCrew();
            Idols();
            OpenRevels();
            crowd.gameObject.SetActive(false);
            ambush.pack.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------ who is here

        /// <summary>How high the floor or the ground is there.</summary>
        float Footing(float x, float z) => cave != null || decks != null ? 0f : inside != null ? Within(new Vector3(x, 0f, z), 0.4f).y : haunt?.on != null ? Floor_(x, z) : on != null ? Onto(new Vector3(x, 0f, z)).at.y : 0f;
        float Floor_(float x, float z) { float h = haunt.world.Height(x, z); return Mathf.Max(h, haunt.town.Top(x, z, h + 0.6f)); }

        /// <summary>Out of whatever stands there.</summary>
        Vector3 Clear(Vector3 p, bool theirs)
        {
            if (cave != null) { float up = p.y; p = cave.Inside(p, 0.4f); p.y = up; return p; }
            if (decks != null) { float up = p.y; p = decks.Inside(deck, p, 0.34f); p.y = up; return p; }
            if (inside == null)
            {
                p = AroundHouses(p, 0.45f);
                if (haunt == null || haunt.on == null) return p;
                // Nor through the walls of whatever the player has built
                float y = p.y;
                p.y = Footing(p.x, p.z);
                p = haunt.town.Around(p);
                p.y = y;
                return p;
            }
            // Those who work behind a desk come out from behind it, and go back there
            if (theirs && p.z < -45.4f) foreach (var d in SpaceStation.Desks) if (Mathf.Abs(p.x - d.x) < 3.6f) { p.z = Mathf.Max(p.z, d.z - 1f); p.y = SpaceStation.Terrace; return p; }
            return Within(AroundCabins(p, 0.45f), 0.45f);
        }

        /// <summary>True when nobody can go there in a fight: deep water, or a wall of rock.</summary>
        bool Bars(Vector3 to)
        {
            if (inside != null || on == null) return false;
            var (at, _, high) = Onto(to);
            return on.relief.wet && high < -0.4f || Mathf.Abs(at.y - to.y) > 2.4f;
        }

        /// <summary>Somebody has just come into a hall, or stepped out onto a world.</summary>
        void Meet()
        {
            metAt = Time.time;
            locals.Clear();
            crowd.gameObject.SetActive(true);
            ambush.pack.gameObject.SetActive(true);
            crowd.MoveTo(Vector2.zero, true);
            band.gameObject.SetActive(true);
            band.MoveTo(Vector2.zero, true);
            hands.gameObject.SetActive(true);
            hands.MoveTo(Vector2.zero, true);
            me.actor = walker;
            walker.Body.Darken(Morals.Dusk(save.standing.at));
            going = Vector2.zero;
            if (cave != null) words.place = own.place = cave.nest ? Outpost.Name : cave.camp ? "the base" : cave.aboard ? "the " + Cygnus.Name : cave.deep ? "the research station" : cave.house ? "the House of Commons" : cave.hold ? "the hold" : Tower ? "the Bastion of Carax" : cave.pinnacle ? "the needle" : Olympus.Name;
            else if (decks != null) words.place = own.place = "the " + Ship.name;
            else if (inside != null) { words.place = own.place = heavens.station.name; words.where = heavens.station.kind == SpaceStation.Kind.Den ? "at.den" : "at.station"; Aboard(); }
            else { words.place = own.place = on.world.name; words.where = Populace.Talk(Populace.Realm(on.world)); }
            Joins();
        }

        /// <summary>And is gone again. Before anything of the place is taken away.</summary>
        void Unmeet()
        {
            if (crowd == null) return;
            talkingTo = null;
            folk.StopTalking();
            bout.Stop(null);
            ambush.Leave();
            Disbands();
            Parts();
            hands.MoveTo(Vector2.zero, true);
            hands.gameObject.SetActive(false);
            crowd.MoveTo(Vector2.zero, true);
            band.MoveTo(Vector2.zero, true);
            band.gameObject.SetActive(false);
            crowd.gameObject.SetActive(false);
            ambush.pack.gameObject.SetActive(false);
            locals.Clear();
            folk.Tick(0f, 0f, everybodyGone, 0, null, view, false);
        }
        static readonly List<ResidentAgent> everybodyGone = new List<ResidentAgent>();

        static readonly string[] Posts = { "a ship dealer", "a trader in ore and cells", "a courier", "a hangar master" }, PostLines = { "desk.dealer", "desk.trader", "desk.courier", "desk.master" };

        /// <summary>Everybody who belongs into this hall today, apart from the residents who come and go.</summary>
        void Aboard()
        {
            var s = heavens.station;
            bool lair_ = s.kind == SpaceStation.Kind.Den;
            string realm = lair_ ? null : s.realm, here_ = $"dock.{s.system.id}.{s.id}";
            for (int i = 0; i < 4; i++)
            {
                var who = Populace.Somebody(realm, $"{here_}.desk.{i}", i + s.seed % 2, words, catalog);
                who.trade = lair_ ? "a fence" : Posts[i];
                locals.Add(new Dweller { who = who, at = new Vector2(SpaceStation.Desks[i].x + 0.6f, SpaceStation.Desks[i].z - 0.5f), roam = 0.05f, post = 0f, lines = words.Words(lair_ || i == 0 && s.Sold.Length == 0 ? "desk.fence" : PostLines[i]) });
            }
            // Those who fled with them never go far from the Nostra
            foreach (var (id, x, z, turn) in new[] { ("orion", -9.4f, -8f, 60f), ("nico", -11.0f, -6f, 100f) })
            {
                if (!save.station.fled && real || save.station.nostraLost) break;
                // Whoever travels with the player walks beside them
                if (Mates.Any(m => m.id == id) || id == "orion" && save.station.OrionAway) continue;
                var file = CompanionFile.Get(id);
                if (!(file?.Look(catalog) is WandererLook look)) continue;
                look.callsign = file.name.ToUpperInvariant();
                locals.Add(new Dweller
                {
                    who = new Stranger { id = id, look = look, trade = id == "orion" ? "a veteran of the Federation" : "a sharpshooter from Ad-Nostra", rank = file.level, held = string.IsNullOrEmpty(file.arms) ? null : file.arms },
                    at = new Vector2(SpaceStation.Own.x + x, SpaceStation.Own.z + z), roam = 0.05f, post = turn, lines = id == "orion" ? OrionSays : NicoSays, cape = id == "orion"
                });
            }
            string today = $"{here_}.{DateTime.UtcNow.DayOfYear}";
            for (int i = 0; i < Passing; i++)
            {
                string id = $"{today}.{i}";
                float H(string key) => Residents.Hash($"{id}|{key}");
                var at = i % 3 == 0 ? new Vector2(H("x") * 60f - 30f, -41f) : i % 3 == 1 ? new Vector2((H("side") < 0.5f ? -1f : 1f) * 11.5f, 12f + H("z") * 58f) : new Vector2(H("x") * 44f - 22f, -26f + H("z") * 3f);
                locals.Add(new Dweller { who = Populace.Somebody(realm, id, i + s.seed % 5, words, catalog), at = at, roam = 9f });
            }
            Peoples();
        }

        /// <summary>On a square: whoever lives in the towns nearby. Called every other second.</summary>
        void Townsfolk()
        {
            for (int i = locals.Count - 1; i >= 0; i--) if (locals[i].metro == null && (!towns.Contains(locals[i].town) || Away(locals[i].town) > 170f)) locals.RemoveAt(i);
            foreach (var t in towns)
            {
                if (Away(t) > 130f || locals.Exists(l => l.town == t)) continue;
                int many = Mathf.Min(Living, t.plan.plots.Count + 3);
                for (int i = 0; i < many; i++)
                {
                    string id = $"town.{t.plan.id}.{i}";
                    float round = (i + 0.6f * Residents.Hash(id + "|round")) * Mathf.PI * 2f / many, far = 4f + 5f * Residents.Hash(id + "|far");
                    var at = t.root.TransformPoint(new Vector3(Mathf.Sin(round) * far, 0f, Mathf.Cos(round) * far));
                    locals.Add(new Dweller { who = Populace.Somebody(t.plan.realm, id, i + t.plan.seed % 5, words, catalog), at = new Vector2(at.x, at.z), roam = 8.5f, town = t });
                }
            }
        }
        float Away(Town t) => Flat(t.root.position - feet).magnitude;

        List<(Resident, Vector2, float)> Present()
        {
            if (cave != null) return new List<(Resident, Vector2, float)>();
            if (decks != null) return Crowding();
            if (inside == null) { Townsfolk(); Citizenry(); }
            var here_ = locals.Where(l => !ambush.Has(l.who) && Town_(l.who.id) == null && (!Ours.Has(l.who.id) || talkingTo?.who.id == l.who.id && !Ours.Follows(l.who.id))).Where(l => !InPrecincts && l.metro == null || (l.at - new Vector2(feet.x, feet.z)).sqrMagnitude < 46f * 46f).Select(l => (l.who, l.at, l.roam)).ToList();
            if (inside != null)
                foreach (var (who, spot, there) in Tenants)
                    if (there && !ambush.Has(who) && !lives.Follows(who) && !Helps(who)) here_.Add((who, spot, 7f));
            here_.AddRange(AtBase().Where(b => !Helps(b.Item1)));
            here_.AddRange(Boarders());
            if (revels.On)
            {
                here_.RemoveAll(h => revels.Has(h.Item1));
                foreach (var r in revels.Guests) here_.Add((r, Flat(revels.Floor), 2.6f));
            }
            return here_;
        }

        // ------------------------------------------------------------ talking

        void StartTalking(ResidentAgent who)
        {
            talkingTo = who;
            CrowdOf(who).Attend(who);
            var known = Known(who);
            Offer(decks != null && !(who.who is Stranger) && HandOf(who.who) != null ? own.Say("aboard.home", who.who, who.mind) : known?.lines != null ? Next(known) : who.who is Stranger ? words.Say(Random.value < 0.6f ? inside != null ? "board" : "town" : "toPlayer", who.who, who.mind) : own.Say("up.toPlayer", who.who, who.mind));
        }

        static string Next(Dweller who) => who.lines[who.said++ % who.lines.Length];

        void StopTalking() => Farewell((talkingTo.who is Stranger ? words : own).Say("farewell", talkingTo.who, talkingTo.mind));

        void Farewell(string line)
        {
            var from = CrowdOf(talkingTo);
            talkingTo = null;
            hushed = Time.unscaledTime;
            folk.StopTalking();
            from.Dismiss(line);
        }

        void Offer(string line)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            var known = Known(talkingTo);
            var choices = new List<(string, Action)>();
            if (r is Stranger)
            {
                if (known?.lines != null) choices.Add(("Tell me something.", () => Offer(Next(known))));
                else choices.Add(("Who are you?", () => Offer($"{words.Introduce(r, mind)} {words.Work(r, mind)}".Trim())));
                choices.Add(("What is this place like?", () => Offer(words.Here(r, mind))));
                choices.Add(("Where should I go next?", () => Offer(words.Of("spacego", Farther(), r, mind))));
                choices.Add(("Have you heard any news?", () => Offer(words.Say("spacenews", r, mind))));
                choices.Add(("Any advice?", () => Offer(words.Say("spacetip", r, mind))));
                if (!save.phone.Knows(r.id) && r.id != "orion" && r.id != "nico") choices.Add(("Can I have your number?", AskNumber));
            }
            else
            {
                var up = lives.Port(r, DateTime.UtcNow);
                choices.Add(("What are you up to?", () => Offer(own.Say("doing", r, mind))));
                choices.Add(("Tell me about yourself.", () => Offer(own.Introduce(r, mind))));
                if (up != null) choices.Add((up == heavens.station && inside != null ? "Is this your base?" : "Where is your base?", () => Offer(own.Of(up == heavens.station && inside != null ? "up" : "base", up.name, r, mind))));
                choices.Add(("Who are your friends?", () => Offer(lives.OfFriends(own, r, mind))));
                choices.Add(("Where have you been?", () => Offer(lives.OfTravels(own, r, mind))));
                if (Loyalists.Of(r) is var side && side != Cause.None) choices.Add(($"Why {Loyalists.Called(side)}?", () => Offer(Loyalists.Reason(side))));
            }
            OfNature(choices, r, mind);
            if (StayChoice() is (string, Action) stay) choices.Add(stay);
            if (!(r is Stranger) && AtTheirs(r)) choices.Add(("Let\u2019s work on your house.", () => Starts_(r)));
            if (HomeChoice(known) is (string, Action) home) choices.Add(home);
            if (known?.post == null && Town_(r.id) == null && GuildChoice() is (string, Action) join) choices.Add(join);
            choices.Add((Style.Ask(save.belongings, Style.Of(r, mind)), Challenge));
            if (!(r is Stranger) && Reborn.Of(r.look) != null) choices.Add(("I challenge you, and your guard.", DaresThem));
            // One good and one evil way to treat them, once.
            if (!Settled("met." + r.id))
            {
                if (!mind.Is("homeless")) choices.Add(($"Here are {Gift} credits. Get yourself something hot.", GiveThem));
                choices.Add(("Hand over what you carry.", RobThem));
            }
            choices.Add(("Goodbye.", StopTalking));
            talkingTo.actor.Body.Speak(null, line, line.Length * 0.055f);
            folk.Talk(talkingTo, line, choices.ToArray());
        }

        /// <summary>A world or a station within reach that is worth a trip.</summary>
        string Farther()
        {
            var near = Galaxy.Near(heavens.system, 12).ToList();
            var to = near[luck.Next(near.Count)];
            return luck.Next(3) == 0 ? heavens.system.worlds.Where(w => w.kind != "station" && !w.minor).Select(w => w.name).Where(n => on == null || n != on.world.name).OrderBy(_ => luck.Next()).FirstOrDefault() ?? to.name : to.name;
        }

        const int Gift = 50;
        bool Settled(string what) => settled.TryGetValue(what, out float until) && Time.time < until;

        void GiveThem()
        {
            if (space.credits < Gift) { folk.Gain("You have not got that much", false); return; }
            settled["met." + talkingTo.who.id] = Time.time + 600f;
            space.credits -= Gift;
            string name = Speech.Name(talkingTo.who.look.callsign);
            Offer(Kindness.Thanks[Random.Range(0, Kindness.Thanks.Length)]);
            Deed(2, $"Gave {name} {Gift} credits");
        }

        void RobThem()
        {
            var who = talkingTo;
            settled["met." + who.who.id] = Time.time + 600f;
            int much = Random.Range(20, 90);
            string name = Speech.Name(who.who.look.callsign);
            Farewell(own.Own("robbed", who.who, who.mind) ?? (who.who.alignment == Alignment.Villain ? "You\u2019ll regret that." : Kindness.Robbed[Random.Range(0, Kindness.Robbed.Length)]));
            space.credits += much;
            folk.Gain($"+{much} credits");
            Deed(-3, $"Robbed {name}");
        }

        void Deed(int points, string what)
        {
            var before = save.standing.Side;
            foreach (var (text, good) in save.standing.Deed(points, Mates)) folk.Gain(text, good);
            folk.Gain($"{(points > 0 ? "Heroic +" : "Villainous \u2212")}{Mathf.Abs(points)}  \u00b7  {what}", points > 0);
            if (save.standing.Side != before) ui.Notice("YOUR ALIGNMENT", Morals.Rank(save.standing.at), 5f);
            if (walker != null) walker.Body.Darken(Morals.Dusk(save.standing.at));
            Snapshot();
        }

        void AskNumber()
        {
            var (who, mind) = ((Stranger)talkingTo.who, talkingTo.mind);
            save.phone.friends.Add(new Friend { id = who.id, callsign = who.look.callsign, trade = who.trade, met = words.place, species = who.look.species, gender = who.look.gender, alignment = who.alignment, personality = who.personality ?? "" });
            texting.place = words.place;
            save.phone.With(who.id).Add(false, Texting.Fill(texting.Say("text.first", who, mind), "met", words.place), DateTime.UtcNow.AddSeconds(9).Ticks);
            folk.Gain($"{Speech.Name(who.look.callsign)} is in your phone now");
            Offer(texting.Say("text.number", who, mind));
            Snapshot();
        }

        // ------------------------------------------------------------ bouts

        void Challenge()
        {
            var who = talkingTo;
            var from = CrowdOf(who);
            var player = new Resident { id = "player", look = save.look };
            var speech = who.who is Stranger ? words : own;
            Farewell(speech.Exchanged("spar", player, new Personality(player), who.who, who.mind).second);
            wished = dodged = 0f;
            bout.Begin(new FoeInCrowd(from, who, speech, save.look, false, save.belongings.InHand == null));
            ambush.Sparring(who.who);
        }

        /// <summary>What it brings to beat Terra Imperia off, and what it costs not to.</summary>
        void Beaten(bool won, int many)
        {
            if (Reckons(won)) return;
            if (won && ambush.Holds != null) { Held(true, many); return; }
            if (won)
            {
                int pay = 150 + 120 * many;
                space.credits += pay;
                save.belongings.Add("scrap", 2 + many);
                folk.Gain($"+{pay} credits, and {2 + many} {Items.Called("scrap")}");
                // Whoever answers for a war of the player’s own is no villain
                if (!Loyalists.Realm(ambush.Side)) Deed(1, "Stood up to " + Loyalists.Called(ambush.Side));
            }
            else
            {
                int gone = Mathf.Min(space.credits, 80 + 20 * many);
                space.credits -= gone;
                if (gone > 0) folk.Gain($"They took {gone} credits", false);
                Snapshot();
            }
        }

        void Learn()
        {
            if (!bout.Over) { if (!bout.On) learnt = false; return; }
            if (learnt) return;
            learnt = true;
            float raw = bout.Taught(save.growth.Level);
            if (raw <= 0f || save.growth.Level >= Levels.Top) return;
            folk.Gain($"+{Difficulties.Experience(raw)} XP");
            Teach(raw);
            Snapshot();
        }

        // ------------------------------------------------------------ every frame

        /// <summary>After the player has moved, while they are on foot.</summary>
        void People(float dt)
        {
            me.at = feet; me.heading = facing;
            crowd.PlayerInScene = Flat(feet);
            crowd.Ring = bout.On ? Flat(bout.Target) : (Vector2?)null;
            crowd.Tick(dt, DateTime.UtcNow);
            March(dt);
            Lend(dt);
            bout.Tick(dt, view);
            Learn();
            jolted = Mathf.Max(jolted, bout.TakeJolt());
        }

        /// <summary>When the camera stands where it will: nobody is seen from the inside, or in the way of a fight.</summary>
        void Seen(float dt)
        {
            everybody.Clear();
            if (crowd.gameObject.activeSelf) { everybody.AddRange(crowd.Around); everybody.AddRange(band.Around); everybody.AddRange(hands.Around); everybody.AddRange(ambush.pack.Around); }
            foreach (var a in everybody)
            {
                var way = a.actor.ground - view.transform.position;
                a.actor.gameObject.SetActive(a == talkingTo || way.x * way.x + way.z * way.z > 0.8f && !InTheWay(a.actor.ground));
            }
            if (party != null)
                foreach (var c in party.Imported)
                    if (c.Shown) c.who.actor.Body.gameObject.SetActive((c.who.actor.ground + new Vector3(0f, 1.2f, 0f) - view.transform.position).sqrMagnitude > 1.7f && !InTheWay(c.who.actor.ground));
            folk.Tick(dt, 0f, everybody, 0, talkingTo, view, false);
        }

        /// <summary>Whom one can speak to right now.</summary>
        ResidentAgent Beside() => bout.On || airborne || swims || Building ? null : Nearest();

        /// <summary>The scene was laid out again around their feet.</summary>
        void Relaid(Func<Vector3, Vector3> move)
        {
            foreach (var l in locals) { var p = move(new Vector3(l.at.x, 0f, l.at.y)); l.at = new Vector2(p.x, p.z); }
            crowd.Shift(move, 220f);
            band.Shift(move, 220f);
            if (plot is (Vector3, float) p_) plot = (move(p_.at), p_.turn + Turned(move));
            hands.Shift(move, 220f);
            ambush.Shift(move);
        }

        /// <summary>By how many degrees the scene was turned about.</summary>
        static float Turned(Func<Vector3, Vector3> move) { var way = move(Vector3.forward) - move(Vector3.zero); return Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg; }

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);

        static readonly string[] OrionSays =
        {
            "I have slept in worse places than a landing pad. Go on, I will watch her.", "Thirty years I told people the Federation would never turn on its own. Ask me how that went.", "If you buy another ship, fine. But the Nostra got us out. You do not sell that."
        };
        static readonly string[] NicoSays =
        {
            "My son is safe with my mother. I ring them from every station.", "I shot at a Head of Government. I keep waiting to feel bad about it.", "You talk in your sleep, you know. It is always the same name."
        };
    }
}
