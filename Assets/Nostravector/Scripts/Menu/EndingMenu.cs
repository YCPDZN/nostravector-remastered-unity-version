using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Nostravector
{
    /// <summary>
    /// The main menu once Chapter IV has ended, in the throne room of Carax, as the user wants it: a picture of its own for each ending instead of the ridge. After the good one the sun is up
    /// over Carax and Lord Zark kneels in chains before those who beat him. After the neutral one Archamus is alone in the burning hall, before an empty throne. After the bad one there is no
    /// game left to go on with: Orion Mascar stands where Zark sat, and around him lie the others. That one stays until a new game begins. Nobody says anything. Built when it is first needed.
    /// </summary>
    [DefaultExecutionOrder(600)]        // before FaceMotion, which follows the head
    public class EndingMenu : MonoBehaviour
    {
        /// <summary>Tools > Nostravector > Path of No Return: "bad" for this one, "ridge", "villain" and "regret" for the others of Chapter V (MainMenuController.cs).</summary>
        public const string Preview = "Nostravector.EndingMenu";

        /// <summary>"bad", or empty for every other game.</summary>
        public static string Of(ExpeditionSave save)
        {
#if UNITY_EDITOR
            string shown = UnityEditor.SessionState.GetString(Preview, "");
            if (shown.Length > 0) return shown == "bad" ? shown : "";
#endif
            return save == null && SaveSystem.Over ? "bad" : "";
        }

        const float Angle = 40f, Entering = MainMenuController.LaunchTime;

        class One
        {
            public string person, name; public Vector3 at; public float yaw, kneel, falls, size = 1f, seed, pitch;
            public PrologueActor who;
        }

        WandererStage stage;
        MenuCamera menuCamera;
        Camera view;
        Ridge ridge;
        GameObject set;
        Material sky;
        Volume grade;
        Light key, left, right, fire;
        string how = "";
        /// <summary>Where the throne room is: behind everything that belongs to the ridge, and behind whoever stands on it.</summary>
        Vector3 hall;
        readonly Queue<One> coming = new Queue<One>();
        readonly List<One> there = new List<One>();
        One bound;
        bool chained;
        float entering = -1f, since;

        public bool On { get; private set; }

        public static EndingMenu Begin(WandererStage stage, MenuCamera menuCamera)
        {
            var m = new GameObject("The Ending's Menu").AddComponent<EndingMenu>();
            m.stage = stage; m.menuCamera = menuCamera;
            m.view = menuCamera.GetComponent<Camera>();
            return m;
        }

        /// <summary>From the ridge to the throne room, or back. Any other backdrop has to be off before this one goes on.</summary>
        public void Turn(bool on, ExpeditionSave save)
        {
            if (on)
            {
                string now = Of(save);
                if (set != null && now != how) { Turn(false, null); Clears(); }
                if (set == null) Build(now);
            }
            if (on == On) return;
            On = on;
            set.SetActive(on);
            grade.enabled = on;
            entering = -1f;
            if (on)
            {
                var (above, around, below) = how == "good" ? (new Color(0.34f, 0.30f, 0.34f), new Color(0.30f, 0.22f, 0.17f), new Color(0.12f, 0.08f, 0.06f))
                    : how == "neutral" ? (new Color(0.110f, 0.050f, 0.040f), new Color(0.100f, 0.036f, 0.024f), new Color(0.060f, 0.018f, 0.010f))
                    : (new Color(0.030f, 0.014f, 0.016f), new Color(0.024f, 0.008f, 0.009f), new Color(0.016f, 0.004f, 0.004f));
                ridge.Hide(sky, above, around, below, how == "good" ? 0.8f : 0.3f);
                AudioDirector.Instance?.Haunt(Resources.Load<AudioClip>(how == "good" ? "Nightmare/LightEgg" : "Carax/Final"), how == "bad" ? 0.34f : 0.62f);
                since = 0f;
                Frame(0f);
            }
            else
            {
                ridge.Show();
                menuCamera.Held = null;
            }
        }

        /// <summary>The game begins: slowly towards them.</summary>
        public void Enter() { if (On) entering = 0f; }

        void OnDestroy()
        {
            if (On && menuCamera != null) menuCamera.Held = null;
            Clears();
        }

        void Clears()
        {
            if (set != null) Destroy(set);
            set = null; bound = null; chained = false;
            coming.Clear(); there.Clear();
            if (sky != null) Destroy(sky);
            if (grade != null) { if (grade.profile != null) Destroy(grade.profile); Destroy(grade); }
            grade = null; sky = null;
        }

        // ------------------------------------------------------------ putting it together

        void Build(string ending)
        {
            how = ending;
            ridge = new Ridge(stage);
            sky = new Material(Resources.Load<Material>("Menu/QuietSky"));
            sky.SetColor("_Dark", new Color(0.004f, 0.001f, 0.001f, 1f));
            sky.SetColor("_Light", new Color(0.05f, 0.006f, 0.004f, 1f));
            set = new GameObject("The throne room, " + how);
            set.transform.SetParent(transform, false);
            hall = stage.transform.position + new Vector3(0f, 0f, -60f);
            set.transform.position = hall;
            NightmareSets.Afterwards(set.transform, how);

            bool good = how == "good", bad = how == "bad", few = PhoneGraphics.Sparing || Mobile.On;
            var middle = hall + new Vector3(0f, bad ? 2.2f : 1.4f, bad ? -5.4f : -2f);
            key = VillainMenu.Lamp("Light", LightType.Spot, good ? new Color(1f, 0.86f, 0.66f) : bad ? new Color(1f, 0.74f, 0.66f) : new Color(1f, 0.70f, 0.48f), true, set.transform);
            left = VillainMenu.Lamp("Left Rim", LightType.Spot, good ? new Color(1f, 0.72f, 0.40f) : new Color(1f, 0.12f, 0.06f), false, set.transform);
            right = VillainMenu.Lamp("Right Rim", LightType.Spot, good ? new Color(1f, 0.82f, 0.56f) : bad ? new Color(1f, 0.06f, 0.05f) : new Color(1f, 0.34f, 0.10f), false, set.transform);
            fire = VillainMenu.Lamp("Fire", LightType.Point, good ? new Color(1f, 0.78f, 0.52f) : new Color(1f, 0.30f, 0.10f), false, set.transform);
            VillainMenu.Rim(key, middle + new Vector3(-5.2f, 5.4f, 7.6f), middle, good ? 84f : bad ? 30f : 46f);
            VillainMenu.Rim(left, middle + new Vector3(-5.4f, 4.6f, -4.6f), middle, good ? 36f : 24f);
            VillainMenu.Rim(right, middle + new Vector3(5.6f, 4.2f, -4.2f), middle, good ? 36f : 28f);
            foreach (var l in new[] { key, left, right }) { l.spotAngle = 70f; l.innerSpotAngle = 40f; }
            fire.range = 12f;
            fire.transform.position = middle + new Vector3(2.4f, 0.4f, 3.4f);

            grade = gameObject.AddComponent<Volume>();
            grade.isGlobal = true;
            grade.priority = 50f;
            grade.profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var edge = grade.profile.Add<Vignette>();
            edge.color.Override(good ? new Color(0.10f, 0.05f, 0.02f) : new Color(0.05f, 0f, 0f));
            edge.smoothness.Override(0.6f);
            edge.intensity.Override(good ? 0.24f : bad ? 0.44f : 0.36f);

            void Comes(string person, string name, float x, float y, float z, float yaw, float kneel = 0f, float falls = 0f, float size = 1f, float pitch = 0f)
            {
                coming.Enqueue(new One { person = person, name = name, at = hall + new Vector3(x, y, z), yaw = yaw, kneel = kneel, falls = falls, size = size, pitch = pitch, seed = 7.1f * coming.Count + 2f });
            }
            if (good)
            {
                Comes("LordZark", "Lord Zark", 0f, 0f, -1.9f, 0f, falls: 0.45f, size: BastionHall.Him, pitch: 20f);
                Comes("Archamus", "Archamus", 0f, 0.9f, -5.7f, 0f, pitch: 12f);
                Comes("HakChompjak", "Hak Chompjak V", 2.15f, 0f, -1.1f, -72f, pitch: 6f);
                Comes("DariusAncin", "Darius Ancin", -2.15f, 0f, -1.1f, 72f, pitch: 6f);
                if (!few)
                {
                    Comes("Vishara", "Vishara Erisconos", -3.25f, 0f, -0.5f, 62f);
                    Comes("AmGrek", "Am-Grek", 3.25f, 0f, -0.5f, -62f);
                    Comes("TimpurIV", "Timpur IV", -4.3f, 0f, 0.2f, 56f);
                }
            }
            else if (!bad) Comes("Archamus", "Archamus", 0f, 0f, -2.4f, 8f, kneel: 1f, pitch: 20f);
            else
            {
                Comes("", "Orion Mascar", 0f, 0.9f, -5.7f, 0f, pitch: 7f);
                Comes("Archamus", "Archamus", 1.3f, 0f, -2.2f, 64f, falls: 1f);
                Comes("HakChompjak", "Hak Chompjak V", -1.5f, 0f, -2.6f, 200f, falls: 1f);
                if (!few)
                {
                    Comes("Nico", "Nico", 0.1f, 0f, -0.5f, 110f, falls: 1f);
                    Comes("Kizna", "Kizna", 3.3f, 0f, -1.1f, 20f, falls: 1f);
                    Comes("Charon", "Charon", 3.9f, 0f, -2.3f, 250f, falls: 1f);
                    Comes("DariusAncin", "Darius Ancin", -2.9f, 0f, -1.0f, 300f, falls: 1f);
                }
            }
        }

        /// <summary>A body is a lot of work, so there is only one in a frame.</summary>
        void FallIn()
        {
            if (coming.Count == 0) return;
            var one = coming.Dequeue();
            if (one.person.Length == 0)
            {
                var file = CompanionFile.Get("orion");
                one.who = PrologueActor.Cast(one.name, file.Look(stage.Catalog), stage.Catalog, set.transform);
                one.who.Body.WearCape(false);
                // The black and red of Terra Imperia, as at the end
                one.who.Body.Dye(new Color32(0x14, 0x15, 0x1A, 0xFF), new Color32(0xB8, 0x14, 0x2A, 0xFF));
                one.who.Wield(file.arms);
            }
            else
            {
                var body = stage.Catalog.Person(one.person);
                if (body == null) return;
                one.who = PrologueActor.Cast(one.name, body, set.transform);
                if (one.who.Body.Painted) one.who.Body.LetLimbsPart();
            }
            if (one.size != 1f) one.who.transform.localScale *= one.size;
            one.who.pace = one.falls > 0f ? -1f : 0f;
            there.Add(one);
            if (one.person == "LordZark") bound = one;
            // Somebody who is there once never comes in front of the camera unposed
            Poses(one, 0f);
        }

        /// <summary>From both of his hands to the floor.</summary>
        void Chains()
        {
            chained = true;
            var pen = new Pen().Seed(5);
            foreach (string side in new[] { "L", "R" })
            {
                if (!(bound.who.Bone("Hand_" + side) is Transform hand) || hand == null) continue;
                Vector3 from = hand.position - hall, to = new Vector3(from.x + (from.x < 0f ? -1.5f : 1.5f), 0.04f, from.z + 1.1f);
                float long_ = (to - from).magnitude;
                int links = Mathf.Max(4, Mathf.RoundToInt(long_ / 0.085f));
                Vector3 At(int i) { float k = i / (float)links; return Vector3.Lerp(from, to, k) + Vector3.down * (0.22f * Mathf.Sin(k * Mathf.PI) * Mathf.Min(1f, from.y)); }
                for (int i = 0; i < links; i++) pen.Paint(Items.Hex(i % 2 == 0 ? 0x8A8578 : 0x6A655A)).Tube(At(i), At(i + 1), i % 2 == 0 ? 0.040f : 0.022f, i % 2 == 0 ? 0.040f : 0.022f, 6);
                pen.Paint(Items.Hex(0xA08A54)).Tube(from + Vector3.up * 0.09f, from - Vector3.up * 0.06f, 0.15f, 0.15f, 10);
                pen.Paint(Items.Hex(0x4A453C)).Tube(to - Vector3.up * 0.04f, to + Vector3.up * 0.05f, 0.16f, 0.12f, 8);
            }
            Shown.Under(set.transform, pen, "Chains");
        }

        // ------------------------------------------------------------ every frame

        void Update()
        {
            if (!On) return;
            FallIn();
            Frame(Mathf.Min(Time.unscaledDeltaTime, 0.05f));
        }

        void LateUpdate()
        {
            if (!On) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f), t = Time.unscaledTime, calm = GameSettings.ReducedMotion ? 0.3f : 1f;
            since += dt;
            foreach (var one in there) Poses(one, dt);
            if (bound != null && !chained && since > 0.5f) Chains();
            fire.intensity = (how == "good" ? 3.5f : how == "bad" ? 1.2f : 5f) * (1f + (how == "good" ? 0f : 0.28f) * calm * (Mathf.PerlinNoise(t * 5.3f, 2f) - 0.5f));
        }

        void Poses(One one, float dt)
        {
            float t = Time.unscaledTime, calm = GameSettings.ReducedMotion ? 0.3f : 1f, drift = Mathf.PerlinNoise(t * 0.13f, one.seed) - 0.5f;
            var a = one.who;
            a.ground = one.at; a.yaw = one.yaw;
            a.kneel = one.kneel; a.collapse = one.falls;
            bool lies = one.falls >= 1f;
            a.hunch = lies ? 0f : one.falls > 0f ? 12f : one.kneel > 0f ? 9f : 0f;
            a.headPitch = lies ? 0f : one.pitch + 5f * calm * drift;
            a.headYaw = lies ? 0f : 9f * calm * (Mathf.PerlinNoise(t * 0.10f, one.seed + 4f) - 0.5f);
            a.Pose(lies ? 0f : dt);
        }

        void Frame(float dt)
        {
            bool bad = how == "bad", good = how == "good";
            float away = bad ? 8.6f : good ? 8.8f : 5.6f, t = Time.unscaledTime, drift = GameSettings.ReducedMotion ? 0f : 1f;
            var subject = hall + (bad ? new Vector3(0f, 1.75f, -4.6f) : good ? new Vector3(0f, 1.95f, -2.4f) : new Vector3(0f, 1.55f, -2.4f));
            // The menu has the left side of the picture to itself
            float shift = (good ? 0.27f : 0.30f) * Mathf.Tan(Angle * 0.5f * Mathf.Deg2Rad) * view.aspect * away;
            // Seen from +z: what is to the left of them in the picture is at +x in the hall
            var eye = subject + new Vector3(shift + 0.05f * drift * Mathf.Sin(t * 0.19f), (bad ? -0.95f : good ? 0.25f : -0.35f) + 0.03f * drift * Mathf.Sin(t * 0.15f + 1f), away);
            var look = Quaternion.LookRotation(subject + new Vector3(shift, 0f, 0f) - eye);
            if (entering >= 0f)
            {
                entering += dt;
                float k = Mathf.Clamp01(entering / Entering), e = k * k * (3f - 2f * k);
                eye = Vector3.Lerp(eye, subject + new Vector3(0f, 0.1f, 2.2f), k * e * 0.8f);
                look = Quaternion.Slerp(look, Quaternion.LookRotation(subject - eye), e);
            }
            menuCamera.Held = (eye, look, Angle);
        }
    }

    public static partial class NightmareSets
    {
        /// <summary>The throne room when it is over (Menu/EndingMenu.cs): at sunrise after the good ending, on fire after the neutral one, and after the bad one nearly dark.</summary>
        public static void Afterwards(Transform root, string ending)
        {
            bool few = PhoneGraphics.Sparing || Mobile.On;
            var pen = new Pen().Seed(341);
            BastionHall.Draw(pen);
            Shown.Under(root, pen, "The throne room");
            void Burns(float much) { foreach (var f in BastionHall.Fires) if (!few || f.x > 0f) Flicker.Begin(root, f + new Vector3(0f, 0.3f, 0f), new Color(1f, 0.38f, 0.12f), 9f * much, 12f, 0.22f); }
            if (ending == "good")
            {
                Sky(root, (0f, 0x3A2A22), (0.5f, 0xFFDFA8), (0.53f, 0xF6BE80), (0.60f, 0xC99A92), (0.70f, 0x7E86B4), (0.84f, 0x44598E), (1f, 0x27366A));
                Sun(root, new Vector3(-26f, 17f, -150f), 40f);
                Glow(root, new Color(1f, 0.74f, 0.40f), 30f, 0.5f);
                Motes.Begin(root, new Color(1f, 0.84f, 0.52f), few ? 60 : 200, "Dust in the sun").Drift(few ? 60 : 200, new Bounds(new Vector3(0f, 4f, -3f), new Vector3(20f, 9f, 18f)));
            }
            else if (ending == "neutral")
            {
                Sky(root, (0f, 0x1E0804), (0.5f, 0xE0561C), (0.53f, 0xB23A14), (0.62f, 0x6A1E12), (0.78f, 0x2E0C0C), (1f, 0x120507));
                Hole(root, new Vector3(-16f, 34f, -88f), 15f, -18f);
                Glow(root, new Color(1f, 0.36f, 0.10f), 26f, 0.7f);
                Burns(1.3f);
                Motes.Begin(root, new Color(1f, 0.42f, 0.12f), few ? 120 : 420, "Embers").Drift(few ? 120 : 420, new Bounds(new Vector3(0f, 5f, -3f), new Vector3(24f, 11f, 22f)));
                Motes.Begin(root, new Color(0.30f, 0.24f, 0.22f), few ? 50 : 160, "Ash").Drift(few ? 50 : 160, new Bounds(new Vector3(0f, 6f, -2f), new Vector3(22f, 12f, 20f)), 0.6f);
            }
            else
            {
                Sky(root, (0f, 0x060102), (0.5f, 0x3A0A0A), (0.53f, 0x2A0708), (0.62f, 0x170406), (0.80f, 0x090203), (1f, 0x040102));
                Hole(root, new Vector3(-9f, 30f, -88f), 17f, -18f);
                Burns(0.35f);
                Motes.Begin(root, new Color(0.34f, 0.28f, 0.27f), few ? 50 : 160, "Ash").Drift(few ? 50 : 160, new Bounds(new Vector3(0f, 5f, -2f), new Vector3(20f, 10f, 18f)), 0.5f);
            }
        }
    }
}
