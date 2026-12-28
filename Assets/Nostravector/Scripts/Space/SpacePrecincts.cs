using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>Archiostal on foot: its numbered places (Precincts.cs), who is there, what one can buy, the apartment and its guests, and the way down.</summary>
    public partial class SpaceDirector
    {
        /// <summary>Somewhere in Archiostal: in the hall, in the gardens or below them.</summary>
        bool InPrecincts => inside != null && cave == null && decks == null && heavens.station.Flower;
        bool Underneath => InPrecincts && Precincts.Level(feet) == 2;

        readonly DeckPlan chartOfRing = new DeckPlan();
        AudioSource clubMusic, partyMusic;
        bool partying;
        int levelShown;

        // ------------------------------------------------------------ every frame

        /// <summary>Numbers over the places nearby, the map in the corner, and music where there is some.</summary>
        void Precincts_(float dt)
        {
            int level = Precincts.Level(feet);
            if (level != levelShown) { levelShown = level; Sanctum.Shows(level); Lit_(level); }
            ui.MarksBegin();
            if (!bout.On && talkingTo == null && !attends && InGardens)
                foreach (var s in Precincts.On(level))
                {
                    float far = Flat(s.at - feet).magnitude;
                    if (far < 7f || far > (level == 1 ? 120f : 62f)) continue;
                    ui.Mark(view, s.at + new Vector3(0f, level == 1 ? 5.4f : 3.4f, 0f), $"{s.number}  {s.name.ToUpperInvariant()}", Metres(far), s.tint);
                }
            if (level == 1 && !bout.On && talkingTo == null && !attends) AwakeMarks();
            if (!bout.On && talkingTo == null && !attends) InformantMark(level);
            ui.MarksEnd();
            RaceNears(dt);

            var p = chartOfRing;
            p.plan = Precincts.Chart(); p.deck = level; p.me = Precincts.Flat(level, feet); p.facing = facing;
            p.crew.Clear();
            foreach (var l in locals) if (l.guest && Precincts.Level(new Vector3(l.at.x, 0f, l.at.y)) == 1) p.crew.Add(new DeckPlan.Face { name = Speech.Name(l.who.look.callsign), mate = l.who is Stranger, deck = 1, number = 5, at = l.at, colour = l.who is Stranger ? new Color(1f, 0.78f, 0.34f) : Residents.Colour(l.who.alignment) });
            ui.Plan(ui.Films || doing != Doing.Walks ? null : p);

            Music(ref clubMusic, Precincts.Floor2, true, level == 2 ? 0.75f : 0f, 34f);
            Music(ref partyMusic, Precincts.Party, partying, partying && level == 1 ? 0.6f : 0f, 30f);
            foreach (var a in crowd.Around) if (a != talkingTo && Known(a)?.dances == true && !crowd.Fights(a)) a.actor.dance = Mathf.MoveTowards(a.actor.dance, 1f, dt * 6f);
        }

        void Music(ref AudioSource from, Vector3 at, bool on, float loud, float far)
        {
            if (!on) { if (from != null) from.volume = 0f; return; }
            if (from == null)
            {
                from = new GameObject("Music").AddComponent<AudioSource>();
                from.transform.SetParent(inside, false);
                from.clip = Sounds.Club(); from.loop = true; from.playOnAwake = false; from.spatialBlend = 0f; from.volume = 0f;
                from.Play();
            }
            float near = 1f - Mathf.InverseLerp(9f, far, Flat(at - feet).magnitude);
            from.volume = near * near * loud * GameSettings.Master * GameSettings.Music;
        }

        void Lit_(int level)
        {
            if (level == 1) { heavens.Indoors(); key.intensity = 1.25f; return; }
            key.intensity = 0f;
            RenderSettings.ambientSkyColor = new Color(0.34f, 0.32f, 0.46f); RenderSettings.ambientEquatorColor = new Color(0.30f, 0.26f, 0.38f); RenderSettings.ambientGroundColor = new Color(0.17f, 0.14f, 0.21f);
        }

        // ------------------------------------------------------------ what one can do there

        void Offers_precincts(Action<Vector3, float, string, Action> can)
        {
            foreach (var s in Precincts.On(Precincts.Level(feet)))
            {
                // The hangar has a desk of its own already
                if (s.use.Length == 0 || s.use == "port") continue;
                var one = s;
                can(s.at, s.use == "bulkhead" ? 6f : 3.4f, $"{s.number}  \u00b7  {s.does}", () => Uses_(one));
            }
            if (Underneath) foreach (var g in Precincts.Nine) { var one = g; can(g.at, 3.6f, $"Do business with {g.name}", () => Business(one)); }
        }

        void Uses_(Precincts.Spot s)
        {
            Sound(beep, 0.25f);
            switch (s.use)
            {
                case "transit": Transit_(); break;
                case "cafe": Menu_(s, Cups_); break;
                case "club": Menu_(s, Shots_); break;
                case "velvet": Menu_(s, Courses_); break;
                case "hospital": Doctor(s); break;
                case "home": Apartment(); break;
                case "down": Rides(Precincts.Find("up").at + new Vector3(0f, 0f, -2.6f), 180f, "THE UNDERWARD", "Nobody down here asks who you are. Return the favour"); break;
                case "up": Rides(Precincts.Find("down").at + new Vector3(3f, 0f, 0f), 90f, "THE SANCTUM RING", "Daylight again"); break;
                case "temple": Prays_(); break;
                case "bulkhead": Four_(); break;
                case "race": Marshals(); break;
            }
        }

        /// <summary>Somewhere else on the station, at once.</summary>
        void Rides(Vector3 to, float look, string big, string below)
        {
            ui.CloseSheet();
            ui.Prompt(null);
            Sound(warp, 0.18f, 1.6f);
            feet = Within(to, 0.45f);
            facing = orbit = look;
            tilt = 7f;
            placed = false;
            Lands();
            crowd.Look();
            ui.Notice("ARCHIOSTAL", big, 4f, below);
        }

        void Transit_()
        {
            var page = new SheetPage { title = "WARD TRANSIT", sub = "Every number on the ring, one stop each", foot = "Enter to go there  \u00b7  Esc to stay" };
            foreach (var s in Precincts.On(1))
            {
                var one = s;
                if (s.use == "transit") continue;
                page.rows.Add(new SheetRow { label = $"{s.number}   {s.name}", side = $"{Flat(s.at - feet).magnitude:N0} m", title = s.name.ToUpperInvariant(), about = s.about, chosen = () => { var way = Flat(s.at - feet); Rides(one.at + new Vector3(one.at.x > 8f ? -2.6f : one.at.x < -8f ? 2.6f : 0f, 0f, one.use == "temple" ? 3f : one.use == "port" ? 2f : 0f), one.at.x > 8f ? 90f : one.at.x < -8f ? -90f : 180f, one.name.ToUpperInvariant(), one.about); } });
            }
            ui.Open(page);
        }

        // ------------------------------------------------------------ cafés, bars and the cabaret

        /// <summary>What it is called, what it costs, what is said about it, and what one takes along: an item, or nothing.</summary>
        static readonly (string name, int price, string about, string takes)[] Cups_ =
        {
            ("Black coffee", 12, "From Earth, from a hill in Ethiopia that is still green.", ""), ("Malana tea", 9, "It smells of rain. The Grek drink it standing up.", ""), ("Orchid latte", 18, "Pink. Nobody can say what is in it, and everybody orders a second one.", ""),
            ("Honey cake", 14, "With honey from the hives beside the lake.", ""), ("Chompy breakfast", 35, "Eleven eggs. It is meant for one person.", ""), ("A thermal cell, to go", 120, "Gives your suit back half of its protection. They sell them beside the sugar.", "thermal")
        };
        static readonly (string name, int price, string about, string takes)[] Shots_ =
        {
            ("Event Horizon", 45, "Black, with one bubble that never comes up.", ""), ("Solar Flare", 38, "It is on fire. That is normal.", ""), ("Grek Sunrise", 32, "Gold at the top, green at the bottom.", ""), ("Eleven Quiet Minutes", 60, "Hamadalian. You will still be holding the glass when it is over.", ""), ("Water", 5, "The barkeeper nods. It is a wise order.", "")
        };
        static readonly (string name, int price, string about, string takes)[] Courses_ =
        {
            ("A table by the stage", 80, "With a candle, and a menu in seven languages.", ""), ("Erisian sparkling wine", 95, "Violet. It hums a little.", ""), ("Supper for one", 70, "Three courses, and nobody hurries you.", ""), ("Roses for the ensemble", 50, "They are collected after the show, and they always write a card back.", ""), ("Lemonade", 8, "With a paper umbrella.", "")
        };

        void Menu_(Precincts.Spot s, (string name, int price, string about, string takes)[] list)
        {
            var page = new SheetPage { title = s.name.ToUpperInvariant(), sub = $"{s.about}", foot = $"{hangar.Credits:N0} credits" };
            foreach (var (name, price, about, takes) in list)
            {
                bool dear = price > hangar.Credits;
                page.rows.Add(new SheetRow
                {
                    label = name, side = $"{price:N0} credits", dim = dear, title = name.ToUpperInvariant(), about = about + (takes.Length > 0 ? "" : " Warms you up: your suit recovers a little."),
                    chosen = () =>
                    {
                        if (dear || !hangar.Pay(price)) return;
                        if (takes.Length > 0) save.belongings.Add(takes, 1); else save.belongings.heat = Mathf.Min(Belongings.FullHeat, save.belongings.heat + 12f);
                        Sound(ping, 0.35f, 1.3f);
                        folk.Gain(takes.Length > 0 ? $"+1  {Items.Called(takes)}" : name, true);
                        Snapshot();
                        Menu_(s, list);
                    }
                });
            }
            ui.Open(page);
        }

        void Doctor(Precincts.Spot s)
        {
            var page = new SheetPage { title = "NANOMEDICAL HOSPITAL", sub = s.about, foot = $"{hangar.Credits:N0} credits" };
            page.rows.Add(new SheetRow { label = "Be looked after", side = "free", title = "BE LOOKED AFTER", about = "A minute inside the ring. Everything that hurts stops hurting, and your suit is sealed again.", chosen = () => { ui.CloseSheet(); vigour = MostVigour; save.belongings.heat = Belongings.FullHeat; Sound(warp, 0.25f, 1.7f); ui.Notice("NANOMEDICAL HOSPITAL", "GOOD AS NEW", 3.6f, "The sixth Ward sends no bills"); Snapshot(); } });
            page.rows.Add(new SheetRow { label = "A thermal cell from the pharmacy", side = "90 credits", dim = hangar.Credits < 90, title = "THERMAL CELL", about = "Cheaper than in the caf\u00e9, and it does not smell of coffee.", chosen = () => { if (!hangar.Pay(90)) return; save.belongings.Add("thermal", 1); folk.Gain($"+1  {Items.Called("thermal")}", true); Sound(ping, 0.35f, 1.2f); Snapshot(); Doctor(s); } });
            page.rows.Add(new SheetRow { label = "Give something for the ward", side = "500 credits", dim = hangar.Credits < 500, title = "GIVE SOMETHING", about = "For those who come in without a ship, without a name, and without anybody waiting outside.", chosen = () => { if (!hangar.Pay(500)) return; Sound(ping, 0.4f, 1.5f); ui.CloseSheet(); ui.Notice("THE SIXTH WARD", "THANK YOU", 3.6f, "Somebody will sleep in a bed tonight because of it"); Snapshot(); } });
            ui.Open(page);
        }

        void Prays_() => ui.Notice("THE TEMPLE OF ARCHAMUS", "HIS LIGHT IS ON YOU", 5f, "It is warm here, and quiet. Whatever you came with weighs a little less");
        void Four_() => ui.Notice("BULKHEAD 4", "SEALED", 5.5f, "Nine lamps for nine keys. All of them would have to be lit at once, and they never have been");

        // ------------------------------------------------------------ the nine

        void Business(Precincts.Gang g)
        {
            Sound(beep, 0.25f);
            int worth = Array.Find(SpaceStation.Goods, q => q.id == g.wants).worth, pays = Mathf.RoundToInt(worth * 1.75f), have = save.belongings.Count(g.wants);
            var page = new SheetPage { title = g.name.ToUpperInvariant(), sub = g.about, foot = $"{hangar.Credits:N0} credits" };
            string what = Items.Called(g.wants).ToLowerInvariant();
            void Sells(int many)
            {
                if (many < 1) return;
                page.rows.Add(new SheetRow { label = many == 1 ? $"Sell one {what}" : $"Sell all {many} {what}", side = $"{pays * many:N0} credits", title = Items.Called(g.wants).ToUpperInvariant(), about = "They pay three quarters more than any desk upstairs, and they do not write anything down.", chosen = () => { if (!save.belongings.Take(g.wants, many)) return; hangar.Earn(pays * many); Sound(ping, 0.4f); folk.Gain($"+{pays * many:N0} credits", true); Snapshot(); Business(g); } });
            }
            if (have == 0) page.rows.Add(new SheetRow { label = $"They want {what}", dim = true, about = $"Come back with {what}. They pay {pays:N0} credits for each, which is more than anybody upstairs does." });
            Sells(Mathf.Min(1, have));
            if (have > 1) Sells(have);
            page.rows.Add(new SheetRow { label = "What do you do here?", title = g.name.ToUpperInvariant(), about = g.about, chosen = () => { ui.CloseSheet(); var boss = crowd.Around.Find(a => a.who.id == "nine." + Array.IndexOf(Precincts.Nine, g) + ".0"); if (boss != null) StartTalking(boss); } });
            ui.Open(page);
        }

        // ------------------------------------------------------------ the apartment

        /// <summary>Whoever could come and stay: the player's own residents, and companions who are not walking beside them just now.</summary>
        IEnumerable<(string id, string name, Func<Resident> body)> Invitable()
        {
            foreach (var r in save.residents) { var one = r; yield return (r.id, Speech.Name(r.look.callsign), () => one); }
            var with = new HashSet<string>(Mates.Select(m => m.id));
            foreach (var f in CompanionFile.All)
            {
                if (with.Contains(f.id) || save.station.Ahead(f.id) || !save.station.company.Contains(f.id) && !(save.station.fled && f.id is "orion" or "nico" && !(f.id == "orion" && save.station.OrionAway))) continue;
                var file = f;
                if (!(f.Look(catalog) is WandererLook look)) continue;
                yield return (f.id, f.name, () => { look.callsign = file.name.ToUpperInvariant(); return new Stranger { id = file.id, look = look, trade = "your guest", rank = file.level }; });
            }
        }

        void Apartment()
        {
            var page = new SheetPage { title = "YOUR APARTMENT", sub = "Free of charge, with the compliments of the Order of Archamus", foot = $"{space.guests.Count} staying with you" };
            page.rows.Add(new SheetRow { label = partying ? "End the party" : "Throw a party", title = partying ? "END THE PARTY" : "THROW A PARTY", about = partying ? "The music stops, the lights go up, and somebody has to do the glasses." : "Music, lights and a dance floor. Everybody who stays with you dances, and the neighbours come over.", chosen = () => { ui.CloseSheet(); Parties(!partying); } });
            page.rows.Add(new SheetRow { label = "Rest for a while", title = "REST FOR A WHILE", about = "The bed is made. It is always made.", chosen = () => { ui.CloseSheet(); vigour = MostVigour; save.belongings.heat = Belongings.FullHeat; ui.Notice("YOUR APARTMENT", "RESTED", 3.4f, "The lake was the last thing you heard"); Snapshot(); } });
            page.rows.Add(new SheetRow { heading = true, label = "GUESTS" });
            bool any = false;
            foreach (var (id, name, _) in Invitable())
            {
                any = true;
                bool stays = space.guests.Contains(id);
                string one = id, who = name;
                page.rows.Add(new SheetRow { label = who, side = stays ? "stays with you" : "invite", title = who.ToUpperInvariant(), about = stays ? "They have a key. Choose this to ask for it back." : "Send them a key. They will be here before you have put the kettle on.", chosen = () => { if (stays) space.guests.Remove(one); else space.guests.Add(one); Sound(ping, 0.35f, stays ? 0.9f : 1.3f); Guests(); Snapshot(); Apartment(); } });
            }
            if (!any) page.rows.Add(new SheetRow { label = "Nobody to invite yet", dim = true, about = "Residents you have made and companions who are not travelling with you can stay here." });
            ui.Open(page);
        }

        void Parties(bool on)
        {
            partying = on;
            Precincts.Lights.Partying = on;
            Guests();
            Sound(on ? ping : thud, 0.4f, on ? 1.5f : 0.8f);
            if (on) ui.Notice("YOUR APARTMENT", "IT\u2019S A PARTY", 4f, space.guests.Count > 0 ? "Everybody is on the dance floor" : "The neighbours have heard the music, and they brought something to drink");
            else ui.Notice("YOUR APARTMENT", "GOOD NIGHT", 3f, "");
        }

        static readonly string[] GuestSays = { "And this costs nothing? Really nothing?", "I could get used to that lake.", "Somebody ate all the honey cake. It was me.", "Up there is the other end of this garden. I have been staring at it for an hour." };
        static readonly string[] PartySays = { "I can\u2019t hear you! It\u2019s a party!", "Who taught you to dance? Nobody? I can tell!", "Best night on this station, and I have seen a few." };

        /// <summary>Whoever stays there, and at a party whoever lives next door.</summary>
        void Guests()
        {
            locals.RemoveAll(l => l.guest);
            int n = 0;
            void Comes(Resident who)
            {
                float a = n * 2.4f, r = 1.6f + 0.42f * n;
                var spot = partying ? new Vector2(Precincts.Party.x + Mathf.Cos(a) * Mathf.Min(r, 3.6f), Precincts.Party.z + Mathf.Sin(a) * Mathf.Min(r, 3.6f)) : new Vector2(-28.5f - n % 3 * 1.7f, -103f - n / 3 * 2f);
                locals.Add(new Dweller { who = who, at = spot, roam = partying ? 0.6f : 2.6f, lines = partying ? PartySays : who is Stranger ? GuestSays : null, guest = true, dances = partying });
                n++;
            }
            foreach (var (id, _, body) in Invitable().ToList()) if (space.guests.Contains(id)) Comes(body());
            if (partying) for (int i = 0; n < 7; i++) Comes(Stranger.Made($"archiostal.neighbour.{i}", (Species)(i * 3 % 10), false, words.Words, catalog, i));
            crowd.Look();
        }

        // ------------------------------------------------------------ who else is there

        static readonly string[] BarSays = { "What\u2019ll it be?", "I hear everything and I remember nothing. It\u2019s in the contract.", "First time? Stay away from the thing with the bubble." },
            CafeSays = { "Welcome! Sit anywhere. The outside tables have the better view.", "The beans came in this morning. From Earth! Can you imagine?", "If the train is late, it is because I was talking to the driver." },
            DoctorSays = { "Sit down. No, properly.", "We see everybody. Grek, Grob, gangsters. They all make the same face at the needle.", "You have been shot at lately. It shows in your shoulders." },
            DanceSays = { "Don\u2019t talk, dance!", "The bass comes through the hull here. You can feel it in Ward Three.", "I came for one drink. That was on Tuesday." },
            ShowSays = { "Thank you, darling. We are on again in ten minutes.", "Forty thousand sequins, and I have sewn on every one of them myself.", "The trick is to smile with the feathers as well." },
            GuardSays = { "Move along.", "The boss is in the back. Hands where I can see them.", "Nice boots. Yours?" };

        /// <summary>Those who work and live in the numbered places. Called with everybody else of the hall.</summary>
        void Peoples()
        {
            if (!heavens.station.Flower) return;
            levelShown = 0;
            void One(string id, Species species, Vector3 at, float face, float roam, string trade, string[] lines, bool dances = false, Color? plate = null, Color? edge = null, int turn = 0)
            {
                var who = Stranger.Made(id, species, false, words.Words, catalog, turn);
                who.trade = trade;
                if (plate.HasValue) { who.look.plate = plate; who.look.edge = edge ?? plate; }
                locals.Add(new Dweller { who = who, at = new Vector2(at.x, at.z), roam = roam, post = roam < 0.1f && !dances ? face : (float?)null, lines = lines, dances = dances });
            }
            float y = SpaceStation.Terrace;
            One("archiostal.cafe.1", Species.Erisian, new Vector3(36f, y, -78f), -90f, 0.05f, "a barista", CafeSays, turn: 1);
            One("archiostal.cafe.2", Species.Grek, new Vector3(34f, y, -222f), -90f, 0.05f, "a tea master", CafeSays);
            One("archiostal.cafe.3", Species.Human, new Vector3(24f, y, -75f), 0f, 1.6f, "a regular", null, turn: 1); One("archiostal.cafe.4", Species.Oilkoumene, new Vector3(23f, y, -82f), 0f, 1.6f, "a poet, she says", null, turn: 1);
            One("archiostal.marshal", Species.Grek, Raceathon.Marshal, -90f, 0.05f, "the race marshal", MarshalSays, plate: new Color(0.16f, 0.30f, 0.20f), edge: new Color(1f, 0.85f, 0.54f), turn: 2);
            One("archiostal.doctor.1", Species.Oilkoumene, new Vector3(42.6f, y, -118f), -90f, 0.05f, "a doctor of the sixth Ward", DoctorSays);
            One("archiostal.doctor.2", Species.Human, new Vector3(44f, y, -112f), 0f, 3f, "a nurse", DoctorSays, turn: 1);
            for (int i = 0; i < 6; i++) One($"archiostal.walk.{i}", (Species)new[] { 3, 0, 3, 1, 5, 4 }[i], new Vector3(3f - i % 2 * 6f, y, -84f - i * 36f), 0f, 10f, i % 2 == 0 ? "a pilgrim" : "a gardener", null, turn: i);

            // The nine, each with two who stand at the door in the same colour
            for (int i = 0; i < Precincts.Nine.Length; i++)
            {
                var g = Precincts.Nine[i];
                Color plate = Color.Lerp(g.colour, Color.black, 0.45f), edge = g.colour;
                float s = g.at.x < Precincts.Below.x ? -1f : 1f;
                One($"nine.{i}.0", g.species, g.at + new Vector3(s * 2.2f, 0f, 0f), g.turn, 0.05f, "of " + g.name, g.says, false, plate, edge, i);
                One($"nine.{i}.1", g.species, g.at + new Vector3(-s * 4f, 0f, 3.6f), g.turn, 0.05f, "of " + g.name, GuardSays, false, plate, edge, i + 1);
                One($"nine.{i}.2", g.species, g.at + new Vector3(-s * 4f, 0f, -3.6f), g.turn, 0.05f, "of " + g.name, GuardSays, false, plate, edge, i);
            }
            Vector3 u = Precincts.Below;
            One("perihelion.bar", Species.Minotaurus, u + new Vector3(-37f, y, -37.6f), 180f, 0.05f, "the barkeeper of the Perihelion", BarSays);
            One("perihelion.dj", Species.Hamadalian, u + new Vector3(-28f, y, -66.2f), 0f, 0.05f, "DJ Syzygy", DanceSays, true, new Color(0.32f, 0.16f, 0.55f), new Color(1f, 0.4f, 0.75f), 1);
            for (int i = 0; i < 9; i++) { float a = i * 2.4f, r = 1.4f + 0.55f * i; One($"perihelion.{i}", (Species)(i * 7 % 10), Precincts.Floor2 + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), 0f, 0.5f, "out for the night", DanceSays, true, turn: i); }
            One("velvet.bar", Species.Erisian, u + new Vector3(20f, y, -37.9f), 180f, 0.05f, "the ma\u00eetre d\u2019 of the Velvet Orbit", new[] { "Good evening. Coats to the left, weapons to the right, applause wherever you like.", "Everything here is a dance and a costume, dear. If you came for something else, there is the lift." }, turn: 1);
            for (int i = 0; i < 3; i++) One($"velvet.show.{i}", (Species)new[] { 1, 0, 6 }[i], u + new Vector3(26f + i * 4f, y, -59.4f), 0f, 0.05f, "of the Velvet Orbit ensemble", ShowSays, true, new[] { new Color(0.75f, 0.10f, 0.30f), new Color(0.85f, 0.65f, 0.20f), new Color(0.25f, 0.30f, 0.80f) }[i], new Color(1f, 0.86f, 0.55f), i);
            for (int i = 0; i < 4; i++) One($"velvet.guest.{i}", (Species)new[] { 0, 2, 8, 4 }[i], u + new Vector3(22f + i * 5f, y, -53.4f), 180f, 0.05f, "a guest", new[] { "Shh. The best number comes now.", "I come for the band. No, truly, the band." }, turn: i);
            One("bulkhead.keeper", Species.Conqrix, u + new Vector3(5.4f, y, -77.6f), -30f, 0.05f, "the keeper of Bulkhead 4", new[] { "Bulkhead 4. My mother kept it, and hers. It has never been opened.", "One, two and three are shafts. Five to ninety are pantries. Four is Four.", "Nine lamps. When all of them burn at once, it opens. I would like to be off duty that day.", "Put your hand on it. It is warm. It should not be warm." });
            Guests();
            Hosts();
        }
    }
}
