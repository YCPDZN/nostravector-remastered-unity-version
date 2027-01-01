using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Nostravector
{
    /// <summary>
    /// The main menu of somebody who took the throne of Carax over everybody's bodies, and then turned back to the light, in the user's words: they still hold the Earth, but it does not burn any more,
    /// and they regret it. They only look at it. Nothing speaks, nothing jumps out of the dark.
    /// </summary>
    [DefaultExecutionOrder(1100)]       // after the face has been put on, as in VillainMenu.cs
    public class RegretMenu : MonoBehaviour
    {
        const float Angle = 40f, Away = 1.16f, Eyes = 0.66f, Aim = 0.70f, Aside = 0.36f, Entering = MainMenuController.LaunchTime;

        WandererStage stage;
        MenuCamera menuCamera;
        Camera view;
        Ridge ridge;
        Material sky, earth;
        Transform globe;
        Light front, left, right;
        Volume grade;
        WandererBody body;
        VillainBody hands;
        float stoop, spin, entering = -1f;

        public bool On { get; private set; }

        /// <summary>The leaders died for their throne, and they are no villain any more.</summary>
        public static bool Holds(ExpeditionSave save) => save?.station != null && save.station.usurper && (save.standing?.Side ?? Alignment.Neutral) != Alignment.Villain;

        public static RegretMenu Begin(WandererStage stage, MenuCamera menuCamera)
        {
            var m = new GameObject("The Regretful Menu").AddComponent<RegretMenu>();
            m.stage = stage; m.menuCamera = menuCamera; m.view = menuCamera.GetComponent<Camera>();
            return m;
        }

        public void Turn(bool on, ExpeditionSave save)
        {
            if (on && globe == null) Build();
            if (on == On) return;
            On = on;
            entering = -1f;
            if (globe != null) globe.parent.gameObject.SetActive(on);
            if (grade != null) grade.enabled = on;
            if (on)
            {
                ridge.Hide(sky, new Color(0.040f, 0.052f, 0.078f), new Color(0.026f, 0.034f, 0.050f), new Color(0.030f, 0.040f, 0.055f), 0.3f);
                AudioDirector.Instance?.Haunt(Resources.Load<AudioClip>("Menu/Theme_Alone"), 0.55f);
            }
            else
            {
                ridge.Show();
                menuCamera.Held = null;
                if (hands != null) hands.Release();
                hands = null; body = null;
                if (stage != null) stage.Settle();
            }
        }

        /// <summary>The game begins: closer, to the world they hold.</summary>
        public void Enter() { if (On) entering = 0f; }

        void OnDestroy()
        {
            if (On && menuCamera != null) menuCamera.Held = null;
            if (sky != null) Destroy(sky);
            if (earth != null) Destroy(earth);
            if (grade != null && grade.profile != null) Destroy(grade.profile);
        }

        void Build()
        {
            ridge = new Ridge(stage);
            sky = new Material(Resources.Load<Material>("Menu/QuietSky"));
            sky.SetColor("_Dark", new Color(0.0022f, 0.0034f, 0.0070f, 1f));
            sky.SetColor("_Light", new Color(0.016f, 0.034f, 0.060f, 1f));
            earth = new Material(Resources.Load<Material>("Menu/EarthInHand"));
            var set = new GameObject("Regret").transform;
            set.SetParent(transform, false);
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(ball.GetComponent<Collider>());
            ball.name = "The Earth";
            globe = ball.transform;
            globe.SetParent(set, false);
            var skin = ball.GetComponent<MeshRenderer>();
            skin.sharedMaterial = earth;
            skin.shadowCastingMode = ShadowCastingMode.Off;
            // What light there is comes from the Earth, and from far away
            front = VillainMenu.Lamp("Earthlight", LightType.Point, new Color(0.50f, 0.72f, 1f), true, set);
            left = VillainMenu.Lamp("Cold Rim", LightType.Spot, new Color(0.52f, 0.68f, 1f), false, set);
            right = VillainMenu.Lamp("Dawn Rim", LightType.Spot, new Color(1f, 0.80f, 0.60f), false, set);

            grade = gameObject.AddComponent<Volume>();
            grade.isGlobal = true;
            grade.priority = 50f;
            grade.profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var edge = grade.profile.Add<Vignette>();
            edge.color.Override(new Color(0.01f, 0.015f, 0.03f));
            edge.smoothness.Override(0.6f);
            edge.intensity.Override(0.38f);
            grade.profile.Add<ColorAdjustments>().saturation.Override(-16f);
        }

        void Take()
        {
            if (body == stage.Body && hands != null || stage.Body == null) return;
            body = stage.Body;
            hands = VillainBody.Take(body);
            stoop = hands == null ? 0f : 1.5f * Mathf.Max(0f, Vector3.Dot(hands.HeadAt - body.transform.position, body.transform.forward) - 0.35f);
            if (hands != null) hands.Sorry = true;
        }

        void Update()
        {
            if (!On) return;
            Take();
            float tall = stage.Height, wide = Mathf.Tan(Angle * 0.5f * Mathf.Deg2Rad) * view.aspect, far = Away * tall + stoop, shift = Aside * wide * far, t = Time.unscaledTime, calm = GameSettings.ReducedMotion ? 0f : 1f;
            var ground = stage.transform.position;
            var eye = ground + new Vector3(-shift + 0.012f * tall * calm * Mathf.Sin(t * 0.21f), (Eyes + 0.006f * calm * Mathf.Sin(t * 0.17f + 1f)) * tall, -far);
            var look = Quaternion.LookRotation(ground + new Vector3(-shift, Aim * tall, 0f) - eye);
            stage.Snap(Mathf.Atan2(-shift, -far) * Mathf.Rad2Deg);
            if (hands != null) hands.Watcher = eye;
            if (entering >= 0f && hands != null)
            {
                entering += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                float k = Mathf.Clamp01(entering / Entering), e = k * k * (3f - 2f * k);
                eye = Vector3.Lerp(eye, hands.World - (hands.World - eye).normalized * (hands.Size * 1.5f), e);
                look = Quaternion.Slerp(look, Quaternion.LookRotation(hands.World - eye), e);
            }
            menuCamera.Held = (eye, look, Angle);
        }

        void LateUpdate()
        {
            if (!On) return;
            float tall = stage.Height, size = tall / 1.85f * (tall / 1.85f);
            var ground = stage.transform.position;
            globe.gameObject.SetActive(hands != null);
            if (hands != null)
            {
                spin += 7f * Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                globe.position = hands.World;
                globe.localScale = Vector3.one * (hands.Size * 2f);
                globe.rotation = Quaternion.Euler(0f, 0f, -23f) * Quaternion.Euler(0f, spin, 0f);
                front.transform.position = hands.World + stage.transform.forward * (hands.Size * 1.2f) + Vector3.up * (hands.Size * 0.3f);
                front.intensity = 0.62f * size;
            }
            var middle = ground + new Vector3(0f, 0.72f * tall, 0f);
            VillainMenu.Rim(left, ground + new Vector3(-1.6f, 2.6f, 2.2f) * (tall / 1.85f), middle, 15f * size);
            VillainMenu.Rim(right, ground + new Vector3(1.9f, 2.3f, 1.9f) * (tall / 1.85f), middle, 9f * size);
        }
    }
}
