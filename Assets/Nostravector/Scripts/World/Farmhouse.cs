using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The farmhouse east of the harbour town, past the dry riverbed, where Nico Brown lives. x points east and z north, and the front
    /// door is on the west side, towards the town. It is as the lions left it: the door smashed, the fence broken, the front room in
    /// pieces, and only the back room whole. What moves in it, and who is in it, is put there by Ferry/Farm.cs.
    /// </summary>
    public static class Farmhouse
    {
        /// <summary>The house from west to east and from south to north, its floor, and the wall between its two rooms with the door in it.</summary>
        public const float West = 2f, East = 14f, Side = 3.8f, Floor = 0.12f, Between = 6.4f, DoorFrom = 1.0f, DoorTo = 2.1f;
        /// <summary>Daniel Brown has come home and put it in order: a door on its hinges, the table on its legs, and a lamp in the room.</summary>
        public static bool Mended;
        public static readonly Vector3 Hung = new Vector3(4.65f, 2.45f, 0.75f);
        const float Wall = 0.24f, High = 3f, Lintel = 2.15f, Gap = 0.7f;

        /// <summary>The middle of the riverbed, from the hills in the north-east round to the sea south of the town.</summary>
        public static readonly Vector2[] Bed = { new Vector2(20f, 290f), new Vector2(-50f, 220f), new Vector2(-110f, 150f), new Vector2(-140f, 70f), new Vector2(-155f, -10f), new Vector2(-185f, -90f), new Vector2(-250f, -155f), new Vector2(-330f, -200f), new Vector2(-420f, -230f), new Vector2(-500f, -250f) };
        /// <summary>Where the way from the town crosses it.</summary>
        static readonly Vector2 Crossing = new Vector2(-150f, 16.7f);

        static readonly Color Lime = Mason.Hex(0xCBAA7C), Timber = Mason.Hex(0x5E4630), Dark = Mason.Hex(0x3A2B1E), Plank = Mason.Hex(0x7A5C3E), Tin = Mason.Hex(0x8C6A44), Iron = Mason.Hex(0x6F7A80), Pale = Mason.Hex(0xB79A6E), Claw = Mason.Hex(0x2C1D12);

        public static void Build(Mason m)
        {
            m.Go(0f, 0f);
            m.Keep(34f, 26f, 2f, 0f);
            Yard(m);
            House(m);
            FrontRoom(m);
            BackRoom(m);
            River(m);
        }

        // ------------------------------------------------------------ outside

        static void Yard(Mason m)
        {
            m.Paint(Mason.Hex(0xA98A5C)).Disc(-5f, 0f, 9f, 0.03f, 26);
            m.Paint(Mason.Hex(0x9A7650)).Sheet(-14f, 0f, 14f, 2.6f, 0.05f);

            // The fence, with a gate to the west. In the north-west something heavy came over it.
            Fence(m, -14f, 3f, -14f, 5f); Fence(m, -14f, -3f, -14f, -12f); Fence(m, -14f, -12f, 18f, -12f); Fence(m, 18f, -12f, 18f, 12f); Fence(m, 18f, 12f, -3f, 12f);
            var keep = m.pen.Frame;
            foreach (var (x, z, turn, lean) in new[] { (-14f, 7.2f, 20f, 38f), (-13.4f, 9.6f, 70f, 74f), (-10.6f, 12f, 160f, 30f), (-7.4f, 11.6f, 110f, 62f) })
            {
                float a = turn * Mathf.Deg2Rad, b = lean * Mathf.Deg2Rad;
                m.Paint(Timber).Bar(new Vector3(x, 0f, z), new Vector3(x + Mathf.Sin(a) * Mathf.Sin(b) * 1.2f, Mathf.Cos(b) * 1.2f, z + Mathf.Cos(a) * Mathf.Sin(b) * 1.2f), 0.07f, 6);
            }
            m.Paint(Pen.Shade(Timber, 1.25f));
            m.Bar(new Vector3(-13.9f, 0.05f, 5.4f), new Vector3(-12.2f, 0.30f, 8.8f), 0.045f).Bar(new Vector3(-13.2f, 0.06f, 9.9f), new Vector3(-10.1f, 0.07f, 10.7f), 0.045f).Bar(new Vector3(-9.8f, 0.06f, 12.4f), new Vector3(-6.2f, 0.45f, 11.2f), 0.045f).Bar(new Vector3(-5.6f, 0.05f, 10.2f), new Vector3(-3.1f, 0.80f, 12f), 0.045f);
            m.pen.Frame = keep;

            // A tank for the rain, a trough, firewood, and a wind pump behind the house.
            m.Paint(Iron).Column(10.6f, 0f, 5.6f, 1.05f, 2.1f, 1.05f, 18);
            m.Paint(Pen.Shade(Iron, 0.8f)); foreach (float y in new[] { 0.5f, 1.1f, 1.7f }) m.pen.Ring(new Vector3(10.6f, y, 5.6f), 1.0f, 1.09f, 0.05f, 18);
            m.Paint(Pen.Shade(Iron, 0.9f)).Box(-3f, 0f, 9.6f, 2.4f, 0.5f, 0.8f); m.Paint(Mason.Hex(0x3E6474)).Trim(-3f, 0.44f, 9.6f, 2.2f, 0.07f, 0.62f);
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 6 - row; i++) m.Paint(Pen.Shade(Timber, m.Luck(0.85f, 1.3f))).Bar(new Vector3(4.2f + i * 0.27f + row * 0.13f, 0.13f + row * 0.23f, -5.1f), new Vector3(4.2f + i * 0.27f + row * 0.13f, 0.13f + row * 0.23f, -4.1f), 0.125f, 7);
            m.Block(4.9f, 0f, -4.6f, 1.7f, 0.65f, 1f);
            Pump(m, 15.4f, 8.6f);
            // A few rows of maize that did not mind any of it.
            for (float x = 4.5f; x < 13f; x += 1.1f)
                for (float z = -10.4f; z < -7f; z += 0.85f)
                {
                    float px = x + m.Luck(-0.12f, 0.12f), pz = z + m.Luck(-0.12f, 0.12f), h = m.Luck(1.0f, 1.5f);
                    m.Paint(Mason.Hex(0x7F8F3E)).Bar(new Vector3(px, 0f, pz), new Vector3(px, h, pz), 0.022f, 4);
                    for (int i = 0; i < 3; i++) { float a = m.Luck(0f, 6.28f), y = h * (0.35f + 0.22f * i); m.Bar(new Vector3(px, y, pz), new Vector3(px + Mathf.Cos(a) * 0.34f, y + 0.14f, pz + Mathf.Sin(a) * 0.34f), 0.014f, 3); }
                }
            Harbours.Acacia(m, -10.5f, -8.6f, 1.25f);
            Harbours.Acacia(m, 21.5f, 3f, 1.1f);
            Harbours.Acacia(m, -21f, 15f, 1.35f);
        }

        static void Fence(Mason m, float x0, float z0, float x1, float z1)
        {
            float dx = x1 - x0, dz = z1 - z0, length = Mathf.Sqrt(dx * dx + dz * dz);
            int spans = Mathf.Max(1, Mathf.RoundToInt(length / 2.6f));
            for (int i = 0; i <= spans; i++) { float t = i / (float)spans; m.Paint(Pen.Shade(Timber, m.Luck(0.85f, 1.15f))).Column(x0 + dx * t, 0f, z0 + dz * t, 0.075f, m.Luck(1.15f, 1.28f), 0.065f, 6, false); }
            foreach (float y in new[] { 0.45f, 0.95f }) m.Paint(Pen.Shade(Timber, 1.25f)).Bar(new Vector3(x0, y, z0), new Vector3(x1, y, z1), 0.045f);
            m.Block((x0 + x1) * 0.5f, 0f, (z0 + z1) * 0.5f, Mathf.Abs(dx) + 0.12f, 1.05f, Mathf.Abs(dz) + 0.12f);
        }

        static void Pump(Mason m, float x, float z)
        {
            m.Paint(Pen.Shade(Iron, 0.7f));
            const float Tall = 7.4f;
            foreach (float a in new[] { -1f, 1f })
                foreach (float b in new[] { -1f, 1f }) { m.Bar(new Vector3(x + a * 0.95f, 0f, z + b * 0.95f), new Vector3(x + a * 0.12f, Tall, z + b * 0.12f), 0.045f, 5); m.Block(x + a * 0.9f, 0f, z + b * 0.9f, 0.16f, 2.2f, 0.16f); }
            for (int i = 1; i < 5; i++)
            {
                float y = Tall * i / 5f, r = Mathf.Lerp(0.95f, 0.12f, i / 5f);
                foreach (float s in new[] { -1f, 1f }) { m.Bar(new Vector3(x - r, y, z + s * r), new Vector3(x + r, y, z + s * r), 0.025f, 4); m.Bar(new Vector3(x + s * r, y, z - r), new Vector3(x + s * r, y, z + r), 0.025f, 4); }
            }
            m.Bar(new Vector3(x, 0f, z), new Vector3(x, Tall, z), 0.03f, 5);
            m.Trim(x + 1.15f, Tall - 0.1f, z, 0.9f, 0.55f, 0.03f); m.Bar(new Vector3(x - 0.4f, Tall + 0.15f, z), new Vector3(x + 1.2f, Tall + 0.15f, z), 0.04f);
            // The wheel looks west and turns about its own z.
            var wheel = new Pen();
            for (int i = 0; i < 14; i++)
            {
                float a = i * Mathf.PI * 2f / 14f, c = Mathf.Cos(a), s = Mathf.Sin(a);
                Vector3 way = new Vector3(c, s, 0f), side = new Vector3(-s, c, 0f), tip = new Vector3(0f, 0f, 0.10f);
                wheel.Paint(Pen.Shade(Iron, i % 2 == 0 ? 1.1f : 0.95f));
                Vector3 p = way * 0.45f - side * 0.06f - tip, q = way * 1.25f - side * 0.17f - tip, r = way * 1.25f + side * 0.17f + tip, t = way * 0.45f + side * 0.06f + tip;
                wheel.Quad(p, q, r, t); wheel.Quad(t, r, q, p);
            }
            wheel.Paint(Pen.Shade(Iron, 0.7f)).Tube(new Vector3(0f, 0f, -0.12f), new Vector3(0f, 0f, 0.12f), 0.10f, 0.10f, 10);
            var at = m.Spot(x - 0.5f, z);
            m.wheels.Add((new Vector3(at.x, m.Ground(at.x, at.y) + Tall + 0.15f, at.y), 90f, 34f, wheel));
        }

        // ------------------------------------------------------------ the house

        static void House(Mason m)
        {
            const float Middle = (West + East) * 0.5f, Long = East - West, Deep = Side * 2f;
            m.Paint(Pen.Shade(Plank, 0.6f)).Box(Middle, -0.4f, 0f, Long, 0.4f + Floor, Deep);
            for (float z = -Side + 0.2f; z < Side; z += 0.4f) m.Paint(Pen.Shade(Plank, m.Luck(0.85f, 1.12f))).Trim(Middle, Floor - 0.025f, z, Long - 0.1f, 0.03f, 0.385f);

            m.Paint(Lime);
            void Across(float x, float z0, float z1, float y = 0f, float top = High) => m.Box(x, y, (z0 + z1) * 0.5f, Wall, top - y, z1 - z0);
            Across(West, -Side, -Gap); Across(West, Gap, Side); Across(West, -Gap, Gap, Lintel);
            Across(East, -Side, Side);
            foreach (float s in new[] { -1f, 1f }) m.Box(Middle, 0f, s * Side, Long + Wall, High, Wall);
            m.Paint(Pen.Shade(Lime, 0.94f));
            Across(Between, -Side, DoorFrom); Across(Between, DoorTo, Side); Across(Between, DoorFrom, DoorTo, 2.1f);

            // Ceiling, beams and a tin roof that reaches out over the door.
            m.Paint(Pen.Shade(Plank, 0.8f)).Box(Middle, High, 0f, Long + 0.3f, 0.14f, Deep + 0.3f);
            m.Paint(Dark); for (float x = West + 1.2f; x < East; x += 1.9f) m.Trim(x, High - 0.18f, 0f, 0.16f, 0.18f, Deep - 0.2f);
            m.Paint(Tin).Roof(Middle - 0.4f, High + 0.14f, 0f, Long + 2.6f, Deep + 1.4f, 1.35f, 1f);
            m.Paint(Pen.Shade(Tin, 0.82f)).Trim(Middle - 0.4f, High + 0.10f, 0f, Long + 2.6f, 0.07f, Deep + 1.4f);
            foreach (float z in new[] { -2.6f, 2.6f }) m.Paint(Timber).Column(West - 1.2f, 0f, z, 0.08f, High + 0.1f, 0.07f, 7);
            m.Paint(Pen.Shade(Plank, 0.9f)).Box(West - 0.75f, -0.2f, 0f, 1.4f, 0.27f, 5.6f);

            // The frame of the front door, and what is left of the door itself, hanging inwards from its lower hinge.
            m.Paint(Timber);
            foreach (float s in new[] { -1f, 1f }) { m.Trim(West, Floor, s * (Gap + 0.02f), Wall + 0.08f, Lintel - Floor, 0.12f); m.Trim(Between, Floor, s < 0f ? DoorFrom : DoorTo, Wall + 0.06f, 2.1f - Floor, 0.08f); }
            m.Trim(West, Lintel - 0.06f, 0f, Wall + 0.08f, 0.12f, Gap * 2f + 0.2f); m.Trim(Between, 2.06f, (DoorFrom + DoorTo) * 0.5f, Wall + 0.06f, 0.09f, DoorTo - DoorFrom + 0.1f);
            var keep = m.pen.Frame;
            if (Mended)
            {
                m.pen.Within(new Vector3(West + 0.14f, Floor + 0.03f, Gap - 0.03f), Quaternion.Euler(0f, 74f, 0f) * Vector3.right, Vector3.up, Quaternion.Euler(0f, 74f, 0f) * Vector3.forward);
                for (int i = 0; i < 5; i++) m.pen.Paint(Pen.Shade(Timber, 1.0f + 0.07f * (i * 3 % 4))).Box(0f, 1.0f, -0.13f - i * 0.25f, 0.05f, 1.98f, 0.245f);
                m.pen.Paint(Dark).Box(0.03f, 0.40f, -0.63f, 0.04f, 0.11f, 1.2f).Box(0.03f, 1.60f, -0.63f, 0.04f, 0.11f, 1.2f);
                m.pen.Frame = keep;
            }
            Quaternion hung = Quaternion.Euler(0f, 62f, 0f) * Quaternion.Euler(0f, 0f, 13f);
            m.pen.Within(new Vector3(West + 0.14f, Floor + 0.03f, Gap - 0.06f), hung * Vector3.right, hung * Vector3.up, hung * Vector3.forward);
            for (int i = 0; i < 5 && !Mended; i++) if (i != 2) m.pen.Paint(Pen.Shade(Timber, 0.9f + 0.08f * i)).Box(0f, i == 3 ? 0.62f : i == 1 ? 0.80f : 0.98f, -0.13f - i * 0.25f, 0.05f, i == 3 ? 1.2f : i == 1 ? 1.55f : 1.92f, 0.235f);
            if (!Mended) m.pen.Paint(Dark).Box(0.03f, 0.45f, -0.6f, 0.04f, 0.10f, 1.15f).Box(0.03f, 1.05f, -0.35f, 0.04f, 0.10f, 0.6f);
            m.pen.Frame = keep;
            for (int i = 0; i < 16 && !Mended; i++)
            {
                float a = m.Luck(0f, 6.28f), x = West + m.Luck(-2.2f, 1.6f), z = m.Luck(-1.3f, 1.3f), up = x > West - 1.4f && x < West ? 0.09f : x >= West ? Floor + 0.02f : 0.06f, l = m.Luck(0.10f, 0.42f);
                m.Paint(Pen.Shade(Timber, m.Luck(0.8f, 1.5f))).Bar(new Vector3(x, up, z), new Vector3(x + Mathf.Cos(a) * l, up + m.Luck(0f, 0.05f), z + Mathf.Sin(a) * l), m.Luck(0.012f, 0.03f), 4);
            }
            // What the claws did to the wall, four at a time.
            m.Paint(Claw);
            foreach (var (z, y, way) in new[] { (-1.35f, 1.5f, 0.35f), (1.30f, 1.25f, -0.25f), (1.75f, 1.8f, 0.2f) })
                for (int i = 0; i < 4; i++) m.Bar(new Vector3(West - Wall * 0.5f, y + i * 0.02f, z + i * 0.10f), new Vector3(West - Wall * 0.5f, y - 0.62f + i * 0.05f, z + i * 0.10f + way), 0.016f, 4);

            // Windows with their shutters, seen from outside and from inside.
            foreach (var (x, s) in new[] { (4.2f, -1f), (4.2f, 1f), (9f, 1f), (11.8f, -1f) })
            {
                m.Paint(Timber).Trim(x, 1.0f, s * Side, 1.15f, 1.15f, Wall + 0.10f);
                m.Shine(Mason.WarmWindow).Trim(x, 1.08f, s * Side, 0.98f, 0.98f, Wall + 0.12f);
                m.Paint(Timber).Trim(x, 1.08f, s * Side, 0.06f, 0.98f, Wall + 0.15f).Trim(x, 1.54f, s * Side, 0.98f, 0.06f, Wall + 0.15f);
                foreach (float k in new[] { -1f, 1f }) m.Paint(Mason.Hex(0x2F6F7F)).Trim(x + k * 0.88f, 1.0f, s * (Side + Wall * 0.5f + 0.03f), 0.52f, 1.15f, 0.05f);
            }

            // A lantern by the door.
            m.Paint(Dark).Bar(new Vector3(West - 0.12f, 2.3f, -1.05f), new Vector3(West - 0.42f, 2.36f, -1.05f), 0.02f);
            m.Shine(Mason.Hex(0xFFC98A)).Trim(West - 0.42f, 2.06f, -1.05f, 0.15f, 0.20f, 0.15f, 0.8f);
            m.Paint(Dark).Trim(West - 0.42f, 2.26f, -1.05f, 0.20f, 0.05f, 0.20f);
            m.lamps.Add((new Vector3(West - 0.5f, m.Ground(West, 0f) + 2.0f, -1.05f), new Color(1f, 0.72f, 0.42f)));
        }

        static void FrontRoom(Mason m)
        {
            // Two years on Daniel Brown has mended the table, and there are three chairs that match
            var keep = m.pen.Frame;
            if (Mended)
            {
                m.Paint(Plank).Trim(4.0f, Floor + 0.70f, -2.55f, 1.0f, 0.06f, 1.7f); m.Block(4.0f, Floor, -2.55f, 1.0f, 0.78f, 1.7f);
                m.Paint(Timber); foreach (float x in new[] { -0.42f, 0.42f }) foreach (float z in new[] { -0.75f, 0.75f }) m.Trim(4.0f + x, Floor, -2.55f + z, 0.08f, 0.70f, 0.08f);
                // One leg is newer than the others, and there is a plank across the top where it broke
                m.Paint(Pen.Shade(Plank, 1.35f)).Trim(4.42f, Floor, -1.80f, 0.10f, 0.70f, 0.10f).Trim(4.0f, Floor + 0.76f, -2.35f, 1.02f, 0.015f, 0.18f);
                foreach (var (x, z, turn) in new[] { (3.05f, -2.75f, -90f), (4.95f, -2.35f, 90f), (4.1f, -3.42f, 180f) })
                {
                    m.pen.Within(new Vector3(x, Floor, z), Quaternion.Euler(0f, turn, 0f) * Vector3.right, Vector3.up, Quaternion.Euler(0f, turn, 0f) * Vector3.forward);
                    m.pen.Paint(Timber).Box(0f, 0.46f, 0f, 0.42f, 0.05f, 0.42f).Box(0f, 0.74f, 0.19f, 0.42f, 0.44f, 0.05f);
                    foreach (float i in new[] { -0.17f, 0.17f }) foreach (float j in new[] { -0.17f, 0.17f }) m.pen.Box(i, 0.23f, j, 0.05f, 0.46f, 0.05f);
                    m.pen.Frame = keep;
                    m.Block(x, Floor, z, 0.42f, 0.9f, 0.42f);
                }
                // A bottle, a tin of formula and a wooden horse
                m.Paint(Mason.Hex(0xD8D8D8)).Column(4.2f, Floor + 0.76f, -2.9f, 0.075f, 0.15f, 0.075f, 12); m.Paint(Mason.Hex(0x8FB6D8)).Column(4.2f, Floor + 0.79f, -2.9f, 0.078f, 0.08f, 0.078f, 12);
                m.Paint(Mason.Hex(0xE8E2D4)).Column(4.0f, Floor + 0.76f, -3.0f, 0.035f, 0.13f, 0.03f, 10);
                m.Paint(Mason.Hex(0xB5763A)).Trim(3.72f, Floor + 0.83f, -2.0f, 0.18f, 0.06f, 0.05f).Trim(3.81f, Floor + 0.86f, -2.0f, 0.04f, 0.10f, 0.04f);
                foreach (float x in new[] { 3.65f, 3.79f }) m.Trim(x, Floor + 0.76f, -2.0f, 0.03f, 0.08f, 0.04f);
                // The lamp over the room
                m.Paint(Dark).Bar(new Vector3(Hung.x, High, Hung.z), new Vector3(Hung.x, Hung.y + 0.1f, Hung.z), 0.012f); m.Trim(Hung.x, Hung.y, Hung.z, 0.34f, 0.10f, 0.34f, 0.3f);
                m.Shine(Mason.Hex(0xFFC98A)).Trim(Hung.x, Hung.y - 0.09f, Hung.z, 0.13f, 0.11f, 0.13f, 0.7f);
            }
            else
            {
                // The table on its side, a chair without a leg, the crockery, and a stove nobody touched.
                Quaternion over = Quaternion.Euler(0f, 24f, 0f) * Quaternion.Euler(0f, 0f, 84f);
                m.pen.Within(new Vector3(4.5f, Floor + 0.52f, -1.9f), over * Vector3.right, over * Vector3.up, over * Vector3.forward);
                m.pen.Paint(Plank).Box(0f, 0f, 0f, 1.0f, 0.06f, 1.7f);
                m.pen.Paint(Timber); foreach (float x in new[] { -0.42f, 0.42f }) foreach (float z in new[] { -0.75f, 0.75f }) m.pen.Box(x, -0.38f, z, 0.08f, 0.72f, 0.08f);
                m.pen.Frame = keep;
                m.Block(4.5f, Floor, -1.9f, 0.9f, 1.0f, 1.8f);
                Quaternion fell = Quaternion.Euler(0f, -40f, 0f) * Quaternion.Euler(82f, 0f, 0f);
                m.pen.Within(new Vector3(3.3f, Floor + 0.24f, 2.2f), fell * Vector3.right, fell * Vector3.up, fell * Vector3.forward);
                m.pen.Paint(Timber).Box(0f, 0f, 0f, 0.44f, 0.05f, 0.44f).Box(0f, 0.34f, -0.2f, 0.44f, 0.5f, 0.05f);
                foreach (var (x, z) in new[] { (-0.18f, -0.18f), (0.18f, -0.18f), (0.18f, 0.18f) }) m.pen.Box(x, -0.23f, z, 0.05f, 0.42f, 0.05f);
                m.pen.Frame = keep;
                for (int i = 0; i < 18; i++) { float x = m.Luck(3f, 6f), z = m.Luck(-3.2f, 0.4f); m.Paint(m.Pick(Mason.Hex(0xE8E2D4), Mason.Hex(0x5E86A0), Mason.Hex(0xC9B79A))).Trim(x, Floor, z, m.Luck(0.04f, 0.13f), 0.02f, m.Luck(0.04f, 0.12f)); }
            }
            m.Paint(Mason.Hex(0x26282B)).Box(5.8f, Floor, -3.1f, 0.8f, 0.85f, 0.7f); m.Column(5.95f, Floor + 0.85f, -3.2f, 0.07f, High - Floor - 0.85f, 0.07f, 8, false);
            m.Paint(Pen.Shade(Plank, 0.9f)); foreach (float y in new[] { 1.2f, 1.65f }) m.Trim(4.6f, y, 3.52f, 1.7f, 0.04f, 0.3f);
            foreach (var (x, y, c) in new[] { (4.0f, 1.24f, 0xB5563A), (4.4f, 1.24f, 0xE8E2D4), (5.0f, 1.24f, 0x5E86A0), (4.2f, 1.69f, 0xC9B79A), (5.1f, 1.69f, 0xB5563A) }) m.Paint(Mason.Hex(c)).Column(x, y, 3.52f, 0.07f, 0.16f, 0.08f, 8, false);
        }

        static void BackRoom(Mason m)
        {
            // The bed under the east wall. She sits on the side of it that looks north.
            m.Paint(Timber).Box(12.75f, Floor, -2.75f, 2.1f, 0.30f, 1.6f); m.Trim(13.74f, Floor, -2.75f, 0.09f, 1.05f, 1.6f); m.Trim(11.72f, Floor, -2.75f, 0.08f, 0.62f, 1.6f);
            m.Paint(Mason.Hex(0xE6DECB)).Trim(12.75f, Floor + 0.30f, -2.75f, 2.0f, 0.17f, 1.52f, 0.97f);
            m.Paint(Mason.Hex(0x9A4B3A)).Trim(12.35f, Floor + 0.44f, -2.95f, 1.15f, 0.06f, 1.16f); m.Paint(Mason.Hex(0xD9B45A)).Trim(12.05f, Floor + 0.485f, -2.95f, 0.16f, 0.025f, 1.16f);
            m.Paint(Mason.Hex(0xF2EDE0)).Trim(13.42f, Floor + 0.46f, -2.75f, 0.44f, 0.13f, 0.95f, 0.85f);

            // The table with the lamp, a chest, a shelf, a rug.
            m.Paint(Plank).Box(13.45f, Floor, -1.45f, 0.62f, 0.62f, 0.62f);
            m.Paint(Mason.Hex(0x8A6A2E)).Column(13.45f, Floor + 0.62f, -1.45f, 0.10f, 0.07f, 0.07f, 10, false);
            m.Shine(Mason.Hex(0xFFD08A)).Trim(13.45f, Floor + 0.69f, -1.45f, 0.10f, 0.17f, 0.10f, 0.6f);
            m.Paint(Mason.Hex(0xE8E2D4)).Column(13.25f, Floor + 0.62f, -1.26f, 0.045f, 0.09f, 0.05f, 8, false);
            m.Paint(Pen.Shade(Timber, 1.1f)).Box(13.4f, Floor, 2.6f, 0.75f, 0.62f, 1.3f); m.Paint(Dark).Trim(13.4f, Floor + 0.60f, 2.6f, 0.79f, 0.05f, 1.34f);
            m.Paint(Pen.Shade(Plank, 0.95f)).Trim(9.6f, 1.55f, -3.52f, 1.6f, 0.04f, 0.28f);
            for (int i = 0; i < 7; i++) m.Paint(m.Pick(Mason.Hex(0x7A3B2A), Mason.Hex(0x2F4F6F), Mason.Hex(0x6B6A3A), Mason.Hex(0x8A6A45))).Trim(9.0f + i * 0.12f, 1.59f, -3.52f, 0.09f, m.Luck(0.20f, 0.29f), 0.2f);
            m.Paint(Mason.Hex(0x7E3A2C)).Trim(10.9f, Floor, 0.2f, 3.0f, 0.015f, 2.0f); m.Paint(Mason.Hex(0xC9A24E)).Trim(10.9f, Floor + 0.004f, 0.2f, 2.6f, 0.015f, 1.6f); m.Paint(Mason.Hex(0x7E3A2C)).Trim(10.9f, Floor + 0.008f, 0.2f, 2.3f, 0.015f, 1.3f);
            // Three stars in a row, painted on the wall above the cradle.
            for (int i = 0; i < 3; i++) m.Paint(Mason.Hex(0xE9D9A0)).Trim(East - Wall * 0.5f - 0.012f, 1.75f + i * 0.13f, 0.0f + i * 0.34f, 0.02f, 0.09f, 0.09f);
        }

        // ------------------------------------------------------------ the riverbed

        static void River(Mason m)
        {
            for (int k = 0; k + 1 < Bed.Length; k++)
                for (float t = 0f; t < 1f; t += 0.085f)
                {
                    var p = Vector2.Lerp(Bed[k], Bed[k + 1], t) + new Vector2(m.Luck(-6.5f, 6.5f), m.Luck(-6.5f, 6.5f));
                    if (Mathf.Abs(p.x) > 236f || Mathf.Abs(p.y) > 236f || (p - Crossing).magnitude < 4f) continue;
                    float size = m.Luck() < 0.22f ? m.Luck(0.9f, 1.8f) : m.Luck(0.2f, 0.65f);
                    m.Go(p.x, p.y, m.Luck(0f, 360f)).Paint(Pen.Shade(Pale, m.Luck(0.75f, 1.1f)));
                    m.pen.Seed(k * 97 + (int)(t * 1000f)).Boulder(new Vector3(0f, size * 0.18f, 0f), new Vector3(size * 1.25f, size * 0.75f, size), 0.16f);
                    if (size > 0.8f) m.Drum(0f, -0.4f, 0f, size * 0.5f, size * 0.45f + 0.4f);
                }

            // Two trunks and some planks, for the years when there was water in it.
            Vector2 along = (Bed[4] - Bed[3]).normalized, over = new Vector2(along.y, -along.x), a = Crossing - over * 12.5f, b = Crossing + over * 12.5f;
            Vector3 from = new Vector3(a.x, m.Ground(a.x, a.y) + 0.22f, a.y), to = new Vector3(b.x, m.Ground(b.x, b.y) + 0.22f, b.y);
            m.Paint(Pen.Shade(Plank, 0.7f)).Way(from, to, 2.0f, 0.10f);
            m.Go(0f, 0f, 0f, -m.Ground(0f, 0f));
            var side = new Vector3(along.x, 0f, along.y);
            m.Paint(Timber); foreach (float s in new[] { -0.75f, 0.75f }) m.Bar(from + side * s - new Vector3(0f, 0.24f, 0f), to + side * s - new Vector3(0f, 0.24f, 0f), 0.17f, 8);
            int n = Mathf.RoundToInt((to - from).magnitude / 0.42f);
            for (int i = 0; i < n; i++)
            {
                Vector3 p = Vector3.Lerp(from, to, (i + 0.5f) / n), w = (to - from).normalized * 0.18f, d = side * (1.05f + m.Luck(-0.08f, 0.08f)), up = new Vector3(0f, 0.045f, 0f);
                m.Paint(Pen.Shade(Plank, m.Luck(0.8f, 1.2f))).pen.Block(p - w - d, p + w - d, p + w + d, p - w + d, p - w - d + up, p + w - d + up, p + w + d + up, p - w + d + up);
            }
            foreach (float s in new[] { -1f, 1f }) foreach (var end in new[] { from, to }) m.Paint(Timber).Bar(end + side * s - new Vector3(0f, 0.6f, 0f), end + side * s + new Vector3(0f, 0.95f, 0f), 0.06f, 6);
        }
    }
}
