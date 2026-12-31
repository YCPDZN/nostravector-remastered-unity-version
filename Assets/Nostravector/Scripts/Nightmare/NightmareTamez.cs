using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Tamez Prime in the films of Chapter IV: "tamezprime", silver grass and black glass under a giant with rings, with Tyrotaronus's house at the back of it;
    /// "tameznight", the same in the middle of the night; and "tamezhouse", in that house while everybody in it sleeps. The house is the one that one can walk into (Space/Tamez.cs).
    /// </summary>
    public static partial class NightmareSets
    {
        public const string TamezPrime = "tamezprime", TamezNight = "tameznight", TamezHouse = "tamezhouse";

        static readonly Mood
            Rimward = new Mood
            {
                sky = new Color(0.420f, 0.430f, 0.600f), middle = new Color(0.360f, 0.360f, 0.480f), ground = new Color(0.200f, 0.200f, 0.270f),
                key = new Color(0.93f, 0.94f, 1f), rim = new Color(0.76f, 0.74f, 1f), other = new Color(0.62f, 0.70f, 1f), power = 1.15f, rims = 34f
            },
            Asleep = new Mood
            {
                sky = new Color(0.070f, 0.085f, 0.150f), middle = new Color(0.052f, 0.062f, 0.105f), ground = new Color(0.030f, 0.033f, 0.055f),
                key = new Color(0.62f, 0.74f, 1f), rim = new Color(0.46f, 0.60f, 1f), other = new Color(0.40f, 0.50f, 1f), power = 0.30f, rims = 26f, stars = 1.2f, side = 60f, high = 48f
            },
            Late = new Mood
            {
                sky = new Color(0.050f, 0.060f, 0.104f), middle = new Color(0.042f, 0.048f, 0.078f), ground = new Color(0.030f, 0.030f, 0.044f),
                key = new Color(0.60f, 0.70f, 1f), rim = new Color(0.44f, 0.58f, 1f), other = new Color(1f, 0.70f, 0.42f), power = 0.16f, rims = 15f, side = 62f, high = 50f
            };

        static Mood MoodOfTamez(string set) => set switch { TamezPrime => Rimward, TamezNight => Asleep, TamezHouse => Late, _ => null };

        static bool DrawTamez(Pen pen, string set)
        {
            if (set == TamezHouse) { Tamez.House(pen, true); return true; }
            if (set != TamezPrime && set != TamezNight) return false;
            Tamez.Plain(pen, set == TamezNight, PhoneGraphics.Sparing);
            return true;
        }

        static void Rims_(Transform root, string set)
        {
            bool few = PhoneGraphics.Sparing;
            if (set == TamezPrime)
            {
                Sky(root, (0f, 0x8088B4), (0.5f, 0xD8DCF6), (0.53f, 0xC2C8F0), (0.60f, 0x9298D2), (0.74f, 0x5458A2), (1f, 0x2A2A6A));
                Glow(root, new Color(0.80f, 0.84f, 1f), 26f, 0.35f);
                Motes.Begin(root, new Color(0.86f, 0.90f, 1f), few ? 60 : 220, "Seeds on the wind").Drift(few ? 60 : 220, new Bounds(new Vector3(0f, 1.8f, -4f), new Vector3(30f, 4f, 26f)), 0.12f, new Vector3(0.9f, 0.04f, 0.1f));
                HouseDoor.Begin(root, Tamez.HomeAt, false);
            }
            else if (set == TamezNight)
            {
                Sky(root, (0f, 0x090B18), (0.5f, 0x2A3052), (0.54f, 0x1E2342), (0.66f, 0x10132A), (1f, 0x05060F));
                Motes.Begin(root, new Color(0.60f, 0.70f, 1f), few ? 40 : 130, "Seeds on the wind").Drift(few ? 40 : 130, new Bounds(new Vector3(-6f, 1.8f, -14f), new Vector3(30f, 4f, 30f)), 0.10f, new Vector3(1.1f, 0.04f, 0.1f));
                HouseDoor.Begin(root, Tamez.HomeAt, true);
            }
            else if (set == TamezHouse)
            {
                Sky(root, (0f, 0x0A0C1A), (0.5f, 0x323A64), (0.56f, 0x1E2342), (0.70f, 0x0E1126), (1f, 0x05060F));
                Flicker.Begin(root, Tamez.LampAt + new Vector3(0f, 0.30f, 0.30f), new Color(1f, 0.70f, 0.42f), 6.5f, 4.2f, 0.06f);
                foreach (int s in new[] { -1, 1 }) Flicker.Begin(root, new Vector3(s * 3.2f, 2.0f, 3.0f), new Color(0.42f, 0.56f, 1f), 5.5f, 1.7f, 0.01f);
                HouseDoor.Begin(root, Vector3.zero, true);
            }
        }
    }

    /// <summary>The door of Tyrotaronus's house, the light that comes in through it, and the wind, which is louder while it is open.</summary>
    public class HouseDoor : MonoBehaviour
    {
        /// <summary>0 for shut, 1 for as far as it goes, and in how many seconds.</summary>
        float open, to, takes = 1f;
        Transform leaf;
        Light beyond;
        AudioSource wind;
        bool late;

        public static HouseDoor Begin(Transform root, Vector3 house, bool late)
        {
            var d = new GameObject("Door").AddComponent<HouseDoor>();
            d.transform.SetParent(root, false);
            d.transform.localPosition = house;
            d.late = late;
            d.leaf = new GameObject("Leaf").transform;
            d.leaf.SetParent(d.transform, false);
            d.leaf.localPosition = Tamez.Hinge;
            var pen = new Pen().Seed(3);
            Tamez.Leaf(pen);
            Shown.Under(d.leaf, pen, "Leaf", false);
            d.beyond = new GameObject("Night outside").AddComponent<Light>();
            d.beyond.transform.SetParent(d.transform, false);
            d.beyond.transform.localPosition = new Vector3(0.3f, 2.7f, Tamez.D + 1.9f);
            d.beyond.type = LightType.Point; d.beyond.color = new Color(0.46f, 0.62f, 1f); d.beyond.range = 11f; d.beyond.shadows = LightShadows.None;
            d.wind = d.gameObject.AddComponent<AudioSource>();
            d.wind.clip = Sounds.Gale(); d.wind.loop = true; d.wind.playOnAwake = false; d.wind.spatialBlend = 0f; d.wind.volume = 0f;
            d.Rests(late ? 0f : 1f);
            return d;
        }

        /// <summary>That far open, at once.</summary>
        public void Rests(float wide) { open = to = wide; Hangs(); }
        public void Swings(float wide, float seconds) { to = wide; takes = Mathf.Max(seconds, 0.05f); }

        void OnEnable() { if (wind != null && !wind.isPlaying) wind.Play(); }

        void Update()
        {
            open = Mathf.MoveTowards(open, to, Time.deltaTime / takes);
            Hangs();
            wind.volume = Mathf.MoveTowards(wind.volume, GameSettings.Master * Mathf.Lerp(0.05f, 0.16f, open), Time.deltaTime * 0.25f);
        }

        void Hangs()
        {
            leaf.localRotation = Quaternion.Euler(0f, Tamez.Open * Mathf.SmoothStep(0f, 1f, open), 0f);
            beyond.intensity = (late ? 13f : 4f) * open;
        }
    }

    public partial class NightmareDirector
    {
        /// <summary>Tyrotaronus calls once five peoples stand; and the night in his house. Space/SpaceTamez.cs starts both.</summary>
        public const string TaroCall = "Tamez", Taken_ = "Taken";

        /// <summary>
        /// The poses "asleep", on their back with x and z for the end of the bed where the head lies, so that everybody fits whatever their size, and
        /// "slung", over the shoulder of whoever is named in "versus". "bears" is for the one who carries, and "looms" for somebody who bends over a bed.
        /// </summary>
        bool Slumbers(Part p, float dt)
        {
            var a = p.actor;
            float tall = a.Body.Height * a.transform.localScale.y;
            if (p.place.pose == "asleep")
            {
                bool his = p.role.file.Length > 0;
                a.pace = -1f;
                a.supine = 1f;
                a.hunch = a.sway = a.headYaw = 0f;
                a.headPitch = -14f;
                a.ground = new Vector3(p.place.x, p.place.y - 0.02f * tall, p.place.z + tall);
                a.yaw = p.place.yaw;
                // He has folded his hands. The wanderer lies as they fell asleep.
                a.rightArm = his ? (new Vector3(-20f, -26f, 4f), new Vector3(-88f, -30f, 0f), 1f) : (new Vector3(6f, 0f, 24f), new Vector3(-22f, 0f, 0f), 1f);
                a.leftArm = his ? (new Vector3(-20f, 26f, -4f), new Vector3(-88f, 30f, 0f), 1f) : (new Vector3(8f, 0f, -20f), new Vector3(-12f, 0f, 0f), 1f);
                a.Body.Dozes(true);
                a.Pose(dt);
                return true;
            }
            if (p.place.pose != "slung" || !parts.TryGetValue(p.place.versus, out var under)) return false;
            var by = under.actor;
            float shoulder = by.Body.Height * by.transform.localScale.y * 0.82f;
            a.pace = -1f;
            a.supine = a.sway = a.headYaw = 0f;
            a.hunch = 34f;
            a.headPitch = 24f;
            a.leftArm = (new Vector3(-74f, 0f, -8f), new Vector3(-12f, 0f, 0f), 1f);
            a.rightArm = (new Vector3(-66f, 0f, 7f), new Vector3(-20f, 0f, 0f), 1f);
            a.Body.Dozes(true);
            a.Pose(dt);
            // The hips are on the shoulder, and they hang down behind it with their head first. The legs hang down before it.
            const float over = 84f, hangs = -72f;
            var turn = Quaternion.Euler(0f, by.yaw, 0f);
            var lies = Quaternion.Euler(0f, by.yaw + 180f, 0f) * Quaternion.Euler(over, 0f, 0f);
            var hip = by.ground + new Vector3(0f, shoulder + 0.075f * tall, 0f) + turn * new Vector3(0.21f, 0f, 0.05f);
            a.transform.SetPositionAndRotation(hip - lies * new Vector3(0f, 0.55f * tall, 0f), lies);
            if (a.HasLegs) foreach (string side in new[] { "Thigh_L", "Thigh_R" }) if (a.Bone(side) is Transform thigh && thigh != null) thigh.rotation = Quaternion.AngleAxis(hangs + (side == "Thigh_L" ? 5f : -4f), a.transform.right) * thigh.rotation;
            return true;
        }

        /// <summary>What the arms of somebody do who carries another one, or bends over them.</summary>
        void Bears(Part p)
        {
            var a = p.actor;
            if (p.place.pose == "bears")
            {
                a.rightArm = (new Vector3(-42f, 6f, 16f), new Vector3(-96f, -18f, 0f), 1f);
                a.hunch += 9f;
            }
            else if (p.place.pose == "looms")
            {
                p.spread = Mathf.MoveTowards(p.spread, 1f, Time.deltaTime / 2.2f);
                float k = Mathf.SmoothStep(0f, 1f, p.spread);
                a.hunch += 30f * k;
                a.headPitch += 12f * k;
                a.leftArm = (new Vector3(-58f, 0f, -6f), new Vector3(-26f, 0f, 0f), k);
                a.rightArm = (new Vector3(-62f, 0f, 6f), new Vector3(-22f, 0f, 0f), k);
            }
        }

        /// <summary>"swing", the door of his house, x of the way open in so many seconds; or at once without any.</summary>
        bool Creaks(NightmareFile.Act act)
        {
            if (act.act != "swing") return false;
            if (!sets.TryGetValue(before, out var root) || root.GetComponentInChildren<HouseDoor>() is not HouseDoor door) return true;
            if (act.seconds <= 0f) door.Rests(act.x);
            else { door.Swings(act.x, act.seconds); Sound(thud, 0.22f); }
            return true;
        }
    }
}
