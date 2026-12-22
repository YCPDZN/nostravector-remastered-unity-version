using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>
    /// Ground from a grid of heights in Art/Prologue: a count, the grid lines in metres, then the heights.
    /// IceField.bytes is the plateau, fine enough for boots at the centre and kilometres wide; Mountains.bytes is the range around it.
    /// </summary>
    [RequireComponent(typeof(MeshFilter))]
    public class IceField : MonoBehaviour
    {
        [SerializeField] TextAsset heights;
        int size;
        float[] axis, height;

        void Awake()
        {
            Read();
            GetComponent<MeshFilter>().sharedMesh = Build();
        }

        void Read()
        {
            var bytes = heights.bytes;
            size = BitConverter.ToInt32(bytes, 0);
            axis = new float[size];
            height = new float[size * size];
            Buffer.BlockCopy(bytes, 4, axis, 0, size * 4);
            Buffer.BlockCopy(bytes, 4 + size * 4, height, 0, size * size * 4);
        }

        Mesh Build()
        {
            var points = new Vector3[size * size];
            var triangles = new int[(size - 1) * (size - 1) * 6];
            int t = 0;
            for (int z = 0; z < size; z++)
                for (int x = 0; x < size; x++)
                {
                    int i = z * size + x;
                    points[i] = new Vector3(axis[x], height[i], axis[z]);
                    if (x == size - 1 || z == size - 1) continue;
                    triangles[t++] = i; triangles[t++] = i + size; triangles[t++] = i + size + 1;
                    triangles[t++] = i; triangles[t++] = i + size + 1; triangles[t++] = i + 1;
                }
            var mesh = new Mesh { name = heights.name, indexFormat = IndexFormat.UInt32, vertices = points, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Height of the snow at a point near the centre.</summary>
        public float Height(float x, float z)
        {
            if (axis == null) Read();
            int i = Cell(x), j = Cell(z);
            float u = Mathf.InverseLerp(axis[i], axis[i + 1], x), v = Mathf.InverseLerp(axis[j], axis[j + 1], z);
            return Mathf.Lerp(Mathf.Lerp(height[j * size + i], height[j * size + i + 1], u),
                              Mathf.Lerp(height[(j + 1) * size + i], height[(j + 1) * size + i + 1], u), v);
        }

        int Cell(float p)
        {
            int k = Array.BinarySearch(axis, p);
            if (k < 0) k = ~k - 1;
            return Mathf.Clamp(k, 0, size - 2);
        }
    }
}
