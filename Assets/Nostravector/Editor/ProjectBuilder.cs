using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// Assembles materials and scenes from the source assets. Runs once by itself when the project is
    /// first opened; afterwards the scenes are ordinary scenes and can be edited by hand.
    /// Tools > Nostravector > Rebuild scenes starts over.
    /// </summary>
    public static partial class ProjectBuilder
    {
        const string Root = "Assets/Nostravector/";
        const string MenuScene = Root + "Scenes/MainMenu.unity";
        const string ExpeditionScene = Root + "Scenes/Expedition.unity";
        const string Generated = Root + "Settings/";

        static readonly Vector3 PlanetCenter = new Vector3(930f, 215f, 4000f);
        const float PlanetRadius = 850f;
        static readonly Vector3 StarOnDisc = new Vector3(-0.62f, 0.40f, -0.67f);

        [InitializeOnLoadMethod]
        static void BuildOnFirstOpen()
        {
            busyUntil = EditorApplication.timeSinceStartup + 1.0;
            EditorApplication.update += BuildWhenIdle;
        }

        static double busyUntil;

        static void BuildWhenIdle()
        {
            // In the moment Play mode stops, components still wake up when they are added. Give the Editor a second to settle.
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) busyUntil = EditorApplication.timeSinceStartup + 1.0;
            if (EditorApplication.timeSinceStartup < busyUntil) return;
            EditorApplication.update -= BuildWhenIdle;
            if (!File.Exists(MenuScene)) { Build(); return; }

            // So did the playable species. A new one needs its body before anything else looks for it.
            var wanted = JsonUtility.FromJson<SpeciesFile>(Load<TextAsset>("Data/Species.json").text).species;
            var known = AssetDatabase.LoadAssetAtPath<SpeciesCatalog>(Root + "Data/SpeciesCatalog.asset").entries;
            if (wanted.Any(s => !known.Any(e => e.species.ToString() == s.id && e.male != null && e.male.IsWhole))) RebuildSpecies();

            // The story characters came in without the Editor. Put them together if one is new, or if this version of Unity reads their models differently.
            var files = AssetDatabase.LoadAssetAtPath<Nostrapedia>(Root + "Data/Nostrapedia.asset");
            int whole = files == null ? -1 : files.sections.Sum(s => s.entries.Count(e => e.body != null && e.body.IsWhole));
            var cast = ReadCast().sections.SelectMany(s => s.entries).ToArray();
            if (whole != cast.Count(e => !string.IsNullOrEmpty(e.model)) || cast.Any(HasNewArt) || cast.Any(e => !string.IsNullOrEmpty(e.cape) && !files.sections.SelectMany(s => s.entries).First(f => f.id == e.id).body.HasCape)) RebuildCast();

            // The same goes for the capes and the human wardrobe.
            var bodies = AssetDatabase.LoadAssetAtPath<SpeciesCatalog>(Root + "Data/SpeciesCatalog.asset").entries.SelectMany(e => new[] { e.male, e.female }).Where(b => b != null);
            if (bodies.Any(b => CapeFor(b.name) != null && !b.HasCape) || !WardrobesAreWhole()) RebuildSpecies();

            if (War.Any(w => !WarIsWhole(w.model))) BuildWar(true);

            if (!File.Exists(PrologueScene)) BuildPrologue();
            if (!File.Exists(FrontierScene)) BuildFrontier();
            if (!File.Exists(StationScene) && AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Art/Station/Station.fbx") != null) BuildStation();
            if (!File.Exists(NightmareScene) && File.Exists(Generated + "Prologue/SpaceSky.mat")) BuildNightmare();
            if (!File.Exists(SpaceScene) && File.Exists(Generated + "Prologue/SpaceSky.mat")) BuildSpace();
        }

        /// <summary>A model that came with a normal map after its material was made.</summary>
        static bool HasNewArt(CastEntry e)
        {
            if (string.IsNullOrEmpty(e.model) || !File.Exists($"{Root}Art/Cast/{e.model}_Normal.png")) return false;
            var paint = AssetDatabase.LoadAssetAtPath<Material>($"{Generated}Cast/{e.model}.mat");
            return paint != null && paint.GetTexture("_BumpMap") == null;
        }

        static bool WardrobesAreWhole()
        {
            var entries = AssetDatabase.LoadAssetAtPath<SpeciesCatalog>(Root + "Data/SpeciesCatalog.asset").entries;
            var file = JsonUtility.FromJson<SpeciesFile>(Load<TextAsset>("Data/Species.json").text);
            foreach (var data in file.species)
            {
                var entry = entries.First(e => e.species.ToString() == data.id);
                foreach (var (wanted, built) in new[] { (data.maleWardrobe, entry.maleWardrobe), (data.femaleWardrobe, entry.femaleWardrobe) })
                {
                    if (built.outfits.Length != (wanted?.outfits?.Length ?? 0) || !built.IsWhole) return false;
                    if (built.faces.Length != (wanted?.faces?.Length ?? 0) || built.hair.Length != (wanted?.hair?.Length ?? 0)) return false;
                    for (int i = 0; i < built.faces.Length; i++)
                        if (built.faces[i].name != wanted.faces[i].name || built.faces[i].HasBeard == string.IsNullOrEmpty(wanted.faces[i].shaven)) return false;
                    for (int i = 0; i < built.outfits.Length; i++)
                        if (built.outfits[i].name != wanted.outfits[i].name || CapeFor(string.IsNullOrEmpty(wanted.outfits[i].cape) ? wanted.outfits[i].model : wanted.outfits[i].cape) != null && !built.outfits[i].body.HasCape) return false;
                }
            }
            return true;
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild Nostrapedia")]
        static void RebuildCast()
        {
            ConfigureImports("Art/Cast/");
            ConfigureImports("Art/Cape/");
            BuildCast();
            AssetDatabase.SaveAssets();
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild species")]
        static void RebuildSpecies()
        {
            ConfigureImports("Art/Character/");
            ConfigureImports("Art/Cape/");
            ConfigureImports("Art/Human/");
            BuildSpecies();
            AssetDatabase.SaveAssets();
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild scenes")]
        static void RebuildFromMenu()
        {
            if (EditorUtility.DisplayDialog("Rebuild scenes", "This recreates the main menu, expedition, prologue and Antarctica scenes and their materials. Changes you made to them by hand are lost.", "Rebuild", "Cancel"))
                Build();
        }

        // In Play mode, components wake up before their fields are filled in, and scenes cannot be created. The menu items are greyed out until it stops.
        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild Nostrapedia", true)]
        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild species", true)]
        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild scenes", true)]
        static bool CanRebuild() => !EditorApplication.isPlayingOrWillChangePlaymode;

        public static void Build()
        {
            ConfigureImports("Art/Character/");
            ConfigureImports("Art/Cast/");
            ConfigureImports("Art/Cape/");
            ConfigureImports("Art/Human/");
            ConfigureSharedImports();
            BuildMaterials();
            BuildProfile();
            BuildPanel();
            BuildSpecies();
            BuildCast();
            AssetDatabase.SaveAssets();

            BuildExpedition();
            BuildMenu();
            BuildPrologue();
            BuildFrontier();
            BuildStation();
            BuildNightmare();
            BuildSpace();
            AssetDatabase.SaveAssets();
        }

        // ------------------------------------------------------------ imports

        static void ConfigureImports(string folder)
        {
            foreach (string path in Directory.GetFiles(Root + folder))
            {
                if (path.EndsWith(".meta")) continue;
                string file = folder + Path.GetFileName(path);
                if (file.EndsWith("_Normal.png")) Texture(file, t => t.textureType = TextureImporterType.NormalMap);
                else if (file.EndsWith("_Mask.png") || file.EndsWith("_Surface.png"))
                    Texture(file, t => { t.sRGBTexture = false; t.alphaSource = TextureImporterAlphaSource.FromInput; t.alphaIsTransparency = false; t.textureCompression = TextureImporterCompression.CompressedHQ; });
                else if (file.Contains("_BaseColor.")) Texture(file, t => t.textureCompression = TextureImporterCompression.CompressedHQ);
                else if (file.EndsWith(".fbx")) Model(file, folder == "Art/Cape/" || file.EndsWith("/Heads.fbx") || file.EndsWith("/HeadsFine.fbx") || file.EndsWith("/Rifles.fbx") ? ModelImporterAnimationType.None : ModelImporterAnimationType.Generic);
            }
        }

        static void ConfigureSharedImports()
        {
            Texture("Art/Environment/Rock_Normal.png", t => { t.textureType = TextureImporterType.NormalMap; t.anisoLevel = 8; });
            Texture("Art/Environment/Rock_Mask.png", t => { t.sRGBTexture = false; t.alphaSource = TextureImporterAlphaSource.FromInput; t.anisoLevel = 4; });
            Texture("Art/Environment/Cloud_Noise.png", t => { t.sRGBTexture = false; t.textureCompression = TextureImporterCompression.CompressedHQ; });
            foreach (var name in new[] { "Wordmark", "Scrim" })
                Texture($"Art/Brand/{name}.png", t =>
                {
                    t.alphaIsTransparency = true;
                    t.wrapMode = TextureWrapMode.Clamp;
                    t.npotScale = TextureImporterNPOTScale.None;
                    t.maxTextureSize = 4096;
                    t.mipmapEnabled = name == "Wordmark";
                    t.filterMode = FilterMode.Trilinear;
                    t.textureCompression = TextureImporterCompression.Uncompressed;
                });

            Model("Art/Environment/Terrain.fbx", ModelImporterAnimationType.None);

            foreach (var file in new[] { "Theme_Menu.mp3", "Music_Menu.wav", "Antarctica_1.mp3", "Antarctica_2.mp3", "Antarctica_3.mp3", "Antarctica_4.mp3" })
            {
                var music = (AudioImporter)AssetImporter.GetAtPath(Root + "Audio/" + file);
                var sample = music.defaultSampleSettings;
                sample.loadType = AudioClipLoadType.Streaming;
                sample.compressionFormat = AudioCompressionFormat.Vorbis;
                sample.quality = 0.8f;
                music.defaultSampleSettings = sample;
                music.SaveAndReimport();
            }
        }

        static void Texture(string path, System.Action<TextureImporter> configure)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(Root + path);
            // A .meta file with only a GUID in it can come in as a cubemap, which Load<Texture2D> and the style sheets cannot use.
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.maxTextureSize = 2048;
            configure(importer);
            importer.SaveAndReimport();
        }

        static void Model(string path, ModelImporterAnimationType rig)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(Root + path);
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.animationType = rig;
            importer.importAnimation = false;
            importer.importCameras = importer.importLights = false;
            importer.importTangents = ModelImporterTangents.CalculateMikk;
            importer.SaveAndReimport();
        }

        // ------------------------------------------------------------ assets

        // Opening a new scene unloads assets that only a script variable points at,
        // so each scene loads the generated assets again instead of sharing references.
        class Materials
        {
            public readonly Material Rock = Load<Material>("Settings/Rock.mat"),
                Sky = Load<Material>("Settings/Sky.mat"), Planet = Load<Material>("Settings/Planet.mat"), Field = Load<Material>("Settings/VectorField.mat"),
                Sea = Load<Material>("Settings/CloudSea.mat"), Mote = Load<Material>("Settings/Mote.mat");
            public readonly Mesh Quad = Load<Mesh>("Settings/FacingQuad.asset"), SeaPlane = Load<Mesh>("Settings/SeaPlane.asset");
        }

        static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(Root + path);
            if (asset == null) throw new FileNotFoundException($"Missing {typeof(T).Name}: {Root + path}");
            return asset;
        }

        static T Store<T>(T asset, string name) where T : Object
        {
            string path = Generated + name;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
            {
                asset.name = existing.name;
                EditorUtility.CopySerialized(asset, existing);
                Object.DestroyImmediate(asset);
                return existing;
            }
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static Material NewMaterial(string shader)
        {
            var found = Shader.Find(shader);
            if (found == null) throw new System.InvalidOperationException($"Shader '{shader}' did not compile or is missing.");
            return new Material(found);
        }

        static void BuildMaterials()
        {
            var rock = NewMaterial("Nostravector/Rock");
            rock.SetTexture("_RockNormal", Load<Texture2D>("Art/Environment/Rock_Normal.png"));
            rock.SetTexture("_RockMask", Load<Texture2D>("Art/Environment/Rock_Mask.png"));
            var sea = NewMaterial("Nostravector/Cloud Sea");
            sea.SetTexture("_Noise", Load<Texture2D>("Art/Environment/Cloud_Noise.png"));
            var planet = NewMaterial("Nostravector/Eclipsed Planet");
            planet.SetVector("_Sun", StarOnDisc);
            var field = NewMaterial("Nostravector/Vector Field");
            field.SetVector("_Sun", StarOnDisc);

            var quad = new Mesh
            {
                vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(-.5f, .5f), new Vector3(.5f, .5f), new Vector3(.5f, -.5f) },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
                bounds = new Bounds(Vector3.zero, Vector3.one * 6.2f)
            };
            var plane = new Mesh
            {
                vertices = new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1), new Vector3(1, 0, -1) },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
                bounds = new Bounds(Vector3.zero, new Vector3(2f, 0.1f, 2f))
            };

            Store(rock, "Rock.mat");
            Store(NewMaterial("Nostravector/Sky"), "Sky.mat");
            Store(planet, "Planet.mat");
            Store(field, "VectorField.mat");
            Store(sea, "CloudSea.mat");
            Store(NewMaterial("Nostravector/Mote"), "Mote.mat");
            Store(quad, "FacingQuad.asset");
            Store(plane, "SeaPlane.asset");
        }

        // ------------------------------------------------------------ species

        [System.Serializable] class SpeciesFile { public SpeciesData[] species; }
        [System.Serializable] class BodyData { public string model; public float height; public float[] reference; public bool beard; }
        [System.Serializable]
        class SpeciesData
        {
            public string id, homeLabel, home, hairLabel;
            public string[] lore, skin, hair, armour, trim, visor;
            /// <summary>Who speaks to them in the dream, as figures of the Nostrapedia. Empty for the first six, whom the station knows.</summary>
            public string[] leaders;
            public bool dyedSkin;
            public float lookRange;
            public BodyData male, female;
            public MaterialData[] materials;
            public WardrobeData maleWardrobe, femaleWardrobe;
        }

        // A wardrobe material paints one texture; "source" says whose mask, surface and normal maps go with it. "skin" is a face's average colour.
        [System.Serializable] class MaterialData { public string id, source; public float[] reference, skin; }
        // "neck" is where a head goes on this armour: position, rotation (xyzw) and scale. An outfit without a model is the species' own body.
        // "paint" is the material when it is not the outfit's own id, "cape" whose cape fits it, and "scale" makes the same armour for somebody smaller.
        [System.Serializable] class OutfitData { public string name, id, model, paint, cape; public float height, lookRange, scale; public float[] neck; public bool uniform; }
        // "source" names the mesh: Face_Source, and Shaven_Source when "shaven" names a material for the face without its beard.
        [System.Serializable] class FaceData { public string name, source, material, shaven; }
        [System.Serializable] class HairData { public string name, source, mesh; public bool uniform; }
        [System.Serializable] class WardrobeData { public OutfitData[] outfits; public FaceData[] faces; public HairData[] hair; }

        static void BuildSpecies()
        {
            var file = JsonUtility.FromJson<SpeciesFile>(Load<TextAsset>("Data/Species.json").text);
            var catalog = ScriptableObject.CreateInstance<SpeciesCatalog>();
            catalog.entries = file.species.Select(BuildEntry).ToArray();

            string path = Root + "Data/SpeciesCatalog.asset";
            var existing = AssetDatabase.LoadAssetAtPath<SpeciesCatalog>(path);
            catalog.rifles = BuildRifles();
            if (existing == null) { AssetDatabase.CreateAsset(catalog, path); return; }
            existing.entries = catalog.entries;
            existing.rifles = catalog.rifles;
            EditorUtility.SetDirty(existing);
            SeatLeaders();
        }

        /// <summary>The rifles the soldiers were modelled with, by themselves.</summary>
        static GameObject[] BuildRifles() => Load<GameObject>("Art/Human/Rifles.fbx").GetComponentsInChildren<MeshFilter>(true).Select(f =>
        {
            var steel = NewMaterial("Nostravector/Character");
            steel.SetTexture("_BaseMap", Load<Texture2D>($"Art/Human/{f.name}_BaseColor.jpg"));
            steel.SetTexture("_BumpMap", Load<Texture2D>($"Art/Human/{f.name}_Normal.png"));
            steel.SetTexture("_SurfaceMap", Load<Texture2D>($"Art/Human/{f.name}_Surface.png"));
            steel.SetVector("_Wind", Vector4.zero);
            var view = Render(f.name, f.sharedMesh, Store(steel, $"Human/{f.name}.mat"), Vector3.zero, Vector3.one);
            var prefab = PrefabUtility.SaveAsPrefabAsset(view.gameObject, $"{Root}Prefabs/Characters/{f.name}.prefab");
            Object.DestroyImmediate(view.gameObject);
            return prefab;
        }).ToArray();

        /// <summary>Tells each species who leads it. The leaders are people from the Nostrapedia, so this waits until those are built.</summary>
        static void SeatLeaders()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<SpeciesCatalog>(Root + "Data/SpeciesCatalog.asset");
            if (catalog == null) return;
            foreach (var data in JsonUtility.FromJson<SpeciesFile>(Load<TextAsset>("Data/Species.json").text).species)
            {
                var entry = catalog.entries.FirstOrDefault(e => e.species.ToString() == data.id);
                if (entry == null || data.leaders == null) continue;
                entry.leaders = data.leaders.Select(name => AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}Prefabs/Cast/{name}.prefab")).Where(p => p != null).Select(p => p.GetComponent<WandererBody>()).ToArray();
            }
            catalog.story = Story.Select(name => AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}Prefabs/Cast/{name}.prefab")).Where(p => p != null).Select(p => p.GetComponent<WandererBody>()).ToArray();
            EditorUtility.SetDirty(catalog);
        }
        /// <summary>People from the Nostrapedia who appear in the story as they are.</summary>
        static readonly string[] Story = { "Nico", "Khazglar", "Charon", "Kizna", "Nyrexia", "Tyrotaronus", "Sevirrus", "ThomasHawthorne", "Irie", "Tigris", "Vishara", "Alexia", "JamesPontifex", "HakChompjak", "DariusAncin",
            // Chapter IV, the anointed, and the people of Project BC
            "LordZark", "CatharsisHawthorne", "CatharsisOrion", "CatharsisCroxian", "Draven", "TajiriJuko", "Taravesh", "PontifexMaximus", "SisterOfHawthorne", "JosiahWilliams",
            "JosiahRichards", "PeterChambers", "GarethWilliams", "GarethWilliamsSuit", "KevinMurderhorn",
            // Archiostal
            "Archamus", "AmGrek",
            // With the leaders in Alphinos
            "TimpurIV",
            // At the siege of Carax
            "Arixal" };

        static SpeciesEntry BuildEntry(SpeciesData d)
        {
            var entry = new SpeciesEntry
            {
                species = (Species)System.Enum.Parse(typeof(Species), d.id),
                homeLabel = d.homeLabel, home = d.home, lore = d.lore, hairLabel = d.hairLabel,
                dyedSkin = d.dyedSkin, skin = d.skin.Length == 1 ? Shades(d.skin[0]) : d.skin.Select(Hex).ToArray(),
                hair = d.hair.Select(Hex).ToArray(), armour = d.armour.Select(Hex).ToArray(),
                trim = d.trim.Select(Hex).ToArray(), visor = d.visor.Select(Hex).ToArray(),
                male = BuildBody(d.male, d), female = BuildBody(d.female, d)
            };
            entry.maleWardrobe = BuildWardrobe(d.maleWardrobe, d, entry.male);
            entry.femaleWardrobe = BuildWardrobe(d.femaleWardrobe, d, entry.male);
            return entry;
        }

        static Wardrobe BuildWardrobe(WardrobeData data, SpeciesData species, WandererBody own)
        {
            if (data?.outfits == null || data.outfits.Length == 0) return new Wardrobe();
            var heads = Load<GameObject>("Art/Human/Heads.fbx").GetComponentsInChildren<MeshFilter>(true).ToDictionary(f => f.name, f => f.sharedMesh);
            // The women of the story and the soldiers' helmets came later and in more detail. They take the place of the first ones.
            foreach (var f in Load<GameObject>("Art/Human/HeadsFine.fbx").GetComponentsInChildren<MeshFilter>(true)) heads[f.name] = f.sharedMesh;
            Material Paint(string id) => string.IsNullOrEmpty(id) ? null : WardrobeMaterial(species.materials.First(m => m.id == id));
            return new Wardrobe
            {
                outfits = data.outfits.Select(o => new Outfit { name = o.name, uniform = o.uniform, body = string.IsNullOrEmpty(o.model) ? own : BuildOutfit(o, species, Paint(string.IsNullOrEmpty(o.paint) ? o.id : o.paint)) }).ToArray(),
                faces = data.faces.Select(f => new Face
                {
                    name = f.name, mesh = heads["Face_" + f.source], material = Paint(string.IsNullOrEmpty(f.material) ? f.source : f.material),
                    shaven = string.IsNullOrEmpty(f.shaven) ? null : heads["Shaven_" + f.source], shavenMaterial = Paint(f.shaven)
                }).ToArray(),
                hair = data.hair.Select(h => new HairStyle
                {
                    name = h.name, material = Paint(h.source), uniform = h.uniform,
                    fits = string.IsNullOrEmpty(h.source) ? new Mesh[0] : data.faces.Select(f => heads.TryGetValue($"Hair_{h.mesh}_{f.source}", out var fit) ? fit : heads["Hair_" + h.mesh]).ToArray()
                }).ToArray()
            };
        }

        static WandererBody BuildOutfit(OutfitData data, SpeciesData species, Material material) =>
            BuildFigure("Art/Human/" + data.model, $"Prefabs/Characters/{species.id}_{data.id}", material, () => material, data.height, data.scale > 0f ? data.scale : 1f, data.lookRange, CapeFor(string.IsNullOrEmpty(data.cape) ? data.model : data.cape), data.neck, packed: data.uniform);

        static Material WardrobeMaterial(MaterialData data)
        {
            var material = NewMaterial("Nostravector/Character");
            string own = $"Art/Human/{data.id}_BaseColor.jpg";
            material.SetTexture("_BaseMap", Load<Texture2D>(File.Exists(Root + own) ? own : $"Art/Cast/{data.id}_BaseColor.jpg"));
            material.SetTexture("_MaskMap", Load<Texture2D>($"Art/Human/{data.source}_Mask.png"));
            string surface = $"Art/Human/{data.source}_Surface.png", normal = $"Art/Human/{data.source}_Normal.png";
            material.SetTexture("_SurfaceMap", Load<Texture2D>(File.Exists(Root + surface) ? surface : $"Art/Cast/{data.source}_Surface.png"));
            if (File.Exists(Root + normal)) material.SetTexture("_BumpMap", Load<Texture2D>(normal));
            material.SetVector("_RefLum", new Vector4(data.reference[0], data.reference[1], data.reference[2], data.reference[3]));
            if (data.skin != null && data.skin.Length == 3) material.SetVector("_SkinRef", new Vector4(data.skin[0], data.skin[1], data.skin[2], 0.6f));
            material.SetVector("_Wind", Vector4.zero);
            return Store(material, $"Human/{data.id}.mat");
        }

        static WandererBody BuildBody(BodyData data, SpeciesData species)
        {
            if (string.IsNullOrEmpty(data.model)) return null;
            string art = "Art/Character/" + data.model;
            return BuildFigure(art, "Prefabs/Characters/" + data.model, CharacterMaterial(data, art, data.model),
                () => CharacterMaterial(data, art + "_Bare", data.model + "_Bare"), data.height, 1f, species.lookRange, CapeFor(data.model));
        }

        /// <summary>The Erisian cape, cut to fit one body. Null for the Erisians, Taredesibans, Hamadalians and Grob, who are modelled in capes and coats of their own, for the Minotaurus, who have wings, and for the Conqrix, who have chimneys.</summary>
        static Mesh CapeFor(string model)
        {
            // Bodies that changed since have a cape in a file of their own.
            string own = $"Art/Cape/Cape_{model}.fbx";
            if (File.Exists(Root + own)) return Load<GameObject>(own).GetComponentInChildren<MeshFilter>(true).sharedMesh;
            return Load<GameObject>("Art/Cape/Cape.fbx").GetComponentsInChildren<MeshFilter>(true).FirstOrDefault(f => f.name == model)?.sharedMesh;
        }

        static Material CapeMaterial()
        {
            var material = NewMaterial("Nostravector/Character");
            material.SetTexture("_BaseMap", Load<Texture2D>("Art/Cape/Cape_BaseColor.jpg"));
            material.SetTexture("_BumpMap", Load<Texture2D>("Art/Cape/Cape_Normal.png"));
            material.SetTexture("_MaskMap", Load<Texture2D>("Art/Cape/Cape_Mask.png"));
            material.SetTexture("_SurfaceMap", Load<Texture2D>("Art/Cape/Cape_Surface.png"));
            material.SetVector("_RefLum", new Vector4(0.2f, 0.2f, 0.08717f, 0.05f));
            return Store(material, "Cape.mat");
        }

        static WandererBody BuildFigure(string art, string prefabPath, Material skinMaterial, System.Func<Material> bareMaterial, float height, float scale, float lookRange, Mesh cape = null, float[] neck = null, bool helmet = false, Material cloth = null, bool packed = false)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(art + ".fbx"));
            instance.name = Path.GetFileName(prefabPath);
            if (scale != 1f) instance.transform.localScale = Vector3.one * scale;
            var skins = instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            SkinnedMeshRenderer Part(string name) => skins.FirstOrDefault(s => s.name == name);
            var beard = Part("Beard");
            var bare = Part("Bare");
            var body = Part("Body") ?? skins[0];

            foreach (var skin in skins)
            {
                skin.sharedMaterial = skin == bare ? bareMaterial() : skinMaterial;
                skin.updateWhenOffscreen = true;
            }
            if (bare != null) bare.gameObject.SetActive(false);

            Transform Bone(string name) => instance.GetComponentsInChildren<Transform>().First(t => t.name == name);
            var idle = instance.AddComponent<WandererIdle>();
            Set(idle, "chest", Bone("Chest"));
            Set(idle, "head", Bone("Head"));
            Set(idle, "armLeft", Bone("Arm_L"));
            Set(idle, "armRight", Bone("Arm_R"));
            Set(idle, "lookRange", lookRange);
            var wanderer = instance.AddComponent<WandererBody>();
            Set(wanderer, "height", height);
            Set(wanderer, "body", body);
            Set(wanderer, "beard", beard);
            Set(wanderer, "shaven", bare);
            Set(wanderer, "packed", packed);
            if (cape != null)
            {
                var worn = Render("Cape", cape, cloth != null ? cloth : CapeMaterial(), Vector3.zero, Vector3.one);
                worn.transform.SetParent(instance.transform, false);
                Set(wanderer, "cape", worn.GetComponent<MeshRenderer>());
            }
            if (neck != null)
            {
                var socket = new GameObject("Neck").transform;
                socket.SetParent(instance.transform, false);
                socket.SetLocalPositionAndRotation(new Vector3(neck[0], neck[1], neck[2]), new Quaternion(neck[3], neck[4], neck[5], neck[6]));
                socket.localScale = Vector3.one * neck[7];
                Set(wanderer, "neck", socket);
            }
            if (helmet)
            {
                var worn = JamesMeeting.SilasHelmet(Bone("Head"), Quaternion.identity, scale);
                Set(wanderer, "helmet", worn.Find("Helmet").GetComponent<MeshRenderer>());
                Set(wanderer, "visor", worn.Find("Visor").GetComponent<MeshRenderer>());
            }

            Directory.CreateDirectory(Path.GetDirectoryName(Root + prefabPath));
            var prefab = PrefabUtility.SaveAsPrefabAsset(instance, $"{Root}{prefabPath}.prefab");
            Object.DestroyImmediate(instance);
            return prefab.GetComponent<WandererBody>();
        }

        static readonly string[] Windy = { "Erisian", "Taredesiban", "ChompyFemale", "Hamadalian", "Minotaurus", "Grob" };

        static Material CharacterMaterial(BodyData data, string art, string name)
        {
            var material = NewMaterial("Nostravector/Character");
            string colour = File.Exists(Root + art + "_BaseColor.jpg") ? "_BaseColor.jpg" : "_BaseColor.png";
            material.SetTexture("_BaseMap", Load<Texture2D>(art + colour));
            material.SetTexture("_BumpMap", Load<Texture2D>(art + "_Normal.png"));
            material.SetTexture("_MaskMap", Load<Texture2D>(art + "_Mask.png"));
            material.SetTexture("_SurfaceMap", Load<Texture2D>(art + "_Surface.png"));
            material.SetVector("_RefLum", new Vector4(data.reference[0], data.reference[1], data.reference[2], data.reference[3]));
            material.SetFloat("_Visor", data.model == "Wanderer" ? 1f : 0f);
            // Only capes and long hair carry painted wind weights.
            if (!Windy.Contains(data.model)) material.SetVector("_Wind", Vector4.zero);
            return Store(material, name + ".mat");
        }

        // ------------------------------------------------------------ Nostrapedia

        [System.Serializable] class CastFile { public CastSection[] sections; }
        [System.Serializable] class CastSection { public string title, later; public bool secret; public CastEntry[] entries; }
        [System.Serializable]
        class CastEntry
        {
            public string id, name, title, stance, figure, model, when, needs, until;
            /// <summary>The colour of their cape. Only for models that Cape.fbx has one for; empty for none.</summary>
            public string cape;
            public int chapter;
            public Nostrapedia.Fact[] facts;
            public string[] text;
            public float height, modelHeight, lookRange;
            public bool wind, helmet;
        }

        static CastFile ReadCast() => JsonUtility.FromJson<CastFile>(Load<TextAsset>("Data/Nostrapedia.json").text);

        static void BuildCast()
        {
            var sections = ReadCast().sections.Select(s => new Nostrapedia.Section
            {
                title = s.title, later = s.later, secret = s.secret,
                entries = s.entries.Select(e => new Nostrapedia.Entry
                {
                    id = e.id, name = e.name, title = e.title, chapter = e.chapter, when = e.when, needs = e.needs, until = e.until, stance = e.stance, facts = e.facts, text = e.text, body = BuildCastBody(e)
                }).ToArray()
            }).ToArray();

            string path = Root + "Data/Nostrapedia.asset";
            var files = AssetDatabase.LoadAssetAtPath<Nostrapedia>(path);
            if (files == null) AssetDatabase.CreateAsset(files = ScriptableObject.CreateInstance<Nostrapedia>(), path);
            files.sections = sections;
            EditorUtility.SetDirty(files);
            SeatLeaders();
            BuildStars(sections.SelectMany(s => s.entries).ToArray());
        }

        /// <summary>
        /// The leaders with a channel on NostraTube, as they stand in the Nostrapedia. Only the body is set here: how far their arms reach
        /// is set by hand on the files in Resources/Stars, and stays.
        /// </summary>
        static void BuildStars(Nostrapedia.Entry[] everybody)
        {
            foreach (var (star, entry) in new[] { ("vishara", "vishara"), ("hak", "hak"), ("ancin", "darius"), ("hawthorne", "hawthorne"), ("amgrek", "am-grek"), ("traveller", "archamus"), ("timpur", "timpur") })
            {
                var body = everybody.FirstOrDefault(e => e.id == entry)?.body;
                if (body == null) continue;
                Directory.CreateDirectory(Root + "Resources/Stars");
                string path = $"{Root}Resources/Stars/{star}.asset";
                var file = AssetDatabase.LoadAssetAtPath<FilmStar>(path);
                if (file == null) AssetDatabase.CreateAsset(file = ScriptableObject.CreateInstance<FilmStar>(), path);
                file.body = body;
                EditorUtility.SetDirty(file);
            }
        }

        /// <summary>A model from Art/Cast, or one of the playable species' own at another size.</summary>
        static WandererBody BuildCastBody(CastEntry entry)
        {
            if (string.IsNullOrEmpty(entry.model)) return null;
            if (entry.helmet) return BuildHelmeted(entry);
            string art = "Art/Cast/" + entry.model;
            Material material;
            if (File.Exists(Root + art + ".fbx")) material = CastMaterial(entry, art);
            else
            {
                art = "Art/Character/" + entry.model;
                material = Load<Material>($"Settings/{entry.model}.mat");
            }
            bool caped = !string.IsNullOrEmpty(entry.cape);
            return BuildFigure(art, "Prefabs/Cast/" + entry.figure, material, () => material, entry.height, entry.height / entry.modelHeight, entry.lookRange,
                caped ? CapeFor(entry.model) : null, cloth: caped ? DyedCape(entry) : null);
        }

        static Material DyedCape(CastEntry entry)
        {
            var dyed = new Material(CapeMaterial());
            dyed.SetColor("_TrimTint", Hex(entry.cape));
            return Store(dyed, $"Cast/{entry.figure}_Cape.mat");
        }

        /// <summary>Silas Brennan: headless armour from the human wardrobe, in his colours, under a closed helmet. The same man as in JamesMeeting.cs.</summary>
        static WandererBody BuildHelmeted(CastEntry entry)
        {
            var dyed = new Material(Load<Material>($"Settings/Human/{entry.model}.mat"));
            dyed.SetColor("_ArmourTint", JamesMeeting.SilasArmour);
            dyed.SetColor("_TrimTint", JamesMeeting.SilasEdge);
            var material = Store(dyed, $"Cast/{entry.figure}.mat");
            return BuildFigure("Art/Human/" + entry.model, "Prefabs/Cast/" + entry.figure, material, () => material, entry.height, entry.height / entry.modelHeight, entry.lookRange, helmet: true);
        }

        static Material CastMaterial(CastEntry entry, string art)
        {
            var material = NewMaterial("Nostravector/Character");
            foreach (var (slot, map) in new[] { ("_BaseMap", "_BaseColor.jpg"), ("_BumpMap", "_Normal.png"), ("_MaskMap", "_Mask.png"), ("_SurfaceMap", "_Surface.png") })
                if (File.Exists(Root + art + map)) material.SetTexture(slot, Load<Texture2D>(art + map));
            if (!entry.wind) material.SetVector("_Wind", Vector4.zero);
            return Store(material, $"Cast/{entry.model}.mat");
        }

        static Color Hex(string html) => ColorUtility.TryParseHtmlString(html, out var colour) ? colour : Color.magenta;

        // The original game's six variations on a species' own skin: darker, lighter, warmer, cooler.
        static Color[] Shades(string html)
        {
            var steps = new[] { Vector2.zero, new Vector2(0f, -0.14f), new Vector2(0f, 0.10f), new Vector2(0.06f, -0.02f), new Vector2(-0.06f, -0.02f), new Vector2(0.14f, -0.06f), new Vector2(-0.14f, 0.02f) };
            return steps.Select(step => Shift(Hex(html), step.x, step.y)).ToArray();
        }

        static Color Shift(Color colour, float hue, float light)
        {
            float max = Mathf.Max(colour.r, colour.g, colour.b), min = Mathf.Min(colour.r, colour.g, colour.b), l = (max + min) * 0.5f, span = max - min;
            Color.RGBToHSV(colour, out float h, out _, out _);
            float s = span < 1e-5f ? 0f : span / (1f - Mathf.Abs(2f * l - 1f));
            h = Mathf.Repeat(h + hue, 1f);
            l = Mathf.Clamp01(l + light);
            float chroma = (1f - Mathf.Abs(2f * l - 1f)) * s;
            var pure = Color.HSVToRGB(h, 1f, 1f);
            float floor = l - chroma * 0.5f;
            return new Color(pure.r * chroma + floor, pure.g * chroma + floor, pure.b * chroma + floor);
        }

        static void BuildProfile()
        {
            string path = Generated + "MenuGrade.asset";
            AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            Add<Tonemapping>(profile).mode.Override(TonemappingMode.ACES);
            var bloom = Add<Bloom>(profile);
            bloom.threshold.Override(1.1f);
            bloom.intensity.Override(0.30f);
            bloom.scatter.Override(0.72f);
            bloom.tint.Override(new Color(0.90f, 0.94f, 1f));
            bloom.highQualityFiltering.Override(true);
            var vignette = Add<Vignette>(profile);
            vignette.intensity.Override(0.27f);
            vignette.smoothness.Override(0.5f);
            vignette.color.Override(Palette.Void);
            var grade = Add<ColorAdjustments>(profile);
            grade.postExposure.Override(0.35f);
            grade.contrast.Override(8f);
            grade.saturation.Override(6f);
            var grain = Add<FilmGrain>(profile);
            grain.type.Override(FilmGrainLookup.Thin1);
            grain.intensity.Override(0.22f);
            grain.response.Override(0.8f);
            EditorUtility.SetDirty(profile);
        }

        static T Add<T>(VolumeProfile profile) where T : VolumeComponent
        {
            var component = profile.Add<T>();
            component.name = typeof(T).Name;
            component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        static void BuildPanel()
        {
            var panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Load<ThemeStyleSheet>("UI/NVTheme.tss");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 1f;
            Store(panel, "MenuPanel.asset");
        }

        // ------------------------------------------------------------ scenes

        static void BuildMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var world = BuildWorld();

            // The menu has its own theme. It is recorded quieter than the ambience the other scenes play.
            var audio = Object.FindAnyObjectByType<AudioDirector>();
            Set(audio, "music", Load<AudioClip>("Audio/Theme_Menu.mp3"));
            Set(audio, "musicLevel", 0.86f);

            var rig = world.camera.gameObject.AddComponent<MenuCamera>();
            Set(rig, "shots", new[]
            {
                Shot(MenuShot.Arrival,  new Vector3(-2.60f, 4.60f, -12.5f), new Vector3(-3.0f, 4.0f, 0f), 35f, 0f),
                Shot(MenuShot.Main,     new Vector3(-1.35f, 2.20f, -7.40f), new Vector3(0.6f, 0f, 0f), 35f, 5.2f),
                Shot(MenuShot.Settings, new Vector3(-2.35f, 1.62f, 2.55f), new Vector3(1.0f, 121f, 0f), 34f, 2.3f, 0.7f),
                Shot(MenuShot.Credits,  new Vector3(-1.35f, 0.85f, -4.10f), new Vector3(-9.5f, 1.5f, 0f), 40f, 2.3f),
                Shot(MenuShot.Create,   new Vector3(-2.75f, 1.45f, 4.05f), new Vector3(4.5f, 141.0f, 0f), 34f, 2.0f, 0.45f),
                Shot(MenuShot.Portrait, new Vector3(-1.20f, 1.74f, 1.78f), new Vector3(1.5f, 137.5f, 0f), 34f, 1.5f, 1f),
                Shot(MenuShot.File,     new Vector3(-2.75f, 1.45f, 4.05f), new Vector3(4.5f, 139.5f, 0f), 39f, 2.0f, 0.45f),
                Shot(MenuShot.Launch,   new Vector3(0.25f, 3.60f, 6.50f), new Vector3(-4.5f, 12f, 0f), 58f, 5.6f)
            });

            var ui = NewUi("UI/MainMenu.uxml");
            var controller = ui.AddComponent<MainMenuController>();
            Set(controller, "menuCamera", rig);
            Set(controller, "field", world.field);
            Set(controller, "stage", world.stage);
            Set(controller, "creditsText", Load<TextAsset>("UI/Credits.txt"));
            Set(controller, "nostrapedia", Load<Nostrapedia>("Data/Nostrapedia.asset"));
            Save(scene, MenuScene);
        }

        static void BuildExpedition()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var world = BuildWorld();
            world.camera.transform.SetPositionAndRotation(new Vector3(-0.75f, 1.95f, -2.9f), Quaternion.Euler(2f, 4f, 0f));
            world.camera.fieldOfView = 48f;
            NewUi("UI/Expedition.uxml").AddComponent<ExpeditionPlaceholder>();
            Save(scene, ExpeditionScene);
        }

        static void Save(Scene scene, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            EditorSceneManager.SaveScene(scene, path);
        }

        static MenuCamera.Shot Shot(MenuShot id, Vector3 position, Vector3 euler, float fov, float seconds, float follow = 0f) =>
            new MenuCamera.Shot { id = id, position = position, euler = euler, fieldOfView = fov, seconds = seconds, follow = follow };

        static GameObject NewUi(string uxml)
        {
            var ui = new GameObject("Interface");
            var document = ui.AddComponent<UIDocument>();
            document.panelSettings = Load<PanelSettings>("Settings/MenuPanel.asset");
            document.visualTreeAsset = Load<VisualTreeAsset>(uxml);
            return ui;
        }

        static (Camera camera, VectorField field, WandererStage stage) BuildWorld()
        {
            var m = new Materials();

            // Light and air
            RenderSettings.skybox = m.Sky;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.105f, 0.135f, 0.200f);
            RenderSettings.ambientEquatorColor = new Color(0.070f, 0.084f, 0.115f);
            RenderSettings.ambientGroundColor = new Color(0.034f, 0.038f, 0.050f);
            RenderSettings.fog = false;
            RenderSettings.reflectionIntensity = 1f;

            var light = new GameObject("Star Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.93f, 0.86f);
            light.intensity = 3.6f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.LookRotation(-new Vector3(-0.42f, 0.46f, 1f));
            RenderSettings.sun = light;

            var fill = new GameObject("Suit Fill Light").AddComponent<Light>();
            fill.type = LightType.Spot;
            fill.color = new Color(0.86f, 0.92f, 1f);
            fill.intensity = 70f;
            fill.range = 16f;
            fill.spotAngle = 38f;
            fill.innerSpotAngle = 12f;
            fill.transform.position = new Vector3(-4.2f, 3.6f, -5.2f);
            fill.transform.LookAt(new Vector3(0f, 1.25f, 0f));

            var rim = new GameObject("Suit Rim Light").AddComponent<Light>();
            rim.type = LightType.Spot;
            rim.color = new Color(1f, 0.90f, 0.80f);
            rim.intensity = 105f;
            rim.range = 14f;
            rim.spotAngle = 40f;
            rim.innerSpotAngle = 20f;
            rim.transform.position = new Vector3(-3.6f, 3.9f, 3.6f);
            rim.transform.LookAt(new Vector3(0f, 1.2f, 0f));

            Vector2 onDisc = new Vector2(StarOnDisc.x, StarOnDisc.y).normalized * PlanetRadius;
            var forward = PlanetCenter.normalized;
            var right = Vector3.Cross(Vector3.up, forward).normalized;
            var star = PlanetCenter + right * onDisc.x + Vector3.Cross(forward, right) * onDisc.y;
            var air = new GameObject("Atmosphere").AddComponent<Atmosphere>();
            air.towardStar = star.normalized;

            // Sky objects
            var planet = Render("Eclipsed Planet", m.Quad, m.Planet, PlanetCenter, Vector3.one * PlanetRadius);
            var fieldObject = Render("Vector Field", null, m.Field, PlanetCenter, Vector3.one * PlanetRadius);
            var field = fieldObject.AddComponent<VectorField>();
            planet.isStatic = false;

            // Ground
            var terrain = Load<GameObject>("Art/Environment/Terrain.fbx");
            var land = new GameObject("Landscape").transform;
            Mesh Part(string name) => terrain.GetComponentsInChildren<MeshFilter>(true).First(f => f.name == name).sharedMesh;
            var outcrop = Render("Outcrop", Part("Outcrop"), m.Rock, Vector3.zero, Vector3.one);
            outcrop.transform.SetParent(land);
            outcrop.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.TwoSided;

            var peaks = new (int mesh, float x, float z, float radius, float height, float yaw)[]
            {
                // toward the planet
                (0, -72, 215, 80, 47, 20), (1, 34, 330, 120, 74, 160), (2, 205, 420, 170, 118, 80), (3, -265, 620, 230, 178, 10),
                (1, 470, 760, 280, 205, 250), (2, -120, 1050, 330, 215, 200), (0, 330, 1350, 420, 260, 120), (3, 900, 1500, 520, 420, 45),
                (0, -760, 1450, 520, 390, 280), (2, -330, 2100, 640, 380, 330), (1, 760, 2500, 760, 470, 20), (3, 160, 2700, 640, 330, 190),
                // behind the wanderer, for the settings shot
                (2, 190, -95, 120, 80, 300), (0, 330, -260, 190, 170, 90), (3, 520, -120, 260, 235, 200), (1, 420, 130, 210, 130, 15),
                (1, 160, -420, 260, 190, 60), (3, 860, -520, 480, 400, 140), (0, 1100, 180, 520, 360, 220), (2, -260, -300, 220, 150, 110)
            };
            foreach (var p in peaks)
            {
                var peak = Render($"Peak {p.x:0} {p.z:0}", Part($"Peak_{p.mesh}"), m.Rock, new Vector3(p.x, -30f, p.z), new Vector3(p.radius, p.height, p.radius));
                peak.transform.rotation = Quaternion.Euler(0f, p.yaw, 0f);
                peak.transform.SetParent(land);
                peak.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
            Render("Cloud Sea", m.SeaPlane, m.Sea, new Vector3(0f, -8.5f, 0f), new Vector3(7000f, 1f, 7000f));

            // Whoever the player created stands here; the default wanderer fills in while editing.
            var stage = new GameObject("Wanderer Stage").AddComponent<WandererStage>();
            stage.transform.SetPositionAndRotation(new Vector3(0f, 0.015f, 0f), Quaternion.Euler(0f, 8f, 0f));
            var catalog = Load<SpeciesCatalog>("Data/SpeciesCatalog.asset");
            var standIn = (WandererBody)PrefabUtility.InstantiatePrefab(catalog[Species.Human].male, stage.transform);
            Set(stage, "catalog", catalog);
            Set(stage, "current", standIn);
            Set(stage, "star", light);
            Set(stage, "rim", rim);

            var probe = new GameObject("Visor Reflections").AddComponent<ReflectionProbe>();
            probe.transform.position = new Vector3(0f, 1.7f, 0.6f);
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.size = Vector3.one * 14f;
            probe.resolution = 256;
            probe.hdr = true;
            probe.farClipPlane = 9000f;

            BuildMotes(m.Mote);

            // Camera and grade
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 9000f;
            camera.backgroundColor = Palette.Void;
            camera.fieldOfView = 35f;
            camera.transform.SetPositionAndRotation(new Vector3(-1.35f, 2.2f, -7.4f), Quaternion.Euler(0.6f, 0f, 0f));
            var data = camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            data.dithering = true;

            var volume = new GameObject("Grade").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = Load<VolumeProfile>("Settings/MenuGrade.asset");
            volume.gameObject.AddComponent<DisplayCalibration>();

            var audio = new GameObject("Audio Director").AddComponent<AudioDirector>();
            Score(audio);
            foreach (var cue in new[] { "hover", "confirm", "back", "adjust", "launch" })
                Set(audio, cue, Load<AudioClip>($"Audio/UI_{char.ToUpper(cue[0]) + cue.Substring(1)}.wav"));

            return (camera, field, stage);
        }

        static void BuildMotes(Material material)
        {
            var motes = new GameObject("Drifting Ice").AddComponent<ParticleSystem>();
            motes.transform.position = new Vector3(-0.5f, 1.8f, -2.5f);
            motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = motes.main;
            main.loop = true;
            main.prewarm = true;
            main.duration = 14f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(9f, 14f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.003f, 0.011f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.25f), new Color(1f, 1f, 1f, 0.9f));
            main.maxParticles = 700;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = motes.emission;
            emission.rateOverTime = 46f;
            var shape = motes.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(11f, 4.5f, 9f);
            var velocity = motes.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(0.08f, 0.30f);
            velocity.y = new ParticleSystem.MinMaxCurve(-0.05f, 0.05f);
            velocity.z = new ParticleSystem.MinMaxCurve(-0.12f, 0.02f);
            var noise = motes.noise;
            noise.enabled = true;
            noise.strength = 0.09f;
            noise.frequency = 0.35f;
            var fade = motes.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
            fade.color = gradient;
            var view = motes.GetComponent<ParticleSystemRenderer>();
            view.sharedMaterial = material;
            view.minParticleSize = 0.0009f;
        }

        static GameObject Render(string name, Mesh mesh, Material material, Vector3 position, Vector3 scale)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var view = go.AddComponent<MeshRenderer>();
            view.sharedMaterial = material;
            if (material.renderQueue >= 2500) { view.shadowCastingMode = ShadowCastingMode.Off; view.receiveShadows = false; }
            return go;
        }

        // ------------------------------------------------------------ serialized fields

        static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Set(Object target, string field, float value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Set(Object target, string field, bool value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Set(MenuCamera target, string field, IReadOnlyList<MenuCamera.Shot> shots)
        {
            var so = new SerializedObject(target);
            var list = so.FindProperty(field);
            list.arraySize = shots.Count;
            for (int i = 0; i < shots.Count; i++)
            {
                var item = list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("id").enumValueIndex = (int)shots[i].id;
                item.FindPropertyRelative("position").vector3Value = shots[i].position;
                item.FindPropertyRelative("euler").vector3Value = shots[i].euler;
                item.FindPropertyRelative("fieldOfView").floatValue = shots[i].fieldOfView;
                item.FindPropertyRelative("seconds").floatValue = shots[i].seconds;
                item.FindPropertyRelative("follow").floatValue = shots[i].follow;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
