using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector.EditorTools
{
    /// <summary>Builds the research station and the dream. Runs by itself when the scene does not exist yet.</summary>
    public static partial class ProjectBuilder
    {
        const string StationScene = Root + "Scenes/Station.unity";
        static readonly string[] Leaders = { "DariusAncin", "Vishara", "HakChompjak", "AmGrek", "TimpurIV", "Tyrotaronus" };   // in the order of the Species list; later species name theirs in Species.json

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild research station")]
        static void RebuildStationFromMenu()
        {
            if (EditorUtility.DisplayDialog("Rebuild research station", "This recreates the research station scene and its materials. Changes you made to them by hand are lost.", "Rebuild", "Cancel")
                && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                BuildStation();
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild research station", true)]
        static bool CanRebuildStation() => CanRebuild() && File.Exists(Generated + "Prologue/SpaceSky.mat");

        static void BuildStation()
        {
            ConfigureStationImports();
            BuildStationMaterials();
            AssetDatabase.SaveAssets();
            BuildBeside(StationScene, FillStation);
        }

        static void ConfigureStationImports()
        {
            const string art = "Art/Station/";
            foreach (string part in new[] { "Shell", "Props" })
            {
                Texture($"{art}{part}_BaseColor.jpg", t => { t.maxTextureSize = 4096; t.anisoLevel = 6; t.textureCompression = TextureImporterCompression.CompressedHQ; });
                Texture($"{art}{part}_Surface.png", t => { t.maxTextureSize = 4096; t.sRGBTexture = false; t.alphaSource = TextureImporterAlphaSource.FromInput; t.alphaIsTransparency = false; t.textureCompression = TextureImporterCompression.CompressedHQ; });
                Texture($"{art}{part}_Normal.png", t => { t.maxTextureSize = 4096; t.textureType = TextureImporterType.NormalMap; });
            }
            foreach (string glow in new[] { "Heater", "Window", "Screen" }) Texture($"{art}Glow_{glow}.jpg", t => t.wrapMode = TextureWrapMode.Clamp);
            Model(art + "Station.fbx", ModelImporterAnimationType.None);
            // StationStorm.cs cuts a hole into its floor
            var station = (ModelImporter)AssetImporter.GetAtPath(Root + art + "Station.fbx");
            if (!station.isReadable) { station.isReadable = true; station.SaveAndReimport(); }
        }

        static void BuildStationMaterials()
        {
            foreach (string part in new[] { "Shell", "Props" })
            {
                var material = NewMaterial("Universal Render Pipeline/Lit");
                material.SetTexture("_BaseMap", Load<Texture2D>($"Art/Station/{part}_BaseColor.jpg"));
                material.SetTexture("_MetallicGlossMap", Load<Texture2D>($"Art/Station/{part}_Surface.png"));
                material.SetTexture("_OcclusionMap", Load<Texture2D>($"Art/Station/{part}_Surface.png"));
                material.SetTexture("_BumpMap", Load<Texture2D>($"Art/Station/{part}_Normal.png"));
                material.SetFloat("_Smoothness", 1f);
                material.SetFloat("_OcclusionStrength", 1f);
                foreach (string keyword in new[] { "_METALLICSPECGLOSSMAP", "_NORMALMAP", "_OCCLUSIONMAP" }) material.EnableKeyword(keyword);
                Store(material, $"Station/{part}.mat");
            }
            foreach (var (name, map, colour) in new[]
            {
                ("Heater", "Heater", new Color(1.15f, 1.15f, 1.15f)), ("Window", "Window", new Color(0.62f, 0.70f, 0.80f)), ("Screen", "Screen", new Color(1.15f, 1.15f, 1.15f)),
                ("Lamp", null, new Color(0.964f, 1.057f, 1.15f)), ("Doorway", null, new Color(0.408f, 0.779f, 1.15f)), ("Radio", null, new Color(1.15f, 0.127f, 0.08f)), ("Outside", "Window", new Color(0.91f, 1.006f, 1.15f)),
                ("Ring", null, new Color(0.625f, 0.51f, 1.15f)), ("OuterRing", null, new Color(0.22f, 0.42f, 0.62f))
            })
            {
                var glow = NewMaterial("Universal Render Pipeline/Unlit");
                if (map != null) glow.SetTexture("_BaseMap", Load<Texture2D>($"Art/Station/Glow_{map}.jpg"));
                glow.SetColor("_BaseColor", colour);
                glow.SetFloat("_Cull", (float)CullMode.Off);
                Store(glow, $"Station/Glow_{name}.mat");
            }
            var floor = NewMaterial("Universal Render Pipeline/Lit");
            floor.SetColor("_BaseColor", new Color(0.030f, 0.028f, 0.060f));
            floor.SetFloat("_Metallic", 0.55f);
            floor.SetFloat("_Smoothness", 0.70f);
            Store(floor, "Station/DreamFloor.mat");
        }

        static Material StationMaterial(string name) => Load<Material>($"Settings/Station/{name}.mat");

        static void FillStation()
        {
            RenderSettings.skybox = M("SpaceSky");
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.105f, 0.112f, 0.128f);
            RenderSettings.ambientEquatorColor = new Color(0.095f, 0.094f, 0.098f);
            RenderSettings.ambientGroundColor = new Color(0.062f, 0.055f, 0.050f);
            RenderSettings.fog = false;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.reflectionIntensity = 0.7f;

            var room = new GameObject("Research Station");
            var model = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>("Art/Station/Station.fbx"));
            model.transform.SetParent(room.transform, false);
            Transform door = null;
            Renderer radio = null;
            foreach (var part in model.GetComponentsInChildren<MeshRenderer>(true))
            {
                string name = part.name;
                if (name == "Door") door = part.transform;
                if (name == "Glow_Radio") radio = part;
                bool glows = name.StartsWith("Glow_");
                part.sharedMaterial = StationMaterial(!glows ? (name == "Shell" ? "Shell" : "Props") : name.StartsWith("Glow_Lamp") ? "Glow_Lamp" : name == "Glow_Porthole" ? "Glow_Window" : name);
                part.shadowCastingMode = glows ? ShadowCastingMode.Off : ShadowCastingMode.On;
            }
            // The glass turns with the door it is in.
            foreach (var glass in model.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Glow_Porthole").ToArray())
            {
                PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                glass.SetParent(door, true);
            }

            Light Lamp(string name, Vector3 position, Color colour, float intensity, float range, bool shadows)
            {
                var light = NewLight(name, LightType.Point, colour, intensity, range);
                light.transform.SetParent(room.transform);
                light.transform.position = position;
                light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
                light.shadowBias = 0.03f;
                light.shadowNormalBias = 0.3f;
                return light;
            }
            Lamp("Bunk Room Lamp", new Vector3(-3.5f, 2.45f, 0f), new Color(0.80f, 0.90f, 1f), 3.4f, 8f, true);
            Lamp("Common Room Lamp", new Vector3(3.5f, 2.45f, 0f), new Color(0.80f, 0.90f, 1f), 4.2f, 8f, true);
            var heat = Lamp("Heater Glow", new Vector3(-3.4f, 0.55f, -2.05f), new Color(1f, 0.50f, 0.20f), 5.2f, 7f, false);
            var screen = Lamp("Screen Glow", new Vector3(3.95f, 1.25f, -2.35f), new Color(0.40f, 0.85f, 1f), 0.9f, 3.5f, false);
            var cold = Lamp("Open Hatch", new Vector3(6.75f, 1.45f, 0f), new Color(0.76f, 0.88f, 1f), 7f, 7f, false);
            cold.enabled = false;

            var probe = new GameObject("Station Reflections").AddComponent<ReflectionProbe>();
            probe.transform.SetParent(room.transform);
            probe.transform.position = new Vector3(0.9f, 1.5f, 0f);
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.size = new Vector3(14f, 3f, 6f);
            probe.center = new Vector3(-0.9f, 0f, 0f);
            probe.boxProjection = true;
            probe.resolution = 256;
            probe.hdr = true;

            var air = new GameObject("Atmosphere").AddComponent<Atmosphere>();
            air.density = 0f;

            var (dream, ring, outer) = Dream();
            var camera = NightCamera();
            camera.nearClipPlane = 0.05f;
            SceneSound(true);

            var director = NewUi("UI/Station.uxml").AddComponent<StationDirector>();
            Set(director, "view", camera); Set(director, "catalog", Load<SpeciesCatalog>("Data/SpeciesCatalog.asset"));
            Set(director, "room", room); Set(director, "door", door); Set(director, "radioLight", radio);
            Set(director, "heat", heat); Set(director, "screenLight", screen); Set(director, "cold", cold);
            Set(director, "dream", dream); Set(director, "ring", ring); Set(director, "outerRing", outer);
            foreach (var clip in new[] { "Wind", "Step", "Heart", "Alarm" }) Set(director, clip.ToLowerInvariant(), Load<AudioClip>($"Audio/Prologue/{clip}.wav"));
            Set(director, "leaders", Leaders.Select(name => (Object)Load<GameObject>($"Prefabs/Cast/{name}.prefab").GetComponent<WandererBody>()).ToArray());
            Set(director, "jamesVoices", Enumerable.Range(1, 3).Select(i => (Object)Load<AudioClip>($"Audio/Station/James_{i}.mp3")).ToArray());
            Set(director, "dreamVoices", System.Enum.GetNames(typeof(Species)).Take(Leaders.Length).SelectMany(s => Enumerable.Range(1, 5).Select(i => (Object)Load<AudioClip>($"Audio/Station/Dream_{s}_{i}.mp3"))).ToArray());
        }

        /// <summary>A dark mirror of a floor, two rings of light, and whoever comes to speak. It stands far below the station.</summary>
        static (GameObject dream, Transform ring, Transform outer) Dream()
        {
            var dream = new GameObject("Dream");
            Primitive(PrimitiveType.Cylinder, "Floor", dream.transform, StationMaterial("DreamFloor"), new Vector3(0f, -0.05f, 0f), new Vector3(60f, 0.05f, 60f));
            Transform Ring(string name, float radius, float width, string material)
            {
                var ring = Render(name, Store(Annulus(radius, width), $"Station/{name.Replace(" ", "")}.asset"), StationMaterial(material), Vector3.zero, Vector3.one);
                ring.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                ring.transform.SetParent(dream.transform, false);
                ring.transform.localPosition = new Vector3(0f, 0.012f, 0f);
                return ring.transform;
            }
            var inner = Ring("Dream Ring", 1.2f, 0.022f, "Glow_Ring");
            var outer = Ring("Dream Outer Ring", 1.92f, 0.034f, "Glow_OuterRing");

            Light Beam(string name, LightType type, Vector3 position, Vector3 towards, Color colour, float intensity, float range, float angle)
            {
                var light = NewLight(name, type, colour, intensity, range);
                light.transform.SetParent(dream.transform, false);
                light.transform.localPosition = position;
                light.transform.localRotation = Quaternion.LookRotation(towards - position);
                if (type == LightType.Spot) { light.spotAngle = angle; light.innerSpotAngle = angle * 0.45f; }
                return light;
            }
            Beam("Dream Key", LightType.Spot, new Vector3(1.9f, 3.9f, 3.9f), new Vector3(0f, 1.3f, 0f), new Color(0.88f, 0.84f, 1f), 42f, 11f, 48f).shadows = LightShadows.Soft;
            Beam("Dream Rim Left", LightType.Spot, new Vector3(-2.6f, 3.3f, -3.0f), new Vector3(0f, 1.4f, 0f), new Color(0.46f, 0.80f, 1f), 48f, 10f, 52f);
            Beam("Dream Rim Right", LightType.Spot, new Vector3(2.8f, 2.9f, -2.6f), new Vector3(0f, 1.3f, 0f), new Color(0.62f, 0.46f, 1f), 40f, 10f, 52f);

            var motes = new GameObject("Dream Motes").AddComponent<ParticleSystem>();
            motes.transform.SetParent(dream.transform, false);
            motes.transform.localPosition = new Vector3(0f, 3f, 0f);
            var main = motes.main;
            main.loop = main.prewarm = true;
            main.startLifetime = 14f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.030f);
            main.startColor = new Color(0.81f, 0.77f, 1f, 0.75f);
            main.maxParticles = 700;
            var emission = motes.emission;
            emission.rateOverTime = 45f;
            var shape = motes.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(14f, 7f, 14f);
            var drift = motes.velocityOverLifetime;
            drift.enabled = true;
            drift.x = drift.z = new ParticleSystem.MinMaxCurve(-0.03f, 0.03f);
            drift.y = new ParticleSystem.MinMaxCurve(0.08f, 0.26f);
            motes.GetComponent<ParticleSystemRenderer>().sharedMaterial = Load<Material>("Settings/Mote.mat");

            dream.transform.position = new Vector3(0f, -200f, 0f);
            return (dream, inner, outer);
        }

        /// <summary>A flat ring lying on the floor.</summary>
        static Mesh Annulus(float radius, float width)
        {
            const int n = 160;
            var points = new Vector3[n * 2];
            var normals = new Vector3[n * 2];
            var triangles = new int[n * 6];
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n;
                var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                points[i * 2] = way * (radius - width * 0.5f);
                points[i * 2 + 1] = way * (radius + width * 0.5f);
                normals[i * 2] = normals[i * 2 + 1] = Vector3.up;
                int next = (i + 1) % n;
                new[] { i * 2, i * 2 + 1, next * 2 + 1, i * 2, next * 2 + 1, next * 2 }.CopyTo(triangles, i * 6);
            }
            var mesh = new Mesh { name = "Ring", vertices = points, normals = normals, triangles = triangles };
            mesh.RecalculateBounds();
            return mesh;
        }

        static void Set(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            var list = so.FindProperty(field);
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
