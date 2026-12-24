using UnityEngine;

namespace Nostravector
{
    /// <summary>One moment of a film: which line is on the screen, who says it, and how loudly.</summary>
    public struct FilmMoment
    {
        /// <summary>Seconds since the film began, and since the line did.</summary>
        public float time, into;
        /// <summary>How far through the line, 0 to 1.</summary>
        public float part;
        public int line, lines;
        /// <summary>The guest who speaks, <see cref="Host"/> for whoever the film is about, or <see cref="Nobody"/>.</summary>
        public int speaker;
        public bool loud;
        public const int Host = -1, Nobody = -2;

        public bool Last => line == lines - 1;
        /// <summary>Eases in at the start of a line.</summary>
        public float In(float seconds = 0.35f) => Mathf.SmoothStep(0f, 1f, into / seconds);

        public static FilmMoment Of(Film film, float time)
        {
            var m = new FilmMoment { time = time, lines = film.captions.Length, speaker = Nobody };
            float t = time;
            while (m.line < m.lines - 1 && t > Film.Stay(film.captions[m.line])) t -= Film.Stay(film.captions[m.line++]);
            if (m.lines == 0) return m;
            string words = film.captions[m.line];
            m.into = t;
            m.part = Mathf.Clamp01(t / Film.Stay(words));
            m.speaker = SpeakerOf(film, words);
            m.loud = m.speaker == Host && Shouts(words);
            return m;
        }

        /// <summary>A line in square brackets only describes. One that begins with the name of a guest is theirs.</summary>
        public static int SpeakerOf(Film film, string words)
        {
            if (words.StartsWith("[")) return Nobody;
            for (int i = 0; i < film.guests.Length; i++) if (words.StartsWith(film.guests[i].name + ":")) return i;
            return Host;
        }

        /// <summary>Whoever writes most of a line in capitals means it.</summary>
        static bool Shouts(string words)
        {
            int big = 0, all = 0;
            foreach (char c in words) if (char.IsLetter(c)) { all++; if (char.IsUpper(c)) big++; }
            return all > 0 && big > all * 0.4f;
        }
    }

    /// <summary>Where somebody stands in a film and what they do with themselves. Angles as in PrologueActor.</summary>
    public struct Part
    {
        public Vector3 at;
        public float yaw, headYaw, headPitch, hunch, sway, greet, cheer;
        public (Vector3 upper, Vector3 fore, float much) left, right;
        /// <summary>What is in the right hand, and which way it points as they see it.</summary>
        public string tool;
        public Vector3 points;
    }

    /// <summary>What the camera sees: where it is, what it looks at, and its angle.</summary>
    public struct Shot
    {
        public Vector3 eye, at;
        public float angle, shake;
        public Shot(float ex, float ey, float ez, float x, float y, float z, float angle) { eye = new Vector3(ex, ey, ez); at = new Vector3(x, y, z); this.angle = angle; shake = 0f; }
    }

    /// <summary>
    /// The direction of the films on NostraTube that are shot on a set, with people as they are in the world. Everything follows from
    /// the time, so a film can begin anywhere. x runs to the left of the picture and z towards the camera, in metres for somebody of
    /// 1.85 m; for taller stars the whole set is built larger.
    /// </summary>
    public static class FilmActing
    {
        public const int Rats = 7;
        static readonly string[] Scenes = { "kitchen", "inspection", "fishing", "square", "hall", "site" };

        /// <summary>True for films that are shot on a set. The others are drawn, in FilmScenes.</summary>
        public static bool Knows(string scene) => System.Array.IndexOf(Scenes, scene) >= 0;

        static float Wave(float t, float speed, float shift = 0f) => Mathf.Sin(t * speed + shift);
        static (Vector3, Vector3, float) Arm(float x, float y, float z, float fore, float turn = 0f, float much = 1f) => (new Vector3(x, y, z), new Vector3(fore, turn, 0f), much);

        // ------------------------------------------------------------ whoever it is about

