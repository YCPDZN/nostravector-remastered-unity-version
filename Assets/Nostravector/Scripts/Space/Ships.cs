using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>A ship somebody owns. 0 is the Nostra; every other number is one of the ships that were ever for sale somewhere.</summary>
    [Serializable]
    public class OwnedShip
    {
        public int number;
    }

    /// <summary>What a parcel is worth, and where it goes.</summary>
    [Serializable]
    public class Parcel
    {
        public string to = "", from = "";
        public int pay;
        public bool Any => to.Length > 0;
    }

    /// <summary>A wanderer's life in space: what they fly, what they have, and where they are. Kept in the save.</summary>
    [Serializable]
    public class SpaceSave
    {
        public int credits = 25000, cells = 5;
        public List<OwnedShip> ships = new List<OwnedShip>();
        /// <summary>The one they fly, by its place in the list.</summary>
        public int flying;
        public string system = "sol";
        /// <summary>They stand in the station of that system, and their ship on its pad.</summary>
        public bool docked;
        /// <summary>They have just set down on Earth, or wait there: the ship stands on the square in New London.</summary>
        public bool landed;
        /// <summary>They have been told how to fly.</summary>
        public bool taught;
        /// <summary>Seconds they have flown, which is how long the nightmare lets them.</summary>
        public float flown;
        public Parcel parcel = new Parcel();
        public List<string> visited = new List<string>();
    }

    /// <summary>
    /// One ship, worked out from nothing but its number, so it is the same for everybody and there is no other like it. They are all sisters
    /// of the Nostra: her hull, with other engines, another length, other colours, and a name of their own on it.
    /// </summary>
    public class ShipDesign
    {
        public const int Nostra = 0, Berths = 6;
        static readonly string[] First =
        {
            "Alvestra", "Austra", "Bellastra", "Calistra", "Celestra", "Corvestra", "Damastra", "Delostra", "Elestra", "Equistra", "Falkestra", "Ferrostra", "Galestra", "Glacistra",
            "Halcystra", "Helistra", "Icostra", "Illustra", "Junostra", "Kalistra", "Kestra", "Lanistra", "Levostra", "Lunastra", "Magistra", "Maristra", "Minostra", "Monstra",
            "Navistra", "Novastra", "Oblistra", "Oristra", "Palestra", "Pelostra", "Quellastra", "Ravestra", "Rinastra", "Rostra", "Sabistra", "Selestra", "Silvestra", "Solistra",
            "Tarastra", "Tempestra", "Terrastra", "Umbrastra", "Ursastra", "Valostra", "Ventastra", "Vestra", "Vivastra", "Voltastra", "Wolvestra", "Xanistra", "Ystra", "Zephystra"
        };
        static readonly string[] Second =
        {
            "of Dawn", "of Dusk", "of the Rim", "of the Deep", "Ascendant", "Vigilant", "Resolute", "Undaunted", "Serene", "Defiant", "Eternal", "Fortunate", "Gallant", "Valiant",
            "Prime", "Minor", "Major", "Regent", "Errant", "Solace", "Mercy", "Verdict", "Oath", "Promise", "Requiem", "Anthem", "Echo", "Ember",
            "Frost", "Tempest", "Mirage", "Zenith", "Nadir", "Meridian", "Horizon", "Solstice", "Equinox", "Eclipse", "Corona", "Aurora", "Halo", "Lantern",
            "Compass", "Anchor", "Harbour", "Voyager", "Pilgrim", "Nomad", "Sentinel", "Herald", "Warden", "Falcon", "Heron", "Lioness", "Wolf", "Phoenix"
        };
        public enum Make { Courier, Interceptor, Freighter, Pathfinder, Flagship }
        static readonly string[] Makes = { "COURIER", "INTERCEPTOR", "FREIGHTER", "PATHFINDER", "FLAGSHIP" };
        static readonly int[] Hulls = { 0x5A6470, 0x2E3640, 0xC9CED4, 0x8A8F96, 0x3A4A5E, 0x6A3A34, 0x3E5A4A, 0x8A7A5A, 0x2A2C48, 0xB5A98C, 0x54406A, 0x23484C, 0x9A5A34, 0xE4E0D4, 0x1C1E24, 0x6E7F8E };
        static readonly int[] Trims = { 0xC8452C, 0xE0A030, 0x2F8FD0, 0x46B070, 0xE8E4DA, 0x8A4AD0, 0xD8D040, 0x20B8B0, 0xE06A9A, 0x20242C, 0xF07828, 0x7A1E28 };
        static readonly int[] Engines = { 0x6FD0FF, 0xFF9A4A, 0x8CFF9A, 0xC88CFF, 0xFF5A6A, 0xFFE27A, 0x5AFFE0, 0xB8C8FF };

        public int number, livery, price;
        public string name = "", kind = "";
        public Make make;
        /// <summary>0 to 3: C, B, A, S.</summary>
        public int grade;
        public Color hull, trim, engine;
        /// <summary>Wide, high and long, as parts of the Nostra's.</summary>
        public Vector3 shape = Vector3.one;
        /// <summary>The engines she has: the pair beside the hull, and the pair at the tips of the wings.</summary>
        public bool inner = true, outer = true;
        /// <summary>What else she carries: 1 tanks under the wings, 2 a mast and dishes, 4 long guns, 8 a pair of fins.</summary>
        public int extras;
        /// <summary>Metres a second under her own thrust and in pulse; light years in one jump; how fast she turns; what she can take.</summary>
        public float speed, pulse, turn, armour;
        public int range;
        public char Grade => "CBAS"[grade];

        static readonly Dictionary<int, ShipDesign> known = new Dictionary<int, ShipDesign>();

        public static ShipDesign Of(int number)
        {
            if (known.TryGetValue(number, out var d)) return d;
            return known[number] = number == Nostra ? Herself() : Built(number);
        }

        static ShipDesign Herself() => new ShipDesign
        {
            name = "Nostra", kind = "LEGEND", make = Make.Flagship, grade = 2, engine = Items.Hex(0x6FD0FF), speed = 260f, pulse = 9000f, turn = 62f, armour = 140f, range = 3000
        };

        static ShipDesign Built(int number)
        {
            var luck = new System.Random(number * 7919 + 17);
            float Next(float from, float to) => from + (to - from) * (float)luck.NextDouble();
            T Pick<T>(T[] of) => of[luck.Next(of.Length)];
            // A walk through all pairs of names that comes back to none before it has been to every one.
            int pair = (int)(((long)number * 1999 + 77) % (First.Length * Second.Length));
            var d = new ShipDesign { number = number, name = First[pair % First.Length] + " " + Second[pair / First.Length], make = (Make)luck.Next(5) };
            double roll = luck.NextDouble();
            d.grade = roll < 0.42 ? 0 : roll < 0.75 ? 1 : roll < 0.94 ? 2 : 3;
            d.kind = Makes[(int)d.make];
            d.livery = luck.Next(5);
            d.hull = Items.Hex(Pick(Hulls));
            d.trim = Items.Hex(Pick(Trims));
            d.engine = Items.Hex(Pick(Engines));
            float better = 1f + 0.16f * d.grade;
            switch (d.make)
            {
                case Make.Courier:
                    d.outer = false; d.shape = new Vector3(Next(0.92f, 1.06f), Next(0.96f, 1.12f), Next(0.74f, 0.86f));
                    d.speed = 240f; d.pulse = 9500f; d.turn = 78f; d.armour = 70f; d.range = 2600; d.price = 38000; d.extras = luck.Next(2) * 2;
                    break;
                case Make.Interceptor:
                    d.inner = luck.Next(3) > 0; d.outer = !d.inner || luck.Next(2) == 0; d.shape = new Vector3(Next(1.08f, 1.26f), Next(0.78f, 0.92f), Next(0.92f, 1.10f));
                    d.speed = 330f; d.pulse = 12000f; d.turn = 96f; d.armour = 95f; d.range = 2800; d.price = 92000; d.extras = 4 + luck.Next(2) * 8;
                    break;
                case Make.Freighter:
                    d.shape = new Vector3(Next(1.02f, 1.16f), Next(1.18f, 1.42f), Next(1.06f, 1.24f));
                    d.speed = 170f; d.pulse = 7600f; d.turn = 40f; d.armour = 190f; d.range = 3400; d.price = 118000; d.extras = 1 + luck.Next(2) * 2;
                    break;
                case Make.Pathfinder:
                    d.outer = luck.Next(2) == 0; d.shape = new Vector3(Next(0.94f, 1.10f), Next(0.94f, 1.10f), Next(1.08f, 1.26f));
                    d.speed = 230f; d.pulse = 11000f; d.turn = 58f; d.armour = 110f; d.range = 6000; d.price = 168000; d.extras = 2 + luck.Next(2);
                    break;
                default:
                    d.shape = new Vector3(Next(1.12f, 1.24f), Next(1.04f, 1.18f), Next(1.12f, 1.28f));
                    d.speed = 250f; d.pulse = 10500f; d.turn = 54f; d.armour = 210f; d.range = 5200; d.price = 295000; d.extras = 8 + luck.Next(8);
                    break;
            }
            if (!d.inner && !d.outer) d.inner = true;
            d.speed *= better; d.pulse *= better; d.turn *= 1f + 0.06f * d.grade; d.armour *= better;
            d.range = Mathf.RoundToInt(d.range * (1f + 0.34f * d.grade) / 50f) * 50;
            d.price = Mathf.RoundToInt(d.price * new[] { 1f, 1.7f, 3.1f, 6.2f }[d.grade] * Next(0.92f, 1.10f) / 100f) * 100;
            return d;
        }

        /// <summary>The ships on the pads of a station: always the same six, whoever comes.</summary>
        public static int[] Sold(StarSystem at)
        {
            int n = Array.IndexOf(Galaxy.Systems, at);
            var all = new int[Berths];
            for (int i = 0; i < Berths; i++) all[i] = 1 + n * Berths + i;
            return all;
        }
    }

    /// <summary>What can be done with ships and money. Everything here changes the save and nothing else.</summary>
    public class Hangar
    {
        public const int Slots = 10;
        /// <summary>What a dealer gives for a ship, as a part of what she cost.</summary>
        const float Back = 0.72f;

        readonly ExpeditionSave save;
        SpaceSave Space => save.space;

        public Hangar(ExpeditionSave save)
        {
            this.save = save;
            save.space ??= new SpaceSave();
            save.space.parcel ??= new Parcel();
            // The Nostra is always there. She came with the story, and she is not for sale.
            if (!Space.ships.Exists(s => s.number == ShipDesign.Nostra)) Space.ships.Insert(0, new OwnedShip());
            Space.flying = Mathf.Clamp(Space.flying, 0, Space.ships.Count - 1);
        }

        public int Count => Space.ships.Count;
        public bool Full => Count >= Slots;
        public ShipDesign At(int slot) => slot < Count ? ShipDesign.Of(Space.ships[slot].number) : null;
        public ShipDesign Flown => At(Space.flying);
        public bool Has(int number) => Space.ships.Exists(s => s.number == number);
        public int Credits => Space.credits;

        public static int Worth(ShipDesign ship) => ship.number == ShipDesign.Nostra ? 0 : Mathf.RoundToInt(ship.price * Back / 100f) * 100;

        /// <summary>Why not, or null.</summary>
        public string Refuses(ShipDesign ship) => Has(ship.number) ? "She is yours already" : Full ? $"All {Slots} slots are taken. Sell or trade in a ship first" : Credits < ship.price ? $"You are {ship.price - Credits:N0} credits short" : null;

        public bool Buy(ShipDesign ship)
        {
            if (Refuses(ship) != null) return false;
            Space.credits -= ship.price;
            Space.ships.Add(new OwnedShip { number = ship.number });
            Space.flying = Count - 1;
            return true;
        }

        /// <summary>One of theirs for one of the station's, and the difference in credits.</summary>
        public int Difference(int slot, ShipDesign ship) => ship.price - Worth(At(slot));
        public bool Trade(int slot, ShipDesign ship)
        {
            if (slot >= Count || At(slot).number == ShipDesign.Nostra || Has(ship.number) || Credits < Difference(slot, ship)) return false;
            Space.credits -= Difference(slot, ship);
            Space.ships[slot] = new OwnedShip { number = ship.number };
            Space.flying = slot;
            return true;
        }

        public bool CanSell(int slot) => slot < Count && At(slot).number != ShipDesign.Nostra;
        public bool Sell(int slot)
        {
            if (!CanSell(slot)) return false;
            Space.credits += Worth(At(slot));
            Space.ships.RemoveAt(slot);
            if (Space.flying == slot) Space.flying = 0;
            else if (Space.flying > slot) Space.flying--;
            return true;
        }

        public void Fly(int slot) { if (slot < Count) Space.flying = slot; }
        public void Earn(int credits) => Space.credits += credits;
        public bool Pay(int credits)
        {
            if (Credits < credits) return false;
            Space.credits -= credits;
            return true;
        }

        // ------------------------------------------------------------ jumping

        /// <summary>One cell takes a ship this far.</summary>
        public const int PerCell = 2500;
        public static int Cells(int lightYears) => Mathf.Max(1, Mathf.CeilToInt(lightYears / (float)PerCell));
        public string Jumps(StarSystem to)
        {
            var here = Galaxy.Get(Space.system) ?? Galaxy.Sol;
            int far = Galaxy.Distance(here, to);
            if (to == here) return "You are here";
            if (far > Flown.range) return $"Out of range. The {Flown.name} jumps {Flown.range:N0} light years";
            return Space.cells < Cells(far) ? $"This takes {(Cells(far) == 1 ? "a warp cell" : Cells(far) + " warp cells")}, and you have {(Space.cells == 0 ? "none" : Space.cells.ToString())}" : null;
        }

        public bool Jump(StarSystem to)
        {
            if (Jumps(to) != null) return false;
            Space.cells -= Cells(Galaxy.Distance(Galaxy.Get(Space.system) ?? Galaxy.Sol, to));
            Space.system = to.id;
            Space.docked = false;
            return true;
        }
    }
}
