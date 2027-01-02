using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The party in the player's house. Whoever is turnt up (Nature.cs) needs no invitation: as soon as the player is near a building of
    /// their own with a closed room, they are in it, with music, coloured lamps and whoever they could talk into coming along. It goes on
    /// until the player sends them home or goes away. What they do there is in ResidentCrowd.cs. The same on Earth and on every other world.
    /// </summary>
    public class Revels
    {
        /// <summary>How many of them there can be, and how near the player has to be for it to begin and to go on.</summary>
        public const int Most = 8;
        const float Begins = 60f, Ends = 110f;
        /// <summary>Seconds for which they keep away once they have been sent home.</summary>
        const float Peace = 1200f;
        /// <summary>Metres from the middle of the room that still belong to it.</summary>
        const float Near = 7f;

        readonly Func<IEnumerable<Resident>> everyone;
        readonly ResidentLives lives;
        readonly List<Resident> guests = new List<Resident>();
        readonly List<string> hosts = new List<string>();
        SiteView house;
        AudioSource music;
        float lookAt, quiet, inside = 1f, over;

        /// <summary>Somebody who is free to come: not with the player, not aboard, and not in a fight.</summary>
        public Func<Resident, bool> Free = _ => true;
        /// <summary>One of them is on top of a rover that the player drives. Nobody ends a party over that.</summary>
        public Func<bool> Rides = () => false;
        /// <summary>It begins, or it is over.</summary>
        public Action<bool> Changed;

        /// <summary>The middle of the room, in the scene.</summary>
        public Vector3 Floor
        {
            get
            {
                // The scene may have been laid against another place since
                if (On && house.at != measured && house.AnyShelter() is Vector3 room) { floor = room; measured = house.at; }
                return floor;
            }
        }
        Vector3 floor, measured;
        /// <summary>For the map and the menu: where they are.</summary>
        public Landmark Place { get; private set; }
        /// <summary>It is not on Earth.</summary>
        public bool Abroad { get; private set; }
        public bool On => house != null;
        /// <summary>The same place, for as long as it takes everybody to walk away from it.</summary>
        public Landmark Venue => On || Time.time < over ? Place : null;
        /// <summary>It can be heard, so the score has to go.</summary>
        public bool Loud => music != null && music.volume > 0.02f;
        public IReadOnlyList<Resident> Guests => guests;
        public bool Has(Resident r) => guests.Contains(r);

        public Revels(Func<IEnumerable<Resident>> everyone, ResidentLives lives)
        {
            this.everyone = everyone; this.lives = lives;
            lives.Revelling = r => On && Has(r) ? (Place, Abroad) : ((Landmark, bool)?)null;
        }

        static bool Turnt(Resident r) => Nature.Has(r, "turnt");
        /// <summary>A spot in the room, or right beside it.</summary>
        public bool At(Vector3 p) => On && Mathf.Abs(p.y - Floor.y) < 2f && new Vector2(p.x - Floor.x, p.z - Floor.z).magnitude < Near;
        /// <summary>Their names, for the notice: "Vega and Rook".</summary>
        public string Hosts => hosts.Count == 0 ? "" : hosts.Count == 1 ? hosts[0] : string.Join(", ", hosts.Take(Mathf.Min(hosts.Count - 1, 3))) + " and " + (hosts.Count > 4 ? "others" : hosts[hosts.Count - 1]);

        // ------------------------------------------------------------ whether there is one

        /// <param name="world">As the save calls it, "sol/mars". Empty for Earth.</param>
        /// <param name="may">Nothing stands against it: no storm, and no scene.</param>
        public void Tick(Settlement town, Vector3 player, string world, bool may, DateTime utc, float dt)
        {
            if (town == null || !may) { Close(); return; }
            if ((lookAt -= dt) > 0f) return;
            lookAt = 0.5f;
            if (Time.time < quiet) { Close(); return; }
            if (On && !(town.Sites.Contains(house) && ((house.at - player).magnitude < Ends + house.reach || Rides()) && house.AnyShelter().HasValue)) Close();
            bool begins = !On;
            if (begins)
            {
                if (!everyone().Any(r => Turnt(r) && Free(r)) || !(Find(town, player) is SiteView found)) return;
                house = found;
                Abroad = world.Length > 0;
                Place = Abroad ? new Landmark("your place on " + ResidentLives.WorldName(world), Terra.HomeLatitude, Terra.HomeLongitude) : Place != null && Place.latitude == house.site.latitude && Place.longitude == house.site.longitude ? Place : new Landmark("your place", house.site.latitude, house.site.longitude);
            }
            floor = house.AnyShelter().Value;
            measured = house.at;
            town.Party = Floor;
            lit = town;
            inside = town.Indoor(player) ? 1f : 0.5f;
            Gather(begins, utc);
            if (guests.Count == 0) { Close(); return; }
            if (begins) Changed?.Invoke(true);
        }
        Settlement lit;

        /// <summary>The nearest building of the player's with a closed room.</summary>
        static SiteView Find(Settlement town, Vector3 player) =>
            town.Sites.Where(v => v.site.owner.Length == 0 && (v.at - player).magnitude < Begins + v.reach).OrderBy(v => (v.at - player).sqrMagnitude).FirstOrDefault(v => v.AnyShelter().HasValue);

        /// <summary>Those who are turnt up, and two for each of them who were talked into it.</summary>
        void Gather(bool begins, DateTime utc)
        {
            guests.RemoveAll(r => !Free(r) || !everyone().Contains(r));
            int room = Mathf.Clamp(house.Rooms + 2, 3, Most);
            foreach (var r in everyone()) if (guests.Count < room && Turnt(r) && Free(r) && !guests.Contains(r)) guests.Add(r);
            int turnt = guests.Count(Turnt);
            if (turnt == 0) { guests.Clear(); return; }
            hosts.Clear();
            hosts.AddRange(guests.Where(Turnt).Select(r => Speech.Name(r.look.callsign)));
            if (!begins) return;
            float Keen(Resident r) => Residents.Hash(r.id + "|guest|" + utc.DayOfYear) - (lives.Mind(r).Loves("dancing") || lives.Mind(r).Is("drunk") ? 1f : 0f);
            guests.AddRange(everyone().Where(r => !Turnt(r) && Free(r) && !Nature.Young(r.personality) && !lives.Mind(r).Is("shy") && !lives.Mind(r).Is("police") && !lives.Now(r, utc).Away).OrderBy(Keen).Take(Mathf.Min(turnt * 2, room - turnt)).ToList());
        }

        void Close()
        {
            if (lit != null) lit.Party = null;
            lit = null;
            if (!On) return;
            house = null;
            over = Time.time + 60f;
            guests.Clear();
            Changed?.Invoke(false);
        }

        /// <summary>Everybody out. They come back another time.</summary>
        public void End() { quiet = Time.time + Peace; Close(); }

        /// <summary>The player wants one. False where there is no house for it.</summary>
        public bool Begin(Settlement town, Vector3 player)
        {
            if (town == null || Find(town, player) == null) return false;
            quiet = 0f;
            lookAt = 0f;
            return true;
        }

        // ------------------------------------------------------------ what one hears

        /// <param name="loud">0 to 1: a call and a scene want it softer, and the radio is music as well.</param>
        public void Sound(Transform under, Vector3 player, float loud, float dt)
        {
            float wanted = 0f;
            if (On && loud > 0f)
            {
                if (music == null)
                {
                    music = new GameObject("Party").AddComponent<AudioSource>();
                    music.transform.SetParent(under, false);
                    music.clip = Sounds.Club(); music.loop = true; music.playOnAwake = false; music.spatialBlend = 0f; music.volume = 0f;
                }
                if (!music.isPlaying) music.Play();
                float near = 1f - Mathf.InverseLerp(6f, 58f, (Floor - player).magnitude);
                wanted = near * near * inside * 0.6f * loud * GameSettings.Master * GameSettings.Music;
            }
            if (music == null) return;
            music.volume = Mathf.MoveTowards(music.volume, wanted, dt * 0.5f);
            if (!On && music.volume <= 0f && music.isPlaying) music.Stop();
        }
    }
}
