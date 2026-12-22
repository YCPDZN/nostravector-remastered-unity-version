using UnityEditor;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// Gives the models simpler shapes for when they are small on the screen, but only when building for phones: a character has about
    /// a hundred thousand triangles, and a phone would draw all of them at any distance. Unity makes and picks the shapes itself
    /// (Mesh LOD); PhoneGraphics.cs sets how soon. Unity imports the models again when the platform is switched.
    /// </summary>
    public class PhoneModels : AssetPostprocessor
    {
        const string Art = "Assets/Nostravector/Art/";

        public override uint GetVersion() => 1;

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(Art)) return;
            var target = context.selectedBuildTarget;       // asking for it here is what makes Unity import again after a switch
            if (target != BuildTarget.Android && target != BuildTarget.iOS) return;
            var importer = (ModelImporter)assetImporter;
            importer.generateMeshLods = true;
            // The simplest shapes ignore how a body bends, so characters stop before them.
            importer.maximumMeshLod = assetPath.StartsWith(Art + "Environment/") ? 5 : 3;
        }
    }
}