        public static Part Host(string scene, in FilmMoment m)
        {
            float t = m.time, breath = Wave(t, 1.3f);
            bool speaks = m.speaker == FilmMoment.Host;
            var p = new Part { headPitch = 2f * breath, sway = 0.6f * Wave(t, 0.7f), points = new Vector3(0f, -0.5f, 0.86f) };
            if (speaks)
            {
                // Hands talk along, never both the same.
                p.left = Arm(-26f + 9f * Wave(t, 2.3f), 0f, -13f, -58f + 16f * Wave(t, 2.9f, 1f));
                p.right = Arm(-24f + 8f * Wave(t, 2.0f, 2f), 0f, 13f, -56f + 15f * Wave(t, 2.6f, 3f));
                p.headPitch += 3f * Wave(t, 3.1f);
                p.headYaw = 5f * Wave(t, 1.1f);
            }
            switch (scene)
            {
                case "kitchen":
                {
                    p.tool = "ladle";
                    p.points = new Vector3(-0.18f, -0.96f, 0.16f);
                    p.hunch = 5f;
                    float round = t * 2.6f;
                    p.right = Arm(-38f + 5f * Mathf.Sin(round), 0f, 4f + 7f * Mathf.Cos(round), -58f);
                    if (!speaks) { p.headPitch = 14f; p.headYaw = 10f; p.left = Arm(-22f, 0f, -8f, -52f); }
                    if (m.Last)
                    {
                        // The proof of it.
                        float up = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.3f, m.part)) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.62f, 0.8f, m.part));
                        p.right = (Vector3.Lerp(p.right.upper, new Vector3(-20f, 0f, -4f), up), Vector3.Lerp(p.right.fore, new Vector3(-88f, -14f, 0f), up), 1f);
                        p.points = Vector3.Lerp(p.points, new Vector3(-0.42f, 0.88f, -0.22f), up);
                        p.headPitch = Mathf.Lerp(p.headPitch, 6f, up);
                    }
                    break;
                }
                case "inspection":
                    p.at = new Vector3(-0.28f, 0f, 0.25f);
                    p.yaw = speaks && !m.loud ? 14f : 34f;
                    if (!speaks) { p.headYaw = 26f * Wave(t, 0.9f); p.headPitch = 8f; }
                    else if (!m.loud && m.line % 2 == 1)
                    {
                        // There. That one.
                        p.right = Arm(-52f + 3f * Wave(t, 8f), 0f, -6f, -14f, 0f, m.In());
                        p.yaw = 48f; p.headPitch = 12f;
                    }
                    break;
                case "fishing":
                {
                    int lands = Mathf.Max(1, m.lines - 2);
                    p.at = new Vector3(-0.55f, 0f, -0.15f);
                    p.yaw = speaks && m.line != lands ? 34f : 62f;
                    p.tool = "rod";
                    float bite = m.line == lands ? m.In(0.5f) : 0f, bob = 2.5f * Wave(t, 1.7f);
                    p.right = Arm(-34f + bob - 12f * bite, 0f, 4f, -44f - 14f * bite);
                    p.left = m.line == lands ? Arm(-44f, 0f, 16f, -62f, 22f) : speaks ? p.left : Arm(-10f, 0f, -6f, -20f);
                    p.points = Vector3.Lerp(new Vector3(0.05f, 0.34f, 0.94f), new Vector3(0.05f, 0.62f, 0.78f), bite);
                    p.hunch = -7f * bite;
                    if (m.line == lands) { p.headPitch = 10f; p.sway += 2f * Wave(t, 13f) * bite * (1f - m.part); }
                    // Afterwards it hangs in the air, for everybody to admire.
                    if (m.line > lands) { p.right = Arm(-42f + bob, 0f, 8f, -50f); p.points = new Vector3(0.20f, 0.58f, 0.79f); p.headYaw += 8f; }
                    break;
                }
                case "square":
                    p.at = new Vector3(-0.80f, 0.16f, 0f);
                    p.yaw = speaks && m.line % 2 == 0 ? 42f : 58f;
                    if (!speaks) { p.headPitch = 6f + 3f * Wave(t, 2f); p.left = Arm(-12f, 0f, 6f, -78f, 34f); p.right = Arm(-12f, 0f, -6f, -78f, -34f); }
                    break;
                case "site":
                {
                    p.at = new Vector3(-0.32f, 0f, -0.05f);
                    p.yaw = speaks ? 24f : 118f;
                    p.tool = "hammer";
                    p.points = new Vector3(0f, 0.72f, 0.66f);
                    float beat = Mathf.Repeat(t * 1.5f, 1f), blow = beat < 0.6f ? Mathf.SmoothStep(0f, 1f, beat / 0.6f) : 1f - Mathf.InverseLerp(0.6f, 0.74f, beat);
                    if (!speaks || m.line == 1) { p.yaw = 118f; p.right = Arm(-62f - 34f * blow, 0f, 4f, -34f - 44f * blow); p.left = Arm(-58f, 0f, 4f, -30f); p.points = new Vector3(0f, 0.55f + 0.4f * blow, 0.8f - 0.9f * blow); }
                    else p.right = Arm(-14f, 0f, 9f, -62f);
                    break;
                }
                default:    // hall
                    p.at = new Vector3(0f, 0.12f, 0f);
                    p.yaw = -6f + 6f * Wave(t, 0.25f);
                    if (!speaks) { p.left = Arm(-12f, 0f, 6f, -78f, 34f); p.right = Arm(-12f, 0f, -6f, -78f, -34f); }
                    break;
            }
            if (m.loud) Rage(ref p, t, m.In(0.2f), scene == "kitchen" || scene == "fishing");
            return p;
        }

        /// <summary>Everything at once: both arms, the head, and the whole upper body behind them.</summary>
        static void Rage(ref Part p, float t, float w, bool busy)
        {
            float fast = Wave(t, 10.5f), slow = Wave(t, 3.7f);
            p.hunch = Mathf.Lerp(p.hunch, 12f + 5f * fast, w);
            p.headYaw = Mathf.Lerp(p.headYaw, 9f * Wave(t, 12f), w);
            p.headPitch = Mathf.Lerp(p.headPitch, -4f + 5f * fast, w);
            p.left = Arm(-40f + 12f * fast, 0f, -15f - 6f * slow, -64f + 20f * Wave(t, 10.5f, 1f), 0f, w);
            // Whoever holds a rod or a ladle shakes it.
            p.right = busy ? Arm(-54f + 10f * fast, 0f, 10f, -58f + 14f * fast, 0f, 1f) : Arm(-40f - 12f * fast, 0f, 15f - 6f * slow, -64f - 20f * Wave(t, 10.5f, 1f), 0f, w);
            if (busy) p.points = new Vector3(0.10f, 0.95f, 0.30f);
        }

        // ------------------------------------------------------------ those who are with them

        public static Part Guest(string scene, int index, Extra who, in FilmMoment m)
        {
            float t = m.time + index * 1.7f;
            bool speaks = m.speaker == index;
            var p = new Part { headPitch = 2f * Wave(t, 1.4f), sway = 0.7f * Wave(t, 0.8f), points = new Vector3(0f, 0.7f, 0.7f) };
            switch (scene)
            {
                case "inspection": p.at = new Vector3(0.92f, 0f, 0.12f); p.yaw = -58f; p.headPitch = m.loud ? 24f : 14f; p.hunch = m.loud ? 10f : 4f; p.left = Arm(-14f, 0f, 8f, -58f, 34f); p.right = Arm(-14f, 0f, -8f, -58f, -34f); break;
                case "site": p.at = new Vector3(0.95f, 0f, 0.35f); p.yaw = -46f; if (m.Last) p.cheer = m.In(); break;
                case "kitchen": p.at = new Vector3(1.05f, 0f, -0.25f); p.yaw = -30f; break;
                case "fishing": p.at = new Vector3(-1.50f, 0f, -0.35f); p.yaw = 48f; break;
                default:
                    p.at = index == 0 ? new Vector3(0.62f, 0f, 0.15f) : index == 1 ? new Vector3(1.22f, 0f, -0.35f) : new Vector3(1.72f, 0f, 0.25f);
                    p.yaw = -62f - index * 6f;
                    break;
            }
            // Some only ever wave, and nobody ever asks them.
            if (who.waves) { p.greet = Mathf.Clamp01(Wave(t, 0.8f) * 2f + 0.6f); return p; }
            if (speaks)
            {
                p.left = Arm(-24f + 8f * Wave(t, 2.5f), 0f, -12f, -60f + 14f * Wave(t, 3.1f));
                p.right = Arm(-20f + 8f * Wave(t, 2.1f, 2f), 0f, 12f, -52f + 14f * Wave(t, 2.7f, 1f));
                p.headPitch = 3f * Wave(t, 3.3f);
                p.headYaw = 4f * Wave(t, 1.3f);
            }
            else if (scene == "square" && m.speaker == FilmMoment.Host) p.headPitch = 5f + 5f * Mathf.Max(0f, Wave(t, 3f)) * Mathf.Max(0f, Wave(t, 0.6f));
            return p;
        }

        // ------------------------------------------------------------ the camera

        public static Shot Camera(string scene, in FilmMoment m)
        {
            float t = m.time, drift = 0.05f * Wave(t, 0.4f);
            Shot s;
            bool near = m.loud || m.line % 2 == 1;
            switch (scene)
            {
                case "kitchen": s = near ? new Shot(0.45f, 1.62f, 2.15f, 0.05f, 1.46f, 0f, 30f) : new Shot(-0.75f, 1.72f, 3.35f, 0.10f, 1.12f, 0f, 33f); break;
                case "inspection": s = m.speaker >= 0 ? new Shot(-0.35f, 1.62f, 2.35f, 0.80f, 1.42f, 0f, 27f) : m.loud ? new Shot(0.55f, 1.58f, 2.75f, 0.12f, 1.40f, 0.1f, 33f) : near ? new Shot(-0.90f, 1.35f, 3.05f, 0.25f, 0.98f, 0f, 34f) : new Shot(0.60f, 1.60f, 3.85f, 0.16f, 1.05f, 0f, 35f); break;
                case "fishing": s = near && m.line < m.lines - 2 ? new Shot(0.75f, 1.60f, 2.35f, -0.42f, 1.46f, 0f, 29f) : new Shot(0.85f, 1.60f, 4.60f, 0.28f, 1.12f, 0f, 38f); break;
                case "square": s = m.speaker >= 0 ? new Shot(-0.75f, 1.68f, 2.55f, 0.80f + 0.35f * m.speaker, 1.46f, 0f, 27f) : near ? new Shot(0.65f, 1.66f, 2.45f, -0.72f, 1.62f, 0f, 29f) : new Shot(0.10f, 1.70f, 4.55f, 0.24f, 1.10f, 0f, 35f); break;
                case "site": s = near ? new Shot(0.60f, 1.55f, 2.70f, 0.05f, 1.32f, 0f, 32f) : new Shot(-0.35f, 1.62f, 4.20f, 0.30f, 1.12f, 0f, 36f); break;
                default: s = near ? new Shot(0.30f, 1.72f, 2.05f, 0f, 1.68f, 0f, 29f) : new Shot(-0.55f, 1.62f, 3.55f, 0f, 1.24f, 0f, 35f); break;
            }
            s.eye.x += drift;
            s.eye.z -= 0.10f * m.part;
            s.shake = m.loud ? 1f : 0f;
            return s;
        }

        /// <summary>The picture of a film that stands still: a moment that shows what it is about.</summary>
        public static float Best(Film film)
        {
            // Somebody shouting is worth more than anything else, and after that the catch.
            float at = 0f, best = -1f;
            int lands = film.captions.Length - 2;
            for (int i = 0; i < film.captions.Length; i++)
            {
                float stay = Film.Stay(film.captions[i]), middle = at + stay * 0.45f;
                if (film.scene == "inspection" && FilmMoment.Of(film, middle).loud) return middle;
                if (film.scene == "fishing" && i == lands) return middle;
                if (best < 0f && i > 0 && i % 2 == 0 && FilmMoment.SpeakerOf(film, film.captions[i]) == FilmMoment.Host) best = middle;
                at += stay;
            }
            return best < 0f ? film.Length * 0.4f : best;
        }

        /// <summary>What can be heard between two moments of a film. Nobody's voice: only a splash, a hammer and what gets knocked over.</summary>
        public static string Sound(Film film, float before, float now)
        {
            if (now <= before) return null;
            var a = FilmMoment.Of(film, before); var b = FilmMoment.Of(film, now);
            switch (film.scene)
            {
                case "fishing": return a.line == b.line && b.line == b.lines - 2 && a.into < 0.2f && b.into >= 0.2f ? "splash" : null;
                case "inspection": return b.loud && a.line != b.line ? "clash" : null;
                case "site": return (b.speaker != FilmMoment.Host || b.line == 1) && Mathf.Repeat(before * 1.5f, 1f) < 0.74f && Mathf.Repeat(now * 1.5f, 1f) >= 0.74f ? "smash" : null;
                default: return null;
            }
        }

        // ------------------------------------------------------------ rats

        /// <summary>
        /// Where a rat is and which way it looks. Two live on the counter, one on the shelf, and the rest on the floor. They sit and
        /// nibble until somebody shouts, and then they are everywhere.
        /// </summary>
        public static (Vector3 at, float heading, float speed, float sit) Rat(int i, in FilmMoment m)
        {
            (Vector3 from, Vector3 to) = i switch
            {
                0 => (new Vector3(-0.15f, FilmSets.Counter, -0.68f), new Vector3(0.62f, FilmSets.Counter, -0.68f)),
                1 => (new Vector3(1.35f, FilmSets.Counter, -0.80f), new Vector3(0.85f, FilmSets.Counter, -0.66f)),
                2 => (new Vector3(-1.75f, FilmSets.Shelf, -1.50f), new Vector3(-0.95f, FilmSets.Shelf, -1.50f)),
                3 => (new Vector3(0.30f, 0f, 0.55f), new Vector3(1.75f, 0f, 0.85f)),
                4 => (new Vector3(-1.10f, 0f, 0.75f), new Vector3(0.25f, 0f, 1.05f)),
                5 => (new Vector3(0.45f, 0f, 1.10f), new Vector3(-1.45f, 0f, 0.30f)),
                _ => (new Vector3(1.55f, 0f, 0.35f), new Vector3(0.40f, 0f, 0.80f))
            };
            // Everyone has their own round: along, a rest, back again, a rest.
            float round = 5.2f + i * 0.9f, phase = Mathf.Repeat(m.time / round + i * 0.37f, 1f), far = (to - from).magnitude;
            const float Runs = 0.18f;
            bool out_ = phase < 0.5f;
            float leg = Mathf.Repeat(phase, 0.5f), along = Mathf.SmoothStep(0f, 1f, leg / Runs);
            bool runs = leg < Runs;
            var a = out_ ? from : to; var b = out_ ? to : from;
            var way = b - a;
            float heading = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            if (!runs) heading += Mathf.Sin(m.time * 0.7f + i) * 30f;
            return (Vector3.Lerp(a, b, along), heading, runs ? far / (Runs * round) : 0f, runs ? 0f : i % 2 == 0 ? 1f : 0.35f);
        }

        /// <summary>How far whatever hangs on the line is out of the water, 0 to 1.</summary>
        public static float Caught(in FilmMoment m)
        {
            int lands = Mathf.Max(1, m.lines - 2);
            return m.line < lands ? 0f : m.line > lands ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.40f, m.part));
        }
    }
}
