using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Nostravector.EditorTools
{
    /// <summary>Builds the prologue (the Milky Way, Earth and Antarctica) and the ice the player walks on afterwards. Each runs by itself when its scene does not exist yet.</summary>
    public static partial class ProjectBuilder
    {
        const string PrologueScene = Root + "Scenes/Prologue.unity", FrontierScene = Root + "Scenes/Antarctica.unity";
        static readonly Vector3 TowardMoon = new Vector3(-0.55f, 0.42f, -0.72f);

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild prologue")]
        static void RebuildPrologueFromMenu()
        {
            if (EditorUtility.DisplayDialog("Rebuild prologue", "This recreates the prologue scene and its materials. Changes you made to them by hand are lost.", "Rebuild", "Cancel")
                && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                BuildPrologue();
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild prologue", true)]
        static bool CanRebuildPrologue() => CanRebuild();

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild Antarctica")]
        static void RebuildFrontierFromMenu()
        {
            if (EditorUtility.DisplayDialog("Rebuild Antarctica", "This recreates the scene the residents live in. Changes you made to it by hand are lost.", "Rebuild", "Cancel")
                && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                BuildFrontier();
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild Antarctica", true)]
        static bool CanRebuildFrontier() => CanRebuild() && File.Exists(Generated + "Prologue/PolarSky.mat");

        static void BuildPrologue()
        {
            ConfigurePrologueImports();
            BuildPrologueMaterials();
            BuildFadingProfile();
            AssetDatabase.SaveAssets();
            BuildBeside(PrologueScene, FillPrologue);
        }

        static void BuildFrontier() => BuildBeside(FrontierScene, FillFrontier);

        /// <summary>Works beside whatever scene is open, and goes back to it afterwards.</summary>
        static void BuildBeside(string path, System.Action fill)
        {
            var before = SceneManager.GetActiveScene();
            // Unity cannot open a second scene next to one that was never saved. An empty untitled one can simply go.
            bool beside = !string.IsNullOrEmpty(before.path);
            if (!beside && before.isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var open = SceneManager.GetSceneByPath(path);
            if (beside && open.isLoaded) beside = false;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, beside ? NewSceneMode.Additive : NewSceneMode.Single);
            SceneManager.SetActiveScene(scene);
            fill();
            Save(scene, path);
            if (beside)
            {
                SceneManager.SetActiveScene(before);
                EditorSceneManager.CloseScene(scene, true);
            }
            else if (File.Exists(MenuScene)) EditorSceneManager.OpenScene(MenuScene);
            ListScenes();
            AssetDatabase.SaveAssets();
        }

        static void ListScenes() =>
            EditorBuildSettings.scenes = new[] { MenuScene, PrologueScene, StationScene, FrontierScene, NightmareScene, SpaceScene, ExpeditionScene }.Where(File.Exists).Select(path => new EditorBuildSettingsScene(path, true)).ToArray();

        static void ConfigurePrologueImports()
        {
            const string art = "Art/Prologue/";
            Texture(art + "Galaxy_Map.png", t => { t.alphaSource = TextureImporterAlphaSource.FromInput; t.alphaIsTransparency = false; t.wrapMode = TextureWrapMode.Repeat; t.textureCompression = TextureImporterCompression.CompressedHQ; });
            Texture(art + "Earth_Day.jpg", t => { t.maxTextureSize = 4096; t.textureCompression = TextureImporterCompression.CompressedHQ; });
            Texture(art + "Earth_Detail.jpg", t => { t.maxTextureSize = 4096; t.sRGBTexture = false; t.textureCompression = TextureImporterCompression.CompressedHQ; });
            Texture(art + "Frost.png", t => { t.alphaIsTransparency = true; t.wrapMode = TextureWrapMode.Clamp; t.npotScale = TextureImporterNPOTScale.None; t.mipmapEnabled = false; });

            var wind = (AudioImporter)AssetImporter.GetAtPath(Root + "Audio/Prologue/Wind.wav");
            var sample = wind.defaultSampleSettings;
            sample.loadType = AudioClipLoadType.CompressedInMemory;
            sample.compressionFormat = AudioCompressionFormat.Vorbis;
            sample.quality = 0.7f;
            wind.defaultSampleSettings = sample;
            wind.SaveAndReimport();
        }

        static void BuildPrologueMaterials()
        {
            var galaxy = NewMaterial("Nostravector/Galaxy");
            galaxy.SetTexture("_Map", Load<Texture2D>("Art/Prologue/Galaxy_Map.png"));
            var earth = NewMaterial("Nostravector/Earth");
            earth.SetTexture("_Day", Load<Texture2D>("Art/Prologue/Earth_Day.jpg"));
            earth.SetTexture("_Detail", Load<Texture2D>("Art/Prologue/Earth_Detail.jpg"));
            earth.SetVector("_Sun", new Vector3(0.74f, -0.22f, -0.58f).normalized);
            var stars = NewMaterial("Nostravector/Glow");
            stars.SetFloat("_Points", 1f);
            stars.SetFloat("_ZTest", (float)CompareFunction.Always);
            stars.SetColor("_Color", new Color(1.1f, 1.1f, 1.1f));
            stars.renderQueue = 2950;           // after the galaxy, before Earth is ever shown
            var halo = NewMaterial("Nostravector/Glow");
            halo.SetColor("_Color", new Color(0.60f, 0.33f, 0.145f));
            halo.SetFloat("_Core", 9f);
            halo.renderQueue = 3030;
            var space = NewMaterial("Nostravector/Sky");
            space.SetColor("_Band", Color.black);
            space.SetColor("_Zenith", new Color(0.0035f, 0.0050f, 0.0095f));
            space.SetColor("_Horizon", new Color(0.0040f, 0.0060f, 0.0110f));
            space.SetFloat("_Stars", 1.4f);
            var mountain = NewMaterial("Nostravector/Snow");
            mountain.SetFloat("_Rocky", 1f);
            var iron = NewMaterial("Universal Render Pipeline/Lit");
            iron.SetColor("_BaseColor", new Color(0.05f, 0.055f, 0.065f));
            iron.SetFloat("_Metallic", 0.7f);
            iron.SetFloat("_Smoothness", 0.45f);
            var flame = NewMaterial("Universal Render Pipeline/Unlit");
            flame.SetColor("_BaseColor", new Color(1.15f, 0.683f, 0.305f));

            foreach (var (material, name) in new[]
            {
                (galaxy, "Galaxy"), (earth, "Earth"), (stars, "Stars"), (halo, "LanternGlow"), (space, "SpaceSky"), (mountain, "Mountain"), (iron, "LanternIron"), (flame, "LanternFlame"),
                (NewMaterial("Nostravector/Snow"), "Snow"), (NewMaterial("Nostravector/Polar Sky"), "PolarSky"), (NewMaterial("Nostravector/Blizzard"), "Blizzard"), (NewMaterial("Nostravector/Snow Veil"), "SnowVeil")
            })
                Store(material, $"Prologue/{name}.mat");
        }

        /// <summary>What a freezing person sees: out of focus, drained and closing in. The director raises its weight.</summary>
        static void BuildFadingProfile()
        {
            string path = Generated + "Prologue/FadingSight.asset";
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            var focus = Add<DepthOfField>(profile);
            focus.mode.Override(DepthOfFieldMode.Gaussian);
            focus.gaussianStart.Override(0f);
            focus.gaussianEnd.Override(0.2f);
            focus.gaussianMaxRadius.Override(1.5f);
            focus.highQualitySampling.Override(true);
            var vignette = Add<Vignette>(profile);
            vignette.intensity.Override(0.60f);
            vignette.smoothness.Override(0.6f);
            Add<ColorAdjustments>(profile).saturation.Override(-34f);
            EditorUtility.SetDirty(profile);
        }

        static void FillPrologue()
        {
            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");

            var (moon, air) = NightLight(M("SpaceSky"), 1f);

            // Space. Both are drawn around the camera; the object says where they are and how big.
            var space = new GameObject("Space");
            var galaxy = Render("Milky Way", cube, M("Galaxy"), Vector3.zero, Vector3.one * 1000f);
            var stars = Render("Stars", null, M("Stars"), Vector3.zero, Vector3.one * 1000f);
            var earth = Render("Earth", cube, M("Earth"), Vector3.zero, Vector3.one * 100f);
            galaxy.transform.SetParent(space.transform);
            stars.transform.SetParent(galaxy.transform);
            earth.transform.SetParent(space.transform);

            var (ice, field, flakes, veils, lantern, flame) = Ice();
            var suit = NewLight("Suit Light", LightType.Point, new Color(0.70f, 0.86f, 1f), 0.30f, 2.5f);
            suit.transform.SetParent(ice.transform);

            var camera = NightCamera();
            var fading = new GameObject("Fading Sight").AddComponent<Volume>();
            fading.isGlobal = true;
            fading.priority = 1f;
            fading.weight = 0f;
            fading.sharedProfile = Load<VolumeProfile>("Settings/Prologue/FadingSight.asset");

            SceneSound();

            var director = NewUi("UI/Prologue.uxml").AddComponent<PrologueDirector>();
            Set(director, "view", camera); Set(director, "air", air); Set(director, "moon", moon); Set(director, "fading", fading);
            Set(director, "catalog", Load<SpeciesCatalog>("Data/SpeciesCatalog.asset"));
            Set(director, "space", space); Set(director, "galaxy", galaxy.transform); Set(director, "earth", earth.transform);
            Set(director, "stars", stars.GetComponent<MeshFilter>()); Set(director, "spaceSky", M("SpaceSky"));
            Set(director, "ice", ice); Set(director, "field", field); Set(director, "polarSky", M("PolarSky"));
            Set(director, "flakes", flakes.GetComponent<MeshFilter>()); Set(director, "veils", veils.GetComponent<MeshFilter>());
            Set(director, "lantern", lantern); Set(director, "lanternLight", flame); Set(director, "suitLight", suit);
            foreach (var clip in new[] { "Wind", "Heart", "Snowfall", "Alarm", "Plunge", "Step" }) Set(director, clip.ToLowerInvariant(), Load<AudioClip>($"Audio/Prologue/{clip}.wav"));
            SetVoices(director, "openingVoices", "Opening");
            SetVoices(director, "jamesVoices", "James");
        }

        static Material M(string name) => Load<Material>($"Settings/Prologue/{name}.mat");

        static (Light moon, Atmosphere air) NightLight(Material sky, float ambient)
        {
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.105f, 0.135f, 0.200f) * ambient;
            RenderSettings.ambientEquatorColor = new Color(0.070f, 0.084f, 0.115f) * ambient;
            RenderSettings.ambientGroundColor = new Color(0.034f, 0.038f, 0.050f) * ambient;
            RenderSettings.fog = false;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;    // the space sky, not a bright default
            RenderSettings.reflectionIntensity = 0.4f;

            var moon = NewLight("Moon", LightType.Directional, new Color(0.62f, 0.76f, 1f), 1.15f, 0f);
            moon.shadows = LightShadows.Soft;
            moon.transform.rotation = Quaternion.LookRotation(-TowardMoon);
            RenderSettings.sun = moon;
            var air = new GameObject("Atmosphere").AddComponent<Atmosphere>();
            air.towardStar = TowardMoon.normalized;
            air.density = 0f;
            return (moon, air);
        }

        /// <summary>The plateau, the mountains, the blowing snow and a lantern.</summary>
        static (GameObject ice, IceField field, GameObject flakes, GameObject veils, Transform lantern, Light flame) Ice()
        {
            var quad = Load<Mesh>("Settings/FacingQuad.asset");
            var ice = new GameObject("Antarctica");
            var ground = Render("Ice Field", null, M("Snow"), Vector3.zero, Vector3.one);
            ground.transform.SetParent(ice.transform);
            var field = ground.AddComponent<IceField>();
            Set(field, "heights", Load<TextAsset>("Art/Prologue/IceField.bytes"));
            var range = Render("Mountains", null, M("Mountain"), Vector3.zero, Vector3.one);
            range.transform.SetParent(ice.transform);
            range.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            Set(range.AddComponent<IceField>(), "heights", Load<TextAsset>("Art/Prologue/Mountains.bytes"));
            var flakes = Render("Blowing Snow", null, M("Blizzard"), Vector3.zero, Vector3.one);
            var veils = Render("Snow Veils", null, M("SnowVeil"), Vector3.zero, Vector3.one);
            flakes.transform.SetParent(ice.transform);
            veils.transform.SetParent(ice.transform);

            var lantern = new GameObject("Lantern").transform;
            lantern.SetParent(ice.transform);
            Primitive(PrimitiveType.Cylinder, "Base", lantern, M("LanternIron"), new Vector3(0f, -0.085f, 0f), new Vector3(0.115f, 0.018f, 0.115f));
            Primitive(PrimitiveType.Cylinder, "Cap", lantern, M("LanternIron"), new Vector3(0f, 0.085f, 0f), new Vector3(0.105f, 0.018f, 0.105f));
            for (int i = 0; i < 4; i++)
                Primitive(PrimitiveType.Cylinder, "Bar", lantern, M("LanternIron"), Quaternion.Euler(0f, 45f + i * 90f, 0f) * new Vector3(0.048f, 0f, 0f), new Vector3(0.008f, 0.08f, 0.008f));
            Primitive(PrimitiveType.Sphere, "Flame", lantern, M("LanternFlame"), Vector3.zero, new Vector3(0.045f, 0.075f, 0.045f));
            Render("Glow", quad, M("LanternGlow"), Vector3.zero, Vector3.one * 0.55f).transform.SetParent(lantern);
            var flame = NewLight("Lantern Light", LightType.Point, new Color(1f, 0.60f, 0.30f), 2.1f, 9f);
            flame.transform.SetParent(lantern);
            return (ice, field, flakes, veils, lantern, flame);
        }

        static Camera NightCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 9000f;
            camera.backgroundColor = Palette.Void;
            var data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            data.dithering = true;
            var grade = new GameObject("Grade").AddComponent<Volume>();
            grade.isGlobal = true;
            grade.sharedProfile = Load<VolumeProfile>("Settings/MenuGrade.asset");
            grade.gameObject.AddComponent<DisplayCalibration>();
            return camera;
        }

        /// <summary>The music of the open world and the prologue.</summary>
        static void Score(AudioDirector audio)
        {
            Set(audio, "music", Load<AudioClip>("Audio/Antarctica_1.mp3"));
            Set(audio, "others", new Object[] { Load<AudioClip>("Audio/Antarctica_2.mp3"), Load<AudioClip>("Audio/Antarctica_3.mp3"), Load<AudioClip>("Audio/Antarctica_4.mp3") });
        }

        /// <summary>So a scene also has its sound when it is played on its own. Coming from the menu, the menu's director stays.</summary>
        /// <param name="indoors">The research station has a song of its own.</param>
        static void SceneSound(bool indoors = false)
        {
            var audio = new GameObject("Audio Director").AddComponent<AudioDirector>();
            if (indoors) { Set(audio, "music", Load<AudioClip>("Audio/Music_Menu.wav")); Set(audio, "musicLevel", 0.62f); }
            else Score(audio);
            foreach (var cue in new[] { "Hover", "Confirm", "Back", "Adjust", "Launch" }) Set(audio, cue.ToLowerInvariant(), Load<AudioClip>($"Audio/UI_{cue}.wav"));
        }

        /// <summary>A calm night on the same ice, with a lantern to gather round. The residents and the player arrive when it runs.</summary>
        static void FillFrontier()
        {
            var (moon, air) = NightLight(M("PolarSky"), 1.7f);
            var (_, field, flakes, veils, lantern, flame) = Ice();
            flame.intensity = 3.2f;
            flame.range = 12f;
            var suit = NewLight("Suit Light", LightType.Point, new Color(0.70f, 0.86f, 1f), 0.45f, 3f);
            var camera = NightCamera();
            SceneSound();

            var director = NewUi("UI/Frontier.uxml").AddComponent<FrontierDirector>();
            Set(director, "view", camera); Set(director, "air", air); Set(director, "moon", moon);
            Set(director, "catalog", Load<SpeciesCatalog>("Data/SpeciesCatalog.asset")); Set(director, "field", field);
            Set(director, "flakes", flakes.GetComponent<MeshFilter>()); Set(director, "veils", veils.GetComponent<MeshFilter>());
            Set(director, "lantern", lantern); Set(director, "lanternLight", flame); Set(director, "suitLight", suit);
            Set(director, "wind", Load<AudioClip>("Audio/Prologue/Wind.wav")); Set(director, "step", Load<AudioClip>("Audio/Prologue/Step.wav"));
        }

        static void SetVoices(Object target, string field, string file)
        {
            var so = new SerializedObject(target);
            var list = so.FindProperty(field);
            list.arraySize = 5;
            for (int i = 0; i < 5; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = Load<AudioClip>($"Audio/Prologue/{file}_{i + 1}.mp3");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static Light NewLight(string name, LightType type, Color colour, float intensity, float range)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.type = type;
            light.color = colour;
            light.intensity = intensity;
            if (type != LightType.Directional) light.range = range;
            return light;
        }

        static void Primitive(PrimitiveType type, string name, Transform parent, Material material, Vector3 position, Vector3 scale)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            var view = part.GetComponent<MeshRenderer>();
            view.sharedMaterial = material;
            view.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}
