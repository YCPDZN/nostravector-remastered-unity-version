using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Somebody in the player's guild.</summary>
    [Serializable]
    public class Member
    {
        public string id = "";
        /// <summary>They walk with the player instead of staying at the base.</summary>
        public bool follows;
        /// <summary>Which of the plots around the base their house stands on. -1 for none yet.</summary>
        public int plot = -1;
    }

    /// <summary>
    /// The player's guild: residents, and people met on the way who joined. They follow the player when they are told to, and live around a
    /// base of their own, wherever the player has led them, on Earth or on another world. All wanderers of a save share it.
    /// </summary>
    [Serializable]
    public class Guild
    {
        public const int Most = 12, LongestName = 24;

        /// <summary>Empty until there is one.</summary>
        public string name = "";
        public List<Member> members = new List<Member>();
        /// <summary>Members who are nobody's residents, because they were met on the way.</summary>
        public List<Resident> recruits = new List<Resident>();

        /// <summary>They have a base of their own. Before that they meet at the lantern in Antarctica like everybody else.</summary>
        public bool based;
        public double latitude, longitude;
        /// <summary>The world they live on and the star it belongs to. Empty for the Earth.</summary>
        public string system = "", world = "";
        public bool Abroad => based && world.Length > 0;
        public bool At(string system, string world) => Formed && based && this.system == system && this.world == world;
        /// <summary>"The Alps", and when they moved there.</summary>
        public string place = "";
        public long movedAt;
        /// <summary>Metres east and north of the middle. Chosen once, so that no house ever moves to another spot.</summary>
        public List<Vector2> plots = new List<Vector2>();

        public bool Formed => name.Length > 0;
        public bool Full => members.Count >= Most;
        public bool Moving => members.Exists(m => m.follows);

        public Member Of(string id) => members.Find(m => m.id == id);
        public bool Has(string id) => Of(id) != null;
        public bool Follows(string id) => Of(id)?.follows == true;
        public bool IsRecruit(string id) => recruits.Exists(r => r.id == id);

        /// <summary>The members themselves, in the order in which they joined.</summary>
        public IEnumerable<Resident> People(IReadOnlyList<Resident> residents) => members.Select(m => Person(m.id, residents)).Where(r => r != null);
        public Resident Person(string id, IReadOnlyList<Resident> residents) => residents.FirstOrDefault(r => r.id == id) ?? recruits.Find(r => r.id == id);

        /// <summary>False when they are in it already, or when there is no room.</summary>
        public bool Join(string id)
        {
            if (!Formed || Full || Has(id)) return false;
            var m = new Member { id = id };
            members.Add(m);
            if (based) Lodge(m);
            return true;
        }

        /// <summary>Somebody met on the way joins, and is somebody of whom the save knows from now on.</summary>
        public Resident Enlist(Stranger who, DateTime utc)
        {
            if (!Join(who.id)) return null;
            var r = new Resident { id = who.id, look = who.look.Clone(), alignment = who.alignment, personality = !string.IsNullOrWhiteSpace(who.personality) ? who.personality : Nature.Born(who) is string born ? Nature.Get(born).idea : "", level = 1 + (int)(Residents.Hash(who.id + "|rank") * 45f), sentAtUtcTicks = utc.Ticks };
            recruits.Add(r);
            return r;
        }

        public void Leave(string id)
        {
            members.RemoveAll(m => m.id == id);
            recruits.RemoveAll(r => r.id == id);
        }

        public void Disband()
        {
            name = "";
            members.Clear();
            recruits.Clear();
            Return();
        }

        /// <summary>The first plot that nobody lives on.</summary>
        void Lodge(Member m)
        {
            m.plot = -1;
            for (int i = 0; i < plots.Count && m.plot < 0; i++) if (!members.Exists(o => o != m && o.plot == i)) m.plot = i;
        }

        /// <summary>Everybody moves here, and nobody has to follow any more.</summary>
        public void Settle(double latitude, double longitude, string place, List<Vector2> plots, DateTime utc, string system = "", string world = "")
        {
            based = true;
            this.system = system; this.world = world;
            this.latitude = latitude; this.longitude = longitude; this.place = place; this.plots = plots;
            movedAt = utc.Ticks;
            foreach (var m in members) m.plot = -1;
            foreach (var m in members) { m.follows = false; Lodge(m); }
        }

        /// <summary>Back to the lantern in Antarctica.</summary>
        public void Return()
        {
            based = false;
            place = system = world = "";
            plots = new List<Vector2>();
            foreach (var m in members) { m.follows = false; m.plot = -1; }
        }

        /// <summary>Forgets members nobody knows any more.</summary>
        public void Tidy(IReadOnlyList<Resident> residents) => members.RemoveAll(m => Person(m.id, residents) == null);
    }
}
