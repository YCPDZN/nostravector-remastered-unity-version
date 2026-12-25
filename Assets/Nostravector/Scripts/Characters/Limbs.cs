using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The king of Timpur was modelled to stand: his legs are one piece with his hips, and his arms do not bend. This gives that model
    /// elbows, wrists, hips, knees and ankles when somebody has to fight in it. It only works while the model may be read.
    /// </summary>
    public static class Supple
    {
        /// <summary>Where the joints of his left side are, in metres: out from the middle, up, and forward.</summary>
        static readonly Vector3 Elbow = new Vector3(0.36f, 1.23f, -0.01f), Wrist = new Vector3(0.40f, 0.96f, 0.05f), Hip = new Vector3(0.125f, 0.92f, 0f), Knee = new Vector3(0.20f, 0.56f, 0.01f), Ankle = new Vector3(0.235f, 0.12f, -0.03f);

        // What he has, and what he is given
        const int Hips = 0, ArmL = 3, ForeL = 5, HandL = 7, ThighL = 9, ShinL = 11, FootL = 13, All = 15;
        static readonly string[] Had = { "Hips", "Chest", "Head", "Arm_L", "Arm_R" };

        public static void Give(WandererBody body)
        {
            var skin = body.GetComponentInChildren<SkinnedMeshRenderer>();
            if (skin == null || skin.sharedMesh == null || !skin.sharedMesh.isReadable) return;
            var root = body.transform;
            var old = skin.bones;
            var bones = new Transform[All];
            var to = new int[old.Length];
            for (int i = 0; i < old.Length; i++)
            {
                to[i] = System.Array.IndexOf(Had, old[i].name);
                if (to[i] < 0) return;
                bones[to[i]] = old[i];
            }
            for (int i = 0; i < Had.Length; i++) if (bones[i] == null) return;
            float left = Mathf.Sign(root.InverseTransformPoint(bones[ArmL].position).x);
            Transform New(string name, Transform under, Vector3 at, float side)
            {
                var bone = new GameObject(name).transform;
                bone.SetParent(under, false);
                bone.SetPositionAndRotation(root.TransformPoint(new Vector3(at.x * side, at.y, at.z)), root.rotation);
                return bone;
            }
            for (int k = 0; k < 2; k++)
            {
                float side = k == 0 ? left : -left;
                string s = k == 0 ? "_L" : "_R";
                bones[ForeL + k] = New("Forearm" + s, bones[ArmL + k], Elbow, side);
                bones[HandL + k] = New("Hand" + s, bones[ForeL + k], Wrist, side);
                bones[ThighL + k] = New("Thigh" + s, bones[Hips], Hip, side);
                bones[ShinL + k] = New("Shin" + s, bones[ThighL + k], Knee, side);
                bones[FootL + k] = New("Foot" + s, bones[ShinL + k], Ankle, side);
            }

            var mesh = Object.Instantiate(skin.sharedMesh);
            mesh.name = skin.sharedMesh.name + " with limbs";
            // From the mesh into the world, as it stands before anybody has moved
            var stands = old[0].localToWorldMatrix * mesh.bindposes[0];
            var binds = new Matrix4x4[All];
            for (int i = 0; i < All; i++) binds[i] = bones[i].worldToLocalMatrix * stands;

            var points = mesh.vertices;
            var weights = mesh.boneWeights;
            var colours = mesh.colors;
            var part = new byte[points.Length];
            var much = new float[All];
            for (int i = 0; i < points.Length; i++)
            {
                System.Array.Clear(much, 0, All);
                var w = weights[i];
                much[to[w.boneIndex0]] += w.weight0; much[to[w.boneIndex1]] += w.weight1; much[to[w.boneIndex2]] += w.weight2; much[to[w.boneIndex3]] += w.weight3;
                var p = root.InverseTransformPoint(stands.MultiplyPoint3x4(points[i]));
                float out_ = p.x * left;
                bool cape = colours.Length > 0 && colours[i].r > 0.03f;
                // The plates over his hips hang so close to his hands that some of them went along with those.
                float near = p.y < 1.02f ? 1f - Between(0.285f, 0.325f, Mathf.Abs(out_)) : 0f;
                for (int k = 0; k < 2; k++)
                {
                    float arm = much[ArmL + k], lost = arm * near, fore = 1f - Between(1.17f, 1.29f, p.y), hand = 1f - Between(0.93f, 0.99f, p.y);
                    much[Hips] += lost;
                    arm -= lost;
                    much[ArmL + k] = arm * (1f - fore); much[ForeL + k] = arm * fore * (1f - hand); much[HandL + k] = arm * fore * hand;
                }
                if (!cape)
                {
                    float hips = much[Hips], leg = 1f - Between(0.80f, 0.99f, p.y);
                    // The flap in front hangs between his legs
                    if (Mathf.Abs(out_) < 0.09f && p.y > 0.60f && p.z > 0.05f) leg *= 0.35f;
                    float knee = 1f - Between(0.51f, 0.61f, p.y), ankle = 1f - Between(0.10f, 0.17f, p.y), mine = Between(-0.05f, 0.05f, out_);
                    for (int k = 0; k < 2; k++)
                    {
                        float q = hips * leg * (k == 0 ? mine : 1f - mine);
                        much[ThighL + k] = q * (1f - knee); much[ShinL + k] = q * knee * (1f - ankle); much[FootL + k] = q * knee * ankle;
                    }
                    much[Hips] = hips * (1f - leg);
                }
                weights[i] = Four(much, out int most);
                // 0 the trunk, 1 and 2 the arms below the elbow, 3 and 4 the legs, 5 the cape
                part[i] = (byte)(most >= ThighL ? 3 + (most & 1 ^ 1) : most >= ForeL ? 1 + (most & 1 ^ 1) : most == Hips ? (cape ? 5 : 6) : 0);
            }
            mesh.boneWeights = weights;
            mesh.bindposes = binds;
            // Red is how loose the cloth is. Green hides what is joined to a limb, and here it would hide the cape.
            for (int i = 0; i < colours.Length; i++) colours[i].g = 0f;
            if (colours.Length > 0) mesh.colors = colours;

            // Where a hand or a boot was joined to something else it would drag that along.
            var kept = new List<int>();
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                var all = mesh.GetTriangles(s);
                kept.Clear();
                for (int i = 0; i < all.Length; i += 3)
                {
                    int a = part[all[i]], b = part[all[i + 1]], c = part[all[i + 2]];
                    if (Joined(a, b) || Joined(b, c) || Joined(c, a)) continue;
                    kept.Add(all[i]); kept.Add(all[i + 1]); kept.Add(all[i + 2]);
                }
                mesh.SetTriangles(kept, s, false);
            }
            skin.sharedMesh = mesh;
            skin.bones = bones;
            skin.updateWhenOffscreen = true;
            if (!skin.TryGetComponent<Lent>(out var lent)) lent = skin.gameObject.AddComponent<Lent>();
            lent.mesh = mesh;
        }

        /// <summary>An arm and anything below it; the cape and a leg.</summary>
        static bool Joined(int a, int b)
        {
            if (a > b) (a, b) = (b, a);
            return (a == 1 || a == 2) && b > a || (a == 3 || a == 4) && b == 5;
        }

        static float Between(float from, float to, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, x));

        /// <summary>The four that count most, as one whole.</summary>
        static BoneWeight Four(float[] much, out int most)
        {
            int a = -1, b = -1, c = -1, d = -1;
            for (int i = 0; i < All; i++)
            {
                float w = much[i];
                if (a < 0 || w > much[a]) { d = c; c = b; b = a; a = i; }
                else if (b < 0 || w > much[b]) { d = c; c = b; b = i; }
                else if (c < 0 || w > much[c]) { d = c; c = i; }
                else if (d < 0 || w > much[d]) d = i;
            }
            float sum = Mathf.Max(much[a] + much[b] + much[c] + much[d], 1e-5f);
            most = a;
            return new BoneWeight { boneIndex0 = a, boneIndex1 = b, boneIndex2 = c, boneIndex3 = d, weight0 = much[a] / sum, weight1 = much[b] / sum, weight2 = much[c] / sum, weight3 = much[d] / sum };
        }

        /// <summary>The mesh goes when he goes.</summary>
        class Lent : MonoBehaviour
        {
            public Mesh mesh;
            void OnDestroy() => Destroy(mesh);
        }
    }
}
