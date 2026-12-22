using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Nostravector
{
    /// <summary>
    /// What a phone leaves out so that it keeps up and stays cool. Nothing here touches a computer. The shaders have their own
    /// shorter versions, marked NV_PHONE, and Editor/PhoneModels.cs gives every model simpler shapes for further away.
    /// </summary>
    public class PhoneGraphics : MonoBehaviour
    {
        /// <summary>In the list of renderers of every NV_ asset in Assets/Settings: the one without ambient occlusion.</summary>
        const int PhoneRenderer = 1;

        /// <summary>The lowest quality on a phone, where every scene keeps to the essentials.</summary>
        public static bool Sparing => Mobile.On && QualitySettings.GetQualityLevel() == 0;

        static readonly Pace pace = new Pace();
        static PhoneGraphics keeper;

        /// <summary>For the whole game, on a real phone only: in the Editor these would be written into the project's settings.</summary>
        public static void Begin(int quality)
        {
            QualitySettings.globalTextureMipmapLimit = quality == 0 ? 1 : 0;      // the menu alone holds the whole cast
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;   // where a texture asks for it, not everywhere
            QualitySettings.skinWeights = quality == 0 ? SkinWeights.TwoBones : SkinWeights.FourBones;
            QualitySettings.meshLodThreshold = quality == 0 ? 3 : quality == 1 ? 2 : 1;
            pace.Reset();
            Apply();
            if (keeper != null) return;
            keeper = new GameObject("Phone Graphics").AddComponent<PhoneGraphics>();
            DontDestroyOnLoad(keeper.gameObject);
            SceneManager.sceneLoaded += (_, _) => { pace.Reset(); Apply(); };
        }

        void Update()
        {
            // A screen that shows 60 pictures a second is not late for 120.
            int most = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value), wanted = GameSettings.FrameRate;
            if (most >= 30) wanted = Mathf.Min(wanted, most);
            if (wanted > 0 && pace.Feed(Time.unscaledDeltaTime, wanted)) Apply();
        }

        /// <summary>
        /// A phone always fills its own screen, which has more pixels than its graphics chip can shade. The world is drawn with fewer
        /// and the interface keeps them all.
        /// </summary>
        static void Apply()
        {
            Application.targetFrameRate = GameSettings.FrameRate > 0 ? Mathf.Min(GameSettings.FrameRate, pace.Limit) : GameSettings.FrameRate;
            int quality = QualitySettings.GetQualityLevel();
            float lines = quality == 0 ? 720f : quality == 1 ? 900f : 1080f, most = quality == 0 ? 0.75f : quality == 1 ? 0.9f : 1f;
            if (QualitySettings.renderPipeline is UniversalRenderPipelineAsset pipeline)
                pipeline.renderScale = Mathf.Clamp(Mathf.Min(lines / Mathf.Min(Screen.width, Screen.height), most) * pace.Share, 0.3f, 1f);
        }

        /// <summary>For one scene: its camera, its effects and its lamps. High quality keeps everything.</summary>
        public static void Lighten(VolumeProfile effects)
        {
            int quality = QualitySettings.GetQualityLevel();
            if (!Mobile.On || quality > 1) return;
            var view = Camera.main;
            if (view != null)
            {
                var data = view.GetUniversalAdditionalCameraData();
                data.SetRenderer(PhoneRenderer);
                data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                // Only the sea of clouds in the menu asks how far away things are.
                if (view.GetComponent<MenuCamera>() == null) data.requiresDepthOption = CameraOverrideOption.Off;
            }
            if (effects.TryGet(out Bloom bloom))
            {
                bloom.highQualityFiltering.Override(false);
                bloom.downscale.Override(BloomDownscaleMode.Quarter);
                bloom.maxIterations.Override(4);
            }
            if (effects.TryGet(out FilmGrain grain)) grain.active = false;
            if (quality > 0) return;
            // A lamp that shines all around needs six pictures for its shadows, every frame.
            foreach (var lamp in Resources.FindObjectsOfTypeAll<Light>())
                if (lamp.type == LightType.Point && lamp.gameObject.scene.IsValid()) lamp.shadows = LightShadows.None;
        }
    }
}
