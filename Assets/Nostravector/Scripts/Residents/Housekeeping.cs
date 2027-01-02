using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The rules for living next to each other and with each other: odd jobs, what a room costs and who agrees to it. They are the same on
    /// Earth (Frontier/Homes.cs, Frontier/Rents.cs) and on every other world (Space/SpaceCrew.cs, Space/SpaceRents.cs).
    /// </summary>
    public static class Housekeeping
    {
        /// <summary>An odd job at a finished house: what it takes, and what is said when it is done.</summary>
        public class Job
        {
            public string name, about, done;
            public (string item, int count)[] needs = Array.Empty<(string, int)>();
        }

        public static readonly Job[] Jobs =
        {
            new Job { name = "Sweep the snow off the porch", about = "It takes nothing but a pair of arms. It will be back tomorrow.", done = "The porch is clear" },
            new Job { name = "Knock the ice off the roof", about = "It takes nothing but good aim.", done = "The roof is free of ice" },
            new Job { name = "Mend the roof", about = "There is a drip over the bed. There is always a drip over the bed.", needs = new[] { ("wood", 3) }, done = "The roof is tight again" },
            new Job { name = "Fill the lanterns", about = "They burn all night so that others find their way.", needs = new[] { ("coal", 2) }, done = "The lanterns are full" },
            new Job { name = "Stop the draught at the windows", about = "Cloth in the cracks does it.", needs = new[] { ("cloth", 2) }, done = "No more draught" },
            new Job { name = "Shore up the wall", about = "It leans a little. It would rather not.", needs = new[] { ("stone", 4) }, done = "The wall stands straight" },
            new Job { name = "Stack firewood by the door", about = "Enough for a week, or for one bad night.", needs = new[] { ("wood", 5) }, done = "The firewood is stacked" }
        };
        /// <summary>Minutes until there is something else to do at a house, and metres within which it can be done.</summary>
        public const double JobEvery = 20;
        public const float AtHouse = 7.5f;
        /// <summary>The same in a conversation: whoever lives there stands before the door, and the player before them.</summary>
        public const float Before = AtHouse + 4f;

        public static long JobSlot(DateTime utc) => (long)(utc.Ticks / (double)TimeSpan.TicksPerMinute / JobEvery);

        /// <summary>What there is to do at a finished house right now. Null when the player has done it.</summary>
        public static Job JobAt(Resident r, DateTime utc) =>
            !ResidentLives.Finished(r, utc) || r.jobAt == JobSlot(utc) ? null : Jobs[(int)(Residents.Hash($"{JobSlot(utc)}|{r.id}|job") * Jobs.Length) % Jobs.Length];

        /// <summary>The next piece of a house that is not up yet, or null.</summary>
        public static Placed NextPiece(Resident r, DateTime utc)
        {
            var plan = ResidentLives.Plan(r, 3);
            int up = ResidentLives.House(r, utc).Count;
            return up < plan.Count ? plan[up] : null;
        }

        public static string Article(string thing) => $"{("aeiou".IndexOf(char.ToLowerInvariant(thing[0])) >= 0 ? "an" : "a")} {thing.ToLowerInvariant()}".Replace("a stairs", "the stairs");

        /// <summary>Most of them are glad of the company. The others want to see first what kind of neighbour they would get.</summary>
        public static bool Willing(Resident r) => r.promised || Takes(r);
        /// <summary>They said no at first, and the promise to help them has changed their mind.</summary>
        public static bool Won(Resident r) => r.promised && !Takes(r);
        static bool Takes(Resident r) => Nature.Has(r, "loyal") || Nature.Has(r, "homeless") || r.helped + r.jobs > 0 || Residents.Hash(r.id + "|roommate") < (r.alignment == Alignment.Villain ? 0.45f : 0.75f);

        public static readonly string[] Winds = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };

        public static readonly string[] Rates = { "", "Low", "Fair", "High" };
        /// <summary>What a landlord wants, one of these.</summary>
        public static readonly (string item, int count)[] Prices = { ("wood", 6), ("stone", 8), ("coal", 4), ("cloth", 3), ("scrap", 5) };
        /// <summary>Seconds of play from one rent to the next, rents that can stay open, and seconds in which nobody asks a tenant twice.</summary>
        public const float RentEvery = 1800f, Patience = 600f;
        public const int MostOwed = 3;

        public static string RateOf(int rate) => $"{Rates[rate]} rent, about {rate * 3} goods every half hour";

        public static readonly (string item, int count)[] Presents = { ("crystal", 2), ("iron", 3), ("cloth", 4), ("coal", 5), ("plate", 1), ("gold", 1), ("wood", 8) };

        /// <summary>How close somebody is to staying for good.</summary>
        public static string Feels(Roommate m) =>
            m.home ? "This is their home. They will never leave, they are never short, and now and then there is a present."
            : !m.Tenant ? (m.town ? "Whoever lives here for free stays for good." : "Roommates stay for good.") + (m.kind < 0 ? "" : $" Kindness: {m.kind} of {Lodging.AtHome}. At {Lodging.AtHome} they bring you presents.")
            : m.kind < 0 ? "They have not forgotten how you spoke to them."
            : $"Kindness: {m.kind} of {Lodging.AtHome}. At {Lodging.AtHome} they never leave. Or just ask them to stay for good.";

        /// <summary>What this one asks for a room. Always the same.</summary>
        public static (string item, int count) PriceFor(Resident r)
        {
            var (item, count) = Prices[(int)(Residents.Hash(r.id + "|price") * Prices.Length) % Prices.Length];
            return (item, r.alignment == Alignment.Villain ? Mathf.CeilToInt(count * 1.5f) : count);
        }

        /// <summary>The cheaper the room, the more of them take it. Whoever gave the player their number trusts them more.</summary>
        public static bool Agrees(Resident r, int rate, bool known) => Nature.Has(r, "loyal") ||
            Residents.Hash($"{r.id}|rate") < (rate == 1 ? 0.95f : rate == 2 ? 0.72f : 0.36f) + (known ? 0.15f : 0f) - (r.alignment == Alignment.Villain ? 0.12f : 0f);

        /// <summary>About every second one has a room to spare.</summary>
        public static bool HasRoom(Resident r) => !Nature.Has(r, "homeless") && Residents.Hash(r.id + "|lets") <= 0.55f;

        /// <summary>True when they let the player have it for less.</summary>
        public static bool Haggle(Lease lease, Resident r, bool known)
        {
            bool less = lease.count > 1 && (Nature.Has(r, "loyal") ? 0f : Residents.Hash(r.id + "|haggle")) < (known ? 0.8f : r.alignment == Alignment.Hero ? 0.7f : r.alignment == Alignment.Villain ? 0.15f : 0.45f);
            if (less) lease.count = Mathf.Max(1, Mathf.FloorToInt(lease.count * 0.7f));
            return less;
        }
    }
}
