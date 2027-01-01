using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>The Raceathon of Archiostal, from the marshal at the gate to the prizes (the circuit itself is in Raceathon.cs).</summary>
    public partial class SpaceDirector
    {
        // Who leads what, and what they say at the start, when they pass, when they are passed, when they win and when they lose. All of it from the browser game
        static readonly Dictionary<string, (string name, int colour, float skill, string[][] says)> RaceLeaders = new Dictionary<string, (string, int, float, string[][])>
        {
            ["hak"] = ("Hak", 0xFFB060, 0.93f, new[] { new[] { "The House of Chompjak has never come second. Not once in nine hundred years.", "I raced the canals of Karribassa before your sun had a name. Keep up." }, new[] { "Make way for the Emperor!", "Chompy engines, wanderer. Built to win." }, new[] { "Enjoy the view from the front. It will not last.", "Hmph. A lucky line." }, new[] { "As it was, so it shall be. The Chompy win.", "Tell them in New London who beat you. Tell them twice." }, new[] { "You ride like a Chompjak. That is the highest praise I have.", "Well raced. My court will never hear of this." } }),
            ["vishara"] = ("Vishara", 0xF2B4E0, 0.9f, new[] { new[] { "A billion years of patience, wanderer. Three laps is nothing.", "Eris taught me to glide on ice. This is warmer." }, new[] { "Cold, and quick. Mind the frost.", "Too slow. Eris was always faster than the sun." }, new[] { "Patience. The race is long.", "Go on, then. I will wait for you at the line." }, new[] { "Eris endures, and Eris wins.", "You raced well. For someone so young." }, new[] { "Well raced. Eris will remember it.", "A billion years, and a wanderer beats me. How refreshing." } }),
            ["alexia"] = ("Alexia", 0xC070FF, 0.88f, new[] { new[] { "I took a throne from my own sister. I can take a race from you.", "Let us see if you can keep what you win." }, new[] { "Mine.", "I take what I want. Today it is first place." }, new[] { "Enjoy it. I take everything back in the end.", "You will not hold that place." }, new[] { "The Citadel is mine, and so is the podium.", "Vishara would never have beaten you. I just did." }, new[] { "Fine. Keep your little trophy.", "This changes nothing in the Citadel." } }),
            ["darius"] = ("Darius", 0x9FD0FF, 0.85f, new[] { new[] { "The Federation is watching, so let us give them a good race.", "I have not raced since the academy. Go easy on an old president." }, new[] { "Sorry, wanderer! Federation coming through!", "For Earth!" }, new[] { "Well driven! Go on!", "My aides are going to hate this." }, new[] { "A win for the Federation. The press office will be thrilled.", "Good race. The drinks are on Earth tonight." }, new[] { "Well raced. Humanity is in good hands.", "Beaten fair and square. I will tell the Commons myself." } }),
            ["taredesiba"] = ("Timpur IV", 0x58D8C0, 0.87f, new[] { new[] { "The Republic votes, wanderer. Today it votes for me.", "For the Republic, and for the senate, who have money on me." }, new[] { "The senate approves of this overtake.", "The motion carries. I lead." }, new[] { "An objection. Noted.", "The Republic has outlived empires. It can outlive one bad lap." }, new[] { "Carried unanimously.", "The Republic thanks you for a fine race." }, new[] { "The senate will demand a recount.", "Well raced. I will propose you for an honour." } }),
            ["archamus"] = ("Archamus", 0xFFD88A, 0.97f, new[] { new[] { "I have watched every race on this ring for a thousand years. Today I ride one.", "Ride with a clear heart, wanderer. I will." }, new[] { "Light is quick, child.", "Follow, and be guided." }, new[] { "Good. Show me what you are.", "Ah. You are faster than you look." }, new[] { "Even the Prime Good enjoys winning. A little.", "Well ridden. Come back and race me again." }, new[] { "You ride well. The gardens will sing of it.", "I yield the line, and gladly. Well raced." } }),
            ["amgrek"] = ("Am-Grek", 0x7FE0A0, 0.9f, new[] { new[] { "Archamus guides my hand. It has never missed a corner.", "I was racing these gardens four hundred years before you were born." }, new[] { "By Archamus\u2019s will!", "Make way for the Hierarch!" }, new[] { "The faithful are patient.", "Hmph. Swift, for an outsider." }, new[] { "Archamus smiles on the Grek today.", "Well raced. Pray harder next time." }, new[] { "Forgive me, Prime Good. I was outridden.", "You honour the gardens. Well raced." } }),
        };
        static readonly Dictionary<string, (float skill, string[][] says)> RaceMates = new Dictionary<string, (float, string[][])>
        {
            ["orion"] = (0.82f, new[] { new[] { "Last one to the line buys the drinks, kid.", "I was racing before they put gravity in this ring." }, new[] { "Ha! Eat my dust!", "Coming through. Old man\u2019s privilege!" }, new[] { "Show-off.", "Go on, then. I\u2019m only letting you." }, new[] { "Still got it.", "First round\u2019s on you. Rules are rules." }, new[] { "Well ridden. Don\u2019t let it go to your head.", "My knees aren\u2019t what they were. Good race." } }),
            ["nico"] = (0.86f, new[] { new[] { "Feeling lucky?", "I slept through ninety years. I am not losing three laps." }, new[] { "Lady Luck, coming through!", "Bye-bye!" }, new[] { "Lucky line!", "Oh, you are fast." }, new[] { "Told you I was lucky.", "Winner! Somebody take a photo for little Orion." }, new[] { "Fine, you win. This time.", "Good race! Again?" } }),
            ["irie"] = (0.81f, new[] { new[] { "Ladies and gentlemen! Inna lane one: di voice a Ad-Nostra!", "Mi nuh race. Mi perform. Watch di show." }, new[] { "Mind yuh foot! Big man a come through!", "Yuh hear dat? A di crowd a call mi name." }, new[] { "Bwoy! Yuh just fly past mi!", "Easy! Di show nuh done!" }, new[] { "Winner! Mek some NOISE!", "Put dat pon a poster. Big letters." }, new[] { "Respect. Yuh earn di encore.", "Mi let yuh win. Good fi di crowd." } }),
            ["khazglar"] = (0.74f, new[] { new[] { "Olympus Mons is very tall. I am used to going downhill fast.", "I have never done this. How hard can it be?" }, new[] { "Ha! The hermit is coming!", "Excuse me. Pardon me. Coming through." }, new[] { "Oh! Very fast.", "I will catch you on the downhill." }, new[] { "I shall tell my garden about this.", "Well! That was fun." }, new[] { "Well raced, little friend.", "I think the board was too small for me." } }),
            ["charon"] = (0.83f, new[] { new[] { "RACE PROTOCOL ENGAGED. PROBABILITY OF VICTORY: HIGH.", "Calculating the optimal line." }, new[] { "OVERTAKE COMPLETE.", "Optimal." }, new[] { "Recalculating.", "Unexpected." }, new[] { "VICTORY. AS CALCULATED.", "Well raced. My sensors are impressed." }, new[] { "Defeat logged. Rematch requested.", "You exceeded my projections." } }),
            ["kizna"] = (0.85f, new[] { new[] { "Kizna is ready! Are you ready?", "Racing mode! Sparkly!" }, new[] { "Wheee!", "Beep beep! Coming through!" }, new[] { "Hey! Not fair!", "You are fast! Kizna likes fast." }, new[] { "Kizna wins! Kizna wins!", "First place is pink today." }, new[] { "Aww. Good race!", "Again! Again!" } }),
            ["nyrexia"] = (0.88f, new[] { new[] { "My sister rides like a glacier. I do not.", "Eris raised me on ice. Try to keep up." }, new[] { "Frost on your visor, wanderer?", "The Erisconos lead." }, new[] { "Well done. Do not get comfortable.", "Hm. Quick." }, new[] { "A crown suits me. So does first place.", "Well raced. Vishara will be furious she missed it." }, new[] { "You ride like the wind off Eris. Well done.", "Next time I will not be so gracious." } }),
            ["croxian"] = (0.9f, new[] { new[] { "A general does not lose. Remember that.", "I was trained for war. This is only faster." }, new[] { "Fall in behind me.", "Outflanked." }, new[] { "A tactical retreat.", "Do not get used to it." }, new[] { "Victory. As planned.", "Well raced. My father would have liked that one." }, new[] { "Defeat accepted. Barely.", "You won. Do not make me say it twice." } }),
            ["malia"] = (0.87f, new[] { new[] { "I hit targets at two kilometres. Three laps is easy.", "Eyes on the line, wanderer." }, new[] { "Target passed.", "In my sights, then behind me." }, new[] { "Nice line.", "Hmph. Lucky." }, new[] { "Clean shot. Clean race.", "Good race. Buy me a drink." }, new[] { "Well ridden. I mean it.", "Next time I aim better." } }),
            ["tigris"] = (0.89f, new[] { new[] { "I know how you take the third corner. I wrote it down.", "Nobody is supposed to see me. So I had better be quick." }, new[] { "You looked left. You always look left.", "Now you can follow me, for once." }, new[] { "Noted.", "That was not in your file." }, new[] { "I would rather nobody mentioned this.", "Good race. I knew the result on Tuesday." }, new[] { "I will have to start a new page on you.", "Well ridden. I let nobody win, so that was yours." } }),
            ["silas"] = (0.86f, new[] { new[] { "Three laps. Understood.", "I do not race. I arrive." }, new[] { "Move.", "Passing. Hold your line." }, new[] { "Go. I have the distance.", "Quick." }, new[] { "Objective reached.", "You rode well. You rode second." }, new[] { "You earned that one.", "I have lost worse things than a race." } }),
            ["james-ti"] = (0.85f, new[] { new[] { "The Pontifex Maximus does not ride for second place.", "Pray, wanderer. It will not help." }, new[] { "Behind me, where you belong.", "Bless you. Goodbye." }, new[] { "Enjoy the lead. It is only borrowed.", "Interesting." }, new[] { "Hawthorne would have liked to see this.", "Forgiveness is free. Victory is mine." }, new[] { "Well. Even I lose a race, now and then.", "Do not tell the Sisters." } }),
            ["pontifex"] = (0.8f, new[] { new[] { "For Hawthorne, and for the race.", "The faithful ride for glory." }, new[] { "Hawthorne guides me.", "Out of my way, heretic." }, new[] { "A trial of faith.", "Go. The race is long." }, new[] { "Glory to Hawthorne!", "The faithful win." }, new[] { "A humbling. I accept it.", "Well raced, wanderer." } }),
            ["josiah2"] = (0.8f, new[] { new[] { "Two families, one finish line.", "My grandfathers would want me to win this." }, new[] { "Sorry! Coming through!", "Two families say hello!" }, new[] { "Ha! Good overtake.", "I will get you back." }, new[] { "Both families will hear about this.", "Good race, wanderer." }, new[] { "Well raced. I owe you one.", "Next time." } }),
            ["javek"] = (0.84f, new[] { new[] { "I have been running for years. Finally, a race worth running.", "A fugitive knows how to go fast." }, new[] { "Catch me if you can. Nobody has.", "Too slow. Like the hunters." }, new[] { "Huh. You run well.", "You would make a good fugitive." }, new[] { "Still free. Still fastest.", "Good race. I needed that." }, new[] { "Caught at last. Well raced.", "Fair. You earned it." } }),
            ["tyrotaronus"] = (0.9f, new[] { new[] { "Where I come from, we raced between stars. This will do.", "Waiting is easier in good company. So is racing." }, new[] { "Pardon me.", "Excuse me, please." }, new[] { "Splendid.", "Very good. Very good indeed." }, new[] { "A small joy, in a long exile. Thank you.", "Well raced, my friend." }, new[] { "You were the better rider today.", "Splendid racing. I am glad I came." } }),
            ["pbc-josiah"] = (0.98f, new[] { new[] { "I have already seen how this ends.", "Time is a circuit, wanderer. I designed it." }, new[] { "Behind me, where the past belongs.", "Tick." }, new[] { "A moment ahead. I have many moments.", "Enjoy it. I can always begin again." }, new[] { "As it always was.", "I reset the universe once. A race is nothing." }, new[] { "Remarkable. I did not see that coming, and I see everything coming.", "Well raced. I will remember this timeline." } }),
            ["pbc-peter"] = (0.86f, new[] { new[] { "I prefer to wait behind, then take it at the very end.", "May the best deputy win." }, new[] { "Nothing personal.", "Patience pays." }, new[] { "Go on. I will be right behind you. I always am.", "Noted." }, new[] { "Succession secured.", "Good race. I had a plan." }, new[] { "Well. Every plan has a flaw.", "You won. For now." } }),
            ["pbc-gareth"] = (0.84f, new[] { new[] { "Grade 7 civil servant, grade 1 racer. Allegedly.", "I filled in the form. I am allowed to win." }, new[] { "Sorry! Sorry! Coming through!", "Lucky me!" }, new[] { "Fair enough!", "Oh, nicely done." }, new[] { "I never win anything! Brilliant!", "Can I expense the trophy?" }, new[] { "Well raced! Cup of tea after?", "Typical. Good race, though." } }),
            ["pbc-kevin"] = (0.88f, new[] { new[] { "\u2026", "The Black Mask does not lose." }, new[] { "Behind you. Always.", "Shadows are quick." }, new[] { "Hm.", "You will see me again." }, new[] { "As expected.", "\u2026" }, new[] { "Next time.", "You are faster than you look. Do not let it happen again." } }),
            ["orion-thomas"] = (0.85f, new[] { new[] { "Last one to the line buys the ration packs.", "Orion taught me to drive in Normandy. Badly." }, new[] { "Coming through!", "Eyes front, wanderer!" }, new[] { "Good line.", "Fine. I\u2019ll get you on the next one." }, new[] { "First across! Wait till the Commander hears.", "That\u2019s how we did it at Harbin." }, new[] { "Good race.", "Next time. By the book." } }),
            ["sev-sevirrus"] = (0.92f, new[] { new[] { "I stole a crown. I can steal a race.", "Ride fast, wanderer. I bite." }, new[] { "Mine now.", "Ha ha ha." }, new[] { "Enjoy the front. The view gets bloody.", "Run, little thing." }, new[] { "The Usurper takes it all.", "Kneel to the winner." }, new[] { "A crown can wait. So can I.", "This is not over." } }),
        };
        static readonly string[][] RaceAnybody = { new[] { "Let\u2019s race!", "Good luck out there." }, new[] { "Coming through!", "See you at the line!" }, new[] { "Nice move!", "Hey!" }, new[] { "Yes! First!", "Good race!" }, new[] { "Well raced!", "Next time!" } },
            RaceRegulars = { new[] { "Gardens are watching, outsider. Do not embarrass yourself.", "I have won this circuit forty times." }, new[] { "Inside line, thank you!", "See you at the finish!" }, new[] { "Hey, nice line!", "Where did you learn that?" }, new[] { "Another one for the board!", "Ha! Too easy." }, new[] { "Good race, outsider.", "You can come back any time." } };
        static readonly (string name, Species kind, int plate, int edge, float skill)[] Regulars =
        {
            ("Tolka Venn", Species.Grek, 0x3A6A42, 0xFFD08A, 0.84f), ("Brassa Oom", Species.Grek, 0x6A4A2E, 0x9FE07F, 0.78f), ("Kix Varrow", Species.Chompy, 0x4A2F6A, 0x69B8EA, 0.82f), ("Ilyse Frostmere", Species.Erisian, 0x5B6475, 0xEDA8D4, 0.80f),
            ("Mara Quill", Species.Human, 0x7A2E2E, 0xF0F0F0, 0.83f), ("Old Hadrik", Species.Grek, 0x4A5A62, 0xC5A87C, 0.74f), ("Steca Rook", Species.Chompy, 0x6A3A2A, 0xE8B860, 0.79f), ("Sa-Vel", Species.Erisian, 0x3E4656, 0xB8C8E8, 0.81f)
        };
        static readonly string[] MarshalSays = { "Welcome to the Raceathon. No war crosses this gate, so anyone may race anyone.", "Three laps. Stay between the gold and the blue, and nobody gets hurt. Much.", "The pads with the arrows are your friends. The walls are not." };

        /// <summary>Somebody on a board.</summary>
        class Racer { public Raceathon.Rider how; public PrologueActor actor; public Transform board; public Streak trail; }
        class Race
        {
            public string kind;
            public Transform root;
            public List<Racer> all = new List<Racer>();
            public Racer me;
            /// <summary>The first seconds are for looking; then the lamps; then it goes on until everybody is over the line.</summary>
            public float clock = -7.4f, ended = -1f, looked, shake, leaves, wide, said;
            public int lamp = 9;
            public Vector3 way;
            public AudioSource wind;
            public VisualElement hud, bar;
            public Label place, lap, time, list, speed, big, small, says;
            public float bigUntil, saysUntil;
        }
        Race race;
        Task<Pen> circuit;
        Transform circuitRoot;

        RaceRecord RaceBook => space.race ??= new RaceRecord();

        /// <summary>Drawn beside the game as soon as somebody comes near the gate.</summary>
        void RaceNears(float dt)
        {
            if (shownBoards.Count == 0 && Sanctum.Garden != null) RaceBoards(Sanctum.Garden);
            if (circuit == null && Flat(Sanctum.Track - feet).magnitude < 130f) circuit = Task.Run(Raceathon.Draw);
            foreach (var b in shownBoards) if (b != null) b.Rotate(0f, dt * 40f, 0f, UnityEngine.Space.World);
        }
        readonly List<Transform> shownBoards = new List<Transform>();
        void RaceBoards(Transform garden)
        {
            shownBoards.Clear();
            foreach (var (z, colour) in new[] { (-5f, 0xFFB060), (5f, 0x7FE0A0) })
            {
                var b = Raceathon.Board(garden, Items.Hex(colour));
                b.localPosition = Sanctum.Track + new Vector3(-3.4f, 2.2f, z); b.localRotation = Quaternion.Euler(0f, 0f, 14f);
                shownBoards.Add(b);
            }
        }

        // ------------------------------------------------------------ the marshal

        IEnumerable<string> RacesNow()
        {
            var s = save.station;
            bool late = save.chapter > 3 || s.betrayed;
            if (!Slain_("hak")) yield return "hak";
            if (Slain_("vishara")) { } else if (!s.erisFallen) yield return "vishara"; else if (!s.erisFree) yield return "alexia";
            if (!late) yield return "darius";
            yield return "taredesiba";
            if (save.chapter == 3) yield return "amgrek";
            if (save.chapter >= 5 && !Slain_("archamus")) yield return "archamus";
        }
        List<CompanionFile> RaceCrew() => Mates.Concat(CompanionFile.All.Where(f => save.station.company.Contains(f.id) && !save.station.Ahead(f.id))).GroupBy(f => f.id).Select(g => g.First()).Where(f => f.Look(catalog) is WandererLook).Take(7).ToList();

        void Marshals()
        {
            Sound(beep, 0.25f);
            var r = RaceBook;
            var page = new SheetPage { title = "THE ARCHIOSTAL RACEATHON", sub = r.races > 0 ? $"{r.races} race{(r.races == 1 ? "" : "s")}, {r.wins} won  \u00b7  best race {Raceathon.Clock(r.best)}  \u00b7  best lap {Raceathon.Clock(r.lap)}" : "Three laps of the Sanctum Ring Circuit, on hoverboards", foot = "W to go  \u00b7  S to brake  \u00b7  A and D to steer  \u00b7  Shift or Space to boost" };
            page.rows.Add(new SheetRow { label = "An open race", side = "4,000 credits", title = "AN OPEN RACE", about = "Against the regulars of the circuit: Grek, Chompy, Erisian and Human pilots who fly in for it.", chosen = () => Grid("open") });
            page.rows.Add(new SheetRow { label = "Race the leaders", side = "9,000 credits", title = "RACE THE LEADERS", about = "Whoever leads the great powers now: " + string.Join(", ", RacesNow().Select(k => RaceLeaders[k].name)) + ". The Raceathon is holy ground, so even those you are at war with come to race.", chosen = () => Grid("leaders") });
            var crew = RaceCrew();
            page.rows.Add(new SheetRow { label = "Race your companions", side = "3,000 credits", dim = crew.Count == 0, title = "RACE YOUR COMPANIONS", about = crew.Count > 0 ? string.Join(", ", crew.Select(f => f.First)) + "." : "Nobody travels with you just now.", chosen = () => { if (crew.Count > 0) Grid("crew"); } });
            if (r.beaten.Count > 0) page.rows.Add(new SheetRow { label = "Leaders you have beaten", dim = true, about = string.Join(", ", r.beaten.Select(k => RaceLeaders.TryGetValue(k, out var l) ? l.name : k)) });
            page.rows.Add(new SheetRow { label = "Not now", chosen = () => ui.CloseSheet() });
            ui.Open(page);
        }

        // ------------------------------------------------------------ onto the grid

        WandererLook RaceLook(string id, Species kind, int plate, int edge, int turn)
        {
            var look = Stranger.Made("race." + id, kind, false, words.Words, catalog, turn).look;
            look.plate = Items.Hex(plate); look.edge = Items.Hex(edge);
            return look;
        }
        WandererLook LeaderLook(string id) => id switch
        {
            "hak" => Of_(Species.Chompy, "HakChompjak"), "vishara" => Of_(Species.Erisian, "Vishara"), "alexia" => Of_(Species.Erisian, "Alexia"), "darius" => Of_(Species.Human, "DariusAncin"), "archamus" => Of_(Species.Grek, "Archamus"), _ => null
        } ?? RaceLook(id, id switch { "hak" => Species.Chompy, "vishara" or "alexia" => Species.Erisian, "darius" => Species.Human, "taredesiba" => Species.Taredesiban, _ => Species.Grek }, id == "taredesiba" ? 0x2A2A6A : id == "amgrek" ? 0x2E5A3A : 0x3A3A50, RaceLeaders[id].colour, 3);

        void Grid(string kind)
        {
            ui.CloseSheet();
            ui.Prompt(null);
            if (race != null) Unrace(false);
            circuit ??= Task.Run(Raceathon.Draw);
            // On paper already if they walked here. Otherwise it takes a moment, once
            if (circuitRoot == null)
            {
                circuitRoot = new GameObject("Raceathon").transform;
                circuitRoot.SetParent(inside, false);
                circuitRoot.localPosition = Raceathon.Where;
                Shown.Under(circuitRoot, circuit.Result, "Circuit", false);
            }
            circuitRoot.gameObject.SetActive(true);
            Sanctum.Shows(0);
            var r = race = new Race { kind = kind, root = new GameObject("Riders").transform, wide = view.fieldOfView };
            r.root.SetParent(inside, false);
            var field = new List<(Raceathon.Rider, Func<WandererLook>)>();
            int most = Mobile.On || PhoneGraphics.Sparing ? 4 : 7;
            if (kind == "leaders")
                foreach (string k in RacesNow()) { string one = k; var l = RaceLeaders[k]; field.Add((new Raceathon.Rider { id = k, name = l.name, colour = Items.Hex(l.colour), skill = l.skill, says = l.says, leads = true }, () => LeaderLook(one))); }
            else if (kind == "crew")
            {
                int i = 0;
                foreach (var f in RaceCrew()) { var one = f; var known = RaceMates.TryGetValue(Reborn.Kind(f.id) ?? f.id, out var m); field.Add((new Raceathon.Rider { id = f.id, name = f.First, colour = Color.HSVToRGB(Mathf.Repeat(0.08f + i++ * 0.17f, 1f), 0.5f, 1f), skill = known ? m.skill : 0.8f, says = known ? m.says : RaceAnybody }, () => one.Look(catalog))); }
            }
            // The regulars fill what is free
            foreach (var g in Regulars.OrderBy(_ => Random.value))
            {
                if (field.Count >= (kind == "open" ? most : Mathf.Min(most, 5))) break;
                var one = g;
                field.Add((new Raceathon.Rider { id = g.name, name = g.name, colour = Items.Hex(g.edge), skill = g.skill, says = RaceRegulars }, () => RaceLook(one.name, one.kind, one.plate, one.edge, 1)));
            }
            var me = new Raceathon.Rider { id = "you", name = "You", colour = new Color(0.56f, 0.91f, 1f), you = true, skill = 1f };
            var order = field.Take(most).OrderByDescending(f => f.Item1.skill).ToList();
            foreach (var (how, look) in order) r.all.Add(Rides_(r, how, look()));
            r.me = Rides_(r, me, null);
            r.all.Add(r.me);
            Raceathon.Line(r.all.Select(o => o.how).ToList());
            walker.Wield(null);
            r.wind = new GameObject("Wind").AddComponent<AudioSource>();
            r.wind.transform.SetParent(r.root, false);
            r.wind.clip = Sounds.Jet(); r.wind.loop = true; r.wind.playOnAwake = false; r.wind.spatialBlend = 0f; r.wind.volume = 0f;
            r.wind.Play();
            RaceHud(r);
            ui.Plan(null);
            RaceStart(r);
        }

        void RaceStart(Race r)
        {
            r.clock = -7.4f; r.ended = -1f; r.looked = 0f; r.lamp = 9; r.shake = 0f; r.way = Vector3.zero; r.leaves = 0f;
            var first = r.all.Where(o => !o.how.you).OrderBy(_ => Random.value).FirstOrDefault();
            if (first != null) RaceSays(r, first.how, 0, 5.5f);
            RaceBig(r, "", "THE SANCTUM RING CIRCUIT  \u00b7  THREE LAPS", 3.4f);
        }

        Racer Rides_(Race r, Raceathon.Rider how, WandererLook look)
        {
            var one = new Racer { how = how, board = Raceathon.Board(r.root, how.colour) };
            one.actor = look != null ? PrologueActor.Cast(how.name, look, catalog, r.root) : walker;
            one.actor.pace = 0f;
            one.trail = Streak.Begin(r.root, how.colour, Streak.Kind.Stripe, "Trail");
            return one;
        }

        void Unrace(bool home = true)
        {
            var r = race;
            race = null;
            if (r == null) return;
            foreach (var o in r.all) if (o.actor != walker && o.actor != null) Destroy(o.actor.gameObject);
            Destroy(r.root.gameObject);
            r.hud.RemoveFromHierarchy();
            if (!home) return;
            circuitRoot.gameObject.SetActive(false);
            Sanctum.Shows(1);
            view.fieldOfView = r.wide;
            Armoury.Dress(walker, save.look, catalog, save.belongings);
            walker.pace = 0f; walker.headYaw = 0f; walker.seated = 0f;
            walker.leftArm.much = walker.rightArm.much = 0f; walker.kneel = 0f; walker.hunch = 0f; walker.sway = 0f;
            feet = Within(Raceathon.Marshal + new Vector3(-3f, 0f, 1.4f), 0.45f);
            facing = orbit = 100f; placed = false;
            Snapshot();
        }

        // ------------------------------------------------------------ every frame

        /// <summary>In place of walking, as long as it lasts.</summary>
        void Races(Keys keys, float dt)
        {
            var r = race;
            ui.Prompt(null);
            if (dt <= 0f) { r.wind.volume = 0f; return; }
            float before = r.clock;
            r.clock += dt;
            var all = r.all.Select(o => o.how).ToList();
            var me = r.me.how;
            // Three lamps, and off
            int lamp = r.clock >= 0f ? 0 : r.clock > -3f ? Mathf.CeilToInt(-r.clock) : 9;
            if (lamp != r.lamp) { r.lamp = lamp; if (lamp == 0) { RaceBig(r, "GO", "", 1f); Sound(warp, 0.5f, 1.4f); } else if (lamp <= 3) { RaceBig(r, lamp.ToString(), "", 0.95f); Sound(beep, 0.4f, 0.9f); } }
            if (r.clock >= 0f)
            {
                // Small steps, so that a slow machine rides as well as a fast one
                int many = Mathf.CeilToInt(dt / 0.0125f);
                for (int i = 0; i < many; i++) foreach (var o in all) RaceStep(r, o, keys, dt / many);
                Raceathon.Apart(all);
                foreach (var p in Raceathon.Places(all))
                {
                    if (p.you) continue;
                    float gap = me.Far - p.Far;
                    p.rub = 1f + Mathf.Clamp(gap / 900f, -0.05f, 0.07f);
                    bool ahead = p.place < me.place;
                    if (p.ahead.HasValue && p.ahead != ahead && !p.over && !me.over && r.clock > 4f) RaceSays(r, p, ahead ? 1 : 2, 3f);
                    p.ahead = ahead;
                }
            }
            foreach (var o in r.all) RacePose(r, o, dt);
            RaceFilm(r, dt);
            RaceTells(r);
            float fast = Mathf.InverseLerp(0f, 70f, me.v);
            r.wind.volume = (0.05f + 0.30f * fast) * GameSettings.Master * GameSettings.Effects; r.wind.pitch = 0.7f + 0.8f * fast + (me.boosting ? 0.25f : 0f);

            // Out of it: E twice
            if (keys.use && !me.over && r.clock > 0f)
            {
                if (r.leaves > 0f) { me.retired = me.over = true; me.took = 9999f; r.ended = r.clock; }
                else { r.leaves = 2.5f; RaceBig(r, "", "PRESS E AGAIN TO GIVE UP", 2f); }
            }
            r.leaves -= dt;
            if (me.over && r.ended < 0f) r.ended = r.clock + 4.2f;
            if (r.ended >= 0f && r.clock > r.ended && !ui.SheetOpen) RaceBoard(r);
        }

        void RaceStep(Race r, Raceathon.Rider o, Keys keys, float dt)
        {
            Raceathon.Wish w;
            if (o.you && !o.over)
            {
                o.steer += (Mathf.Clamp(keys.move.x, -1f, 1f) - o.steer) * Mathf.Min(1f, dt * 9f);
                // With thumbs they go on their own
                w = new Raceathon.Wish { thrust = Mobile.On ? keys.push < -0.4f ? 0f : 1f : Mathf.Max(0f, Mathf.Max(keys.push, keys.move.y)), brakes = keys.push < -0.4f || keys.move.y < -0.4f, steer = o.steer, boosts = keys.sprint || keys.hold };
            }
            else w = Raceathon.Thinks(o, dt, Random.value);
            if (o.over) { w.top = Raceathon.Top * 0.6f; w.boosts = false; }
            bool round = Raceathon.Step(o, w, dt, out int met);
            if (o.you && met == 1) { r.shake = 1f; Sound(thud, 0.5f, 1.1f); }
            if (o.you && met == 2) { Sound(warp, 0.35f, 1.7f); RaceBig(r, "", "BOOST", 0.7f); }
            if (!round) return;
            float t = r.clock;
            if (o.lap >= 2)
            {
                float lap = t - o.lapAt;
                if (o.bestLap <= 0f || lap < o.bestLap) o.bestLap = lap;
                if (o.you && !o.over && (RaceBook.lap <= 0f || lap < RaceBook.lap)) { RaceBook.lap = lap; if (o.lap <= Raceathon.Laps) RaceBig(r, "", $"YOUR BEST LAP SO FAR  \u00b7  {Raceathon.Clock(lap)}", 2f); }
            }
            o.lapAt = t;
            if (o.lap > Raceathon.Laps && !o.over)
            {
                o.over = true; o.took = t;
                int place = r.all.Count(q => q.how.over);
                if (o.you) { RaceBig(r, Raceathon.Nth(place).ToUpperInvariant(), Raceathon.Clock(t), 4f); Sound(ping, 0.6f, place == 1 ? 1.2f : 0.9f); var other = r.all.Select(q => q.how).Where(q => !q.you && !q.over).OrderByDescending(q => q.Far).FirstOrDefault(); if (place == 1 && other != null) RaceSays(r, other, 4, 5f); }
                else if (place == 1) RaceSays(r, o, 3, 4f);
            }
            else if (o.you && o.lap == Raceathon.Laps) { RaceBig(r, "FINAL LAP", "", 1.6f); Sound(ping, 0.5f); }
            else if (o.you && o.lap > 1) RaceBig(r, $"LAP {o.lap}", "", 1.2f);
        }

        /// <summary>The board on the track, leaning into the turn, and whoever stands on it: sideways, knees bent, arms out.</summary>
        void RacePose(Race r, Racer o, float dt)
        {
            var h = o.how;
            Vector3 up = Raceathon.Up(h.s), way = (Raceathon.Along(h.s) * Mathf.Cos(h.psi) + Raceathon.Right(h.s) * Mathf.Sin(h.psi)).normalized;
            var at = Raceathon.At(h.s, h.d, 0.55f + Mathf.Sin(Time.time * 3f + h.sways) * 0.04f);
            h.tilted = Mathf.Lerp(h.tilted, h.lean * 18f, Mathf.Min(1f, dt * 6f));
            var turn = Quaternion.LookRotation(way, up) * Quaternion.Euler(h.boosting ? -4f : 0f, 0f, -h.tilted);
            o.board.SetPositionAndRotation(at, turn);
            var a = o.actor;
            if (a == null) return;
            a.walk = 0f; a.kneel = 0f; a.seated = 0.22f; a.hunch = 10f + (h.boosting ? 9f : 0f);
            a.headYaw = -58f; a.leftArm = (new Vector3(-18f, 0f, -58f), new Vector3(-26f, 0f, 0f), 1f); a.rightArm = (new Vector3(12f, 0f, 58f), new Vector3(-30f, 0f, 0f), 1f);
            a.ground = at; a.yaw = 0f;
            a.Pose(dt);
            // They stand across the board, left foot first
            a.transform.SetPositionAndRotation(at + turn * new Vector3(0f, 0.12f - 0.31f * a.seated, 0f), turn * Quaternion.Euler(0f, 68f, 0f));
            float v = h.v;
            if (v > 4f) o.trail.Between(at - way * 0.9f, Raceathon.At(h.s - v * 0.28f, h.d - Mathf.Sin(h.psi) * v * 0.28f, 0.5f), h.boosting ? 0.85f : 0.5f, h.boosting ? 0.85f : 0.45f); else o.trail.Hide();
        }

        void RaceFilm(Race r, float dt)
        {
            var h = r.me.how;
            if (r.clock < -3.6f)
            {
                // Along the grid from the front, past everybody
                float k = Mathf.SmoothStep(0f, 1f, (r.clock + 7.4f) / 3.8f), l = Raceathon.Length;
                Vector3 eye = Raceathon.At(l - 2f - 34f * k, -7.4f + 1.6f * k, 2.5f + 0.8f * k), to = Raceathon.At(l - 24f - 22f * k, 1.5f, 1.1f);
                view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(to - eye, Vector3.up));
                view.fieldOfView = 58f;
                return;
            }
            Vector3 up = Raceathon.Up(h.s), along = Raceathon.Along(h.s), way = (along * 0.6f + (along * Mathf.Cos(h.psi) + Raceathon.Right(h.s) * Mathf.Sin(h.psi)) * 0.4f).normalized;
            r.way = r.way == Vector3.zero ? way : Vector3.Slerp(r.way, way, 1f - Mathf.Exp(-dt * 6f)).normalized;
            var on = Raceathon.At(h.s, h.d, 0.55f);
            var from = on - r.way * (6.2f + Mathf.Min(3f, h.v * 0.035f)) + up * 2.6f;
            r.shake = Mathf.Max(0f, r.shake - dt * 2.5f);
            if (r.shake > 0f) from += Random.insideUnitSphere * (r.shake * 0.22f);
            var tall = Vector3.Slerp(up, Vector3.up, 0.5f);
            view.transform.SetPositionAndRotation(from, Quaternion.LookRotation(on + r.way * 8f + up * 1.2f - from, tall));
            float open = 60f + Mathf.Min(16f, h.v * 0.22f) + (h.boosting ? 8f : 0f);
            view.fieldOfView = Mathf.Lerp(view.fieldOfView, open, Mathf.Min(1f, dt * 3f));
        }

        // ------------------------------------------------------------ on the glass

        void RaceHud(Race r)
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            var hud = r.hud = new VisualElement { name = "race", pickingMode = PickingMode.Ignore };
            hud.style.position = Position.Absolute; hud.style.left = hud.style.top = hud.style.right = hud.style.bottom = 0f;
            Label One(float? left, float? top, float? right, float? bottom, int size, Color colour, TextAnchor how)
            {
                var l = new Label { pickingMode = PickingMode.Ignore };
                l.style.position = Position.Absolute;
                if (left.HasValue) l.style.left = left.Value; if (top.HasValue) l.style.top = top.Value; if (right.HasValue) l.style.right = right.Value; if (bottom.HasValue) l.style.bottom = bottom.Value;
                l.style.fontSize = size; l.style.color = colour; l.style.unityTextAlign = how; l.style.whiteSpace = WhiteSpace.Normal;
                l.style.textShadow = new TextShadow { offset = new Vector2(0f, 1f), blurRadius = 5f, color = new Color(0f, 0f, 0f, 0.75f) };
                hud.Add(l);
                return l;
            }
            Color gold = new Color(1f, 0.85f, 0.54f), pale = new Color(0.93f, 0.95f, 1f), blue = new Color(0.75f, 0.94f, 1f);
            r.place = One(44f, 34f, null, null, 54, gold, TextAnchor.UpperLeft); r.lap = One(48f, 100f, null, null, 17, pale, TextAnchor.UpperLeft); r.time = One(48f, 124f, null, null, 17, blue, TextAnchor.UpperLeft);
            r.list = One(null, 40f, 48f, null, 15, pale, TextAnchor.UpperRight);
            r.big = One(0f, 190f, 0f, null, 92, gold, TextAnchor.MiddleCenter); r.small = One(0f, 300f, 0f, null, 20, pale, TextAnchor.MiddleCenter);
            r.says = One(0f, 40f, 0f, null, 18, pale, TextAnchor.UpperCenter);
            r.speed = One(0f, null, 0f, 46f, 30, pale, TextAnchor.LowerCenter);
            var under = new VisualElement { pickingMode = PickingMode.Ignore };
            under.style.position = Position.Absolute; under.style.bottom = 32f; under.style.left = Length.Percent(42f); under.style.width = Length.Percent(16f); under.style.height = 6f; under.style.backgroundColor = new Color(1f, 1f, 1f, 0.16f);
            r.bar = new VisualElement { pickingMode = PickingMode.Ignore };
            r.bar.style.height = 6f; r.bar.style.backgroundColor = new Color(0.45f, 0.95f, 1f);
            under.Add(r.bar); hud.Add(under);
            root.Add(hud);
            // Under the sheets and the pause menu
            if (root.Q("fader") is VisualElement fader && fader.parent == root) hud.PlaceBehind(fader);
        }

        void RaceBig(Race r, string big, string small, float seconds) { r.big.text = big; r.small.text = small; r.bigUntil = Time.time + seconds; }
        void RaceSays(Race r, Raceathon.Rider who, int which, float seconds)
        {
            if (which is 1 or 2 && Time.time < r.said) return;
            string line = who.Say(which, Random.value);
            if (line == null) return;
            r.said = Time.time + 6f;
            r.says.text = $"<color=#{ColorUtility.ToHtmlStringRGB(who.colour)}>{who.name.ToUpperInvariant()}</color>   {line}";
            r.saysUntil = Time.time + seconds;
        }

        void RaceTells(Race r)
        {
            var me = r.me.how;
            bool runs = r.clock >= 0f;
            r.place.text = runs ? Raceathon.Nth(me.place) : "";
            r.lap.text = runs ? $"LAP {Mathf.Clamp(me.lap, 1, Raceathon.Laps)} OF {Raceathon.Laps}" : "";
            r.time.text = runs ? Raceathon.Clock(me.over && !me.retired ? me.took : r.clock) + (me.bestLap > 0f ? $"   best {Raceathon.Clock(me.bestLap)}" : "") : "";
            r.speed.text = r.clock > -3.6f ? $"{me.v * 3.6f:0} km/h" : "";
            r.bar.style.width = Length.Percent(me.boost * 100f);
            r.list.text = string.Join("\n", r.all.Select(o => o.how).OrderBy(h => h.place).Select(h => $"{h.place}   <color=#{ColorUtility.ToHtmlStringRGB(h.colour)}>{(h.you ? "YOU" : h.name.ToUpperInvariant())}</color>"));
            if (Time.time > r.bigUntil) r.big.text = r.small.text = "";
            if (Time.time > r.saysUntil) r.says.text = "";
        }

        // ------------------------------------------------------------ the board, and home

        void RaceBoard(Race r)
        {
            var me = r.me.how;
            // Whoever is still out there is timed by how far they have to go
            foreach (var o in r.all) if (!o.how.over) { o.how.over = true; o.how.took = r.clock + ((Raceathon.Laps + 1) * Raceathon.Length - o.how.Far) / 46f; }
            var order = Raceathon.Places(r.all.Select(o => o.how).ToList());
            var book = RaceBook;
            int place = me.retired ? 0 : me.place, pays = 0;
            if (!r.hud.ClassListContains("told"))
            {
                r.hud.AddToClassList("told");
                if (r.clock > 0f) book.races++;
                if (place > 0)
                {
                    if (place == 1) book.wins++;
                    if (book.best <= 0f || me.took < book.best) book.best = me.took;
                    var prize = r.kind == "leaders" ? new[] { 9000, 4500, 2200 } : r.kind == "crew" ? new[] { 3000, 1500, 700 } : new[] { 4000, 2000, 1000 };
                    if (place <= 3) { pays = prize[place - 1]; hangar.Earn(pays); }
                    float raw = new[] { 160f, 100f, 60f, 30f }[Mathf.Min(place, 4) - 1];
                    Teach(raw);
                    foreach (var o in order) if (o.leads && o.place > place && !book.beaten.Contains(o.id)) { book.beaten.Add(o.id); folk.Gain($"You have beaten {o.name} for the first time", true); }
                }
            }
            string kind = r.kind;
            var page = new SheetPage { title = me.retired ? "YOU GAVE UP" : place == 1 ? "YOU WON" : $"YOU CAME {Raceathon.Nth(place).ToUpperInvariant()}", sub = pays > 0 ? $"{pays:N0} credits  \u00b7  best lap {Raceathon.Clock(me.bestLap)}" : me.bestLap > 0f ? $"Best lap {Raceathon.Clock(me.bestLap)}" : "The Sanctum Ring Circuit", foot = $"{hangar.Credits:N0} credits" };
            page.rows.Add(new SheetRow { label = "Race again", chosen = () => { ui.CloseSheet(); r.hud.RemoveFromClassList("told"); Raceathon.Line(r.all.Select(o => o.how).ToList()); RaceStart(r); } });
            page.rows.Add(new SheetRow { label = "Back to the gardens", chosen = () => { ui.CloseSheet(); Unrace(); } });
            page.rows.Add(new SheetRow { heading = true, label = "THE BOARD" });
            foreach (var o in order) page.rows.Add(new SheetRow { label = $"{o.place}   {(o.you ? "You" : o.name)}", side = o.retired ? "gave up" : Raceathon.Clock(o.took), dim = !o.you });
            ui.Open(page);
            Snapshot();
        }
    }
}
