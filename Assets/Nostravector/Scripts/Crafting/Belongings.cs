using System;
using System.Collections.Generic;
using System.Linq;

namespace Nostravector
{
    /// <summary>So many of one thing.</summary>
    [Serializable]
    public class Stack
    {
        public string id = "";
        public int count;
    }

    /// <summary>What a companion carries since they traded with the wanderer.</summary>
    [Serializable]
    public class Lent
    {
        public string who = "", weapon = "";
    }

    /// <summary>What one wanderer carries and wears. Kept in the save with the person.</summary>
    [Serializable]
    public class Belongings
    {
        public const float FullHeat = 100f;

        public List<Stack> bag = new List<Stack>();
        /// <summary>Helmet, chestplate, greaves, boots. Empty for none.</summary>
        public List<string> worn = new List<string>();
        /// <summary>What they chose to hold: a weapon, or "hands" for nothing. Empty for the best pickaxe in the bag.</summary>
        public string held = "";
        /// <summary>What the suit has left against a storm, 0 to 100.</summary>
        public float heat = FullHeat;

        /// <summary>The weapons of companions who no longer carry their own.</summary>
        public List<Lent> lent = new List<Lent>();

        /// <summary>A thermal cell goes into the suit. Not into one that is full.</summary>
        public bool Recharge()
        {
            if (heat > FullHeat - 1f || !Take("thermal", 1)) return false;
            heat = Math.Min(FullHeat, heat + FullHeat * 0.5f);
            return true;
        }

        /// <summary>Something warm to eat does the suit good too. Not while it is full.</summary>
        public bool Eat(string id)
        {
            float warmth = Items.Warms(id);
            if (warmth <= 0f || heat > FullHeat - 1f || !Take(id, 1)) return false;
            heat = Math.Min(FullHeat, heat + warmth);
            return true;
        }

        public int Count(string id) => Count(bag, id);
        public void Add(string id, int count) => Add(bag, id, count);
        public bool Take(string id, int count) => Take(bag, id, count);

        public static int Count(List<Stack> from, string id)
        {
            foreach (var s in from) if (s.id == id) return s.count;
            return 0;
        }

        public static void Add(List<Stack> to, string id, int count)
        {
            if (count <= 0) return;
            var known = to.Find(s => s.id == id);
            if (known != null) known.count += count;
            else to.Add(new Stack { id = id, count = count });
        }

        /// <summary>All of them or nothing.</summary>
        public static bool Take(List<Stack> from, string id, int count)
        {
            var known = from.Find(s => s.id == id);
            if (known == null || known.count < count) return count <= 0;
            if ((known.count -= count) == 0) from.Remove(known);
            return true;
        }

        public bool Has(IEnumerable<(string item, int count)> needs) => needs.All(n => Count(n.item) >= n.count);

        public bool Pay(IEnumerable<(string item, int count)> needs)
        {
            if (!Has(needs)) return false;
            foreach (var (item, count) in needs) Take(item, count);
            return true;
        }

        public string Missing(IEnumerable<(string item, int count)> needs) =>
            Items.List(needs.Where(n => Count(n.item) < n.count).Select(n => (n.item, n.count - Count(n.item))));

        // ------------------------------------------------------------ tools and armour

        /// <summary>The best pickaxe in the bag is the one they use. 0 for bare hands.</summary>
        public int Pick
        {
            get
            {
                for (int i = Items.Picks.Length - 1; i > 0; i--) if (Count(Items.Picks[i]) > 0) return i;
                return 0;
            }
        }

        public const string Hands = "hands";

        /// <summary>How they fight with nothing in their hands: one of the styles in Martial.cs that they have learned. Empty for the three blows that everybody knows.</summary>
        public string style = "";
        /// <summary>One entry for every lesson they have had in one of them.</summary>
        public List<string> lessons = new List<string>();

        public int Lessons(string of) => lessons.Count(l => l == of);
        public bool Knows(string of) => of.Length == 0 || Lessons(of) >= Nostravector.Style.Lessons;
        /// <summary>True if that was the last thing they did not know about it.</summary>
        public bool Learn(string of, bool all)
        {
            if (Knows(of)) return false;
            do lessons.Add(of); while (all && !Knows(of));
            if (!Knows(of)) return false;
            if (style.Length == 0) style = of;
            return true;
        }
        /// <summary>The next one that they know.</summary>
        public void NextStyle()
        {
            var known = new List<string> { "" };
            foreach (var s in Nostravector.Style.All) if (Knows(s.id)) known.Add(s.id);
            style = known[(known.IndexOf(style) + 1) % known.Count];
        }

        /// <summary>The best pickaxe, or null.</summary>
        public string BestPick => Items.Picks[Pick];

        /// <summary>What is in their right hand, or null for nothing.</summary>
        public string InHand => held == Hands ? null : Arms.IsWeapon(held) && Count(held) > 0 ? held : BestPick;

