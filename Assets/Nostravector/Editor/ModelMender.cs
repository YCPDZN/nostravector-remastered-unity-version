using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// Whenever Unity imports a character, its skin is made to bend without tearing (Mend.cs has the how and why). The files in Art are
    /// not touched, and a new model is mended like the others. What joins two parts that move apart is only marked, in the green of the
    /// vertex colour, and hidden once somebody moves (WandererBody.LetLimbsPart), so nobody has holes while they stand as they were made.
    /// Raise the version below after changing anything in Mend.cs, and Unity imports them all again.
    /// </summary>
    public class ModelMender : AssetPostprocessor
    {
        const string Art = "Assets/Nostravector/Art/";
        /// <summary>Whoever would lose more of their faces than this was only ever made to stand, and stays as they are.</summary>
        const float TooMuch = 0.035f;

        public override uint GetVersion() => 2;

        void OnPostprocessModel(GameObject model)
        {
            bool folk = assetPath.StartsWith(Art + "Character/");
            if (!folk && !assetPath.StartsWith(Art + "Human/") && !assetPath.StartsWith(Art + "Cast/")) return;

            var skins = new List<SkinnedMeshRenderer>();
            var bones = new List<Transform>(new Transform[Mend.Known]);
            foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (skin.sharedMesh == null || skin.bones.Length == 0) continue;
                skins.Add(skin);
                foreach (var bone in skin.bones)
                {
                    if (bone == null) return;
                    int known = Array.IndexOf(Mend.Names, bone.name);
                    if (known >= 0) bones[known] ??= bone;
                    else if (!bones.Contains(bone)) bones.Add(bone);
                }
            }
            for (int i = 0; i < Mend.Known; i++) if (bones[i] == null) return;     // stands, and never bends an elbow

            var joints = new float[Mend.Known * 3];
            for (int i = 0; i < Mend.Known; i++) { var at = bones[i].position; joints[i * 3] = at.x; joints[i * 3 + 1] = at.y; joints[i * 3 + 2] = at.z; }
            if (joints[Mend.Head * 3 + 1] - joints[Mend.Hips * 3 + 1] < 0.2f) return;
            var under = new int[bones.Count];
            for (int i = 0; i < under.Length; i++)
            {
                var bone = bones[i];
                while (bone != null && Array.IndexOf(Mend.Names, bone.name) < 0) bone = bone.parent;
                under[i] = bone == null ? Mend.Hips : Array.IndexOf(Mend.Names, bone.name);
            }

            // A beard and the body under it have to bend alike, so all the pieces are mended as one.
            var points = new List<float>();
            var faces = new List<int>();
            var starts = new List<int>();
            foreach (var skin in skins)
            {
                int start = points.Count / 3;
                starts.Add(start);
                var stands = skin.bones[0].localToWorldMatrix * skin.sharedMesh.bindposes[0];
                foreach (var p in skin.sharedMesh.vertices) { var q = stands.MultiplyPoint3x4(p); points.Add(q.x); points.Add(q.y); points.Add(q.z); }
                foreach (int i in skin.sharedMesh.triangles) faces.Add(start + i);
            }
            int B = bones.Count;
            var much = new float[points.Count / 3 * B];
            for (int s = 0; s < skins.Count; s++)
            {
                var to = Array.ConvertAll(skins[s].bones, bones.IndexOf);
                for (int i = 0; i < to.Length; i++) { int known = Array.IndexOf(Mend.Names, skins[s].bones[i].name); if (known >= 0) to[i] = known; }
                var weights = skins[s].sharedMesh.boneWeights;
                for (int i = 0; i < weights.Length; i++)
                {
                    int at = (starts[s] + i) * B;
                    var w = weights[i];
                    much[at + to[w.boneIndex0]] += w.weight0; much[at + to[w.boneIndex1]] += w.weight1;
                    much[at + to[w.boneIndex2]] += w.weight2; much[at + to[w.boneIndex3]] += w.weight3;
                }
            }

            var done = Mend.Heal(points.ToArray(), faces.ToArray(), much, B, under, joints, out var cut);
            if (done.torn == 0 || done.cut > cut.Length * TooMuch) return;

            int face = 0;
            for (int s = 0; s < skins.Count; s++)
            {
                var mesh = skins[s].sharedMesh;
                var from = new int[B];
                for (int i = 0; i < B; i++) from[i] = Array.FindIndex(skins[s].bones, b => b == bones[i] || i < Mend.Known && b.name == Mend.Names[i]);
                var weights = mesh.boneWeights;
                for (int i = 0; i < weights.Length; i++) weights[i] = Four(much, (starts[s] + i) * B, B, from, weights[i]);
                mesh.boneWeights = weights;
                int many = mesh.triangles.Length / 3;
                Mark(mesh, cut, face, folk);
                face += many;
            }
        }

        static BoneWeight Four(float[] much, int at, int bones, int[] from, BoneWeight was)
        {
            var to = new BoneWeight();
            int n = 0;
            float all = 0f;
            for (int b = 0; b < bones && n < 4; b++)
            {
                float w = much[at + b];
                if (w <= 0f) continue;
                // This piece does not know that bone.
                if (from[b] < 0) return was;
                switch (n++)
                {
                    case 0: to.boneIndex0 = from[b]; to.weight0 = w; break;
                    case 1: to.boneIndex1 = from[b]; to.weight1 = w; break;
                    case 2: to.boneIndex2 = from[b]; to.weight2 = w; break;
                    default: to.boneIndex3 = from[b]; to.weight3 = w; break;
                }
                all += w;
            }
            if (all <= 0f) return was;
            to.weight0 /= all; to.weight1 /= all; to.weight2 /= all; to.weight3 /= all;
            return to;
        }

        /// <summary>Gives the faces to be hidden points of their own, and colours those green.</summary>
        static void Mark(Mesh mesh, bool[] cut, int first, bool afresh)
        {
            var colours = new List<Color>();
            mesh.GetColors(colours);
            if (colours.Count == 0 || mesh.lodCount > 1) return;      // simpler shapes for phones are made of the same points
            // The marks that the species came with were never used, and hide more than has to go.
            if (afresh) for (int i = 0; i < colours.Count; i++) { var c = colours[i]; c.g = 0f; colours[i] = c; }

            var points = new List<Vector3>(); var normals = new List<Vector3>(); var tangents = new List<Vector4>(); var uv = new List<Vector2>();
            mesh.GetVertices(points); mesh.GetNormals(normals); mesh.GetTangents(tangents); mesh.GetUVs(0, uv);
            var weights = new List<BoneWeight>(mesh.boneWeights);
            var parts = new List<int[]>();
            int face = first;
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                var all = mesh.GetTriangles(s);
                for (int i = 0; i < all.Length; i += 3, face++)
                {
                    if (!cut[face]) continue;
                    for (int k = i; k < i + 3; k++)
                    {
                        int old = all[k];
                        all[k] = points.Count;
                        points.Add(points[old]); weights.Add(weights[old]);
                        if (normals.Count > 0) normals.Add(normals[old]);
                        if (tangents.Count > 0) tangents.Add(tangents[old]);
                        if (uv.Count > 0) uv.Add(uv[old]);
                        var c = colours[old]; c.g = 1f; colours.Add(c);
                    }
                }
                parts.Add(all);
            }
            if (points.Count > colours.Count) return;
            if (points.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(points);
            if (normals.Count > 0) mesh.SetNormals(normals);
            if (tangents.Count > 0) mesh.SetTangents(tangents);
            if (uv.Count > 0) mesh.SetUVs(0, uv);
            mesh.SetColors(colours);
            mesh.boneWeights = weights.ToArray();
            for (int s = 0; s < parts.Count; s++) mesh.SetTriangles(parts[s], s, false);
        }
    }
}
