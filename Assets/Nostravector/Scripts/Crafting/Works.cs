using System;
using System.Collections.Generic;

namespace Nostravector
{
    /// <summary>One piece of a building, or something that stands in it. Metres from the middle of its site.</summary>
    [Serializable]
    public class Placed
    {
        /// <summary>A name from the list in Pieces, and the material for the ones that come in several.</summary>
        public string kind = "", matter = "";
        public float x, y, z, turn;
        /// <summary>What a sign says, or what a teleporter is called.</summary>
        public string text = "";
        /// <summary>What a chest holds.</summary>
        public List<Stack> holds = new List<Stack>();
        /// <summary>What a mannequin wears.</summary>
        public List<string> worn = new List<string>();
        /// <summary>How far something large has come. 0 for its first stage.</summary>
        public int stage;
        /// <summary>When something that grows was planted, by the real clock.</summary>
        public long since;
        /// <summary>A lamp or a fire that somebody has put out.</summary>
        public bool off;
        /// <summary>For a sloping roof and what belongs to it: where it sits in its row. Worked out again every time.</summary>
        [NonSerialized] public Pitch pitch;
    }

    /// <summary>A place somebody builds on: a grid of three metres laid flat on the planet.</summary>
    [Serializable]
    public class Site
    {
        public string id = "";
        /// <summary>The resident whose house it is. Empty for the player's own.</summary>
        public string owner = "";
        public double latitude, longitude;
        /// <summary>Metres above the sea, and degrees from north.</summary>
        public float height, turn;
        public List<Placed> pieces = new List<Placed>();
    }

    [Serializable]
    public class ParkedRover
    {
        public string id = "";
        public double latitude, longitude;
        /// <summary>Degrees from north.</summary>
        public float heading;
    }

    /// <summary>Ore that was taken, until it is there again.</summary>
    [Serializable]
    public class Mined
    {
        public string id = "";
        public long untilUtcTicks;
    }

    /// <summary>Everything that was made or used up in this world. All wanderers of a save share it.</summary>
    [Serializable]
    public class Works
    {
        const int MostMined = 1500;

        public List<Site> sites = new List<Site>();
        public List<ParkedRover> rovers = new List<ParkedRover>();
        public List<Mined> mined = new List<Mined>();
        /// <summary>The world's own time in seconds. 0 in a save from before it had one.</summary>
        public double clock;
        /// <summary>When somebody last got up, by that time.</summary>
        public double rested;
        /// <summary>From before that: seconds that were slept away, by which the sun was ahead of the real time.</summary>
        public double slept;
        /// <summary>The station the Nostra's radio is set to. Empty for switched off.</summary>
        public string radio = "core";
        /// <summary>The same for the rovers and the Jewel of Archamus, where it is off until the player switches it on.</summary>
        public string tuned = "";
        /// <summary>Residents who live in one of the player's buildings, in the order they moved in.</summary>
        public List<Roommate> roommates = new List<Roommate>();
        /// <summary>The player's tenants and their landlord, who are people from the cities.</summary>
        public List<Townsperson> townsfolk = new List<Townsperson>();
        /// <summary>The room the player rents in a city, if there is one.</summary>
        public Lease lease = new Lease();
        /// <summary>Residents who were told to stay on the player's ship, by their ids. Whatever ship that is.</summary>
        public List<string> aboard = new List<string>();

        public bool IsMined(string id, DateTime utc)
        {
            foreach (var m in mined) if (m.id == id) return m.untilUtcTicks > utc.Ticks;
            return false;
        }

        public void Mine(string id, DateTime utc, TimeSpan rest)
        {
            mined.RemoveAll(m => m.id == id || m.untilUtcTicks <= utc.Ticks);
            if (mined.Count >= MostMined) mined.RemoveAt(0);
            mined.Add(new Mined { id = id, untilUtcTicks = (utc + rest).Ticks });
        }

        /// <summary>Every teleporter in the world, with the site it stands on.</summary>
        public IEnumerable<(Site site, Placed pad)> Teleporters
        {
            get { foreach (var s in sites) foreach (var p in s.pieces) if (p.kind == "teleporter") yield return (s, p); }
        }
    }
}
