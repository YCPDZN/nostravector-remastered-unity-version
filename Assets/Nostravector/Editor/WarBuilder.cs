using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// Puts together the people of the Third World War, as the Human nightmare remembers them. They come from the browser game and stand
    /// only there, so they are not in the Nostrapedia. Runs by itself when one of them is missing.
    /// </summary>
    public static partial class ProjectBuilder
    {
        /// <summary>The model, how tall they are, how far they look around, and whose textures they wear if they have none.</summary>
        static readonly (string model, float height, float lookRange, string wears)[] War =
        {
            ("WarOrion", 1.82f, 0.9f, ""), ("WarOrionEyepatch", 1.82f, 0.9f, ""), ("WarThomas", 1.82f, 1f, ""), ("WarTalina", 1.72f, 0.8f, ""), ("WarYiLiang", 1.82f, 0.8f, ""),
            // A soldier of Hamadalia, for the nightmare of the Minotaurus: Flacario's model, with elbows and knees
            ("Legionary", 2.02f, 0.8f, "Flacario")
        };

        static string WarPrefab(string model) => $"{Root}Resources/Nightmare/Cast/{model}.prefab";

        static bool WarIsWhole(string model)
        {
            if (!File.Exists($"{Root}Art/Cast/{model}.fbx")) return true;      // nothing to build it from
            var made = AssetDatabase.LoadAssetAtPath<GameObject>(WarPrefab(model));
            return made != null && made.TryGetComponent<WandererBody>(out var body) && body.IsWhole;
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild the war's people")]
        static void RebuildWar() => BuildWar(false);

        /// <summary>All of them, or only those that are missing.</summary>
        static void BuildWar(bool missing)
        {
            foreach (var (model, height, lookRange, wears) in War)
            {
                string art = "Art/Cast/" + model;
                if (!File.Exists($"{Root}{art}.fbx") || missing && WarIsWhole(model)) continue;
                if (wears.Length > 0)
                {
                    Model(art + ".fbx", ModelImporterAnimationType.Generic);
                    var same = Load<Material>($"Settings/Cast/{wears}.mat");
                    BuildFigure(art, "Resources/Nightmare/Cast/" + model, same, () => same, height, 1f, lookRange);
                    continue;
                }
                Texture(art + "_Normal.png", t => t.textureType = TextureImporterType.NormalMap);
                Texture(art + "_Surface.png", t => { t.sRGBTexture = false; t.alphaSource = TextureImporterAlphaSource.FromInput; t.alphaIsTransparency = false; t.textureCompression = TextureImporterCompression.CompressedHQ; });
                Texture(art + "_BaseColor.jpg", t => t.textureCompression = TextureImporterCompression.CompressedHQ);
                Model(art + ".fbx", ModelImporterAnimationType.Generic);
                var material = CastMaterial(new CastEntry { model = model }, art);
                BuildFigure(art, "Resources/Nightmare/Cast/" + model, material, () => material, height, 1f, lookRange);
            }
            AssetDatabase.SaveAssets();
        }

        [UnityEditor.MenuItem("Tools/Nostravector/Rebuild the war's people", true)]
        static bool CanRebuildWar() => CanRebuild();
    }
}
