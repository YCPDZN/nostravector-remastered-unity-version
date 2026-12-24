using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What comes after James was found: a camp with a crafting table and a teleporter, his warning, a shelter, the super blizzard and
    /// the bed in which Am-Grek speaks. Words and voices are from the browser game.
    /// </summary>
    public class CampStory : MonoBehaviour
    {
        /// <summary>Seconds of storm.</summary>
        public const float Length = 300f;
        const float Rising = 20f, Low = 30f, Rescued = 60f;

        static readonly string[] Survival =
        {
            "Feel that? The wind\u2019s turned. There\u2019s a storm rolling in off the plateau, and it\u2019s a big one.",
            "We\u2019ll never make it back to the station before it hits. We need to get inside a shelter.",
            "There\u2019s no shelter out here, so we build one. A floor, walls and a roof, out of whatever we\u2019ve gathered. Let\u2019s move."
        };
        static readonly string[] Bed = { "I\u2019ll make a bed. Feel free to sleep." };
        const string Warning = "WEATHER WARNING: SUPER BLIZZARD INCOMING";
        static readonly string[] Narrator =
        {
            "Your suit has detected a super blizzard. Visibility will fall, and staying outside will drain your suit\u2019s heat.",
            "Watch your suit heat gauge. The station and the rover protect you from the cold. At zero heat, your suit performs an emergency recovery at the station.",
            "Sprinting drains stamina. Use it for short escapes, then walk to recover. Never exhaust yourself far from shelter.",
            "When the whiteout hides your path, follow the station beacon or open your field map with M. Landmarks may disappear; the beacon keeps pointing home.",
            "Get inside the station and let your heat recover. Stay with James while the storm passes. This super blizzard lasts five minutes of active game time."
        };

        /// <summary>0 calm, 1 the full storm.</summary>
        public float Storm { get; private set; }
        public bool Sheltered { get; private set; }
        /// <summary>The suit gave up. The director takes the player back to the station.</summary>
        public event Action Fainted;
        public event Action Changed;

        Planet planet;
        JamesMeeting james;
        FrontierView ui;
        Settlement town;
        Camp camp;
        Explorer player;
        ExpeditionSave save;
        AudioSource voice;
        readonly Queue<(string who, string text, string file)> radio = new Queue<(string, string, string)>();
        string speaking;
        float spoken, length, rate, look, homeHeat;
        bool wasLow, wasInside, hinted, held;

        StationProgress Told => save.station;
        Belongings Suit => save.belongings;

        public static CampStory Begin(Planet planet, JamesMeeting james, FrontierView ui, Camp camp, Explorer player, ExpeditionSave save)
        {
            var c = new GameObject("Camp story").AddComponent<CampStory>();
            c.planet = planet; c.james = james; c.ui = ui; c.camp = camp; c.town = camp.town; c.player = player; c.save = save;
            c.voice = c.gameObject.AddComponent<AudioSource>();
            c.voice.playOnAwake = false;
            camp.Made += c.Made;
            // Loaded in the middle of it: the storm is still there.
            if (c.Blowing && c.Told.stormed > 0f) c.Storm = 1f;
            foreach (var s in save.works.sites)
                foreach (var p in s.pieces) { if (p.kind == "table") c.Told.table = true; if (p.kind == "teleporter" && c.Told.found) c.Told.linked = true; }
            return c;
        }

        bool Ready => Told.found;
        /// <summary>The suit or the narrator has something to say, or is saying it.</summary>
        public bool Speaking => speaking != null || radio.Count > 0;
        /// <summary>From the moment the shelter stands until the storm has blown over.</summary>
        public bool Blowing => Told.sheltered && !Told.weathered;

        void Made(string kind)
        {
            if (kind == "table" && !Told.table)
            {
                Told.table = true;
                if (Ready) ui.Notice("CRAFTING TABLE BUILT", "NOW BUILD A TELEPORTER", 5f);
                Changed?.Invoke();
            }
            if (kind == "teleporter" && !Told.linked && Ready)
            {
                Told.linked = true;
                ui.Notice("CAMP LINKED TO THE STATION", "CAMP MADE", 5f);
                Changed?.Invoke();
            }
        }

        // ------------------------------------------------------------ what to do next

        public string Goal
        {
            get
            {
                if (!Ready) return null;
                if (!Told.table) return Suit.Count("table") > 0 ? "Set up the crafting table you made" : "Gather wood, stone and scrap, and make a crafting table";
                if (!Told.linked) return "Build a teleporter";
                if (!Told.warned) return "Speak to James Brown";
                if (!Told.sheltered) return "Build a shelter: a floor, walls and a roof";
                if (!Told.weathered) return Storm < 0.97f && !Sheltered ? "Get inside" : Sheltered ? "Wait out the storm with James" : "Get to shelter";
                if (!Told.bedded) return "Speak to James Brown";
                if (!Told.dreamt) return "Sleep in the bed";
                return null;
            }
        }

        bool Wants => Ready && (Told.linked && !Told.warned || Told.weathered && !Told.bedded);
        public string Offer => Wants && james.Close ? "Speak to James Brown" : null;

        public void Use()
        {
            if (Offer == null) return;
            if (!Told.warned) james.Tell(Survival, "Camp/Survival_", () =>
            {
                Told.warned = true;
                ui.Notice("A STORM IS COMING", "BUILD A SHELTER", 5f);
                Changed?.Invoke();
            });
            else james.Tell(Bed, "Camp/Bed_", () =>
            {
                MakeBed();
                Told.bedded = true;
                ui.Notice("JAMES MADE A BED", "SLEEP", 5f);
                Changed?.Invoke();
            });
        }

        /// <summary>He puts it where there is room: in the shelter if they are in one, otherwise beside the player.</summary>
        void MakeBed()
        {
            foreach (var s in save.works.sites) foreach (var p in s.pieces) if (p.kind == "bed" && (planet.Stand(s.latitude, s.longitude) - player.at).magnitude < 60f) return;
            var site = town.ShelterAt(player.at) ?? Shelter(400f)?.site;
            if (site != null)
                foreach (var p in site.site.pieces)
                {
                    if (p.kind != "floor" && p.kind != "roof") continue;
                    foreach (var (x, z, turn) in new[] { (-0.8f, 0.15f, 0f), (0.8f, 0.15f, 0f), (0.8f, -0.15f, 180f), (-0.8f, -0.15f, 180f), (0.15f, 0.8f, 90f), (0.15f, -0.8f, 90f) })
                    {
                        var bed = new Placed { kind = "bed", x = p.x + x, y = p.y, z = p.z + z, turn = turn };
                        if (!site.Shelters(site.Scene(new Vector3(p.x, p.y + 0.05f, p.z))) || !Free(site, bed)) continue;
                        site.site.pieces.Add(bed);
                        town.Redraw(site);
                        return;
                    }
                }
            // No room anywhere: he hands it over.
            Suit.Add("bed", 1);
            ui.Gain("+1 bed. Set it up with B");
        }

        static bool Free(SiteView site, Placed bed)
        {
            float a = bed.turn * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
            for (int i = 0; i < 15; i++)
            {
                float x = (i % 3 - 1) * 0.52f, z = (i / 3 - 2) * 0.52f;
                if (site.Holds(site.Scene(new Vector3(bed.x + x * c + z * s, bed.y + 0.3f, bed.z - x * s + z * c)), 0f)) return false;
            }
            return true;
        }

        /// <summary>The nearest closed room the player has built, and where it is.</summary>
        (SiteView site, Vector3 at)? Shelter(float within)
        {
            (SiteView, Vector3)? best = null;
            foreach (var v in town.Sites)
            {
                if (v.site.owner.Length > 0 || (v.at - player.at).magnitude > within) continue;
                var room = v.AnyShelter();
                if (!room.HasValue) continue;
                within = (v.at - player.at).magnitude;
                best = (v, room.Value);
            }
            return best;
        }

        /// <summary>Where the compass points: to the shelter in the storm, or to James. Null for nowhere.</summary>
        public (Vector3 at, string name)? Mark
        {
            get
            {
                if (!Ready) return null;
                if (Blowing && !Sheltered) { var s = Shelter(3000f); if (s.HasValue) return (s.Value.at, "SHELTER"); }
                return Wants && !james.Close ? (james.James.at, "JAMES") : ((Vector3, string)?)null;
            }
        }

        // ------------------------------------------------------------ every frame

        /// <param name="nearHut">They stand at the station's hut, which lets nobody freeze.</param>
        public void Tick(float dt, bool free, bool nearHut)
        {
            Speak(dt);
            if (!Ready) { Storm = 0f; return; }
            if (!hinted && free && !Told.table && Suit.Count("table") == 0) { hinted = true; ui.Notice("MAKE A CAMP", "BREAK OPEN THE SUPPLY CRATES AROUND THE STATION", 7f); }

            if ((look -= dt) <= 0f)
            {
                look = 0.4f;
                Sheltered = camp.Driving || nearHut || town.ShelterAt(player.at) != null;
                if (Told.warned && !Told.sheltered && Shelter(700f).HasValue)
                {
                    Told.sheltered = true;
                    ui.Notice("SHELTER BUILT", "GET INSIDE", 5f);
                    radio.Enqueue(("EXOSUIT", Warning, "Camp/Suit_1"));
                    for (int i = 0; i < Narrator.Length; i++) radio.Enqueue(("NARRATOR", Narrator[i], "Camp/Storm_" + (i + 1)));
                    Changed?.Invoke();
                }
            }

            // It only blows over Antarctica. Whoever takes the teleporter elsewhere finds it waiting.
            bool south = planet.PlaceOf(player.at).latitude < -62.0;
            Storm = Mathf.MoveTowards(Storm, Blowing && south ? 1f : 0f, dt / Rising);
            bool full = Storm > 0.97f;
            if (Blowing && full)
            {
                Told.stormed += dt;
                if (Sheltered && !wasInside) { wasInside = true; ui.Notice("YOU MADE IT INSIDE", "WAIT OUT THE STORM WITH JAMES", 5f); }
                if (Told.stormed >= Length)
                {
                    Told.weathered = true;
                    ui.Notice("THE SUPER BLIZZARD HAS PASSED", "JAMES WANTS A WORD", 6f);
                    Changed?.Invoke();
                }
            }

            float before = Suit.heat;
            if (Storm > 0.6f && !Sheltered) Suit.heat -= Difficulties.Exposure(1.1f * (1f - Suit.Warmth)) * dt;
            else Suit.heat += (Sheltered ? 9f : 3f) * dt;
            Suit.heat = Mathf.Clamp(Suit.heat, 0f, Belongings.FullHeat);
            if (Suit.heat < Low && before >= Low && !wasLow)
            {
                wasLow = true;
                ui.Notice("EXOSUIT \u00b7 HEAT CRITICAL", "GET TO SHELTER", 4f);
                voice.PlayOneShot(Resources.Load<AudioClip>("Camp/Suit_2"), GameSettings.Master * 0.9f);
            }
            if (Suit.heat > Low + 15f) wasLow = false;
            if (Suit.heat <= 0f)
            {
                Suit.heat = Rescued;
                Fainted?.Invoke();
                ui.Notice("EXOSUIT \u00b7 EMERGENCY RECOVERY", "RETURNED TO THE STATION", 5f);
            }
            int left = Mathf.CeilToInt(Mathf.Max(0f, Length - Told.stormed));
            ui.Heat(Suit.heat, !Blowing || Storm <= 0f ? null : full ? $"Super blizzard  {left / 60}:{left % 60:00}" : "Super blizzard incoming");
        }

        /// <summary>The suit and the narrator speak while the game goes on, one after the other. Scenes come first.</summary>
        void Speak(float dt)
        {
            // The words stand still behind the pause menu, and the voice with them.
            bool still = Time.timeScale == 0f;
            if (still != held)
            {
                held = still;
                if (held) voice.Pause(); else voice.UnPause();
            }
            if (held) return;
            if (james.Holds)
            {
                // The rest of an interrupted line is lost, but nothing that has not begun.
                if (speaking != null) { voice.Stop(); speaking = null; }
                return;
            }
            if (speaking == null)
            {
                if (radio.Count == 0) return;
                var (who, text, file) = radio.Dequeue();
                var clip = Resources.Load<AudioClip>(file);
                length = clip != null ? clip.length : text.Length * 0.055f + 1f;
                rate = Mathf.Clamp(length * 0.82f / text.Length, 0.012f, 0.055f);
                if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
                speaking = text;
                spoken = 0f;
                ui.Speak(who, true);
            }
            spoken += dt;
            ui.Type(speaking, (int)(spoken / rate));
            if (spoken < length + 0.8f) return;
            speaking = null;
            if (radio.Count == 0) ui.Hush();
        }
    }
}
