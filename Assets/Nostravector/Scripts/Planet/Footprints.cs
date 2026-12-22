using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Nostravector
{
    /// <summary>A trail of boot prints pressed into snow or sand. The oldest fade out when there are too many.</summary>
    public class Footprints : MonoBehaviour
    {
        struct Print { public Vector3 at, ahead, side; public float deep; }

        Print[] prints;
        int next, count;
        Mesh mesh;
        Vector3[] points;
        Color[] colours;
        bool changed, lasting;

        public static Footprints Begin(Planet planet, int most, bool lasting)
        {
            var f = new GameObject("Footprints", typeof(MeshFilter), typeof(MeshRenderer)).AddComponent<Footprints>();
            f.lasting = lasting;
            f.prints = new Print[most];
            f.points = new Vector3[most * 4];
            f.colours = new Color[most * 4];
            var uv = new Vector2[most * 4];
            var triangles = new int[most * 6];
            for (int i = 0; i < most; i++)
            {
                uv[i * 4] = new Vector2(-1f, -1f); uv[i * 4 + 1] = new Vector2(1f, -1f); uv[i * 4 + 2] = new Vector2(1f, 1f); uv[i * 4 + 3] = new Vector2(-1f, 1f);
                int t = i * 6, v = i * 4;
                triangles[t] = v; triangles[t + 1] = v + 3; triangles[t + 2] = v + 2; triangles[t + 3] = v; triangles[t + 4] = v + 2; triangles[t + 5] = v + 1;
            }
            f.mesh = new Mesh { name = "Footprints", indexFormat = IndexFormat.UInt32, vertices = f.points, colors = f.colours, uv = uv, triangles = triangles };
            f.GetComponent<MeshFilter>().sharedMesh = f.mesh;
            var view = f.GetComponent<MeshRenderer>();
            view.sharedMaterial = Resources.Load<Material>("Planet/Footprints");
            view.shadowCastingMode = ShadowCastingMode.Off;
            if (planet != null) planet.Moved += move =>
            {
                for (int i = 0; i < f.count; i++) f.prints[i].at = move(f.prints[i].at);
                f.changed = true;
            };
            return f;
        }

        /// <param name="terrain">So the print lies on the slope.</param>
        public void Add(Vector3 at, float yaw, bool left, float deep, System.Func<float, float, float> terrain)
        {
            var turn = Quaternion.Euler(0f, yaw, 0f);
            at += turn * new Vector3(left ? -0.11f : 0.11f, 0f, 0f);
            Vector3 ahead = turn * new Vector3(0f, 0f, 0.17f), side = turn * new Vector3(0.10f, 0f, 0f);
            at.y = terrain(at.x, at.z);
            ahead.y = (terrain(at.x + ahead.x, at.z + ahead.z) - terrain(at.x - ahead.x, at.z - ahead.z)) * 0.5f;
            side.y = (terrain(at.x + side.x, at.z + side.z) - terrain(at.x - side.x, at.z - side.z)) * 0.5f;
            prints[next] = new Print { at = at, ahead = ahead, side = left ? -side : side, deep = deep };
            next = (next + 1) % prints.Length;
            count = Mathf.Min(count + 1, prints.Length);
            changed = true;
        }

        void LateUpdate()
        {
            if (!changed) return;
            changed = false;
            for (int i = 0; i < count; i++)
            {
                var p = prints[i];
                int age = (next - 1 - i + prints.Length) % prints.Length;
                float a = lasting ? p.deep : p.deep * Mathf.Clamp01((prints.Length - age) / (prints.Length * 0.4f));
                var up = new Vector3(0f, 0.018f, 0f);
                points[i * 4] = p.at - p.ahead - p.side + up; points[i * 4 + 1] = p.at - p.ahead + p.side + up;
                points[i * 4 + 2] = p.at + p.ahead + p.side + up; points[i * 4 + 3] = p.at + p.ahead - p.side + up;
                colours[i * 4] = colours[i * 4 + 1] = colours[i * 4 + 2] = colours[i * 4 + 3] = new Color(1f, 1f, 1f, a);
            }
            mesh.vertices = points;
            mesh.colors = colours;
            mesh.RecalculateBounds();
        }

        void OnDestroy() { if (mesh != null) Destroy(mesh); }
    }
}
