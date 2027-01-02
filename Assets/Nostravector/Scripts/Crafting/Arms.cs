using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What somebody has in their right hand, for how they carry and swing it.</summary>
    public enum Grip { None, Pick, Sword, Axe, Spear, Naginata, Scythe, Rifle }

    /// <summary>
    /// Swords, battle axes, spears, naginatas, scythes and pickaxes: which item is which, how they look, and who carries what. Items.cs says what they are
    /// made of; Wielding.cs puts them into a hand and swings them.
    /// </summary>
    public static class Arms
    {
        public static string Id(Grip grip, Matter of) => grip == Grip.Pick ? "pick." + of.id : $"weapon.{grip.ToString().ToLowerInvariant()}.{of.id}";

        /// <summary>What an item is in a hand. No matter for anything that is not held.</summary>
        public static (Grip grip, Matter matter) Of(string id)
        {
            if (string.IsNullOrEmpty(id)) return (Grip.None, null);
            var parts = id.Split('.');
            if (parts.Length == 2 && parts[0] == "pick") return Known(Grip.Pick, parts[1]);
            if (parts.Length == 3 && parts[0] == "weapon" && Enum.TryParse(parts[1], true, out Grip grip) && grip > Grip.Pick) return Known(grip, parts[2]);
            return (Grip.None, null);
        }

        static (Grip, Matter) Known(Grip grip, string matter)
        {
            var m = Array.Find(Named, n => n.matter.id == matter).matter ?? Array.Find(Items.Blades, b => b.id == matter) ?? Array.Find(Vectors, v => v.id == matter) ?? (matter == Tribal.id ? Tribal : null);
            return m != null ? (grip, m) : (Grip.None, null);
        }

        /// <summary>What Croxian Mascar's scythe is made of: slate, dark couplings and cyan light. The light is a low one: there are four blades of it, and any brighter they run together into one glare.</summary>
        public static readonly Matter Mascar = new Matter { id = "mascar", item = "", name = "Mascar", body = new Color(0.28f, 0.32f, 0.41f), edge = new Color(0.125f, 0.13f, 0.18f), glow = new Color(0.16f, 0.50f, 0.52f), guard = 34 };

        /// <summary>James Brown's, since Hawthorne made his Pontifex Maximus of him: black steel, a red stone at the head of it, and two horns.</summary>
        public static readonly Matter Pontifex = new Matter { id = "pontifex", item = "", name = "Pontifex", body = new Color(0.17f, 0.18f, 0.21f), edge = new Color(0.42f, 0.10f, 0.11f), glow = new Color(1f, 0.12f, 0.14f), guard = 30 };

        /// <summary>What a Sister of Hawthorne carries: the same steel as a Pontifex, and cyan where his is red.</summary>
        public static readonly Matter Sister = new Matter { id = "sister", item = "", name = "Sister", body = new Color(0.17f, 0.18f, 0.21f), edge = new Color(0.08f, 0.34f, 0.40f), glow = new Color(0.10f, 0.90f, 1f), guard = 28 };

        /// <summary>The chains of Josiah Richards and Kevin Murderhorn, the rifles of Peter Chambers and Josiah Williams II, and Gareth Williams's pistols.</summary>
        public static readonly Matter
            Office = new Matter { id = "office", item = "", name = "Office", body = new Color(0.86f, 0.64f, 0.24f), edge = new Color(0.98f, 0.84f, 0.48f), guard = 32 },
            Debt = new Matter { id = "debt", item = "", name = "Debt", body = new Color(0.10f, 0.10f, 0.12f), edge = new Color(0.24f, 0.24f, 0.28f), guard = 28 },
            Deputy = new Matter { id = "deputy", item = "", name = "Deputy", body = new Color(0.14f, 0.15f, 0.17f), edge = new Color(0.30f, 0.20f, 0.13f), guard = 26 },
            Williams = new Matter { id = "williams", item = "", name = "Williams", body = new Color(0.24f, 0.25f, 0.24f), edge = new Color(0.34f, 0.32f, 0.26f), guard = 25 },
            Triplicate = new Matter { id = "triplicate", item = "", name = "Triplicate", body = new Color(0.20f, 0.21f, 0.23f), edge = new Color(0.36f, 0.24f, 0.16f), guard = 17 };

        /// <summary>The rifle that goes through the shell of the Catharsis: black, with crimson plates of the same shell, and a coil that glows a deep red.</summary>
        public static readonly Matter Carapace = new Matter { id = "carapace", item = "", name = "Carapace", body = new Color(0.10f, 0.085f, 0.11f), edge = new Color(0.40f, 0.055f, 0.075f), glow = new Color(0.92f, 0.13f, 0.10f), guard = 46 };
        /// <summary>What is in somebody's bag then.</summary>
        public static readonly string ShellBreaker = Id(Grip.Rifle, Carapace);
        /// <summary>It goes through the shell of the Catharsis. Nothing else does.</summary>
        public static bool Pierces(string id) => id == ShellBreaker;

        /// <summary>What Orion Mascar's sword is made of: a hilt, and light.</summary>
        public static readonly Matter Thermal = new Matter { id = "thermal", item = "", name = "Thermal", body = new Color(0.23f, 0.25f, 0.28f), edge = new Color(0.43f, 0.46f, 0.51f), glow = new Color(0.20f, 0.58f, 1f), guard = 26 };

        /// <summary>
        /// The swords of two of the Vectors, of Order and of Darkness. All light, like Orion Mascar's, and nobody else ever holds
        /// one, so they are not among the Named. The heart of the dark one is black.
        /// </summary>
        static readonly Matter[] Vectors =
        {
            new Matter { id = "order", item = "", name = "Order", body = new Color(0.14f, 0.30f, 0.23f), edge = new Color(0.55f, 0.20f, 0.19f), glow = new Color(0.12f, 0.86f, 0.74f), guard = 36 },
            new Matter { id = "darkness", item = "", name = "Darkness", body = new Color(0.16f, 0.10f, 0.16f), edge = new Color(0.52f, 0.40f, 0.26f), glow = new Color(0.92f, 0.05f, 0.14f), guard = 38 }
        };

        /// <summary>A hilt that lights a blade, and not a blade of steel or stone.</summary>
        public static bool Burns(Matter m) => m == Thermal || Vast(m);
        /// <summary>Made for somebody three metres tall.</summary>
        public static bool Vast(Matter m) => Array.IndexOf(Vectors, m) >= 0;

        /// <summary>Khazglar's hammer and Charon's cutter, which have a head of their own at the end of the haft.</summary>
        public static readonly Matter
            Hermit = new Matter { id = "hermit", item = "", name = "Hermit", body = new Color(0.37f, 0.35f, 0.33f), edge = new Color(0.54f, 0.35f, 0.17f), glow = new Color(1.00f, 0.42f, 0.12f), guard = 28 },
            Cutter = new Matter { id = "cutter", item = "", name = "Cutter", body = new Color(0.60f, 0.63f, 0.66f), edge = new Color(0.85f, 0.55f, 0.12f), guard = 22 };

        /// <summary>The great hammer of Gor'er'garen'dur, who led the Conqrix when they were tribes. It is only ever seen in a dream.</summary>
        public static readonly Matter Tribal = new Matter { id = "tribal", item = "", name = "Tribal", body = new Color(0.27f, 0.25f, 0.25f), edge = new Color(0.66f, 0.48f, 0.24f), glow = new Color(1f, 0.56f, 0.16f), guard = 40 };

        /// <summary>
        /// Weapons there is only one of. Companions bring them along ("arms" in CompanionLines.json) and trade them; nobody can make one. In
        /// any hand they are like all the others.
        /// </summary>
        public static readonly (Grip grip, Matter matter, string name, string about)[] Named =
        {
            (Grip.Sword, Thermal, "Lion of Harbin", "Orion Mascar\u2019s energy sword. A blade of blue light on a dark hilt."),
            (Grip.Axe, new Matter { id = "ice", item = "", name = "Ice", body = new Color(0.62f, 0.67f, 0.72f), edge = new Color(0.80f, 0.36f, 0.10f), guard = 12 }, "Ice axe", "James Brown\u2019s. Made for climbing, and good for more than that."),
            (Grip.Sword, new Matter { id = "service", item = "", name = "Service", body = new Color(0.76f, 0.79f, 0.83f), edge = new Color(0.69f, 0.55f, 0.24f), guard = 14 }, "Service sabre", "Thomas Hawthorne\u2019s. British Command issue, with a brass guard."),
            (Grip.Naginata, new Matter { id = "collective", item = "", name = "Collective", body = new Color(0.24f, 0.26f, 0.29f), edge = new Color(0.54f, 0.23f, 0.20f), glow = new Color(1f, 0.36f, 0.22f), guard = 22 }, "Collective glaive", "Javek\u2019s, from the days when the Grob Collective was his. He calls it a walking stick."),
            (Grip.Sword, new Matter { id = "luck", item = "", name = "Lucky", body = new Color(0.68f, 0.71f, 0.72f), edge = new Color(0.48f, 0.29f, 0.16f), guard = 13 }, "Lucky machete", "Nico Brown\u2019s, from the shed behind the farmhouse. The pistols stay in their holsters."),
            (Grip.Sword, new Matter { id = "irie", item = "", name = "Sound clash", body = new Color(0.07f, 0.08f, 0.08f), edge = new Color(0.86f, 0.66f, 0.12f), glow = new Color(0.10f, 0.72f, 0.26f), guard = 18 }, "Sound clash blade", "MC Irie\u2019s. Black, gold and green, and louder than it looks."),
            (Grip.Scythe, Mascar, "Reaper Mascar", "Croxian Mascar\u2019s scythe. Four blades on one shaft, and an edge of cyan light in each."),
            (Grip.Scythe, Pontifex, "Scythe of the Pontifex", "James Brown\u2019s, since the sea gave him back. The stone in it beats when his heart does."),
            (Grip.Scythe, Sister, "Sister\u2019s reaper", "A Sister of Hawthorne\u2019s. The other one is hers as well."),
            (Grip.Axe, Office, "Chain of office", "Josiah Richards\u2019s, from a government that was never formed. Gold, heavy, and entirely official."),
            (Grip.Axe, Debt, "Chain of debt", "Kevin Murderhorn\u2019s. Black iron, one link for every year he owes."),
            (Grip.Spear, Deputy, "Deputy\u2019s rifle", "Peter Chambers\u2019s, with a bayonet. He prefers a distance, and is never without a second plan."),
            (Grip.Spear, Williams, "Father\u2019s rifle", "Josiah Williams II\u2019s. It was his father\u2019s before the occupation. The bayonet is his own idea."),
            (Grip.Sword, Triplicate, "Twin pistols", "Gareth Williams\u2019s. He mostly hits people with them. Nobody has had the heart to say anything, because it works."),
            (Grip.Sword, new Matter { id = "toledo", item = "", name = "Toledo", body = new Color(0.79f, 0.82f, 0.85f), edge = new Color(0.55f, 0.16f, 0.16f), guard = 16 }, "Toledo sword", "Malia de Toro\u2019s. Spanish steel, kept sharper than any order she was ever given."),
            (Grip.Axe, Hermit, "Craftsman\u2019s hammer", "Khazglar\u2019s. It has mended more engines than it has broken bones."),
            (Grip.Axe, Cutter, "Grinding cutter", "Charon\u2019s. Made for ice, rock and airlock doors."),
            (Grip.Rifle, Carapace, "Carapace rifle", "The shell-breaker, from the hold under Ulmira. Its rounds go through the shell of the Catharsis, and nothing else does. It shoots as far as you can see, and through up to three of them."),
            (Grip.Sword, new Matter { id = "precision", item = "", name = "Precision", body = new Color(0.85f, 0.87f, 0.89f), edge = new Color(0.85f, 0.55f, 0.12f), glow = new Color(0.35f, 0.78f, 1.00f), guard = 18 }, "Precision cutter", "Kizna\u2019s. It goes exactly where she means it to, and then she apologises."),
            (Grip.Spear, new Matter { id = "eris", item = "", name = "Erisian", body = new Color(0.81f, 0.90f, 1.00f), edge = new Color(0.18f, 0.34f, 0.78f), glow = new Color(0.50f, 0.77f, 1.00f), guard = 24 }, "Royal staff of Eris", "Nyrexia Erisconos\u2019s. It belongs at court. She took it along."),
            (Grip.Naginata, new Matter { id = "andromeda", item = "", name = "Andromedan", body = new Color(0.73f, 0.70f, 0.80f), edge = new Color(0.29f, 0.23f, 0.47f), glow = new Color(0.71f, 0.55f, 1.00f), guard = 32 }, "Andromedan blade", "Tyrotaronus\u2019s. He held a galaxy with it once, and will not say how he lost it."),
            (Grip.Sword, new Matter { id = "usurper", item = "", name = "Usurper", body = new Color(0.08f, 0.07f, 0.09f), edge = new Color(0.23f, 0.07f, 0.09f), glow = new Color(0.88f, 0.15f, 0.11f), guard = 26 }, "Black sword", "Lord Sevirrus\u2019s. He took an empire with it, and lost it again.")
        };

        /// <summary>Those of them whose name keeps its capital inside a sentence.</summary>
        public static readonly string[] Titled = { "thermal", "mascar", "pontifex", "collective", "toledo", "andromeda", "sister" };

        public static bool IsWeapon(string id) => Of(id).grip > Grip.Pick;

        /// <summary>What one plain blow takes from somebody who has a hundred. Bare fists do for a start.</summary>
        public static int Bite(Grip grip, Matter m) => m == null ? 6 : Mathf.RoundToInt((5f + m.guard * 0.6f) * grip switch
        {
            Grip.Axe => 1.3f, Grip.Scythe => 1.25f, Grip.Rifle => 1.2f, Grip.Naginata => 1.05f, Grip.Spear => 0.9f, Grip.Pick => 0.8f, _ => 1f
        });

        /// <summary>How much further than a fist it reaches, in metres.</summary>
        public static float Reach(Grip grip) => grip switch { Grip.Naginata => 0.6f, Grip.Spear => 0.55f, Grip.Scythe => 0.45f, Grip.Sword => 0.3f, Grip.Axe => 0.2f, Grip.Rifle => 15f, _ => 0f };

        /// <summary>Degrees to either side of straight ahead that one blow covers.</summary>
        public static float Sweep(Grip grip) => grip switch { Grip.Scythe => 95f, Grip.Naginata => 85f, Grip.Sword => 62f, Grip.Axe => 58f, Grip.Spear => 32f, Grip.Rifle => 9f, _ => 45f };

        /// <summary>Held with a hand at either end of the grip, for every blow.</summary>
        public static bool Long(Grip grip) => grip >= Grip.Spear;

        /// <summary>Blows it takes to fell a tree.</summary>
        public static int Fells(Grip grip, Matter m) => grip != Grip.Axe ? 3 : m.guard < 20 ? 2 : 1;

        /// <summary>From the fist to the end of it, in metres.</summary>
        public static float Length(Grip grip) => grip switch { Grip.Naginata => 1.27f, Grip.Spear => 1.12f, Grip.Scythe => 1.0f, Grip.Sword => 0.92f, Grip.Rifle => 0.86f, _ => 0.52f };

        // ------------------------------------------------------------ who carries what

        /// <summary>
        /// What somebody who is not played has in their hand. Residents keep what they were sent with; otherwise it follows from who they
        /// are and gets better with their level. Most townsfolk carry nothing.
        /// </summary>
        public static string For(Resident r, Personality mind, int level)
        {
            if (!string.IsNullOrEmpty(r.held)) return r.held;
            // Their hands are full (Characters/Bottle.cs)
            if (mind.Is("drunk")) return null;
            float H(string key) => Residents.Hash($"{r.id}|{key}");
            bool stranger = r is Stranger, road = r.id.StartsWith("road.");
            if (stranger && H("armed") > (road ? 0.65f : 0.15f)) return null;
            float g = H("arm");
            var grip = mind.Loves("mining") || mind.job == "miner" ? Grip.Pick
                : mind.Loves("fighting") ? g < 0.32f ? Grip.Sword : g < 0.58f ? Grip.Naginata : g < 0.80f ? Grip.Axe : Grip.Scythe
                : mind.Loves("exploring") ? g < 0.45f ? Grip.Spear : g < 0.70f ? Grip.Naginata : Grip.Sword
                : r.alignment == Alignment.Villain && g < 0.40f ? Grip.Scythe
                : g < 0.28f ? Grip.Sword : g < 0.44f ? Grip.Axe : g < 0.60f ? Grip.Spear : g < 0.74f ? Grip.Naginata : g < 0.84f ? Grip.Scythe : Grip.Pick;
            if (stranger) level = 1 + (int)(H("rank") * 45f);
            string gem = r.alignment == Alignment.Hero ? "sapphire" : r.alignment == Alignment.Villain ? "ruby" : "emerald";
            string of = level < 8 ? "stone" : level < 20 ? "metal" : level < 40 ? gem : level < 70 ? "diamond" : r.alignment == Alignment.Hero ? "solar" : r.alignment == Alignment.Villain ? "obsidian" : "lunar";
            // Pickaxes come in fewer kinds.
            if (grip == Grip.Pick) of = level < 8 ? "stone" : level < 40 ? "metal" : level < 70 ? "diamond" : "lunar";
            return Id(grip, Array.Find(Items.Blades, b => b.id == of));
        }

        // ------------------------------------------------------------ how they look

        /// <summary>The hand is at the grip. The barrel goes to +z, the top is +y.</summary>
        static void ShellRifle(Pen pen, Matter m)
        {
            Color dark = Pen.Shade(m.body, 0.75f), steel = Pen.Shade(m.body, 1.7f), shell = m.edge, pale = Pen.Shade(m.edge, 1.5f);
            // The grip, the trigger and the body
            pen.Paint(dark).Tube(new Vector3(0f, -0.075f, -0.030f), new Vector3(0f, 0.030f, 0.004f), 0.017f, 0.020f, 8);
            pen.Paint(m.body).Box(0f, 0.062f, 0.105f, 0.050f, 0.078f, 0.36f, 0.86f);
            pen.Paint(steel).Box(0f, 0.108f, 0.09f, 0.022f, 0.016f, 0.34f).Tube(new Vector3(0f, -0.010f, 0.030f), new Vector3(0f, -0.004f, 0.085f), 0.005f, 0.005f, 6);
            // The stock, to the shoulder
            pen.Paint(m.body).Box(0f, 0.052f, -0.175f, 0.034f, 0.052f, 0.22f, 0.9f).Box(0f, 0.018f, -0.305f, 0.042f, 0.150f, 0.052f, 0.84f);
            // Three plates of shell over the barrel, one behind the other, like a back
            for (int i = 0; i < 3; i++)
            {
                float z = 0.335f + i * 0.108f, w = 0.036f - i * 0.005f;
                pen.Paint(i == 0 ? pale : shell);
                foreach (float s in Both) Wedge(pen, new Vector3(s * 0.010f, 0.090f, z), new Vector3(s * (w + 0.012f), 0.046f, z - 0.022f), 0.012f, 0.004f, 0.100f, 0.060f);
                Wedge(pen, new Vector3(0f, 0.092f, z), new Vector3(0f, 0.132f - i * 0.008f, z - 0.050f), 0.010f, 0.002f, 0.060f, 0.012f);
            }
            pen.Paint(steel).Tube(new Vector3(0f, 0.066f, 0.28f), new Vector3(0f, 0.066f, 0.82f), 0.0135f, 0.0115f, 10).Tube(new Vector3(0f, 0.034f, 0.28f), new Vector3(0f, 0.034f, 0.60f), 0.009f, 0.009f, 8);
            // The coil, and what comes out of it
            pen.Shine(m.glow);
            for (int i = 0; i < 5; i++) pen.Tube(new Vector3(0f, 0.066f, 0.325f + i * 0.090f), new Vector3(0f, 0.066f, 0.337f + i * 0.090f), 0.0180f, 0.0180f, 10);
            foreach (float s in Both) pen.Box(s * 0.0262f, 0.066f, 0.10f, 0.002f, 0.010f, 0.20f);
            pen.Paint(dark).Tube(new Vector3(0f, 0.066f, 0.79f), new Vector3(0f, 0.066f, 0.865f), 0.021f, 0.017f, 10);
            foreach (float s in Both) Wedge(pen, new Vector3(s * 0.014f, 0.066f, 0.80f), new Vector3(s * 0.020f, 0.066f, 0.905f), 0.010f, 0.002f, 0.012f, 0.002f);
            // A sight, and the magazine
            pen.Paint(m.body).Box(0f, 0.132f, 0.045f, 0.024f, 0.028f, 0.100f, 0.9f).Shine(m.glow).Box(0f, 0.132f, 0.097f, 0.013f, 0.014f, 0.003f).Paint(shell).Box(0f, -0.030f, 0.160f, 0.030f, 0.120f, 0.052f, 0.88f);
        }

        /// <summary>The fist is at the origin, the end points along +z and the edge towards -y.</summary>
        public static void Draw(Pen pen, Grip grip, Matter m)
        {
            Color wood = Items.Hex(0x6B4A2E), leather = Items.Hex(0x33241A), body = Pen.Shade(m.body, 0.92f), light = Pen.Shade(m.body, 1.1f);
            bool shines = m.glow.maxColorComponent > 0f, rough = m.id == "stone";
            if (rough) { body = Pen.Shade(m.body, 0.62f); light = Pen.Shade(m.body, 0.80f); }
            // The dark ones have a shaft to match.
            var shaft = m.id == "carax" || m.id == "obsidian" ? Items.Hex(0x241C2C) : wood;
            pen.At(Vector3.zero);
            switch (grip)
            {
                case Grip.Sword when m == Triplicate:
                    Pistols(pen, m);
                    break;
                case Grip.Sword when Burns(m):
                    Hilt(pen, m);
                    break;
                case Grip.Sword:
                {
                    float w = rough ? 0.044f : 0.034f, t = rough ? 0.015f : 0.0095f;
                    pen.Paint(leather).Tube(new Vector3(0f, 0f, -0.105f), new Vector3(0f, 0f, 0.105f), 0.0155f, 0.0175f, 8);
                    pen.Paint(m.edge);
                    foreach (float z in new[] { -0.055f, 0f, 0.055f }) pen.Tube(new Vector3(0f, 0f, z - 0.005f), new Vector3(0f, 0f, z + 0.005f), 0.019f, 0.019f, 8);
                    pen.Box(0f, 0f, -0.122f, 0.036f, 0.044f, 0.036f, 0.8f);
                    // The guard sweeps towards the blade.
                    foreach (float s in Both) Wedge(pen, new Vector3(0f, 0f, 0.118f), new Vector3(0f, s * 0.108f, 0.142f), 0.019f, 0.010f, 0.019f, 0.010f);
                    Blade(pen, body, light, (0.125f, w * 0.92f, t), (0.24f, w, t), (0.72f, w * 0.80f, t * 0.85f), (0.92f, 0.001f, 0.001f));
                    if (shines)
                    {
                        pen.Shine(m.glow).Box(0f, 0f, 0.44f, t * 2f + 0.004f, 0.007f, 0.50f);
                        pen.Box(0f, 0f, 0.126f, 0.046f, 0.022f, 0.022f);
                    }
                    break;
                }
                case Grip.Axe when m == Office || m == Debt:
                    Chained(pen, m);
                    break;
                case Grip.Axe when m == Hermit:
                    Haft(pen, shaft, leather, -0.34f, 0.52f);
                    // Square stone with a bronze shoe at either end.
                    pen.Paint(body).Box(0f, 0f, 0.455f, 0.112f, 0.225f, 0.128f);
                    pen.Paint(m.edge);
                    foreach (float s in Both) { pen.Box(0f, s * 0.122f, 0.455f, 0.128f, 0.030f, 0.144f); pen.Box(0f, s * 0.146f, 0.455f, 0.104f, 0.022f, 0.120f); }
                    pen.Box(0f, 0f, 0.528f, 0.060f, 0.060f, 0.026f).Box(0f, 0f, 0.380f, 0.056f, 0.056f, 0.026f);
                    pen.Shine(m.glow);
                    foreach (float s in Both) pen.Box(0f, s * 0.052f, 0.455f, 0.116f, 0.010f, 0.084f);
                    break;
                case Grip.Axe when m == Tribal:
                    pen.Paint(Items.Hex(0x3A3634)).Tube(new Vector3(0f, 0f, -0.42f), new Vector3(0f, 0f, 0.66f), 0.027f, 0.030f, 10);
                    pen.Paint(leather).Tube(new Vector3(0f, 0f, -0.16f), new Vector3(0f, 0f, 0.16f), 0.032f, 0.032f, 10);
                    pen.Paint(m.edge);
                    foreach (float z in new[] { -0.44f, -0.19f, 0.18f, 0.36f }) pen.Tube(new Vector3(0f, 0f, z), new Vector3(0f, 0f, z + 0.035f), 0.041f, 0.041f, 10);
                    // A block of iron as long as an arm, with a face of bronze at both ends
                    pen.Paint(body).Box(0f, 0f, 0.62f, 0.170f, 0.30f, 0.190f);
                    foreach (float s in Both)
                    {
                        pen.Paint(light).Box(0f, s * 0.185f, 0.62f, 0.205f, 0.120f, 0.228f);
                        pen.Paint(m.edge).Box(0f, s * 0.258f, 0.62f, 0.222f, 0.036f, 0.246f).Box(0f, s * 0.118f, 0.62f, 0.216f, 0.020f, 0.240f);
                        pen.Paint(body).Box(0f, s * 0.290f, 0.62f, 0.176f, 0.034f, 0.198f);
                        foreach (float x in Both) foreach (float z in Both) pen.Paint(m.edge).Box(x * 0.066f, s * 0.309f, 0.62f + z * 0.074f, 0.026f, 0.012f, 0.026f);
                    }
                    pen.Paint(m.edge).Box(0f, 0f, 0.735f, 0.085f, 0.110f, 0.045f).Box(0f, 0f, 0.505f, 0.085f, 0.110f, 0.045f);
                    // The same fire as in their pipes
                    pen.Shine(m.glow);
                    foreach (float x in Both) for (int k = -1; k <= 1; k++) pen.Box(x * 0.086f, k * 0.062f, 0.62f, 0.008f, 0.024f, 0.120f);
                    break;
                case Grip.Axe when m == Cutter:
                {
                    pen.Paint(Items.Hex(0x2A2D31)).Tube(new Vector3(0f, 0f, -0.30f), new Vector3(0f, 0f, 0.34f), 0.0215f, 0.0215f, 8);
                    pen.Paint(m.edge).Box(0f, 0f, 0.30f, 0.070f, 0.080f, 0.150f).Box(0f, 0f, -0.29f, 0.052f, 0.052f, 0.050f);
                    pen.Paint(Items.Hex(0x3A3E44)).Box(0f, -0.045f, 0.40f, 0.044f, 0.050f, 0.130f).Tube(new Vector3(-0.034f, -0.075f, 0.44f), new Vector3(0.034f, -0.075f, 0.44f), 0.034f, 0.034f, 10);
                    // The wheel, with teeth that all lean the same way.
                    var hub = new Vector3(0f, -0.075f, 0.44f);
                    pen.Paint(body).Tube(hub - new Vector3(0.007f, 0f, 0f), hub + new Vector3(0.007f, 0f, 0f), 0.128f, 0.128f, 20);
                    pen.Paint(light);
                    for (int i = 0; i < 14; i++)
                    {
                        float a = i * Mathf.PI / 7f, b = a + 0.30f;
                        Wedge(pen, hub + new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)) * 0.122f, hub + new Vector3(0f, Mathf.Sin(b), Mathf.Cos(b)) * 0.153f, 0.0065f, 0.003f, 0.018f, 0.002f);
                    }
                    break;
                }
                case Grip.Axe:
                    Haft(pen, shaft, leather, -0.30f, 0.52f);
                    pen.Paint(m.edge).Box(0f, 0f, 0.44f, 0.050f, 0.066f, 0.115f);
                    pen.Paint(body);
                    Wedge(pen, new Vector3(0f, -0.030f, 0.44f), new Vector3(0f, -0.125f, 0.435f), 0.020f, 0.013f, 0.046f, 0.082f);
                    pen.Paint(light);
                    Wedge(pen, new Vector3(0f, -0.125f, 0.435f), new Vector3(0f, -0.198f, 0.425f), 0.013f, 0.0012f, 0.082f, 0.142f);
                    pen.Paint(body);
                    Wedge(pen, new Vector3(0f, 0.030f, 0.44f), new Vector3(0f, 0.125f, 0.425f), 0.020f, 0.002f, 0.034f, 0.004f);
                    if (shines) { pen.Shine(m.glow).Box(0f, -0.085f, 0.437f, 0.036f, 0.010f, 0.10f); pen.Box(0f, 0f, 0.505f, 0.030f, 0.030f, 0.014f); }
                    break;
                case Grip.Spear when m == Deputy || m == Williams:
                    Bayonet(pen, m);
                    break;
                case Grip.Spear:
                    pen.Paint(shaft).Tube(new Vector3(0f, 0f, -0.90f), new Vector3(0f, 0f, 0.80f), 0.0145f, 0.0145f, 8);
                    pen.Paint(leather).Tube(new Vector3(0f, 0f, -0.12f), new Vector3(0f, 0f, 0.12f), 0.0180f, 0.0180f, 8);
                    pen.Paint(m.edge).Tube(new Vector3(0f, 0f, -0.93f), new Vector3(0f, 0f, -0.86f), 0.006f, 0.019f, 8).Tube(new Vector3(0f, 0f, 0.74f), new Vector3(0f, 0f, 0.84f), 0.020f, 0.025f, 8);
                    Blade(pen, body, light, (0.82f, 0.014f, 0.012f), (0.90f, rough ? 0.056f : 0.048f, 0.014f), (1.02f, 0.030f, 0.010f), (1.12f, 0.001f, 0.001f));
                    if (shines) { pen.Shine(m.glow).Box(0f, 0f, 0.94f, 0.033f, 0.009f, 0.12f); pen.Tube(new Vector3(0f, 0f, 0.775f), new Vector3(0f, 0f, 0.795f), 0.027f, 0.027f, 8); }
                    break;
                case Grip.Rifle:
                    ShellRifle(pen, m);
                    break;
                case Grip.Naginata:
                {
                    pen.Paint(shaft).Tube(new Vector3(0f, 0f, -0.88f), new Vector3(0f, 0f, 0.66f), 0.0150f, 0.0150f, 8);
                    pen.Paint(leather).Tube(new Vector3(0f, 0f, -0.14f), new Vector3(0f, 0f, 0.14f), 0.0182f, 0.0182f, 8).Tube(new Vector3(0f, 0f, 0.30f), new Vector3(0f, 0f, 0.44f), 0.0178f, 0.0178f, 8);
                    pen.Paint(m.edge).Tube(new Vector3(0f, 0f, -0.92f), new Vector3(0f, 0f, -0.85f), 0.010f, 0.020f, 8).Tube(new Vector3(0f, 0f, 0.56f), new Vector3(0f, 0f, 0.655f), 0.0185f, 0.0210f, 8);
                    pen.Tube(new Vector3(0f, 0f, 0.652f), new Vector3(0f, 0f, 0.668f), 0.040f, 0.040f, 12);
                    // The back of the blade bends away from the edge.
                    float t = rough ? 0.013f : 0.0095f;
                    Curve(pen, body, light, new Vector2(0.018f, 0.665f), new Vector2(-0.022f, 0.665f), t, (0.021f, 0.84f, -0.031f, 0.84f, t), (0.032f, 0.99f, -0.028f, 1.01f, t * 0.9f), (0.060f, 1.13f, 0.004f, 1.17f, t * 0.7f), (0.106f, 1.268f, 0.105f, 1.270f, 0.0008f));
                    if (shines)
                    {
                        pen.Shine(m.glow).Box(0f, 0.002f, 0.83f, t * 2f + 0.004f, 0.007f, 0.27f);
                        pen.Tube(new Vector3(0f, 0f, 0.600f), new Vector3(0f, 0f, 0.614f), 0.0225f, 0.0225f, 8);
                    }
                    break;
                }
                case Grip.Scythe when m == Pontifex || m == Sister:
                    Horned(pen, m);
                    break;
                case Grip.Scythe when m == Mascar:
                    Fourfold(pen, m);
                    break;
                case Grip.Scythe:
                {
                    pen.Paint(shaft).Tube(new Vector3(0f, 0f, -0.66f), new Vector3(0f, 0f, 0.93f), 0.0185f, 0.0165f, 8);
                    pen.Paint(leather).Tube(new Vector3(0f, 0f, -0.12f), new Vector3(0f, 0f, 0.12f), 0.0212f, 0.0208f, 8).Tube(new Vector3(0f, 0f, 0.27f), new Vector3(0f, 0f, 0.42f), 0.0205f, 0.0202f, 8);
                    pen.Paint(m.edge).Tube(new Vector3(0f, 0f, -0.70f), new Vector3(0f, 0f, -0.62f), 0.012f, 0.0235f, 8).Box(0f, 0f, 0.935f, 0.048f, 0.060f, 0.095f);
                    // The spine runs outside, the edge inside, back towards whoever holds it.
                    float t = rough ? 0.015f : 0.011f;
                    Curve(pen, body, light, new Vector2(-0.020f, 0.985f), new Vector2(-0.020f, 0.890f), t, (-0.170f, 1.010f, -0.165f, 0.918f, t), (-0.330f, 0.980f, -0.310f, 0.892f, t * 0.9f), (-0.480f, 0.890f, -0.446f, 0.822f, t * 0.7f), (-0.615f, 0.730f, -0.613f, 0.729f, 0.0008f));
                    pen.Paint(body);
                    Wedge(pen, new Vector3(0f, 0.028f, 0.94f), new Vector3(0f, 0.115f, 0.985f), 0.016f, 0.002f, 0.028f, 0.004f);
                    if (shines)
                    {
                        pen.Shine(m.glow);
                        var spine = new[] { new Vector3(0f, -0.05f, 0.956f), new Vector3(0f, -0.170f, 0.976f), new Vector3(0f, -0.322f, 0.946f), new Vector3(0f, -0.455f, 0.866f) };
                        for (int i = 0; i + 1 < spine.Length; i++) pen.Tube(spine[i], spine[i + 1], t + 0.0025f, t * (i == 2 ? 0.8f : 1f) + 0.0025f, 6);
                    }
                    break;
                }
                case Grip.Pick:
                    Haft(pen, shaft, leather, -0.30f, 0.50f);
                    pen.Paint(m.edge).Box(0f, 0f, 0.45f, 0.052f, 0.070f, 0.075f);
                    foreach (float s in Both)
                    {
                        Vector3 a = new Vector3(0f, s * 0.030f, 0.452f), b = new Vector3(0f, s * 0.165f, 0.428f), c = new Vector3(0f, s * 0.290f, 0.352f);
                        pen.Paint(body);
                        Wedge(pen, a, b, 0.021f, 0.017f, 0.026f, 0.021f);
                        pen.Paint(light);
                        // One end is a point, the other a chisel.
                        Wedge(pen, b, c, s < 0f ? 0.017f : 0.024f, s < 0f ? 0.002f : 0.026f, 0.021f, 0.003f);
                        if (shines) pen.Shine(m.glow).Box(0f, s * 0.10f, 0.441f, 0.043f, 0.05f, 0.010f);
                    }
                    break;
            }
        }

        /// <summary>One blade of Croxian's scythe, as on his own model: its back, its edge, and both sides of the light in it, across and along the shaft.</summary>
        static readonly (float by, float bz, float ey, float ez, float uy, float uz, float ly, float lz)[] Crescent =
        {
            (-0.106f, 0.050f, -0.087f, -0.022f, -0.095f, 0.009f, -0.089f, -0.011f),
            (-0.221f, 0.054f, -0.190f, -0.027f, -0.202f, 0.007f, -0.194f, -0.015f),
            (-0.337f, 0.035f, -0.301f, -0.047f, -0.316f, -0.012f, -0.306f, -0.034f),
            (-0.449f, -0.013f, -0.416f, -0.082f, -0.430f, -0.054f, -0.422f, -0.072f),
            (-0.552f, -0.096f, -0.531f, -0.139f, -0.540f, -0.121f, -0.535f, -0.133f),
            (-0.598f, -0.152f, -0.587f, -0.176f, -0.592f, -0.166f, -0.589f, -0.173f)
        };

        /// <summary>A length of heavy chain out of a wrapped grip, with a seal of the same metal at the end of it.</summary>
        static void Chained(Pen pen, Matter m)
        {
            Color dark = Pen.Shade(m.body, 0.75f);
            pen.Paint(Items.Hex(0x2A2320)).Tube(new Vector3(0f, 0f, -0.16f), new Vector3(0f, 0f, 0.12f), 0.019f, 0.021f, 10);
            pen.Paint(m.edge).Tube(new Vector3(0f, 0f, -0.185f), new Vector3(0f, 0f, -0.155f), 0.027f, 0.027f, 10).Tube(new Vector3(0f, 0f, 0.115f), new Vector3(0f, 0f, 0.14f), 0.027f, 0.024f, 10);
            // It hangs a little, towards the edge. Every other link lies across.
            const int Links = 9;
            Vector3 At(float k) => new Vector3(0f, -0.075f * Mathf.Sin(k * Mathf.PI * 0.62f), 0.15f + 0.40f * k);
            for (int i = 0; i < Links; i++)
            {
                Vector3 a = At(i / (float)Links), b = At((i + 1.25f) / Links), along = (b - a).normalized, side = i % 2 == 0 ? Vector3.right : Vector3.Cross(along, Vector3.right).normalized;
                pen.Paint(i % 2 == 0 ? m.body : dark);
                foreach (float s in Both) pen.Tube(a + side * (s * 0.017f), b + side * (s * 0.017f), 0.0075f, 0.0075f, 6);
                pen.Tube(a - side * 0.017f, a + side * 0.017f, 0.0075f, 0.0075f, 6).Tube(b - side * 0.017f, b + side * 0.017f, 0.0075f, 0.0075f, 6);
            }
            var end = At(1f) + new Vector3(0f, -0.012f, 0.055f);
            pen.Paint(m.body).Tube(end - new Vector3(0.022f, 0f, 0f), end + new Vector3(0.022f, 0f, 0f), 0.066f, 0.066f, 14);
            pen.Paint(m.edge).Tube(end - new Vector3(0.028f, 0f, 0f), end + new Vector3(0.028f, 0f, 0f), 0.046f, 0.046f, 14);
            pen.Paint(dark).Crystal(end + new Vector3(0f, -0.055f, 0.03f), new Vector3(0f, -0.6f, 1f), 0.016f, 0.075f);
        }

        /// <summary>A rifle held like a spear, which is what it is with a knife at the end.</summary>
        static void Bayonet(Pen pen, Matter m)
        {
            Color steel = m.body, dark = Pen.Shade(m.body, 0.6f);
            // Stock, body, handguard, barrel
            pen.Paint(m.edge).Box(0f, -0.030f, -0.42f, 0.034f, 0.105f, 0.200f, 0.9f).Box(0f, -0.004f, -0.255f, 0.028f, 0.046f, 0.150f);
            pen.Paint(steel).Box(0f, 0.004f, -0.05f, 0.042f, 0.070f, 0.280f).Box(0f, 0.050f, -0.02f, 0.022f, 0.018f, 0.240f);
            pen.Paint(dark).Box(0f, -0.078f, 0.030f, 0.026f, 0.115f, 0.052f).Box(0f, -0.062f, -0.135f, 0.026f, 0.080f, 0.036f);
            pen.Paint(m.edge).Box(0f, 0f, 0.245f, 0.040f, 0.048f, 0.300f);
            pen.Paint(dark).Tube(new Vector3(0f, 0.006f, 0.38f), new Vector3(0f, 0.006f, 0.74f), 0.0105f, 0.0105f, 8).Tube(new Vector3(0f, 0.006f, 0.72f), new Vector3(0f, 0.006f, 0.80f), 0.0165f, 0.0165f, 8);
            // What he looks through
            pen.Paint(steel).Tube(new Vector3(0f, 0.088f, -0.10f), new Vector3(0f, 0.088f, 0.09f), 0.0165f, 0.0205f, 10);
            pen.Shine(new Color(0.18f, 0.42f, 0.62f)).Tube(new Vector3(0f, 0.088f, 0.0905f), new Vector3(0f, 0.088f, 0.093f), 0.0165f, 0.0165f, 10);
            pen.Paint(dark).Box(0f, -0.024f, 0.735f, 0.020f, 0.028f, 0.070f);
            Color blade = new Color(0.66f, 0.68f, 0.71f);
            pen.Paint(blade);
            Wedge(pen, new Vector3(0f, -0.026f, 0.77f), new Vector3(0f, -0.026f, 1.02f), 0.0045f, 0.0040f, 0.0150f, 0.0140f);
            Wedge(pen, new Vector3(0f, -0.026f, 1.02f), new Vector3(0f, -0.020f, 1.12f), 0.0040f, 0.0008f, 0.0140f, 0.0010f);
        }

        /// <summary>Two pistols, back to back in one hand. He has another way of holding them on paper.</summary>
        static void Pistols(Pen pen, Matter m)
        {
            Color dark = Pen.Shade(m.body, 0.62f);
            foreach (float s in Both)
            {
                float x = s * 0.021f;
                pen.Paint(m.edge).Box(x, -0.006f, -0.005f, 0.026f, 0.050f, 0.120f, 0.92f);
                pen.Paint(m.body).Box(x, 0.030f, 0.115f, 0.028f, 0.042f, 0.250f);
                pen.Paint(dark).Box(x, -0.002f, 0.150f, 0.022f, 0.024f, 0.150f).Tube(new Vector3(x, 0.034f, 0.238f), new Vector3(x, 0.034f, 0.262f), 0.0092f, 0.0092f, 8);
                pen.Box(x, 0.054f, 0.225f, 0.005f, 0.008f, 0.010f).Box(x, 0.054f, 0.005f, 0.016f, 0.008f, 0.012f);
                foreach (float z in new[] { 0.015f, 0.030f, 0.045f }) pen.Box(x, 0.032f, z, 0.0296f, 0.030f, 0.004f);
            }
        }

        /// <summary>James's scythe: a long blade and a short one like the horns of a moon, a channel of red light in both, and a stone between them.</summary>
        static void Horned(Pen pen, Matter m)
        {
            Color steel = Pen.Shade(m.body, 1.5f), bright = Pen.Shade(m.body, 2.3f);
            pen.Paint(m.body).Tube(new Vector3(0f, 0f, -0.66f), new Vector3(0f, 0f, 1.12f), 0.0185f, 0.0180f, 8).Tube(new Vector3(0f, 0f, -0.80f), new Vector3(0f, 0f, -0.66f), 0.0015f, 0.0215f, 6);
            pen.Paint(m.edge);
            foreach (float z in new[] { -0.62f, -0.12f, 0.12f, 0.30f, 0.62f, 0.90f }) pen.Tube(new Vector3(0f, 0f, z - 0.013f), new Vector3(0f, 0f, z + 0.013f), 0.0235f, 0.0235f, 8);
            pen.Shine(m.glow);
            foreach (float s in Both) pen.Box(s * 0.0175f, 0f, 0.76f, 0.004f, 0.006f, 0.22f);
            // The head, and the stone in it
            pen.Paint(m.body).Tube(new Vector3(-0.026f, 0f, 1.12f), new Vector3(0.026f, 0f, 1.12f), 0.078f, 0.078f, 12).Paint(m.edge).Tube(new Vector3(-0.031f, 0f, 1.12f), new Vector3(0.031f, 0f, 1.12f), 0.055f, 0.055f, 12);
            pen.Shine(m.glow).Tube(new Vector3(-0.036f, 0f, 1.12f), new Vector3(0.036f, 0f, 1.12f), 0.036f, 0.036f, 10);
            pen.Paint(steel).Crystal(new Vector3(0f, 0f, 1.18f), Vector3.forward, 0.026f, 0.20f);
            const float T = 0.0115f;
            // Back towards whoever holds it, and the short one the other way
            foreach (var (s, k) in new[] { (-1f, 1f), (1f, 0.62f) })
            {
                Vector2 P(float y, float z) => new Vector2(s * y * k, 1.12f + z * k);
                (float, float, float, float, float) S(float by, float bz, float ey, float ez, float thick) { Vector2 b = P(by, bz), e = P(ey, ez); return (b.x, b.y, e.x, e.y, thick); }
                Curve(pen, steel, bright, P(0.045f, 0.075f), P(0.045f, -0.050f), T, S(0.20f, 0.135f, 0.18f, -0.005f, T), S(0.38f, 0.130f, 0.34f, -0.010f, T * 0.95f), S(0.56f, 0.060f, 0.50f, -0.060f, T * 0.85f), S(0.71f, -0.075f, 0.65f, -0.155f, T * 0.7f), S(0.82f, -0.265f, 0.818f, -0.270f, 0.0008f));
                var vein = new[] { P(0.07f, 0.030f), P(0.20f, 0.085f), P(0.37f, 0.082f), P(0.54f, 0.020f), P(0.67f, -0.095f) };
                pen.Shine(m.glow);
                for (int i = 0; i + 1 < vein.Length; i++) pen.Tube(new Vector3(0f, vein[i].x, vein[i].y), new Vector3(0f, vein[i + 1].x, vein[i + 1].y), T + 0.0030f, (i == 3 ? T * 0.6f : T) + 0.0025f, 6);
                // Thorns along the back
                foreach (var (y, z) in new[] { (0.17f, 0.125f), (0.31f, 0.135f), (0.46f, 0.100f) }) { var a = P(y, z); pen.Paint(m.edge).Crystal(new Vector3(0f, a.x, a.y - 0.01f), new Vector3(0f, s * 0.35f, 1f), 0.012f * k + 0.003f, 0.085f * k + 0.01f); }
            }
        }

        /// <summary>Croxian's scythe: four blades one below the other, and a spike at the foot.</summary>
        static void Fourfold(Pen pen, Matter m)
        {
            Color slate = m.body, bright = Pen.Shade(m.body, 1.12f);
            pen.Paint(slate).Tube(new Vector3(0f, 0f, -0.80f), new Vector3(0f, 0f, 1.07f), 0.0175f, 0.0165f, 8).Tube(new Vector3(0f, 0f, -0.90f), new Vector3(0f, 0f, -0.80f), 0.0015f, 0.0175f, 8);
            pen.Paint(m.edge).Tube(new Vector3(0f, 0f, 1.065f), new Vector3(0f, 0f, 1.095f), 0.0225f, 0.0200f, 8);
            foreach (float z in new[] { -0.13f, -0.075f, 0.075f, 0.13f, 0.26f, 0.33f }) pen.Tube(new Vector3(0f, 0f, z - 0.010f), new Vector3(0f, 0f, z + 0.010f), 0.0212f, 0.0212f, 8);
            pen.Shine(m.glow);
            foreach (float s in Both) pen.Box(s * 0.0165f, 0f, -0.52f, 0.004f, 0.007f, 0.46f);
            for (int i = 0; i < 4; i++)
            {
                float up = 1.025f - i * 0.153f, t = 0.0105f;
                pen.Paint(m.edge).Box(0f, 0f, up, 0.048f, 0.054f, 0.054f);
                Vector2 By(float y, float z) => new Vector2(y, up + z);
                var steps = new (float, float, float, float, float)[Crescent.Length + 1];
                for (int k = 0; k < Crescent.Length; k++) steps[k] = (Crescent[k].by, up + Crescent[k].bz, Crescent[k].ey, up + Crescent[k].ez, t * (1f - 0.08f * k));
                steps[Crescent.Length] = (-0.641f, up - 0.218f, -0.641f + 0.001f, up - 0.2195f, 0.0008f);
                Curve(pen, slate, bright, By(-0.020f, 0.027f), By(-0.020f, -0.024f), t, steps);
                pen.Shine(m.glow);
                for (int k = 0; k + 1 < Crescent.Length; k++)
                    foreach (float s in Both)
                    {
                        // It lies on the ground part of the blade, which gets thinner towards the edge.
                        var (a, b) = (Crescent[k], Crescent[k + 1]);
                        float ta = t * (1f - 0.08f * k) + 0.0015f, tb = t * (1f - 0.08f * (k + 1)) + 0.0015f;
                        Vector3 p = new Vector3(s * ta, a.uy, up + a.uz), q = new Vector3(s * tb, b.uy, up + b.uz), r = new Vector3(s * tb * 0.55f, b.ly, up + b.lz), o = new Vector3(s * ta * 0.55f, a.ly, up + a.lz);
                        if (Vector3.Cross(r - p, o - q).x * s < 0f) pen.Quad(o, r, q, p); else pen.Quad(p, q, r, o);
                    }
            }
        }

        /// <summary>Where the light begins, along the hilt, and how long it is.</summary>
        public const float Mouth = 0.135f, Beam = 0.88f;

        static void Hilt(Pen pen, Matter m)
        {
            Color dark = Items.Hex(0x15161A);
            pen.Paint(dark).Tube(new Vector3(0f, 0f, -0.125f), new Vector3(0f, 0f, 0.095f), 0.0165f, 0.0180f, 10);
            pen.Paint(m.body);
            for (int i = 0; i < 5; i++) pen.Tube(new Vector3(0f, 0f, -0.092f + i * 0.038f), new Vector3(0f, 0f, -0.082f + i * 0.038f), 0.0205f, 0.0205f, 10);
            pen.Paint(m.edge).Tube(new Vector3(0f, 0f, -0.150f), new Vector3(0f, 0f, -0.120f), 0.015f, 0.023f, 10);
            // Two short arms reach towards the light and hold it.
            pen.Paint(dark).Box(0f, 0f, 0.106f, 0.044f, 0.100f, 0.034f);
            pen.Paint(m.body);
            foreach (float s in Both) Wedge(pen, new Vector3(0f, s * 0.046f, 0.106f), new Vector3(0f, s * 0.066f, 0.165f), 0.015f, 0.007f, 0.016f, 0.010f);
            pen.Paint(m.edge).Tube(new Vector3(0f, 0f, 0.118f), new Vector3(0f, 0f, 0.138f), 0.027f, 0.022f, 10);
            pen.Shine(m.glow).Box(0f, 0f, 0.106f, 0.047f, 0.060f, 0.009f);
        }

        /// <summary>The blade of light from where it leaves the hilt: nearly white inside, its own colour around that.</summary>
        public static void Light(Pen pen, Matter m)
        {
            pen.At(Vector3.zero).Shine(m.glow);
            Shaft(pen, 0.0105f, 0.024f, 0f, Beam);
            bool dark = m.id == "darkness";
            pen.Shine(dark ? new Color(0.05f, 0f, 0.01f) : Color.Lerp(m.glow, Color.white, 0.45f));
            Shaft(pen, 0.0125f, dark ? 0.0165f : 0.0105f, 0.01f, Beam - 0.05f);
        }

        /// <summary>Six sides that run to a point.</summary>
        static void Shaft(Pen pen, float thick, float wide, float from, float to)
        {
            float neck = to - 0.11f;
            Vector3 Rim(int i, float z, float k) { float a = i * Mathf.PI / 3f; return new Vector3(Mathf.Sin(a) * thick * k, Mathf.Cos(a) * wide * k, z); }
            for (int i = 0; i < 6; i++)
            {
                pen.Quad(Rim(i, from, 1f), Rim(i, neck, 1f), Rim(i + 1, neck, 1f), Rim(i + 1, from, 1f));
                pen.Triangle(Rim(i, neck, 1f), new Vector3(0f, 0f, to), Rim(i + 1, neck, 1f));
            }
        }

        static readonly float[] Both = { -1f, 1f };

        static void Haft(Pen pen, Color wood, Color leather, float from, float to)
        {
            pen.Paint(wood).Tube(new Vector3(0f, 0f, from), new Vector3(0f, 0f, to), 0.0190f, 0.0165f, 8);
            pen.Paint(leather).Tube(new Vector3(0f, 0f, -0.10f), new Vector3(0f, 0f, 0.09f), 0.0215f, 0.0205f, 8).Tube(new Vector3(0f, 0f, from - 0.01f), new Vector3(0f, 0f, from + 0.03f), 0.0235f, 0.0225f, 8);
        }

        /// <summary>A bar that changes its thickness on the way. The first two numbers are half its width across, the others half of it along the shaft.</summary>
        static void Wedge(Pen pen, Vector3 from, Vector3 to, float x0, float x1, float z0, float z1) =>
            pen.Block(from + new Vector3(-x0, 0f, -z0), from + new Vector3(-x0, 0f, z0), from + new Vector3(x0, 0f, z0), from + new Vector3(x0, 0f, -z0),
                to + new Vector3(-x1, 0f, -z1), to + new Vector3(-x1, 0f, z1), to + new Vector3(x1, 0f, z1), to + new Vector3(x1, 0f, -z1));

        /// <summary>
        /// A blade with one edge that bends. Every step says where its back and its edge are, across and along the shaft, and half how thick
        /// the back is.
        /// </summary>
        static void Curve(Pen pen, Color body, Color light, Vector2 back, Vector2 edge, float thick, params (float by, float bz, float ey, float ez, float thick)[] steps)
        {
            void Face(Color colour, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 out_)
            {
                pen.Paint(colour);
                if (Vector3.Dot(Vector3.Cross(c - a, d - b), out_) < 0f) pen.Quad(d, c, b, a); else pen.Quad(a, b, c, d);
            }
            foreach (var s in steps)
            {
                Vector2 back1 = new Vector2(s.by, s.bz), edge1 = new Vector2(s.ey, s.ez), away = back + back1 - edge - edge1;
                Vector2 ground0 = Vector2.Lerp(edge, back, 0.42f), ground1 = Vector2.Lerp(edge1, back1, 0.42f);
                Vector3 At(Vector2 p, float x) => new Vector3(x, p.x, p.y);
                foreach (float side in Both)
                {
                    var out_ = new Vector3(side, 0f, 0f);
                    // Ground bright towards the edge.
                    Face(body, At(back, side * thick), At(back1, side * s.thick), At(ground1, side * s.thick), At(ground0, side * thick), out_);
                    Face(light, At(ground0, side * thick), At(ground1, side * s.thick), At(edge1, 0f), At(edge, 0f), out_);
                }
                Face(body, At(back, -thick), At(back1, -s.thick), At(back1, s.thick), At(back, thick), At(away, 0f));
                (back, edge, thick) = (back1, edge1, s.thick);
            }
        }

        /// <summary>Four faces that meet in a ridge on both sides. Each step is how far out it is, half its width and half its thickness.</summary>
        static void Blade(Pen pen, Color body, Color light, params (float z, float wide, float thick)[] steps)
        {
            Vector3 Rim((float z, float wide, float thick) s, int i) => new Vector3(i == 0 ? s.thick : i == 2 ? -s.thick : 0f, i == 1 ? s.wide : i == 3 ? -s.wide : 0f, s.z);
            for (int k = 0; k + 1 < steps.Length; k++)
                for (int i = 0; i < 4; i++)
                {
                    int j = (i + 1) % 4;
                    Vector3 a = Rim(steps[k], i), b = Rim(steps[k + 1], i), c = Rim(steps[k + 1], j), d = Rim(steps[k], j);
                    // The two faces towards the edge are ground brighter.
                    pen.Paint(i >= 2 ? light : body);
                    var out_ = (a + b + c + d) * 0.25f;
                    out_.z = 0f;
                    if (Vector3.Dot(Vector3.Cross(c - a, d - b), out_) < 0f) pen.Quad(d, c, b, a); else pen.Quad(a, b, c, d);
                }
        }
    }
}
