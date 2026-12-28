using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The main menu of Chapter III. Thomas Hawthorne stands in the quiet of space with the Earth between his hands, in its own colours,
    /// and says what he thinks of it. This is him at his height. Silas Brennan, Croxian Mascar and Malia de Toro guard him, and Tigris, his spymistress, stands at
    /// his shoulder; James Brown too, once he has risen. Whoever is beaten, defects or dies is not there any more (StationProgress.Guards). Behind them
    /// stand the player's own residents who have joined Terra Imperia. It is calm: nobody jumps at anybody, and
    /// the music is the one that always plays. If Croxian was killed his father stands in his place. When the last of them has gone
    /// it is HawthorneAlone.cs; and after his death Orion Mascar holds the Earth, the Grand Imperarch after him, until the two years of Chapter IV. The villain's menu (VillainMenu.cs) goes before it. Built when it is first needed.
    /// </summary>
    [DefaultExecutionOrder(600)]        // before FaceMotion, which follows the head
    public class HawthorneMenu : MonoBehaviour
    {
        /// <summary>The chapter this menu belongs to.</summary>
        const int Chapter = 3;

        /// <summary>
        /// He holds the Earth until everybody has left him. After his death the Grand Imperarch is Orion Mascar, if they killed his son and he is still alive: from
        /// that moment until the two years are over, so the ridge does not come back in between.
        /// </summary>
        public static bool Holds(ExpeditionSave save) => save?.station != null
            && (save.chapter == Chapter && !save.station.hawthorneBeaten && !save.station.HawthorneAlone || save.chapter is Chapter or Chapter + 1 && !Era.Skipped(save) && Era.OrionReigns(save));

        const float Tall = 1.9f, Angle = 42f, Away = 1.53f, Eyes = 0.70f, Aim = 0.735f, Aside = 0.30f, Letter = 0.055f, Stop = 0.16f, Fade = 0.6f, Entering = MainMenuController.LaunchTime;
        /// <summary>How far ahead of the ridge they stand, so that the wanderer is behind the camera.</summary>
        const float Ahead = 60f;
        static readonly int Behind = Shader.PropertyToID("_Behind");
        static readonly Color Cape = new Color32(0x15, 0x16, 0x1B, 0xFF);

        class Guard { public PrologueActor who; public Vector2 spot; public float seed; }

        /// <summary>Where residents who have joined him stand: to the side, behind him, and how much higher, so that each face is seen past those in front. The best places first.</summary>
        static readonly Vector3[] Ranks =
        {
            new Vector3(0.88f, 1.80f, 0.22f), new Vector3(1.73f, 1.80f, 0.22f), new Vector3(-0.80f, 1.70f, 0.22f), new Vector3(2.39f, 1.70f, 0.22f), new Vector3(2.68f, 2.80f, 0.50f), new Vector3(-0.17f, 2.70f, 0.50f), new Vector3(-1.26f, 2.80f, 0.50f)
        };
        static int Most => PhoneGraphics.Sparing || Mobile.On ? 3 : Ranks.Length;

        int Many => Most - (risen ? 1 : 0);

        WandererStage stage;
        MenuCamera menuCamera;
        Camera view;
        VisualElement screen, words;
        Label line, signed;

        Ridge ridge;
        HawthorneLines book;
        Material sky;
        GameObject set;
        PrologueActor him;
        readonly List<Guard> guards = new List<Guard>(), sworn = new List<Guard>();
        /// <summary>Those who are still on their way in, and who stands there, as they were then.</summary>
        readonly Queue<Resident> coming = new Queue<Resident>();
        string mustered = "";
        /// <summary>Who holds the Earth in the set that stands there, and who is with him.</summary>
        string built;
        bool orions, risen;
        Transform globe;
        Light key, glow, left, right;

        Vector3 ground, world;
        float length, size, spin, glance, entering = -1f;

        List<string> lines = new List<string>();
        string saying = "";
        int next, shown;
        float letterIn, stays, pause;
        bool quiet;

        public bool On { get; private set; }
        /// <summary>The player is reading something else. He holds the Earth, and says nothing.</summary>
        public bool Quiet { get => quiet || entering >= 0f; set => quiet = value; }

        public static HawthorneMenu Begin(WandererStage stage, MenuCamera menuCamera, VisualElement screen)
        {
            var m = new GameObject("Hawthorne's Menu").AddComponent<HawthorneMenu>();
            m.stage = stage; m.menuCamera = menuCamera; m.screen = screen;
            m.view = menuCamera.GetComponent<Camera>();
            return m;
        }

        /// <summary>From the ridge to him, or back. Any other backdrop has to be off before this one goes on.</summary>
        public void Turn(bool on, ExpeditionSave save)
        {
            if (on)
            {
                string wanted = Present(save);
                if (wanted != built)
                {
                    if (set != null) Strike();
                    built = wanted;
                    orions = Era.OrionReigns(save);
                    Build(save);
                }
                lines = book.For(save);
                Muster(save);
                next = 0;
                Silence(2.2f);
            }
            if (on == On) return;
            On = on;
            set.SetActive(on);
            words.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            entering = -1f;
            if (on)
            {
                ridge.Hide(sky, new Color(0.050f, 0.070f, 0.105f), new Color(0.034f, 0.046f, 0.066f), new Color(0.016f, 0.021f, 0.030f), 1f);
                Frame(0f);
                Stand(0f);
            }
            else
            {
                ridge.Show();
                menuCamera.Held = null;
            }
        }

        /// <summary>The game begins: slowly towards the Earth.</summary>
        public void Enter()
        {
            if (!On) return;
            Silence(0f);
            entering = 0f;
        }

        void OnDestroy()
        {
            words?.RemoveFromHierarchy();
            if (On && menuCamera != null) menuCamera.Held = null;
            if (sky != null) Destroy(sky);
        }

        // ------------------------------------------------------------ putting it together

        const string Silas = "silas";
        /// <summary>That one stands there today. In the preview everybody does, as they do when James Brown has just risen.</summary>
        static bool Serves(ExpeditionSave save, string who) => !Era.OrionReigns(save) && (Peak || save?.station == null ? who != Fate.Orion : save.station.Guards(who));
        static string Present(ExpeditionSave save) => string.Join(" ", new[] { Silas, Fate.Croxian, Fate.Malia, Fate.James, Fate.Tigris, Fate.Orion }.Where(who => Serves(save, who)).Append(Era.OrionReigns(save) ? "reigns" : ""));

        /// <summary>Another game has been chosen, in which others stand there.</summary>
        void Strike()
        {
            if (On) { ridge.Show(); menuCamera.Held = null; On = false; }
            Destroy(set);
            words.RemoveFromHierarchy();
            Destroy(sky);
            guards.Clear();
            sworn.Clear();
            coming.Clear();
            mustered = "";
        }

        void Build(ExpeditionSave save)
        {
            ridge ??= new Ridge(stage);
            book = HawthorneLines.Load(orions ? "Orion" : "Hawthorne");
            sky = new Material(Resources.Load<Material>("Menu/QuietSky"));
            ground = stage.transform.position + new Vector3(0f, 0f, Ahead);

            words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList("imperarch");
            screen.Insert(1, words);            // under the menu
            line = Text("imperarch__line");
            signed = Text("imperarch__name");

            set = new GameObject("Hawthorne and his Guards");
            set.transform.SetParent(transform, false);
            var catalog = stage.Catalog;

            if (orions)
            {
                // The man who walked beside them, and nothing about him has been painted over
                him = PrologueActor.Cast(CompanionFile.Get("orion").name, CompanionFile.Get("orion").Look(catalog), catalog, set.transform);
                him.Body.WearCape(false);
            }
            else him = Himself(catalog, set.transform);
            him.pace = 0f;
            him.ground = ground;
            Vector3 upper = him.Bone("Arm_L").position, fore = him.Bone("Forearm_L").position, hand = him.Bone("Hand_L").position;
            length = (fore - upper).magnitude + (hand - fore).magnitude;
            size = 0.38f * length;

            // Silas at his right hand, where he always is. The scythe stands on the far side, clear of the title.
            if (Serves(save, Silas))
            {
                var silas = JamesMeeting.SilasBrennan(catalog, set.transform);
                silas.Wield(Arms.Id(Grip.Sword, System.Array.Find(Items.Blades, b => b.id == "lunar")));
                Post(silas, -1.02f, 0.74f);
            }
            if (Serves(save, Fate.Croxian)) Post(Mate("croxian", 1.06f), 0.95f, 0.88f);
            else if (Serves(save, Fate.Orion)) Post(Mate("orion", 1.03f), 0.95f, 0.88f);
            if (Serves(save, Fate.Malia)) Post(Mate("malia", 1f), 1.48f, 0.70f);
            // Over his shoulder, where otherwise the first of the residents stands
            risen = Serves(save, Fate.James);
            if (risen) Post(Mate("james-ti", 1f), 0.72f, 1.35f, 0.32f);
            // Tigris stands between Silas and him, near enough to whisper. Unity puts her together when it opens; until then her place is empty.
            if (catalog.Person("Tigris") != null && Serves(save, Fate.Tigris))
            {
                var tigris = PrologueActor.Cast("Tigris", new WandererLook { callsign = "TIGRIS", species = Species.Human, gender = Gender.Female, person = "Tigris" }, catalog, set.transform);
                tigris.Body.WearCape(false);
                Post(tigris, -0.50f, 0.50f);
            }

            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(ball.GetComponent<Collider>());
            ball.name = "The Earth";
            globe = ball.transform;
            globe.SetParent(set.transform, false);
            globe.localScale = Vector3.one * (size * 2f);
            var skin = ball.GetComponent<MeshRenderer>();
            skin.sharedMaterial = Resources.Load<Material>("Menu/EarthInHand");
            skin.shadowCastingMode = ShadowCastingMode.Off;

            // Four, which is as many as a phone gives to one body.
            key = VillainMenu.Lamp("Daylight", LightType.Spot, new Color(1f, 0.95f, 0.88f), true, set.transform);
            glow = VillainMenu.Lamp("Earthlight", LightType.Point, new Color(0.55f, 0.78f, 1f), false, set.transform);
            left = VillainMenu.Lamp("Left Rim", LightType.Spot, new Color(0.35f, 0.85f, 1f), false, set.transform);
            right = VillainMenu.Lamp("Right Rim", LightType.Spot, new Color(0.35f, 0.85f, 1f), false, set.transform);
            var middle = ground + new Vector3(0f, 1.3f, 0.4f);
            VillainMenu.Rim(key, ground + new Vector3(-2.6f, 3.4f, -3.2f), middle, 34f);
            VillainMenu.Rim(left, ground + new Vector3(-2.4f, 2.9f, 3.2f), middle, 22f);
            VillainMenu.Rim(right, ground + new Vector3(2.9f, 2.7f, 2.9f), middle, 22f);
            glow.intensity = 0.45f;

            PrologueActor Mate(string id, float scale)
            {
                var file = CompanionFile.Get(id);
                var who = PrologueActor.Cast(file.name, file.Look(catalog), catalog, set.transform);
                who.Body.WearCape(false);
                who.transform.localScale = Vector3.one * scale;
                who.Wield(file.arms);
                return who;
            }
        }

        /// <summary>Thomas Hawthorne in his black cape.</summary>
        public static PrologueActor Himself(SpeciesCatalog catalog, Transform set)
        {
            var who = PrologueActor.Cast("Thomas Hawthorne", Hawthorne(catalog), catalog, set);
            who.Body.WearCape(true);
            // The one everybody wears is torn at the hem. His is whole.
            who.Body.WearCape(Resources.Load<GameObject>("Menu/HawthorneCape").GetComponentInChildren<MeshFilter>(true).sharedMesh);
            who.Body.DyeCape(Cape);
            return who;
        }

        static WandererLook Hawthorne(SpeciesCatalog catalog)
        {
            var wardrobe = catalog[Species.Human].maleWardrobe;
            return new WandererLook
            {
                callsign = "THOMAS HAWTHORNE", species = Species.Human, gender = Gender.Male,
                outfit = Mathf.Max(0, System.Array.FindIndex(wardrobe.outfits, o => o.name == "Hawthorne")),
                face = Mathf.Max(0, System.Array.FindIndex(wardrobe.faces, f => f.name == "Hawthorne")),
                hairStyle = Mathf.Max(0, System.Array.FindIndex(wardrobe.hair, h => h.name == "Buzzed"))
            };
        }

        /// <summary>The player's residents who have joined Terra Imperia, the strongest first. Whoever is written anew, or dressed anew, is looked at again.</summary>
        void Muster(ExpeditionSave save)
        {
            var now = System.DateTime.UtcNow;
            var those = (save?.residents ?? new List<Resident>()).Where(r => Loyalists.Drawn(r.look.species, r.personality) == Cause.Imperia).OrderByDescending(r => Residents.Level(r, now)).ThenBy(r => r.id).Take(Many).ToList();
#if UNITY_EDITOR
            // Tools > Nostravector > Preview Hawthorne's menu: all of them at their peak, and made-up ones in the places that are left
            if (Peak) for (int n = 0; those.Count < Many; n++) those.Add(Loyalists.Follower(n, Levels.Top, stage.Catalog));
#endif
            string who = string.Join("\n", those.Select(r => $"{r.id} {JsonUtility.ToJson(r.look)} {r.held} {string.Join(",", r.worn ?? new List<string>())}"));
            if (who == mustered) return;
            mustered = who;
            coming.Clear();
            foreach (var g in sworn) { guards.Remove(g); Destroy(g.who.gameObject); }
            sworn.Clear();
            foreach (var r in those) coming.Enqueue(r);
        }

        static bool Peak =>
#if UNITY_EDITOR
            UnityEditor.SessionState.GetBool(MainMenuController.HawthornePreview, false);
#else
            false;
#endif

        /// <summary>One of them takes their place. A body is a lot of work, so there is only one in a frame.</summary>
        void FallIn()
        {
            if (coming.Count == 0) return;
            var r = coming.Dequeue();
            var catalog = stage.Catalog;
            var actor = PrologueActor.Cast(Speech.Name(r.look.callsign), r.look, catalog, set.transform);
            actor.Body.WearCape(false);
            if (r.worn != null && r.worn.Exists(w => !string.IsNullOrEmpty(w))) Armoury.Dress(actor, r.look, catalog, r.worn);
            var at = Ranks[sworn.Count + (risen ? 1 : 0)];
            string arms = Arms.For(r, new Personality(r), Peak ? Levels.Top : Residents.Level(r, System.DateTime.UtcNow));
            // On the left a long pole would stand in the title
            if (at.x < -0.5f && Arms.Of(arms).grip is Grip.Scythe or Grip.Spear or Grip.Naginata) arms = null;
            actor.Wield(arms);
            sworn.Add(Post(actor, at.x, at.y, at.z));
        }

        Guard Post(PrologueActor who, float x, float z, float higher = 0f)
        {
            who.pace = 0f;
            who.ground = ground + new Vector3(x, higher, z);
            var guard = new Guard { who = who, spot = new Vector2(x, z), seed = 17.3f * (guards.Count + 1) };
            guards.Add(guard);
            return guard;
        }

        Label Text(string of)
        {
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList(of);
            words.Add(label);
            return label;
        }

        // ------------------------------------------------------------ his lines

        void Silence(float seconds)
        {
            saying = "";
            pause = seconds;
            line.text = signed.text = "";
            line.style.opacity = signed.style.opacity = 0f;
            him.Body.Hush();
        }

        void Speak(float dt)
        {
            if (saying.Length == 0)
            {
                if ((pause -= dt) > 0f || lines.Count == 0) return;
                saying = lines[next];
                next = (next + 1) % lines.Count;
                shown = 0;
                letterIn = 0f;
                stays = 3.6f + 0.03f * saying.Length;
                signed.text = orions ? "\u2014 Orion Mascar, Grand Imperarch" : "\u2014 Thomas Hawthorne";
                line.style.opacity = signed.style.opacity = 1f;
                float takes = 0f;
                foreach (char c in saying) takes += After(c);
                him.Body.Speak(null, saying, takes);
            }
            if (shown < saying.Length)
            {
                if ((letterIn -= dt) > 0f) return;
                while (letterIn <= 0f && shown < saying.Length) letterIn += After(saying[shown++]);
                // The rest is there already, unseen, so the lines do not jump.
                line.text = saying.Substring(0, shown) + "<alpha=#00>" + saying.Substring(shown);
                return;
            }
            stays -= dt;
            line.style.opacity = signed.style.opacity = Mathf.Clamp01(1f + stays / Fade);
            if (stays < -Fade) Silence(1.5f);
        }

        static float After(char letter) => letter == '.' ? Stop : Letter;

        // ------------------------------------------------------------ every frame

        void Update()
        {
            if (!On) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (!Quiet) Speak(dt);
            else if (saying.Length > 0) Silence(1.5f);
            FallIn();
            Frame(dt);
        }

        void LateUpdate() { if (On) Stand(Mathf.Min(Time.unscaledDeltaTime, 0.05f)); }

        /// <summary>How far the camera stands to the left of him, so he has the right side of the picture to himself.</summary>
        float Shift => Aside * Mathf.Tan(Angle * 0.5f * Mathf.Deg2Rad) * view.aspect * Away * Tall;

        void Frame(float dt)
        {
            float shift = Shift, far = Away * Tall;
            var eye = ground + new Vector3(-shift, Eyes * Tall, -far);
            var look = Quaternion.LookRotation(ground + new Vector3(-shift, Aim * Tall, 0f) - eye);
            if (entering >= 0f)
            {
                entering += dt;
                float k = Mathf.Clamp01(entering / Entering), e = k * k * (3f - 2f * k);
                eye = Vector3.Lerp(eye, world - (world - eye).normalized * (size * 1.7f), k * e);
                look = Quaternion.Slerp(look, Quaternion.LookRotation(world - eye), e);
            }
            menuCamera.Held = (eye, look, Angle);
            // Low, so his black cape stands out against the light.
            sky.SetVector(Behind, new Vector4(shift / far + 0.03f, -0.08f));
        }

        void Stand(float dt)
        {
            float shift = Shift, far = Away * Tall, t = Time.unscaledTime, calm = GameSettings.ReducedMotion ? 0.4f : 1f;
            float Towards(float x, float z) => Mathf.Atan2(-shift - x, -far - z) * Mathf.Rad2Deg;
            float Drift(float seed, float speed) => (Mathf.PerlinNoise(t * speed, seed) - 0.5f) * 2f;

            // He looks at whoever is there while he talks, and at the Earth in between.
            glance = Mathf.MoveTowards(glance, saying.Length > 0 || Quiet ? 0f : 1f, dt / 1.1f);
            him.yaw = Towards(0f, 0f);
            him.headPitch = Mathf.Lerp(4f, 19f, Mathf.SmoothStep(0f, 1f, glance)) + 1.5f * calm * Drift(3f, 0.21f);
            him.headYaw = 3f * calm * Drift(8f, 0.17f);
            him.Pose(dt);
            Hold();

            // The guards watch everything else.
            foreach (var g in guards)
            {
                g.who.yaw = Towards(g.spot.x, g.spot.y) * 0.75f;
                g.who.headYaw = 26f * calm * Drift(g.seed, 0.11f);
                g.who.headPitch = 2f + 4f * calm * Drift(g.seed + 5f, 0.13f);
                g.who.Pose(dt);
            }

            spin += dt * 5f * calm;
            globe.SetPositionAndRotation(world, Quaternion.Euler(0f, 0f, -23f) * Quaternion.Euler(0f, -spin, 0f));     // eastwards
            glow.transform.position = world + him.transform.forward * (size * 1.5f) + Vector3.up * (size * 0.2f);
        }

        /// <summary>The Earth in front of his chest, and a hand under each side of it.</summary>
        void Hold()
        {
            Vector3 right = him.transform.right, up = him.transform.up, fwd = him.transform.forward;
            var middle = (him.Bone("Arm_L").position + him.Bone("Arm_R").position) * 0.5f;
            middle += right * Vector3.Dot(him.Bone("Chest").position - middle, right);
            world = middle - up * (0.51f * length) + fwd * (0.68f * length);
            Grasp("L", -right);
            Grasp("R", right);

            void Grasp(string of, Vector3 outward)
            {
                var touch = (outward * 0.86f - up * 0.48f - fwd * 0.02f).normalized;
                var hand = world + touch * (size + 0.05f * length) - fwd * (0.08f * length) - up * (0.03f * length);
                WorldGrip.Bend(him.Bone("Arm_" + of), him.Bone("Forearm_" + of), him.Bone("Hand_" + of), outward, world, hand, outward * 0.8f - up * 0.75f - fwd * 0.25f, 1f);
            }
        }
    }
}