        /// <summary>Takes something out of the bag and into the hand. Any pickaxe means the best one.</summary>
        public void Hold(string id) => held = id == null ? Hands : Arms.IsWeapon(id) ? id : "";

        /// <summary>The next thing in the bag that can be held, with empty hands at the end.</summary>
        public void HoldNext(int by)
        {
            var choice = new List<string>();
            if (BestPick != null) choice.Add(BestPick);
            foreach (var s in bag) if (Arms.IsWeapon(s.id)) choice.Add(s.id);
            choice.Add(null);
            int now = Math.Max(0, choice.IndexOf(InHand));
            Hold(choice[(now + by + choice.Count) % choice.Count]);
        }

        /// <summary>What a companion carries, or null while it is still their own.</summary>
        public string LentTo(string who) => lent.Find(l => l.who == who)?.weapon;

        /// <summary>One weapon out of the bag for the one that a companion carries. Whoever had the first in their hand holds the other now.</summary>
        /// <param name="own">What the companion brought along. Null or empty for nothing.</param>
        public bool Trade(string who, string own, string given)
        {
            string theirs = LentTo(who) ?? own;
            if (given == theirs || !Arms.IsWeapon(given)) return false;
            bool inHand = InHand == given;
            if (!Take(given, 1)) return false;
            lent.RemoveAll(l => l.who == who);
            if (given != own) lent.Add(new Lent { who = who, weapon = given });
            if (string.IsNullOrEmpty(theirs)) return true;
            Add(theirs, 1);
            if (inHand) Hold(theirs);
            return true;
        }

        /// <summary>
        /// They have parted: what the wanderer gave them is back in the bag, and what they brought along goes with them, wherever it is by
        /// now. Returns what is back, or null.
        /// </summary>
        /// <param name="own">What each companion brought along, by their id.</param>
        /// <param name="chests">Everywhere else that things are kept.</param>
        public string Part(string who, Func<string, string> own, IEnumerable<List<Stack>> chests = null)
        {
            string weapon = LentTo(who);
            if (weapon == null) return null;
            lent.RemoveAll(l => l.who == who);
            Add(weapon, 1);
            Return(own(who), own, chests);
            return weapon;
        }

        /// <summary>Finds a companion's own weapon. If another one carries it by now, they get theirs back.</summary>
        void Return(string weapon, Func<string, string> own, IEnumerable<List<Stack>> chests)
        {
            if (string.IsNullOrEmpty(weapon) || Take(weapon, 1)) return;
            var other = lent.Find(l => l.weapon == weapon);
            if (other != null) { lent.Remove(other); Return(own(other.who), own, chests); return; }
            if (chests != null) foreach (var c in chests) if (Take(c, weapon, 1)) return;
        }

        public string Worn(int slot) => slot < worn.Count && !string.IsNullOrEmpty(worn[slot]) ? worn[slot] : null;

        static void Put(List<string> on, int slot, string id)
        {
            while (on.Count < Items.Slots) on.Add("");
            on[slot] = id ?? "";
        }

        /// <summary>From the bag onto the body. What was there goes into the bag.</summary>
        public bool Wear(string id)
        {
            var (slot, matter) = Items.ArmourOf(id);
            if (matter == null || !Take(id, 1)) return false;
            Undress(slot);
            Put(worn, slot, id);
            return true;
        }

        public void Undress(int slot)
        {
            if (Worn(slot) == null) return;
            Add(Worn(slot), 1);
            Put(worn, slot, null);
        }

        /// <summary>Changes clothes with a mannequin.</summary>
        public void Swap(List<string> figure)
        {
            for (int s = 0; s < Items.Slots; s++)
            {
                string mine = Worn(s), its = s < figure.Count ? figure[s] : null;
                Put(worn, s, its);
                Put(figure, s, mine);
            }
        }

        /// <summary>How much of a storm the armour keeps out, 0 to 0.96.</summary>
        public float Warmth
        {
            get
            {
                float sum = 0f;
                for (int s = 0; s < Items.Slots; s++) sum += Items.ArmourOf(Worn(s)).matter?.warmth ?? 0f;
                return Math.Min(sum, 0.96f);
            }
        }

        /// <summary>What part of a blow the armour takes, in percent.</summary>
        public int Guard
        {
            get
            {
                float sum = 0f;
                for (int s = 0; s < Items.Slots; s++) sum += (Items.ArmourOf(Worn(s)).matter?.guard ?? 0f) / Items.Slots;
                return (int)Math.Round(sum);
            }
        }

        /// <summary>The set they wear from head to foot, or null.</summary>
        public Matter WholeSet
        {
            get
            {
                var first = Items.ArmourOf(Worn(0)).matter;
                for (int s = 1; s < Items.Slots; s++) if (Items.ArmourOf(Worn(s)).matter != first) return null;
                return first;
            }
        }
    }
}
