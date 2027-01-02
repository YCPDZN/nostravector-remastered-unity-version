using System;
using System.Collections.Generic;

namespace Nostravector
{
    /// <summary>One message.</summary>
    [Serializable]
    public class Text
    {
        /// <summary>The player wrote it.</summary>
        public bool mine;
        public string words = "";
        /// <summary>When it arrives. An answer is written down at once with a time a few seconds ahead, so it also arrives when the game is closed.</summary>
        public long at;
    }

    /// <summary>Everything that went back and forth with one person.</summary>
    [Serializable]
    public class Thread
    {
        const int Most = 60;

        public string id = "";
        public long readAt;
        public List<Text> texts = new List<Text>();

        /// <summary>In the order in which they arrive, whoever began to write first.</summary>
        public void Add(bool mine, string words, long at)
        {
            int place = texts.Count;
            while (place > 0 && texts[place - 1].at > at) place--;
            texts.Insert(place, new Text { mine = mine, words = words, at = at });
            if (texts.Count > Most) texts.RemoveRange(0, texts.Count - Most);
        }

        /// <summary>When the last message that is on its way arrives.</summary>
        public long Last => texts.Count > 0 ? texts[texts.Count - 1].at : 0;

        public Text Latest(long now)
        {
            for (int i = texts.Count - 1; i >= 0; i--) if (texts[i].at <= now) return texts[i];
            return null;
        }

        public int Unread(long now)
        {
            int count = 0;
            foreach (var t in texts) if (!t.mine && t.at <= now && t.at > readAt) count++;
            return count;
        }
    }

    /// <summary>
    /// Somebody met on the way who gave the player their number. Townspeople and travellers are thought up anew every day, so what the
    /// phone has to know about them is written down here.
    /// </summary>
    [Serializable]
    public class Friend
    {
        public string id = "", callsign = "", trade = "", met = "", personality = "";
        public Species species;
        public Gender gender;
        public Alignment alignment = Alignment.Neutral;

        /// <summary>The same person again, for whatever makes people talk.</summary>
        public Stranger Person => new Stranger { id = id, trade = trade, alignment = alignment, look = new WandererLook { callsign = callsign, species = species, gender = gender }, personality = personality, sentAtUtcTicks = DateTime.UtcNow.Ticks };
    }

    /// <summary>What the player answered to a comment, and what came back.</summary>
    [Serializable]
    public class Answer
    {
        public int index;
        public Reply how;
        public string said = "", back = "";
        public long at;
    }

    public enum Reply { Kind, Clap, Thanks, Hide }

    /// <summary>A video the player made. How often it was watched follows from the clock, so it goes on while the game is closed.</summary>
    [Serializable]
    public class Clip
    {
        public string id = "", kind = "", title = "", place = "", with = "", land = "";
        public bool bait;
        public long at;
        /// <summary>0 to 1.</summary>
        public float quality;
        /// <summary>How many will have watched it in the end, and how much of that drama added.</summary>
        public float reach, boost;
        /// <summary>Which part of the comments is angry. It never changes, or comments would change their mind.</summary>
        public float hate;
        /// <summary>Everybody saw it, whether they wanted to or not.</summary>
        public bool viral;
        /// <summary>Subscribers won or lost in the comments.</summary>
        public int bonus;
        /// <summary>How Nigel felt when it came out.</summary>
        public int nigel;
        /// <summary>Comments the player has looked at.</summary>
        public int seen;
        public List<Answer> answers = new List<Answer>();
    }

    /// <summary>What the player wrote under somebody else's video.</summary>
    [Serializable]
    public class Remarked
    {
        public string film = "", words = "", who = "", back = "";
        public long at;
    }

    /// <summary>The player's own channel, and what they think of the others.</summary>
    [Serializable]
    public class Channel
    {
        public List<Clip> clips = new List<Clip>();
        /// <summary>Subscribers from videos too old to be listed.</summary>
        public int kept;
        public List<string> following = new List<string>(), liked = new List<string>(), disliked = new List<string>(), places = new List<string>();
        public List<Remarked> remarks = new List<Remarked>();
        /// <summary>How kind the player has been to the one who hates every video.</summary>
        public int nigel;
        public int awards;
    }

    /// <summary>One page of the journal.</summary>
    [Serializable]
    public class JournalPage
    {
        public string id = "", title = "", words = "", place = "";
        public long at;
        /// <summary>Names of files, see Album.cs.</summary>
        public List<string> pictures = new List<string>();
        public bool Empty => title.Trim().Length == 0 && words.Trim().Length == 0 && pictures.Count == 0;
    }

    /// <summary>A picture the player took.</summary>
    [Serializable]
    public class Photo
    {
        public string file = "", place = "";
        public long at;
    }

    [Serializable]
    public class Journal
    {
        public List<JournalPage> pages = new List<JournalPage>();
        public List<Photo> photos = new List<Photo>();
    }

    /// <summary>One wanderer's Nostraphone. Kept in the save with the person.</summary>
    [Serializable]
    public class Handset
    {
        public bool begun;
        public List<Thread> threads = new List<Thread>();
        public List<Friend> friends = new List<Friend>();
        public Channel channel = new Channel();
        public Journal journal = new Journal();
        /// <summary>The universal basic income (Income.cs).</summary>
        public Claim income = new Claim();

        public Thread With(string id)
        {
            var thread = threads.Find(t => t.id == id);
            if (thread == null) threads.Add(thread = new Thread { id = id });
            return thread;
        }

        public bool Knows(string id) => friends.Exists(f => f.id == id);
    }
}
