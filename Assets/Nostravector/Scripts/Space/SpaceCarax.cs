using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, part 14: the siege of Carax. A film (Tools/Films/carax.py), then the avenue with Hak Chompjak, his cousin Arixal and Arixal's three sons beside the player, and the tower
    /// at the end of it: the player's own residents who have sworn themselves to Terra Imperia or to the Catharsis on the first floor, Taravesh, Tajiri Juko under his own name, what is left of
    /// Thomas Hawthorne (and of Orion Mascar, if the player killed him), and Lord Zark. Who they are and what they say is in CaraxTower.cs. In the user's words.
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly Rival Zealot_ = new Rival
        {
            id = "taravesh", name = "Taravesh", title = "High Priest of Zark", arms = "weapon.scythe.obsidian", hint = "He keeps away from you and throws what he has. Roll through it, and stay close to him", light = new Color(0.70f, 0.34f, 1f),
            second = "HE LIKES IT", third = "HE WANTS MORE", waits = "Taravesh is waiting for you to get up", speaks2 = Outpost.PriestSecond, speaks3 = Outpost.PriestThird, beaten = CaraxTower.PriestFalls,
            slow = 0.98f, mends = 0.20f, reaps = 0.9f, charges = 0.3f, leaps = 0f, volleys = 1.7f, blinks = 1.1f, spirals = 1.3f, drags = 1.0f, keeps = 7f
        },
        Scorned_ = new Rival
        {
            id = "malia", name = "Malia de Toro", title = "She has knelt to Lord Zark", arms = "weapon.sword.toledo", her = "her", hint = "", light = new Color(1f, 0.14f, 0.12f),
            second = "SHE WANTS IT QUIET", third = "SHE WANTS IT TO END", waits = "They are both waiting for you to get up", speaks2 = CaraxTower.MaliaSecond, speaks3 = CaraxTower.MaliaThird, beaten = CaraxTower.MaliaFalls, alone = CaraxTower.MaliaAlone,
            slow = 0.90f, mends = 0.22f, reaps = 1.5f, charges = 1.5f, leaps = 0.5f, volleys = 0f, blinks = 0.5f, spirals = 0f, drags = 0f, chains = 1, grand = false
        },
        Exalted_ = new Rival
        {
            id = "tajiri", name = "Tajiri Juko", title = "The Exalted One", arms = "weapon.axe.obsidian", hint = "He charges, and he turns on his heel. Step off his line, and strike when he stops", light = new Color(1f, 0.30f, 0.12f),
            second = "MURDER BREAKOUT", third = "HE WAS ALMOST A GOD", waits = "Tajiri Juko is waiting for you to get up", speaks2 = CaraxTower.HeirSecond, speaks3 = CaraxTower.HeirThird, beaten = CaraxTower.HeirFalls,
            slow = 0.90f, mends = 0.20f, reaps = 1.3f, charges = 1.9f, leaps = 1.5f, volleys = 0f, blinks = 0f, spirals = 0.6f, drags = 0f, chains = 2
        },
        Hollow_ = new Rival
        {
            id = "hawthorne-catharsis", name = "Thomas Hawthorne", title = "What the Catharsis made of him", arms = null, hint = "He leaps to where you stand. Roll out of the ring, and strike when he lands", light = new Color(1f, 0.16f, 0.10f),
            second = "THE CATHARSIS GAVE IT BACK", third = "FOR LORD ZARK", waits = "What is left of Hawthorne is waiting for you to get up", begins = CaraxTower.HawthorneBegins, speaks2 = CaraxTower.HawthorneSecond, speaks3 = CaraxTower.HawthorneThird, beaten = CaraxTower.HawthorneFalls, alone = CaraxTower.HawthorneThird,
            slow = 0.86f, mends = 0.20f, reaps = 1.3f, charges = 1.2f, leaps = 1.9f, volleys = 1.1f, blinks = 0.5f, spirals = 0.5f, drags = 0.6f, chains = 1
        },
        Ashen_ = new Rival
        {
            id = "orion-catharsis", name = "Orion Mascar", title = "What the Catharsis made of him", arms = null, hint = "He fights the way he taught you. Do not stand still, and never stand in front of him", light = new Color(1f, 0.34f, 0.10f),
            second = "HE WAS BETTER THAN THIS ONCE", third = "NOTHING LEFT TO LOSE", waits = "What is left of Orion is waiting for you to get up", begins = CaraxTower.OrionBegins, speaks2 = CaraxTower.OrionSecond, speaks3 = CaraxTower.OrionThird, beaten = CaraxTower.OrionFalls, alone = CaraxTower.OrionThird,
            slow = 0.84f, mends = 0.20f, reaps = 1.4f, charges = 1.8f, leaps = 1.2f, volleys = 1.3f, blinks = 0f, spirals = 0f, drags = 0f, chains = 2
        },
        Evil_ = new Rival
        {
            id = "zark", name = "Lord Zark", title = "The Prime Evil", arms = null, hint = "He can do everything that the others could. Watch his hands, and keep moving", light = new Color(1f, 0.10f, 0.06f),
            second = "HE IS ENJOYING THIS", third = "HE WILL BLIND ANOTHER GOD", waits = "Lord Zark has all the time there is", begins = CaraxTower.ZarkBegins, speaks2 = CaraxTower.ZarkSecond, speaks3 = CaraxTower.ZarkThird, beaten = CaraxTower.ZarkFalls,
            slow = 0.84f, mends = 0.16f, reaps = 1.2f, charges = 1.1f, leaps = 1.2f, volleys = 1.4f, blinks = 1.4f, spirals = 1.3f, drags = 1.2f, chains = 2
        };

        /// <summary>Ulmira I has fallen, and the only course that is open leads to Carax.</summary>
        bool ToCarax => Awake4 && save.station.ulmiraFallen && !save.station.zarkDown && !save.station.caraxSeen;
        /// <summary>They have landed on Carax. Until Lord Zark is down there is nothing else for them.</summary>
        bool Climbing => Awake4 && save.station.caraxSeen && !save.station.zarkDown;
        /// <summary>Malia de Toro killed Nico, and Nico is not coming back. Then she stands beside Taravesh.</summary>
        bool Scorned => save.station.duelDead == "nico";
        bool Tower => cave != null && cave.tower >= 0;

        /// <summary>A few of the Catharsis who belong together: where they stand, and whether they have seen anybody yet.</summary>
        class Pack_ { public float z; public bool up; public readonly List<(Brood.One one, Vector3 at)> them = new List<(Brood.One, Vector3)>(); public bool Gone => !them.Exists(t => t.one.Up); }
        readonly List<Pack_> packs_ = new List<Pack_>();
        /// <summary>The player's residents on the first floor, in the order in which they step forward, and how many were the player's own.</summary>
        readonly List<MarsBeasts.One> sworn2_ = new List<MarsBeasts.One>();
        int own_, steps_;
        bool faced2_, cleared_;
        float rest_;

        string Carax_goal
        {
            get
            {
                int n = cave.tower;
                if (homeward_) return "Walk out of the Bastion  \u00b7  by the door you came in";
                if (Open_) return "Look around the Bastion";
                if (save.station.towerFloor > n) return n == 0 ? "Enter the Bastion, at the end of the avenue" : "Climb on  \u00b7  the stairs are at the far side of the hall";
                if (n == 0) return packs_.Exists(p => p.up && !p.Gone) ? $"Fight up the avenue  \u00b7  {brood.Left} of them left" : "Fight up the avenue to the Bastion";
                if (n == 1) { int left = sworn2_.Count(o => o.does != MarsBeasts.Does.Kneels && o.does != MarsBeasts.Does.Falls); return faced2_ ? $"Beat those who swore themselves to him  \u00b7  {left} left" : "Somebody is standing in the hall"; }
                if (pair != null && n == 4) { var up_ = pair.Where(h => !h.down).ToList(); return !Fights ? "Two of them are waiting" : up_.Count == 1 ? "Beat " + up_[0].p.who.name : "Beat Thomas Hawthorne and Orion Mascar"; }
                if (pair != null) return Fights ? Pair_goal.Replace("the Exalted One", "Malia de Toro").Replace("the other one", "her") : "Taravesh is praying, and somebody is standing beside him";
                return pont == null ? "" : Fights ? "Beat " + pont.who.name : pont.who.name + " is waiting";
            }
        }

        // ------------------------------------------------------------ the way there

        /// <summary>They are there: the film first, and then the avenue. Somebody who only looks goes straight there.</summary>
        void Reaches_Carax() { if (!leaving) StartCoroutine(Opens_carax()); }

        IEnumerator Opens_carax()
        {
            hangar.Open = "";
            space.system = Pinnacle.Next;
            space.docked = false; space.ground = new Grounded(); space.stood = null; space.aboard = 0;
            if (real) save.place = new Place { scene = Here };
            Snapshot();
            if (!save.station.caraxSeen && real && Filmed(NightmareDirector.ToCarax))
            {
                leaving = true;
                AudioDirector.Instance?.FadeMusic(0f, 1.2f);
                NightmareDirector.Showing = NightmareDirector.ToCarax;
                yield return To(NightmareDirector.Here, true);
                yield break;
            }
            save.station.caraxSeen = save.station.caraxReached = true;
            yield return null;
            Lands_carax();
        }

        /// <summary>From the film, or a save: where they had come to, with everybody they have.</summary>
        void Lands_carax()
        {
            if (cave != null) Crumble(); else if (inside != null) Empty();
            space.ground = new Grounded();
            space.docked = false; space.stood = null;
            Arrive(false);
            StopAllCoroutines();
            vigour = MostVigour;
            space.aboard = 0;
            ui.Flying(false);
            ui.Letterbox(false);
            if (save.station.shellBreaker && save.belongings.Count(Arms.ShellBreaker) == 0) save.belongings.Add(Arms.ShellBreaker, 1);
            int n = Mathf.Clamp(save.station.towerFloor, 0, CaraxTower.Floors);
            if (Scorned && !save.station.maliaTurned) { save.station.maliaTurned = true; save.station.company.Remove("malia"); save.party.RemoveAll(c => c.id == "malia"); }
            Delves(CaraxTower.Avenue + n, false);
            doing = Doing.Walks;
            black = 1f; ui.Black = 1f;
            StartCoroutine(Shades_in());
            if (real) { save.place = new Place { scene = Here }; save.chapter = Mathf.Max(save.chapter, 4); Snapshot(); }
            AudioDirector.Instance?.FadeMusic(0.45f, 2f);
            Names_floor();
        }

        void Names_floor()
        {
            int n = cave.tower;
            ui.Notice(n == 0 ? "THE SIEGE OF CARAX" : $"THE BASTION  \u00b7  FLOOR {n} OF {CaraxTower.Floors}", cave.look.name.ToUpperInvariant(), 5f, n == 0 ? "The tower is at the end of it. The leaders of the galaxy are with you" : "");
        }

        /// <summary>In by the door, or up the stairs.</summary>
        IEnumerator Climbs_on(int n, bool above = false)
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            Sound(thud, 0.4f, 0.6f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            Crumble();
            yield return null;
            vigour = MostVigour;
            Delves(CaraxTower.Avenue + n, above);
            Snapshot();
            Names_floor();
            yield return null;
            doing = Doing.Walks;
        }

        // ------------------------------------------------------------ what stands there

        static readonly string[] Sons_ = { "kiv", "zhar", "ulma" };
        /// <summary>In the user's words: Hak all the way up, with Arixal, and Archamus, Am-Grek, Darius Ancin, Vishara and Timpur IV follow as well.</summary>
        static readonly string[] Allied_ = { "hak", "arixal", "archamus", "am-grek", "darius", "vishara", "timpur" };

        /// <summary>A floor has been put up. Whatever they have done already stays done.</summary>
        void Mounts_tower()
        {
            Kindles();
            foreach (var c in curtain) if (c != null) Destroy(c.gameObject);
            curtain = null;
            hisSaid = faced2_ = cleared_ = false;
            brood = null; praying_ = null; duelM = duelN = duelMe = null; duels_ = homeward_ = false;
            packs_.Clear(); sworn2_.Clear(); lying_.Clear(); tracer_ = null; traced_ = 0f;
            own_ = steps_ = 0; rest_ = 0f;
            int n = cave.tower;
            bool done = save.station.towerFloor > n;
            cavern.Opens(done);
            // The leaders of the galaxy all the way up, and the sons as far as the door
            if (party != null && !Open_)
            {
                int i = 0;
                foreach (string id in Allied_.Take(save.station.crown > 0 ? 0 : PhoneGraphics.Sparing ? 2 : Allied_.Length).Concat(n == 0 || Dark_ && n == CaraxTower.Floors ? Sons_ : Array.Empty<string>()).Concat(Dark_ ? Fate.Doomed[n].SelectMany(d => d).Where(Allied_.Contains) : Array.Empty<string>()).Distinct().ToArray())
                    if (party.Mate(id) == null) party.Visit(id, cave.Inside(feet + new Vector3((i++ % 2 == 0 ? -1.4f : 1.4f) * (1 + i / 2), 0f, -0.9f), 0.4f), facing);
                Allies();
            }
            if (done) return;
            if (n == 0) Mans_avenue();
            else if (n == 1) Musters_sworn();
            else if (n == 2 && Scorned) Forges_scorned();
            else if (n == 4 && Era.OrionTaken(save)) Forges_dead();
            else if (n == CaraxTower.Floors && save.station.crown > 0) Seats_heir();
            else Seats_(n);
        }

        void Leaves_tower() { packs_.Clear(); sworn2_.Clear(); lying_.Clear(); tracer_ = null; }

        /// <summary>One of those with a name, with his back to the stairs.</summary>
        void Seats_(int n)
        {
            var (who, level, most, look) = n switch
            {
                2 => (Zealot_, CaraxTower.PriestLevel, 7000f, Of_(Species.Grek, "Taravesh")),
                3 => (Exalted_, CaraxTower.HeirLevel, 8000f, Person_("TajiriJuko", 0, "TAJIRI JUKO")),
                4 => (Hollow_, CaraxTower.HawthorneLevel, 9400f, Person_("CatharsisHawthorne", 0, "THOMAS HAWTHORNE")),
                _ => (Evil_, CaraxTower.ZarkLevel, 13000f, Person_("LordZark", 0, "LORD ZARK"))
            };
            hisSaid = false;
            pont = new Pont { who = who, level = level, hard = 1f + 0.012f * (level - 18), most = most * Levels.Might(level - 15) };
            pont.health = pont.most;
            pont.actor = PrologueActor.Cast(who.name, look, catalog, inside);
            pont.actor.pace = 0f;
            if (who == Evil_) pont.actor.transform.localScale *= 1.1f;
            if (who.arms != null) pont.actor.Wield(who.arms);
            Awaits();
        }

        // ------------------------------------------------------------ the avenue

        void Mans_avenue()
        {
            brood = new Brood(inside, catalog, impacts)
            {
                Inside = (p, wide) => cave.Inside(p, Mathf.Min(wide, 0.45f)), Toward = (a, b) => cave.Toward(a, b), Ray = (a, b) => cave.Sees(a, b) ? 1f : 0f, Mauls = Claws_, Breaks = Broken_, Sound = (clip, loud, pitch) => Sound(clip, loud, pitch),
                Spots = o => brood.Wakes(o)
            };
            bool few = PhoneGraphics.Sparing;
            Posts(15f, few ? 2 : 3, 4.2f, false);
            Posts(27f, few ? 2 : 3, 4.2f, false);
            Posts(50f, few ? 2 : 4, 7.5f, false);
            Posts(71f, few ? 2 : 3, 4.6f, true);
            StartCoroutine(Scorned ? Chats_(("hak", CaraxTower.HakArrives), ("arixal", CaraxTower.ArixalArrives), ("hak", CaraxTower.HakMisses)) : Chats_(("hak", CaraxTower.HakArrives), ("arixal", CaraxTower.ArixalArrives)));

            void Posts(float z, int many, float wide, bool commander)
            {
                var pack = new Pack_ { z = z };
                for (int i = 0; i < many; i++)
                {
                    float x = many == 1 ? 0f : Mathf.Lerp(-wide, wide, i / (many - 1f));
                    bool first = commander && i == many / 2;
                    var at = cave.Inside(new Vector3(x, 0f, z + (first ? 1.8f : i % 2 * 1.3f)), 0.6f);
                    var one = brood.Add(at, 180f, first ? 13f : 3.2f, first);
                    one.fierce = 1.1f;
                    // They only stand there until somebody comes near
                    one.wakes = Asleep;
                    pack.them.Add((one, at));
                }
                packs_.Add(pack);
            }
        }
        const float Asleep = 1e6f;
        static bool Stirred_(Brood.One o) => o.Up && o.wakes < Asleep;

        void Fights_avenue(float dt)
        {
            if (brood == null) return;
            foreach (var p in packs_)
            {
                if (p.up || p.Gone || !(feet.z > p.z - 12f || p.them.Exists(t => t.one.health < t.one.most || !t.one.Up))) continue;
                p.up = true;
                foreach (var (one, _) in p.them) one.wakes = one.time + Random.Range(0.05f, 0.5f);
                Sound(Sounds.Roar(0), 0.5f, 0.6f);
            }
            Prowls_brood(dt);
            if (brood.Left > 0) return;
            if ((rest_ += dt) < 1.4f) return;
            brood.Remove(); brood = null;
            packs_.Clear();
            Clears_(900f);
            ui.Notice("THE AVENUE IS YOURS", "ENTER THE BASTION", 5f, "Kiv, Zhar and Ulma hold it behind you");
            StartCoroutine(Chats_(("kiv", CaraxTower.KivStays), ("zhar", CaraxTower.ZharStays), ("ulma", CaraxTower.UlmaStays)));
        }

        /// <summary>One of those who came along strikes at a shell. It only cracks a little.</summary>
        Vector3? Chips_(Vector3 from, float heading, float reach) => brood?.Struck(from, heading, reach, 45f, 0.30f, 1)?.at;
        /// <summary>The nearest of those who have seen them, for somebody who came along.</summary>
        Brood.One Shell_near(Vector3 at, float within)
        {
            if (!Tower || brood == null) return null;
            Brood.One best = null;
            foreach (var o in brood.all) { if (!Stirred_(o)) continue; float far = (Flat(o.at) - Flat(at)).magnitude; if (far < within) { within = far; best = o; } }
            return best;
        }

        // ------------------------------------------------------------ those who swore themselves to him

        const int SwornMost = 8, SwornLeast = 5, Forward = 4;

        /// <summary>The player's own residents who would go for them anyway, the strongest first, and strangers for as many as are missing.</summary>
        void Musters_sworn()
        {
            var now = DateTime.UtcNow;
            int most = PhoneGraphics.Sparing ? 5 : SwornMost;
            var those = save.residents == null ? new List<Resident>() : save.residents.Where(r => Loyalists.Of(r) is Cause.Imperia or Cause.Catharsis && save.guild?.members.Exists(m => m.id == r.id && m.follows) != true).OrderByDescending(r => Residents.Level(r, now)).ThenBy(r => r.id, StringComparer.Ordinal).Take(most).ToList();
            own_ = those.Count;
            for (int i = those.Count; i < SwornLeast; i++) those.Add(Loyalists.Follower(40 + i, Mathf.Max(CaraxTower.Guards, save.growth.Level - 2), catalog, i % 2 == 0));
            for (int i = 0; i < those.Count; i++)
            {
                var r = those[i];
                string name = Speech.Name(r.look.callsign);
                var body = PrologueActor.Cast(name, r.look, catalog, inside);
                if (r.worn != null && r.worn.Exists(w => !string.IsNullOrEmpty(w))) Armoury.Dress(body, r.look, catalog, r.worn);
                int level = Mathf.Max(Residents.Level(r, now), i < own_ ? 1 : CaraxTower.Guards);
                string arms = Arms.For(r, new Personality(r), level);
                body.Wield(string.IsNullOrEmpty(arms) ? "weapon.sword.service" : arms);
                // Two rows: those in front first, and the others a good way behind them
                int row = i / Forward, k = i % Forward, wide = Mathf.Min(Forward, those.Count - row * Forward);
                var at = cave.Inside(new Vector3((k - (wide - 1) * 0.5f) * 3.2f, 0f, 52f + 14f * row + (k % 2) * 0.8f), 0.5f);
                var one = beasts.Stands(at, body, name, r.look.gender == Gender.Female, level);
                one.cause = Loyalists.Of(r) is var side && side != Cause.None ? side : Loyalists.Drawn(r.look.species, r.personality);
                sworn2_.Add(one);
            }
        }

        void Faces_sworn(float dt)
        {
            static bool Up(MarsBeasts.One o) => o.does != MarsBeasts.Does.Kneels && o.does != MarsBeasts.Does.Falls;
            if (cleared_) return;
            if (!faced2_)
            {
                if (feet.z < 34f) return;
                faced2_ = true;
                ui.Notice("SWORN TO LORD ZARK", own_ == 0 ? "THOSE WHO CAME TO HIM" : own_ == 1 ? "ONE OF YOUR OWN RESIDENTS" : $"{own_} OF YOUR OWN RESIDENTS", 4.6f, "Nobody has to die in here. Beat them, and they will stay down");
                StartCoroutine(Chats_(("hak", CaraxTower.HakKnows)));
                Steps_up(Forward);
            }
            int left = sworn2_.Count(Up), busy = sworn2_.Count(o => Up(o) && !o.held);
            if (busy < 2 && left > busy) Steps_up(steps_ + 2);
            if (left > 0) { rest_ = 0f; return; }
            if ((rest_ += dt) < 1.2f) return;
            cleared_ = true;
            if (Owed_here() != null) { ui.Notice("THEY LAY DOWN THEIR WEAPONS", "NOBODY DIED", 3f, ""); StartCoroutine(Falls_sworn()); return; }
            Clears_(1200f);
            ui.Notice("THEY LAY DOWN THEIR WEAPONS", "NOBODY DIED", 5f, own_ == 0 ? "The stairs are open" : "They will find their own way home. The stairs are open");
        }

        /// <summary>So many of them have stepped forward by now.</summary>
        void Steps_up(int to)
        {
            for (; steps_ < Mathf.Min(to, sworn2_.Count); steps_++)
            {
                var one = sworn2_[steps_];
                beasts.Rouses(one);
                if (steps_ % 2 == 0 && party?.Speaking != true && !voice_.isPlaying) ui.Speak(one.name.ToUpperInvariant(), steps_ < Forward ? Loyalists.Shout(one.cause) : Loyalists.Come(one.cause));
            }
        }

        // ------------------------------------------------------------ every frame in there

        void Climbs_(float dt)
        {
            if (lying_.Count > 0) Lies_(dt);
            if (cave.tower == 0) { Fights_avenue(dt); return; }
            Falls_due();
            if (scripted) return;
            if (cave.tower == 1) { Faces_sworn(dt); return; }
            if (pair != null) { Duos(dt); return; }
            Lurks(dt);
            Preaching(dt);
            Haunts_(dt);
        }

        // ------------------------------------------------------------ Taravesh, and Malia de Toro beside him

        void Forges_scorned()
        {
            // Her own clothes, in black, with a red edge and a red cape
            var hers = CompanionFile.Get("malia").Look(catalog);
            hers.plate = new Color(0.022f, 0.016f, 0.018f); hers.edge = new Color(0.72f, 0.03f, 0.04f); hers.cloak = new Color(0.30f, 0.012f, 0.018f);
            Forges_two((Scorned_, hers, CaraxTower.PriestLevel, 4600f), (Priest, Of_(Species.Grek, "Taravesh"), CaraxTower.PriestLevel, 4600f));
        }

        /// <summary>What is left of Thomas Hawthorne, and of Orion Mascar, side by side. In the user's words: both together, not one or the other.</summary>
        void Forges_dead()
        {
            Forges_two((Hollow_, Person_("CatharsisHawthorne", 0, "THOMAS HAWTHORNE"), CaraxTower.HawthorneLevel, 6000f), (Ashen_, Person_("CatharsisOrion", 0, "ORION MASCAR"), CaraxTower.OrionLevel, 6000f));
        }

        void Forges_two((Rival who, WandererLook look, int level, float most) one, (Rival who, WandererLook look, int level, float most) two)
        {
            Pont Made((Rival who, WandererLook look, int level, float most) of)
            {
                var p = new Pont { who = of.who, level = of.level, hard = 1f + 0.012f * (of.level - 18), most = of.most * Levels.Might(of.level - 15) };
                p.health = p.most;
                p.actor = PrologueActor.Cast(of.who.name, of.look, catalog, inside);
                p.actor.pace = 0f;
                if (of.who.arms != null) p.actor.Wield(of.who.arms);
                return p;
            }
            pair = new List<Duellist>
            {
                new Duellist { p = Made(one), where = where, lane = lane, glare = glare, veil = veil_ },
                new Duellist
                {
                    p = Made(two), where = Streak.Begin(inside, Void_, Streak.Kind.Ward, "Where it lands"), lane = Streak.Begin(inside, Void_, Streak.Kind.Stripe, "What he pulls with"),
                    glare = Streak.Begin(inside, two.who.light, Streak.Kind.Ball, "Glare"), veil = Streak.Begin(inside, Void_, Streak.Kind.Ball, "Gone")
                }
            };
            foreach (var h in pair) foreach (var s in new[] { h.where, h.lane, h.glare, h.veil }) s.Hide();
            prayer = Streak.Begin(inside, Priest.light, Streak.Kind.Stripe, "Prayer");
            blessed = Streak.Begin(inside, Priest.light, Streak.Kind.Ball, "Blessed");
            prayer.Hide(); blessed.Hide();
            Awaits_pair();
        }

        /// <summary>They turn round together, and each of them has one thing to say.</summary>
        IEnumerator Meets_dead()
        {
            Quiets();
            cave.shut = true;
            var stand = new Vector3(Mathf.Clamp(feet.x, -2f, 2f), 0f, Mathf.Max(feet.z, Cavern.HallLong + 7f));
            feet = stand; facing = 0f; regards = (pair[0].p.at + pair[1].p.at) * 0.5f;
            Gathers(stand);
            Behind_(stand, Vector3.back);
            Sound(warp, 0.4f, 0.5f);
            folk.Skip(true);
            for (int i = 0; i < 2 && !hisSaid && !skipped_; i++)
            {
                var h = pair[i];
                float side = i == 0 ? -1f : 1f;
                yield return Growls(h.p.who.begins, (t, l) =>
                {
                    h.p.yaw = Mathf.MoveTowardsAngle(h.p.yaw, 180f, 150f * Time.deltaTime);
                    // Both of them first, and then whoever speaks
                    var mid = (pair[0].p.at + pair[1].p.at) * 0.5f;
                    if (h == pair[0] && t < l * 0.4f) Shoots(mid + new Vector3(0f, 1.5f, -5.2f + 0.2f * t), mid + new Vector3(0f, 1.45f, 0f), 42f);
                    else Shoots(h.p.at + new Vector3(side * 0.7f, 1.65f, -2.0f + 0.04f * t), h.p.at + new Vector3(0f, 1.66f, 0f), 35f);
                }, h.p.who.Caps, h.p.actor);
                if (pair == null) yield break;
            }
            hisSaid = true;
            for (int i = 0; i < 2; i++)
            {
                var k = pair[i].p;
                k.at = stand + new Vector3(i == 0 ? -2.6f : 2.6f, 0f, 8.6f); k.pace = 0f; k.yaw = 180f; k.actor.kneel = k.actor.headYaw = 0f;
            }
            Begins_pair();
        }

        /// <summary>Both of them go down, one after the other, and what the Catharsis is made of goes out of them.</summary>
        IEnumerator Ends_dead()
        {
            Quiets();
            Clears_air();
            foreach (var h in pair) { Takes(h); Stills(); h.p.actor.Calm(); h.p.up = 0f; h.p.Set(Pont.Does.Kneels); }
            cavern.anger = 0f; cavern.flash = 1.2f;
            Sound(blast, 0.7f, 0.5f);
            for (float t = 0f; t < 0.45f; t += Time.deltaTime) { shade_ = t / 0.45f; Holds(Mathf.Min(Time.deltaTime, 0.05f)); yield return null; if (pair == null) yield break; }
            for (int i = 0; i < 2; i++) { pair[i].p.at = Cavern.Centre + new Vector3(i == 0 ? -1.9f : 1.9f, 0f, 9.6f); pair[i].p.yaw = i == 0 ? 174f : 186f; }
            feet = Cavern.Centre + new Vector3(0f, 0f, 4.6f); facing = 0f; regards = (pair[0].p.at + pair[1].p.at) * 0.5f;
            Musters_beside();
            foreach (var m in allies) m.who.who.actor.Wield(null);
            StartCoroutine(Shade_off());
            folk.Skip(true);
            while (pair.Count > 0)
            {
                var h = pair[0];
                var at = h.p.at;
                float side = h.p.who == Hollow_ ? 1f : -1f;
                front = h; Takes(h);
                if (!skipped_) yield return Growls(h.p.who.beaten, (t, _) => Shoots(at + new Vector3(0.9f * side, 1.0f, -1.9f + 0.03f * t), at + new Vector3(0f, 1.22f, 0f), 37f), h.p.who.Caps, h.p.actor);
                if (pair == null) yield break;
                foreach (var s in new[] { h.where, h.lane, h.veil }) s.Hide();
                corpse = h.p.actor;
                // The last one stays in the list until he is gone: nobody walks off in the middle of it
                if (pair.Count > 1) pair.Remove(h);
                Sound(thud, 0.9f, 0.5f);
                for (float t = 0f; t < 2.5f && !skipped_; t += Time.deltaTime)
                {
                    if (Skips_()) skipped_ = true;
                    float fall = Mathf.Clamp01(t / 1.1f), u = Mathf.Clamp01((t - 1.0f) / 1.5f);
                    corpse.kneel = 1f - Mathf.Clamp01(fall * 2f); corpse.pace = -1f; corpse.collapse = Mathf.Lerp(0.45f, 1f, fall); corpse.hunch = corpse.headPitch = 0f; corpse.ground = at;
                    if (u > 0f) { h.glare.Around(inside.TransformPoint(at + new Vector3(0f, 0.5f + 2.2f * u, 0f)), 0.6f + 1.6f * u, 1f - u); corpse.Body.Darken(u); }
                    Holds(Mathf.Min(Time.deltaTime, 0.05f));
                    Shoots(at + new Vector3(2.4f * side, 1.2f + 0.2f * t, -2.2f), at + new Vector3(0f, 0.5f, 0f), 42f);
                    yield return null;
                    if (pair == null) yield break;
                }
                h.glare.Hide();
                Destroy(corpse.gameObject); corpse = null;
                if (pair.Count == 1 && pair[0] == h) break;
            }
            pair = null; held_ = front = null; pont = null;
            save.station.Meets(Hollow_.id); save.station.Meets(Ashen_.id);
            Stirs();
            Settles_();
            Clears_(5200f);
            ui.Notice("HAWTHORNE AND MASCAR", "IT IS QUIET", 6f, "This time they stay dead. The stairs are open");
        }

        /// <summary>He introduces her, and she turns round.</summary>
        IEnumerator Meets_scorned()
        {
            Quiets();
            cave.shut = true;
            Duellist her = pair[0], priest = pair[1];
            var stand = new Vector3(Mathf.Clamp(feet.x, -2f, 2f), 0f, Mathf.Max(feet.z, Cavern.HallLong + 7f));
            feet = stand; facing = 0f; regards = (her.p.at + priest.p.at) * 0.5f;
            Gathers(stand);
            Behind_(stand, Vector3.back);
            Sound(warp, 0.4f, 0.5f);
            Vector3 a1 = her.p.at, a2 = priest.p.at, to1 = stand + new Vector3(2.5f, 0f, 8.2f), to2 = stand + new Vector3(-2.5f, 0f, 9.4f);
            folk.Skip(true);
            if (!hisSaid)
            {
                yield return Growls(CaraxTower.PriestGuest, (t, l) =>
                {
                    float k = Mathf.Clamp01(t / 1.2f);
                    priest.p.actor.kneel = 1f - Mathf.SmoothStep(0f, 1f, k);
                    priest.p.yaw = Mathf.MoveTowardsAngle(priest.p.yaw, 180f, 190f * Time.deltaTime);
                    if (t < l * 0.55f) Shoots(a2 + new Vector3(0.7f, 1.7f, -2.3f + 0.05f * t), a2 + new Vector3(0f, 1.7f, 0f), 37f); else Shoots(a1 + new Vector3(-1.1f, 1.5f, -2.2f + 0.05f * t), a1 + new Vector3(0f, 1.5f, 0f), 36f);
                }, Priest.Caps, priest.p.actor);
                for (int i = 0; i < CaraxTower.Malia.Length && !skipped_; i++)
                {
                    if (pair == null) yield break;
                    int n = i;
                    yield return Growls(CaraxTower.Malia[i], (t, _) =>
                    {
                        her.p.yaw = Mathf.MoveTowardsAngle(her.p.yaw, 180f, 130f * Time.deltaTime);
                        Shoots(a1 + new Vector3(n == 0 ? 0.6f : -0.5f, 1.55f, -1.7f + 0.03f * t), a1 + new Vector3(0f, 1.54f, 0f), 33f);
                    }, Scorned_.Caps, her.p.actor);
                }
            }
            if (pair == null) yield break;
            hisSaid = true;
            her.p.at = to1; priest.p.at = to2;
            foreach (var h in pair) { h.p.pace = 0f; h.p.yaw = 180f; h.p.actor.kneel = h.p.actor.headYaw = 0f; }
            Begins_pair();
        }

        /// <summary>He dies, and likes it. She does not die: whatever it was lets go of her, and somebody carries her down.</summary>
        IEnumerator Ends_scorned()
        {
            Quiets();
            Clears_air();
            Duellist her = pair[0], priest = pair[1];
            foreach (var h in pair) { Takes(h); Stills(); h.p.actor.Calm(); h.p.up = 0f; h.p.Set(Pont.Does.Kneels); }
            cavern.anger = 0f; cavern.flash = 1.2f;
            Sound(blast, 0.7f, 0.5f);
            Vector3 hers = Cavern.Centre + new Vector3(1.9f, 0f, 9.4f), his = Cavern.Centre + new Vector3(-1.9f, 0f, 10f), stand = Cavern.Centre + new Vector3(0f, 0f, 4.6f);
            for (float t = 0f; t < 0.45f; t += Time.deltaTime) { shade_ = t / 0.45f; Holds(Mathf.Min(Time.deltaTime, 0.05f)); yield return null; if (pair == null) yield break; }
            her.p.at = hers; priest.p.at = his; her.p.yaw = 186f; priest.p.yaw = 174f;
            feet = stand; facing = 0f; regards = (hers + his) * 0.5f;
            Musters_beside();
            foreach (var m in allies) m.who.who.actor.Wield(null);
            foreach (var h in pair) h.p.actor.Wield(null);
            StartCoroutine(Shade_off());
            folk.Skip(true);
            yield return Growls(CaraxTower.PriestFalls, (t, _) => Shoots(his + new Vector3(0.9f, 1.0f, -1.9f + 0.03f * t), his + new Vector3(0f, 1.22f, 0f), 37f), Priest.Caps, priest.p.actor);
            if (pair == null) yield break;
            // He falls where he knelt. He is not one of the two any more, and stays there
            corpse = priest.p.actor;
            foreach (var s in new[] { priest.where, priest.lane, priest.glare, priest.veil }) s.Hide();
            pair.Remove(priest); front = her; Takes(her);
            Sound(thud, 0.9f, 0.5f);
            void Sinks_(float t) { float fall = Mathf.Clamp01(t / 1.3f); corpse.kneel = 1f - Mathf.Clamp01(fall * 2f); corpse.pace = -1f; corpse.collapse = Mathf.Lerp(0.45f, 1f, fall); corpse.hunch = corpse.headPitch = 0f; corpse.ground = his; }
            if (!skipped_) yield return Growls(CaraxTower.MaliaFalls, (t, _) => { Sinks_(t); glare.Around(inside.TransformPoint(hers + new Vector3(0f, 1f + 0.5f * t, 0f)), 0.5f + 0.35f * t, 0.9f * Mathf.Clamp01(1f - t / 3.5f)); Shoots(hers + new Vector3(-0.8f, 1.05f, -1.7f + 0.03f * t), hers + new Vector3(0f, 1.12f, 0f), 34f); }, Scorned_.Caps, her.p.actor);
            if (pair == null) yield break;
            Sinks_(2f);
            glare.Hide();
            if (!skipped_ && party?.Mate("hak") is Companion hak) yield return Growls(CaraxTower.HakCarries, (t, _) => Shoots(hers + new Vector3(0.9f, 1.0f, 1.3f), hak.who.at + new Vector3(0f, 1.5f, 0f), 40f), hak.file.name.ToUpperInvariant(), hak.who.actor);
            if (pair == null) yield break;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime) { shade_ = t / 0.5f; Holds(Mathf.Min(Time.deltaTime, 0.05f)); yield return null; if (pair == null) yield break; }
            foreach (var s in new[] { her.where, her.lane, her.glare, her.veil }) s.Hide();
            Destroy(her.p.actor.gameObject);
            pair = null; held_ = front = null; pont = null;
            save.station.Meets("taravesh");
            Stirs();
            Settles_();
            StartCoroutine(Shade_off());
            Clears_(3200f);
            ui.Notice("TARAVESH DIED SMILING", "MALIA DE TORO IS ALIVE", 6f, "Kiv carries her down to the ships. The stairs are open");
        }

        /// <summary>It is done here, and stays done.</summary>
        void Clears_(float worth)
        {
            save.station.towerFloor = Mathf.Max(save.station.towerFloor, cave.tower + 1);
            cavern.Opens(true);
            Sound(warp, 0.4f, 0.6f);
            Told_($"carax.{cave.tower}", worth);
            vigour = MostVigour;
            Snapshot();
        }

        /// <summary>They went down, and are back at the door. Whoever is beaten stays beaten.</summary>
        void Again_tower()
        {
            foreach (var p in packs_)
            {
                p.up = false;
                foreach (var (one, at) in p.them) if (one.Up) { one.at = at; one.yaw = 180f; one.does = Brood.Does.Hunts; one.time = 0f; one.wakes = Asleep; one.actor.Calm(); }
                // What is left of a pack that was struck would wake at once
                foreach (var (one, _) in p.them) if (one.Up) one.most = one.health;
                p.them.RemoveAll(t => !t.one.Up);
            }
            if (sworn2_.Count == 0 || cleared_) return;
            steps_ = 0; faced2_ = false;
            sworn2_.RemoveAll(o => o.does is MarsBeasts.Does.Kneels or MarsBeasts.Does.Falls);
            foreach (var o in sworn2_) o.held = true;
        }

        void Tower_(ref string offer, ref Action does, Func<Vector3, float> off, bool awake)
        {
            int n = cave.tower;
            if (homeward_ && off(cave.down) < 3.2f) { offer = "Walk out into the city"; does = () => StartCoroutine(Leaves_keep()); return; }
            // Once it is over the Bastion is a part of the city like any other, and the stairs lead both ways
            if (!homeward_ && Open_ && off(cave.down + cave.downWay) < 2.6f) { offer = n == 1 ? "Walk out into the city" : $"Down to {CaraxTower.Look(cave.floor - 1).name.Replace("The ", "the ")}"; does = () => StartCoroutine(n == 1 ? Leaves_keep() : Climbs_on(n - 1, true)); return; }
            if (!homeward_ && n < CaraxTower.Floors && off(cave.up + cave.upWay) < 2.9f)
            {
                if (save.station.towerFloor > n) { offer = n == 0 ? "Enter the Bastion" : n == 4 && Fate.Road(save.station) == "bad" ? "Climb on to Lord Zark  \u00b7  nobody comes back from this" : $"Climb on  \u00b7  {CaraxTower.Look(cave.floor + 1).name}"; does = () => StartCoroutine(Climbs_on(n + 1)); }
                else if (!Fights) { offer = n == 0 ? "The door is barred" : "The stairs are barred"; does = () => ui.Notice(n == 0 ? "THE DOOR IS BARRED" : "THE STAIRS ARE BARRED", (n == 0 ? "THE CATHARSIS" : cave.look.warden).ToUpperInvariant(), 3f, n == 0 ? "Nobody goes in while they hold the avenue" : "Nobody goes up before that is settled"); }
                return;
            }
            if (!awake && !Fights && Shell_near(feet, 16f) == null) Offers(ref offer, ref does, true);
        }

        /// <summary>What those who came along have to say while everybody goes on. Nothing stops for it.</summary>
        IEnumerator Chats_(params (string id, Crypt.Line line)[] lines)
        {
            var here_ = cave;
            for (float t = 0f; t < 1.4f; t += Time.deltaTime) yield return null;
            foreach (var (id, line) in lines)
            {
                while (cave == here_ && (party == null || party.Speaking || scripted || voice_ != null && voice_.isPlaying)) yield return null;
                if (cave != here_ || leaving) yield break;
                party.Tells(id, line.text, line.Recording);
                for (float t = 0f; t < 0.3f; t += Time.deltaTime) yield return null;
            }
        }

        // ------------------------------------------------------------ those with a name

        /// <summary>What is said before it begins.</summary>
        IEnumerator Opens_tower()
        {
            var who = pont.who;
            if (who.heir != null) { yield return Opens_heir(); yield break; }
            var lines = who == Zealot_ ? CaraxTower.Priest : who == Exalted_ ? CaraxTower.Heir : new[] { who.begins };
            for (int i = 0; i < lines.Length && !skipped_; i++)
            {
                // He says his name himself, and they see him for it
                yield return Growls(lines[i], Around_him(i == 0 ? 0 : i == 1 ? 2 : 1));
                if (pont == null) yield break;
            }
            if (who != Evil_) yield break;
            foreach (var (id, line) in new[] { ("hak", CaraxTower.HakSees), ("arixal", CaraxTower.ArixalTurns) })
            {
                if (skipped_ || !(party?.Mate(id) is Companion c)) continue;
                Vector3 at = c.who.at, to = (pont.at - at).normalized, side = Vector3.Cross(Vector3.up, to) * (id == "hak" ? 1f : -1f);
                yield return Growls(line, (t, _) => Shoots(at + to * (1.7f - 0.03f * t) + side * 0.55f + new Vector3(0f, 1.50f, 0f), at + new Vector3(0f, 1.58f, 0f), 34f), c.file.name.ToUpperInvariant(), c.who.actor);
                if (pont == null) yield break;
            }
        }

        /// <summary>He goes down, and does not get up again. After Lord Zark nothing is left up there.</summary>
        IEnumerator Ends_tower()
        {
            var who = pont.who;
            if (who.heir != null) { yield return Ends_heir(); yield break; }
            if (who == Evil_ && Usurps_ && !(real && Filmed(NightmareDirector.EndingDark))) { yield return Sinks(true); if (pont != null) Seats_again(1); yield break; }
            if (who == Evil_ && real && Filmed(NightmareDirector.EndingOf(Fate.Road(save.station)))) { yield return Ends_chapter(); yield break; }
            yield return Sinks(true);
            if (pont == null) yield break;
            Vector3 way = toMe, side = Vector3.Cross(Vector3.up, -way), at = pont.at;
            folk.Hush(); folk.Skip(false);
            voice_.Stop();
            cavern.hush = 1f;
            corpse = pont.actor; pont = null;
            Sound(thud, 0.9f, 0.5f);
            bool zark = who == Evil_, goes = who != Zealot_;
            float long_ = zark ? 5.2f : 3.4f;
            for (float t = 0f; t < long_; t += Time.deltaTime)
            {
                if (t > 1.2f && Skips_()) break;
                float fall = Mathf.Clamp01(t / 1.3f);
                corpse.kneel = 1f - Mathf.Clamp01(fall * 2f); corpse.pace = -1f; corpse.collapse = Mathf.Lerp(0.45f, 1f, fall); corpse.hunch = corpse.headPitch = 0f; corpse.ground = at;
                // What the Catharsis is made of goes out of them
                if (goes && t > 1.3f) { float u = Mathf.Clamp01((t - 1.3f) / (long_ - 1.8f)); glare.Around(inside.TransformPoint(at + new Vector3(0f, 0.5f + (zark ? 5f : 2.2f) * u, 0f)), 0.6f + (zark ? 2.6f : 1.6f) * u, 1.0f * (1f - u)); corpse.Body.Darken(u); }
                if (zark) jolted = Mathf.Max(jolted, 0.25f);
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(at - way * (0.6f + 0.2f * t) + side * 3.1f + new Vector3(0f, 1.1f + 0.25f * t, 0f), at + way * 0.6f + new Vector3(0f, 0.35f, 0f), 42f);
                yield return null;
                if (cave == null) yield break;
            }
            glare.Hide();
            cavern.hush = 0f;
            if (goes) { Destroy(corpse.gameObject); corpse = null; }
            var s = save.station;
            s.Meets(who.id);
            if (zark) s.zarkDown = true;
            Settles_();
            parley = false;
            Clears_(zark ? 6000f : 2600f);
            string name = who.Caps, says = who == Zealot_ ? "HE DIED SMILING" : who == Exalted_ ? "HE IS FALLING AGAIN" : who == Hollow_ ? "HE IS DEAD, AND THIS TIME HE STAYS IT" : "HAS FALLEN";
            ui.Notice(name, says, zark ? 7f : 5f, zark ? "Walk out of the Bastion, by the door you came in" : "The stairs are open");
            if (zark) homeward_ = true;
        }

        /// <summary>He is on his knees, and the rest is a film (Nightmare/NightmareEnding.cs). On the bad road nothing is written before it: after it there is no save.</summary>
        IEnumerator Ends_chapter()
        {
            string road = Fate.Road(save.station);
            Quiets();
            Clears_air();
            leaving = true;
            pont.up = 0f; pont.fights = false; pont.Set(Pont.Does.Kneels);
            Stills(); pont.actor.Calm();
            Sound(blast, 0.8f, 0.45f); Sound(thud, 1f, 0.5f);
            party?.Hush(true);
            AudioDirector.Instance?.FadeMusic(0f, 1.4f);
            for (float t = 0f; t < 1.5f; t += Time.deltaTime) { Holds(Mathf.Min(Time.deltaTime, 0.05f)); shade_ = Mathf.Clamp01((t - 0.5f) / 0.9f); yield return null; if (cave == null) yield break; }
            // To be written down once it is done: there is more to come up there
            if (Usurps_) road = "villain";
            else if (road != "bad")
            {
                Told_("carax.5", 6000f);
                save.station.Meets("zark");
                save.station.Ends(road);
                Snapshot();
            }
            NightmareDirector.Showing = road == "villain" ? NightmareDirector.EndingDark : NightmareDirector.EndingOf(road);
            yield return To(NightmareDirector.Here, true);
        }

        /// <summary>After the film: out on the plaza, and it is Chapter V.</summary>
        void Begins_five()
        {
            if (cave != null) Crumble(); else if (inside != null) Empty();
            Arrive(false);
            StopAllCoroutines();
            black = 1f; ui.Black = 1f;
            StartCoroutine(Out());
            IEnumerator Out()
            {
                yield return Stands_before();
                save.station.walkOut = false;
                if (real) save.chapter = Mathf.Max(5, save.chapter);
                if (save.station.usurper) { ui.Notice("THE CATHARSIS FALLS", "NO ONE IS LEFT TO STOP YOU", 6f, "Every world of theirs is yours"); yield return new WaitForSeconds(6.4f); }
                ui.Notice("CHAPTER V", "EXPLORE THE GALAXY", 7f, save.station.usurper ? "All their lands are yours. You will find them under Diplomacy, Colonies" : save.station.ending == "good" ? "The Catharsis has fallen. Your ship is at the spaceport" : "Lord Zark got away, and the war goes on. Your ship is at the spaceport");
                StartCoroutine(Opens_up());
                Snapshot();
            }
        }

        /// <summary>Somebody who beat Lord Zark before there was an ending to it gets it now. On the bad road they stand before him once more: that one is not to come over anybody unasked.</summary>
        bool Owed_()
        {
            var s = save.station;
            if (!real || !Awake4 || !s.zarkDown || s.ending.Length > 0 || !s.caraxSeen) return false;
            string road = Fate.Road(s);
            if (!Filmed(NightmareDirector.EndingOf(road))) return false;
            if (Usurps_) { s.zarkDown = false; s.towerFloor = CaraxTower.Floors; leaving = true; NightmareDirector.Showing = NightmareDirector.EndingDark; Snapshot(); StartCoroutine(To(NightmareDirector.Here, true)); return true; }
            if (road == "bad") { s.zarkDown = false; s.towerFloor = CaraxTower.Floors; Lands_carax(); return true; }
            s.Ends(road);
            leaving = true;
            NightmareDirector.Showing = NightmareDirector.EndingOf(road);
            StartCoroutine(To(NightmareDirector.Here, true));
            return true;
        }

        // ------------------------------------------------------------ and out again

        /// <summary>Lord Zark is down, and the Bastion stands open in the city of Carax.</summary>
        bool Open_ => save.station.zarkDown && !homeward_;
        static Metropolis Carax_ => Metropolis.All.First(m => m.id == CaraxTower.World);
        /// <summary>Metres north of the middle of the city: before its door.</summary>
        const float BeforeKeep = 24.6f;
        Transform keep_;
        bool keepOpen_;

        /// <summary>The door of the Bastion on the plaza of Carax: barred until Lord Zark is down.</summary>
        void Opens_keep()
        {
            if (metroRoot == null || metro?.id != CaraxTower.World) { keep_ = null; return; }
            if (keep_ != null && keepOpen_ == save.station.zarkDown) return;
            if (keep_ != null) Destroy(keep_.gameObject);
            keepOpen_ = save.station.zarkDown;
            keep_ = new GameObject("The door of the Bastion").transform;
            keep_.SetParent(metroRoot, false);
            keep_.localPosition = new Vector3(0f, Metropolis.KeepSill, Metropolis.KeepDoor);
            var pen = new Pen();
            CaraxTower.Gate(pen, keepOpen_, !metroFallen);
            Shown.Under(keep_, pen, "Door");
            if (keepOpen_) Glows(keep_, new Vector3(0f, 2.6f, 2f), new Color(1f, 0.46f, 0.22f), 11f, 12f);
        }

        bool Keep_(ref string offer, ref Action does)
        {
            if (keep_ == null || airborne || Flat(metroRoot.TransformPoint(new Vector3(0f, 0f, BeforeKeep)) - feet).magnitude > 4f) return false;
            if (save.station.zarkDown) { offer = "Enter the Bastion"; does = () => StartCoroutine(Visits_keep()); return true; }
            offer = "The doors of the Bastion";
            does = () => { Sound(thud, 0.5f, 0.6f); ui.Notice("THE BASTION OF CARAX", "THE DOORS ARE SHUT", 4f, metroFallen ? "Lord Zark is at home. Nobody goes in before Ulmira I has fallen" : "Five floors, and nobody has been past the first of them in three hundred years"); };
            return true;
        }

        /// <summary>On the glass, for somebody in the city.</summary>
        void KeepMark(Vector3 from)
        {
            if (keep_ == null || !save.station.zarkDown) return;
            var at = keep_.position + keep_.up * 9.4f;
            float far = (at - from).magnitude;
            if (far > 14f && far < 900f) ui.Mark(view, at, "THE BASTION", Metres(far), Gold);
        }

        /// <summary>In from the plaza, with whoever is with them.</summary>
        IEnumerator Visits_keep(int floor = CaraxTower.Avenue + 1)
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            Sound(thud, 0.4f, 0.55f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.6f)) { ui.Black = black; yield return null; }
            Unmeet();
            if (walker != null) Destroy(walker.gameObject);
            walker = null; pack = null;
            vigour = MostVigour;
            yield return null;
            // The city round it would stand in the middle of it. It is drawn again when they come out
            if (metroRoot != null) Destroy(metroRoot.gameObject);
            metro = null; metroRoot = null; metroDrawn = null; metroOn = null; metroBeam = null; keep_ = null;
            metroCars.Clear();
            Delves(floor, false);
            Snapshot();
            Names_floor();
            yield return null;
            doing = Doing.Walks;
        }

        /// <summary>Out by the door onto the plaza of Carax. The first time that is the end of the siege; what comes of it is part 15.</summary>
        IEnumerator Leaves_keep()
        {
            bool over = homeward_;
            homeward_ = false;
            doing = Doing.Delves;
            scripted = true;
            party?.Hush(true);
            ui.Prompt(null);
            Sound(thud, 0.4f, 0.6f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.6f)) { ui.Black = black; yield return null; }
            shade_ = null;
            scripted = staged = parley = false;
            ui.Letterbox(false);
            hangar.Open = "";
            yield return Stands_before();
            if (over) ui.Notice("LORD ZARK HAS FALLEN", "CARAX IS QUIET", 8f, "Your ship is at the spaceport, and every course is open again");
            Snapshot();
        }

        /// <summary>On the plaza, in front of the Bastion, with the ship at the spaceport of the city.</summary>
        IEnumerator Stands_before()
        {
            if (cave != null) Crumble();
            if (impacts != null) Destroy(impacts.gameObject);
            impacts = null;
            key.intensity = Sunlight;
            key.color = heavens.light;
            heavens.Lit();
            if (ship != null) ship.gameObject.SetActive(true);
            space.system = Pinnacle.Next;
            space.docked = false; space.stood = null;
            var b = heavens.bodies.Find(q => q.world.id == CaraxTower.World);
            if (b == null) { space.ground = new Grounded(); yield return To(Here); yield break; }
            if (!space.ground.Any || space.ground.world != CaraxTower.World) { var pad = Carax_.At(Carax_.Pad); space.ground = new Grounded { world = CaraxTower.World, x = pad.x, y = pad.y, z = pad.z, yaw = 180f }; }
            doorstep = Carax_.At(BeforeKeep + 2f);
            if (real) save.place = new Place { scene = Here };
            yield return WakeAshore(b);
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>Tools > Nostravector > Path of No Return: "siegecarax0" for the avenue, 1 to 5 for the floors, "siegecarax4orion" with what is left of Orion Mascar, 6 when it is all over, and 7 for the city with the Bastion open.</summary>
        void Rehearses_tower(string part)
        {
            var s = save.station;
            s.hakWar = s.noReturn = s.ulmiraSeen = s.croxianLaid = s.dravenBeaten = s.duelDone = s.ulmiraFallen = s.caraxReached = s.caraxSeen = true;
            int n = part[0] - '0';
            s.towerFloor = Mathf.Min(n, CaraxTower.Floors); s.zarkDown = false;
            if (part.EndsWith("orion")) { s.company.Remove("orion"); save.party.RemoveAll(c => c.id == "orion"); if (!s.chosenBadly.Contains(Fate.Croxian)) s.chosenBadly.Add(Fate.Croxian); if (!s.chosenWell.Contains(Fate.Orion)) s.chosenWell.Add(Fate.Orion); }
            if (part.EndsWith("malia")) s.duelDead = "nico";
            int crown = part.IndexOf("crown");
            if (crown > 0) { s.crown = part[crown + 5] - '0'; heir_ = part.Length > crown + 6 ? Crown.Get(part.Substring(crown + 6)) : null; }
            int dark = part.IndexOf("dark");
            if (dark > 0) Dooms_(part.Substring(dark + 4));
            space.system = Pinnacle.Next;
            if (n == 7) { s.towerFloor = CaraxTower.Floors + 1; s.zarkDown = true; StopAllCoroutines(); black = 1f; ui.Black = 1f; StartCoroutine(Stands_before()); return; }
            Lands_carax();
            if (dark > 0 && part.Length > dark + 4) StartCoroutine(Shows_fall(part.Substring(dark + 4)));
            if (n == 6) { Destroy(pont.actor.gameObject); pont = null; s.towerFloor = CaraxTower.Floors + 1; s.zarkDown = homeward_ = true; }
        }
#endif
    }
}
