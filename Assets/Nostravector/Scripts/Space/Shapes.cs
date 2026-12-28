using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Draws a model of plain coloured shapes, without textures or bones, from the small file that Tools/Cast/shapes.py makes of it.</summary>
    public static class Shapes
    {
        public static Transform Make(string file, Transform parent)
        {
            var root = new GameObject(file).transform;
            root.SetParent(parent, false);
            var text = Resources.Load<TextAsset>("Cast/" + file);
            if (text == null) { Debug.LogWarning($"There is no Cast/{file} in Resources."); return root; }
            byte[] b = text.bytes;
            int at = 4;
            for (int g = BitConverter.ToInt32(b, 0); g > 0; g--)
            {
                bool lit = b[at] != 0;
                int n = BitConverter.ToInt32(b, at + 1), k = BitConverter.ToInt32(b, at + 5);
                at += 13;
                var points = new List<Vector3>(n); var normals = new List<Vector3>(n); var colours = new List<Color32>(n); var faces = new int[k];
                for (int i = 0; i < n; i++, at += 12) points.Add(new Vector3(BitConverter.ToSingle(b, at), BitConverter.ToSingle(b, at + 4), BitConverter.ToSingle(b, at + 8)));
                for (int i = 0; i < n; i++, at += 3) normals.Add(new Vector3((sbyte)b[at], (sbyte)b[at + 1], (sbyte)b[at + 2]) / 127f);
                for (int i = 0; i < n; i++, at += 3) colours.Add(new Color32(b[at], b[at + 1], b[at + 2], (byte)(lit ? 255 : 0)));
                Buffer.BlockCopy(b, at, faces, 0, k * 4);
                at += k * 4;
                var mesh = new Mesh { name = file, indexFormat = n > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
                mesh.SetVertices(points); mesh.SetNormals(normals); mesh.SetColors(colours);
                mesh.SetTriangles(faces, 0);
                mesh.RecalculateBounds();
                Shown.Mesh(root, mesh, lit ? Shown.Lamp(colours[0]) : Resources.Load<Material>("Planet/Gear"), file, !lit);
            }
            return root;
        }
    }
}
