using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// Puts together those who are only in a nightmare, and so not in the Nostrapedia: the people of the Third World War, from the browser
    /// game, a soldier of Hamadalia, and those of the Grob nightmare. Runs by itself when one of them is missing.
    /// </summary>
    public static partial class ProjectBuilder
    {
        /// <summary>
        /// The model, how tall they are, how far they look around, whose textures they wear if they have none, and whose body they have if it
        /// is not their own. Somebody who wears another's textures and has a BaseColor of their own is that other one in different colours.
        /// </summary>
        static readonly (string model, float height, float lookRange, string wears, string body)[] War =
        {
            ("WarOrion", 1.82f, 0.9f, "", ""), ("WarOrionEyepatch", 1.82f, 0.9f, "", ""), ("WarThomas", 1.82f, 1f, "", ""), ("WarTalina", 1.72f, 0.8f, "", ""), ("WarYiLiang", 1.82f, 0.8f, "", ""),
            // A soldier of Hamadalia, for the nightmare of the Minotaurus: Flacario's model, with elbows and knees
            ("Legionary", 2.02f, 0.8f, "Flacario", ""),
            // For the nightmare of the Grob: Shakhak Chompjak; Roximus, who is Javek's grandfather and has his face and his eyepatch; and
            // Jacobus, who is that soldier in blue, and has a patch of his own
            ("Shakhak", 2.00f, 0.8f, "", ""), ("Roximus", 1.98f, 0.6f, "Javek", "Javek"), ("Jacobus", 2.02f, 0.8f, "Flacario", ""),
            // And what came aboard the Nostra at the end of Chapter III (SpaceNostra.cs), out of Ad Nostra
            ("CatharsisSpawn", 2.80f, 0.8f, "", "")
        };

        static string WarPrefab(string model) => $"{Root}Resources/Nightmare/Cast/{model}.prefab";

        /// <summary>Where the body is, without its ending.</summary>
        static string WarArt(string model)
        {
            string body = War.First(w => w.model == model).body;
            return "Art/Cast/" + (body.Length > 0 ? body : model);
        }

        static bool WarIsWhole(string model)
        {
            if (!File.Exists($"{Root}{WarArt(model)}.fbx")) return true;      // nothing to build it from
            var made = AssetDatabase.LoadAssetAtPath<GameObject>(WarPrefab(model));
            return made != null && made.TryGetComponent<WandererBody>(out var body) && body.IsWhole;
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild the war's people")]
        static void RebuildWar() => BuildWar(false);

        /// <summary>All of them, or only those that are missing.</summary>
        static void BuildWar(bool missing)
        {
            foreach (var (model, height, lookRange, wears, _) in War)
            {
                string art = WarArt(model), own = $"Art/Cast/{model}_BaseColor.jpg";
                if (!File.Exists($"{Root}{art}.fbx") || missing && WarIsWhole(model)) continue;
                if (wears.Length > 0)
                {
                    Model(art + ".fbx", ModelImporterAnimationType.Generic);
                    var same = Load<Material>($"Settings/Cast/{wears}.mat");
                    if (File.Exists(Root + own))
                    {
                        Texture(own, t => t.textureCompression = TextureImporterCompression.CompressedHQ);
                        var dyed = new Material(same);
                        dyed.SetTexture("_BaseMap", Load<Texture2D>(own));
                        same = Store(dyed, $"Cast/{model}.mat");
                    }
                    BuildFigure(art, "Resources/Nightmare/Cast/" + model, same, () => same, height, 1f, lookRange);
                    continue;
                }
                Texture(art + "_Normal.png", t => t.textureType = TextureImporterType.NormalMap);
                Texture(art + "_Surface.png", t => { t.sRGBTexture = false; t.alphaSource = TextureImporterAlphaSource.FromInput; t.alphaIsTransparency = false; t.textureCompression = TextureImporterCompression.CompressedHQ; });
                Texture(art + "_BaseColor.jpg", t => t.textureCompression = TextureImporterCompression.CompressedHQ);
                Model(art + ".fbx", ModelImporterAnimationType.Generic);
                // Shakhak has a cape, and it moves.
                var material = CastMaterial(new CastEntry { model = model, wind = model == "Shakhak" }, art);
                BuildFigure(art, "Resources/Nightmare/Cast/" + model, material, () => material, height, 1f, lookRange);
            }
            AssetDatabase.SaveAssets();
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild the war's people", true)]
        static bool CanRebuildWar() => CanRebuild();
    }
}
