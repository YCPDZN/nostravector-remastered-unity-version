using System;
using System.Collections.Generic;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// The characters were modelled in one piece, standing still: hands are joined to hips, sleeves to capes and plates to the legs behind
    /// them. Once somebody swings an arm, rolls or sits down, those faces are pulled into long smears of texture. This finds them, by
    /// putting the body into the hardest poses of the game and measuring every edge. Skin that ends at a joint from one face to the next
    /// is given more faces to bend over, scraps that went along with the wrong limb are given back, and what still joins two parts that
    /// have nothing to do with each other is cut. Plain numbers only, so it can be tried without Unity. ModelMender.cs hands it the models.
    /// </summary>
    public static class Mend
    {
        public const int Hips = 0, Chest = 1, Head = 2, ThighL = 3, ThighR = 4, ShinL = 5, ShinR = 6, FootL = 7, FootR = 8,
            ArmL = 9, ArmR = 10, ForearmL = 11, ForearmR = 12, HandL = 13, HandR = 14, Known = 15;
        public static readonly string[] Names = { "Hips", "Chest", "Head", "Thigh_L", "Thigh_R", "Shin_L", "Shin_R", "Foot_L", "Foot_R", "Arm_L", "Arm_R", "Forearm_L", "Forearm_R", "Hand_L", "Hand_R" };
        static readonly int[] Parent = { -1, Hips, Chest, Hips, Hips, ThighL, ThighR, ShinL, ShinR, Chest, Chest, ArmL, ArmR, ForearmL, ForearmR };

        /// <summary>An edge has torn when it is this many times as long as it was made, and this much longer in metres (for somebody of 1.85 m).</summary>
        const float Torn = 2.3f, Least = 0.026f, Hopeless = 2.9f, HopelessLeast = 0.045f;

        // ------------------------------------------------------------ the hardest things that a body does

        /// <summary>Degrees about the character's own axes, as in Locomotion.cs: bone, x, y, z.</summary>
        static readonly float[][] Poses =
        {
            // rolling
            new float[] { Hips,14,0,0, Chest,50,0,0, Head,34,0,0, ThighL,-108,0,0, ShinL,126,0,0, FootL,18,0,0, ThighR,-116,0,0, ShinR,122,0,0, FootR,14,0,0, ArmL,-58,0,6, ForearmL,-84,0,0, ArmR,-50,0,-4, ForearmR,-88,0,0 },
            // both hands high over the head, and down in front
            new float[] { Hips,-6,0,0, Chest,-16,0,0, Head,6,0,0, ArmL,-156,0,14, ArmR,-156,0,-8, ForearmL,-62,0,0, ForearmR,-66,0,0, ThighL,-8,0,0, ShinL,12,0,0, ThighR,8,0,0, ShinR,12,0,0 },
            new float[] { Hips,16,0,0, Chest,36,0,0, Head,-18,0,0, ArmL,-56,0,20, ArmR,-54,0,-14, ForearmL,-16,0,0, ForearmR,-10,0,0, ThighL,-50,0,0, ShinL,58,0,0, FootL,-10,0,0, ThighR,12,0,0, ShinR,56,0,0, FootR,-24,0,0 },
            // a cut from the right, drawn back and landed; and from the left
            new float[] { Hips,5,18,0, Chest,-4,40,0, Head,-8,-36,0, ArmR,-142,0,36, ForearmR,-84,0,0, ArmL,-50,0,-16, ForearmL,-96,0,0, ThighL,-24,0,0, ShinL,28,0,0, ThighR,6,0,0, ShinR,24,0,0, FootR,-18,0,0 },
            new float[] { Hips,6,-22,0, Chest,18,-44,0, Head,-8,42,0, ArmR,-60,0,-34, ForearmR,-10,0,0, ArmL,24,0,-28, ForearmL,-70,0,0, ThighL,-44,0,0, ShinL,46,0,0, ThighR,24,0,0, ShinR,14,0,0, FootR,-20,0,0 },
            new float[] { Hips,5,-20,0, Chest,8,-42,0, Head,-6,38,0, ArmR,-76,0,-46, ForearmR,-96,0,0, ArmL,-26,0,-24, ForearmL,-64,0,0, ThighR,-26,0,0, ShinR,30,0,0, ThighL,10,0,0, ShinL,26,0,0 },
            new float[] { Hips,6,18,0, Chest,12,38,0, Head,-6,-32,0, ArmR,-84,0,52, ForearmR,-8,0,0, ArmL,28,0,-26, ForearmL,-50,0,0, ThighL,-40,0,0, ShinL,42,0,0, ThighR,22,0,0, ShinR,16,0,0 },
            // a thrust drawn back
            new float[] { Hips,6,16,0, Chest,2,34,0, Head,-8,-32,0, ArmR,40,0,12, ForearmR,-110,0,0, ArmL,-66,0,22, ForearmL,-40,0,0 },
            // thrown back, and open
            new float[] { Hips,-10,0,0, Chest,-24,0,0, Head,10,0,0, ThighL,-32,0,0, ShinL,46,0,0, ThighR,14,0,0, ShinR,38,0,0, FootR,-26,0,0, ArmL,-66,0,-64, ForearmL,-24,0,0, ArmR,-72,0,68, ForearmR,-20,0,0 },
            // sprinting, one side and the other
            new float[] { Hips,6,-7,0, Chest,11,14,0, ThighL,-68,0,0, ShinL,76,0,0, ThighR,24,0,0, ShinR,40,0,0, FootR,26,0,0, ArmL,64,0,-9, ForearmL,-104,0,0, ArmR,-52,0,9, ForearmR,-80,0,0 },
            new float[] { Hips,6,7,0, Chest,11,-14,0, ThighR,-68,0,0, ShinR,76,0,0, ThighL,24,0,0, ShinL,40,0,0, FootL,26,0,0, ArmR,64,0,9, ForearmR,-104,0,0, ArmL,-52,0,-9, ForearmL,-80,0,0 },
            // sitting, on one knee, waving and cheering
            new float[] { ThighL,-78,0,0, ThighR,-74,0,0, ShinL,80,0,0, ShinR,72,0,0, ArmR,-24,0,2, ForearmR,-46,-18,0, ArmL,-34,0,-30, ForearmL,-22,0,0 },
            new float[] { ThighL,-82,0,0, ThighR,6,0,0, ShinL,84,0,0, ShinR,84,0,0, ArmR,-28,0,92, ForearmR,-14,0,70 },
            new float[] { ArmL,-128,0,-26, ArmR,-128,0,26, ForearmL,-26,0,0, ForearmR,-26,0,0 },
            // guarding
            new float[] { Hips,5,12,0, Chest,9,-4,0, ArmR,-42,0,-24, ForearmR,-112,0,0, ArmL,-54,0,24, ForearmL,-100,0,0, ThighL,-34,0,0, ShinL,40,0,0, ThighR,10,0,0, ShinR,32,0,0 }
        };

        public struct Result { public int torn, left, cut, moved; }

        // ------------------------------------------------------------ the work

        /// <param name="p">Every point in metres, as the character stands: x to its right, y up, z ahead. Three numbers each.</param>
        /// <param name="tris">Three points to a face.</param>
        /// <param name="w">How much each point follows each bone: Bones numbers a point. The first fifteen are those of Names. It is changed.</param>
        /// <param name="under">For every bone which of the fifteen it moves with. The first fifteen move with themselves.</param>
        /// <param name="joints">Where the fifteen turn. Three numbers each.</param>
        /// <param name="cut">The faces that have to go.</param>
        public static Result Heal(float[] p, int[] tris, float[] w, int bones, int[] under, float[] joints, out bool[] cut)
        {
            int faces = tris.Length / 3, points = p.Length / 3;
            cut = new bool[faces];
            var result = new Result();
            // Points that lie on each other are one: the model is only split there because the picture is.
            var one = new int[points];
            var at = new Dictionary<(float, float, float), int>(points);
            var first = new List<int>(points);
            for (int i = 0; i < points; i++)
            {
                var key = (p[i * 3], p[i * 3 + 1], p[i * 3 + 2]);
                if (!at.TryGetValue(key, out int k)) { at[key] = k = first.Count; first.Add(i); }
                one[i] = k;
            }
            int n = first.Count;
            float top = 0f, low = float.MaxValue;
            for (int i = 0; i < points; i++) { top = Math.Max(top, p[i * 3 + 1]); low = Math.Min(low, p[i * 3 + 1]); }
            float size = Math.Max(0.3f, (top - low) / 1.85f);
            var x = new float[n * 3];
            var v = new float[n * bones];
            for (int k = 0; k < n; k++)
            {
                Array.Copy(p, first[k] * 3, x, k * 3, 3);
                Array.Copy(w, first[k] * bones, v, k * bones, bones);
            }
            var was = (float[])v.Clone();
            var t = new int[tris.Length];
            for (int i = 0; i < t.Length; i++) t[i] = one[tris[i]];

            // Who is next to whom, and where the model ends. Another piece begins there, so it has to stay as it is around the neck.
            // Both ends in one number, mixed so that neighbours do not end up in the same drawer of the dictionary.
            long Key(int a, int b) => a < b ? (long)a * n + b : (long)b * n + a;
            var edges = new Dictionary<long, int>(faces * 2);
            for (int f = 0; f < faces; f++)
                for (int e = 0; e < 3; e++)
                {
                    int a = t[f * 3 + e], b = t[f * 3 + (e + 1) % 3];
                    if (a == b) continue;
                    long key = Key(a, b);
                    edges.TryGetValue(key, out int many);
                    edges[key] = many + 1;
                }
            int E = edges.Count, at_ = 0;
            int[] ea = new int[E], eb = new int[E];
            var rest = new float[E];
            var pinned = new bool[n];
            float neck = joints[Head * 3 + 1] - 0.12f * size;
            foreach (var pair in edges)
            {
                int a = (int)(pair.Key / n), b = (int)(pair.Key % n);
                ea[at_] = a; eb[at_] = b;
                rest[at_] = Far(x, a, b);
                if (pair.Value == 1) { if (x[a * 3 + 1] > neck) pinned[a] = true; if (x[b * 3 + 1] > neck) pinned[b] = true; }
                at_++;
            }
            var start = new int[n + 1];
            for (int e = 0; e < E; e++) { start[ea[e] + 1]++; start[eb[e] + 1]++; }
            for (int i = 0; i < n; i++) start[i + 1] += start[i];
            var fill = (int[])start.Clone();
            int[] near = new int[E * 2], via = new int[E * 2];
            for (int e = 0; e < E; e++) { near[fill[ea[e]]] = eb[e]; via[fill[ea[e]]++] = e; near[fill[eb[e]]] = ea[e]; via[fill[eb[e]]++] = e; }

            var turns = new List<float[]>();
            foreach (var pose in Poses) turns.Add(Bones(pose, joints));
            var stretch = new float[E];     // times as long, at worst
            var longer = new float[E];      // metres, at worst
            var shut = new bool[E];         // joins what does not belong together: nothing is passed on over it
            var main = new int[n];

            void Measure()
            {
                Array.Clear(stretch, 0, E); Array.Clear(longer, 0, E);
                var y = new float[n * 3];
                foreach (var turn in turns)
                {
                    Pose(x, v, bones, under, turn, y, n);
                    for (int e = 0; e < E; e++)
                    {
                        float far = Far(y, ea[e], eb[e]), more = far - rest[e], times = far / Math.Max(rest[e], 0.002f * size);
                        if (more > longer[e]) longer[e] = more;
                        if (times > stretch[e]) stretch[e] = times;
                    }
                }
            }
            bool Bad(int e, float times, float least) => stretch[e] > times && longer[e] > least * size;
            void Sort() { for (int k = 0; k < n; k++) main[k] = Most(v, k, bones, under); }

            Measure();
            for (int e = 0; e < E; e++) if (Bad(e, Hopeless, HopelessLeast)) result.torn++;
            if (result.torn == 0) return result;

            // A plate over the hip that is joined to the hand beside it belongs to the hip. A hand is no bigger than a hand.
            for (int round = 0; round < 2; round++)
            {
                Sort();
                if (!Astray(n, start, near, x, v, bones, main, pinned, joints, size)) break;
            }
            // What went along with the wrong limb: a scrap of a coat that hangs from a hand, a buckle that walks off with a wrist.
            for (int round = 0; round < 3; round++)
            {
                Sort();
                if (!Return(n, start, near, x, v, bones, under, main, pinned)) break;
            }
            Sort();
            for (int e = 0; e < E; e++) shut[e] = Strangers(main[ea[e]], main[eb[e]]);

            // The rest is a joint without enough faces to bend over. How far they follow one bone or the other changes little by little.
            var soft = new bool[n];
            var next = new float[n * bones];
            int before = int.MaxValue;
            for (int round = 0; round < 9; round++)
            {
                Measure();
                int any = 0;
                var grown = new bool[n];
                for (int e = 0; e < E; e++)
                    if (!shut[e] && Bad(e, Torn, Least)) { any++; if (!pinned[ea[e]]) grown[ea[e]] = true; if (!pinned[eb[e]]) grown[eb[e]] = true; }
                // What is left by now is held by something that stays as it is.
                if (any == 0 || any > before * 0.97f) break;
                before = any;
                for (int ring = 0; ring < 3 + round / 2; ring++)
                {
                    var wider = (bool[])grown.Clone();
                    for (int e = 0; e < E; e++) if (!shut[e]) { if (grown[ea[e]] && !pinned[eb[e]]) wider[eb[e]] = true; if (grown[eb[e]] && !pinned[ea[e]]) wider[ea[e]] = true; }
                    grown = wider;
                }
                for (int k = 0; k < n; k++) soft[k] = grown[k];
                for (int pass = 0; pass < 14; pass++)
                {
                    for (int k = 0; k < n; k++)
                    {
                        if (!soft[k]) continue;
                        float all = 0f;
                        for (int b = 0; b < bones; b++) next[k * bones + b] = 0f;
                        for (int i = start[k]; i < start[k + 1]; i++)
                        {
                            if (shut[via[i]]) continue;
                            int m = near[i] * bones;
                            for (int b = 0; b < bones; b++) next[k * bones + b] += v[m + b];
                            all++;
                        }
                        for (int b = 0; b < bones; b++) next[k * bones + b] = all > 0f ? 0.35f * v[k * bones + b] + 0.65f * next[k * bones + b] / all : v[k * bones + b];
                    }
                    for (int k = 0; k < n; k++) if (soft[k]) Array.Copy(next, k * bones, v, k * bones, bones);
                }
            }

            // No point follows more than four bones.
            for (int k = 0; k < n; k++) Four(v, k * bones, bones);
            Measure();
            var gone = new Dictionary<long, bool>();
            for (int e = 0; e < E; e++) if (Bad(e, Hopeless, HopelessLeast)) { result.left++; gone[Key(ea[e], eb[e])] = true; }
            for (int f = 0; f < faces; f++)
                for (int e = 0; e < 3; e++)
                {
                    int a = t[f * 3 + e], b = t[f * 3 + (e + 1) % 3];
                    if (gone.ContainsKey(Key(a, b))) cut[f] = true;
                }
            Crumbs(t, n, cut);
            foreach (bool c in cut) if (c) result.cut++;
            for (int k = 0; k < n; k++) for (int b = 0; b < bones; b++) if (Math.Abs(v[k * bones + b] - was[k * bones + b]) > 0.01f) { result.moved++; break; }
            for (int i = 0; i < points; i++) Array.Copy(v, one[i] * bones, w, i * bones, bones);
            return result;
        }

        /// <summary>What a cut leaves over that hangs from nothing any more goes with it.</summary>
        static void Crumbs(int[] t, int n, bool[] cut)
        {
            var root = new int[n];
            for (int i = 0; i < n; i++) root[i] = i;
            int Root(int i) { while (root[i] != i) i = root[i] = root[root[i]]; return i; }
            for (int f = 0; f < cut.Length; f++) if (!cut[f]) { root[Root(t[f * 3 + 1])] = Root(t[f * 3]); root[Root(t[f * 3 + 2])] = Root(t[f * 3]); }
            var many = new int[n];
            var beside = new bool[n];
            for (int f = 0; f < cut.Length; f++)
                if (cut[f]) for (int e = 0; e < 3; e++) beside[Root(t[f * 3 + e])] = true;
                else many[Root(t[f * 3])]++;
            for (int f = 0; f < cut.Length; f++) if (!cut[f] && beside[Root(t[f * 3])] && many[Root(t[f * 3])] < 90) cut[f] = true;
        }

        /// <summary>Two parts that only touch, and are not each other's neighbours in a body.</summary>
        static bool Strangers(int a, int b)
        {
            if (a == b || Parent[a] == b || Parent[b] == a) return false;
            bool arm = a >= ArmL || b >= ArmL, low = a >= ShinL && a <= FootR || b >= ShinL && b <= FootR;
            // Belts and collars reach over a joint or two.
            if (!arm && !low) return false;
            if (arm && (a >= ForearmL || b >= ForearmL)) return true;
            return a != Head && b != Head;
        }

        /// <summary>
        /// Points that follow a forearm or a hand, but are far from it and beside something else that they are joined to, follow that. What
        /// somebody holds is far from the hand too, but it is joined to nothing else.
        /// </summary>
        static bool Astray(int n, int[] start, int[] near, float[] x, float[] v, int bones, int[] main, bool[] pinned, float[] joints, float size)
        {
            var out_ = new bool[n];
            for (int k = 0; k < n; k++)
            {
                if (main[k] < ForearmL || pinned[k]) continue;
                int side = (main[k] - ForearmL) % 2;
                float arm = Beside(x, k, joints, ForearmL + side, HandL + side, 0f, 1f), hand = Beside(x, k, joints, ForearmL + side, HandL + side, 1f, 1f + 0.19f * size / Length(joints, ForearmL + side, HandL + side));
                out_[k] = arm > 0.115f * size && hand > 0.095f * size;
            }
            var seen = new bool[n];
            var stack = new Stack<int>();
            var list = new List<int>();
            bool any = false;
            for (int i = 0; i < n; i++)
            {
                if (!out_[i] || seen[i]) continue;
                list.Clear();
                seen[i] = true;
                stack.Push(i);
                int own = 0, strange = 0;
                var around = new float[bones];
                while (stack.Count > 0)
                {
                    int k = stack.Pop();
                    list.Add(k);
                    for (int j = start[k]; j < start[k + 1]; j++)
                    {
                        int o = near[j];
                        if (out_[o]) { if (!seen[o]) { seen[o] = true; stack.Push(o); } continue; }
                        if (main[o] >= ArmL) { own++; continue; }
                        strange++;
                        for (int b = 0; b < bones; b++) around[b] += v[o * bones + b];
                    }
                }
                if (strange == 0 || strange * 3 < own) continue;
                foreach (int k in list) for (int b = 0; b < bones; b++) v[k * bones + b] = around[b] / strange;
                any = true;
            }
            return any;
        }

        static float Length(float[] joints, int a, int b) => Math.Max(0.05f, Far(joints, a, b));

        /// <summary>How far a point is from a stretch of the line through two joints.</summary>
        static float Beside(float[] x, int k, float[] joints, int a, int b, float from, float to)
        {
            float ax = joints[a * 3], ay = joints[a * 3 + 1], az = joints[a * 3 + 2], dx = joints[b * 3] - ax, dy = joints[b * 3 + 1] - ay, dz = joints[b * 3 + 2] - az;
            float px = x[k * 3] - ax, py = x[k * 3 + 1] - ay, pz = x[k * 3 + 2] - az, t = (px * dx + py * dy + pz * dz) / Math.Max(1e-6f, dx * dx + dy * dy + dz * dz);
            t = Math.Min(to, Math.Max(from, t));
            px -= dx * t; py -= dy * t; pz -= dz * t;
            return (float)Math.Sqrt(px * px + py * py + pz * pz);
        }

        /// <summary>Pieces that follow a limb, but hang together with something else and not with the rest of that limb, follow what is around them.</summary>
        static bool Return(int n, int[] start, int[] near, float[] x, float[] v, int bones, int[] under, int[] main, bool[] pinned)
        {
            var piece = new int[n];
            for (int i = 0; i < n; i++) piece[i] = -1;
            var lists = new List<List<int>>();
            var stack = new Stack<int>();
            for (int i = 0; i < n; i++)
            {
                if (piece[i] >= 0) continue;
                var list = new List<int>();
                piece[i] = lists.Count;
                stack.Push(i);
                while (stack.Count > 0)
                {
                    int k = stack.Pop();
                    list.Add(k);
                    for (int j = start[k]; j < start[k + 1]; j++) if (piece[near[j]] < 0 && main[near[j]] == main[i]) { piece[near[j]] = piece[i]; stack.Push(near[j]); }
                }
                lists.Add(list);
            }
            var largest = new int[Known];
            foreach (var list in lists) largest[main[list[0]]] = Math.Max(largest[main[list[0]]], list.Count);
            bool any = false;
            foreach (var list in lists)
            {
                int mine = main[list[0]];
                if (mine < ThighL || list.Count > largest[mine] * 0.12f) continue;
                // Who is around it?
                var around = new float[bones];
                var who = new int[Known];
                int all = 0, strange = 0;
                foreach (int k in list)
                    for (int j = start[k]; j < start[k + 1]; j++)
                    {
                        int o = near[j];
                        if (piece[o] == piece[k]) continue;
                        for (int b = 0; b < bones; b++) around[b] += v[o * bones + b];
                        who[main[o]]++;
                        all++;
                        if (Strangers(mine, main[o])) strange++;
                    }
                if (all == 0 || strange * 2 < all) continue;
                int most = 0;
                for (int b = 1; b < Known; b++) if (who[b] > who[most]) most = b;
                foreach (int k in list)
                {
                    if (pinned[k]) continue;
                    for (int b = 0; b < bones; b++) v[k * bones + b] = around[b] / all;
                }
                any = true;
            }
            return any;
        }

        static int Most(float[] v, int k, int bones, int[] under)
        {
            Span<float> sum = stackalloc float[Known];
            for (int b = 0; b < bones; b++) sum[under[b]] += v[k * bones + b];
            int most = 0;
            for (int b = 1; b < Known; b++) if (sum[b] > sum[most]) most = b;
            return most;
        }

        static void Four(float[] v, int at, int bones)
        {
            float all = 0f;
            for (int kept = 0; kept < 4; kept++)
            {
                int best = -1;
                for (int b = 0; b < bones; b++) if (v[at + b] > 0.004f && (best < 0 || v[at + b] > v[at + best])) best = b;
                if (best < 0) break;
                all += v[at + best];
                v[at + best] = -v[at + best];
            }
            if (all <= 0f) return;
            for (int b = 0; b < bones; b++) v[at + b] = v[at + b] < 0f ? -v[at + b] / all : 0f;
        }

        static float Far(float[] x, int a, int b)
        {
            float u = x[a * 3] - x[b * 3], v = x[a * 3 + 1] - x[b * 3 + 1], w = x[a * 3 + 2] - x[b * 3 + 2];
            return (float)Math.Sqrt(u * u + v * v + w * w);
        }

        /// <summary>For each of the fifteen how it turns and moves: twelve numbers.</summary>
        static float[] Bones(float[] pose, float[] joints)
        {
            var turn = new float[Known * 3];
            for (int i = 0; i < pose.Length; i += 4) Array.Copy(pose, i + 1, turn, (int)pose[i] * 3, 3);
            var all = new float[Known * 12];
            for (int k = 0; k < Known; k++)
            {
                double rx = turn[k * 3] * Math.PI / 180.0, ry = turn[k * 3 + 1] * Math.PI / 180.0, rz = turn[k * 3 + 2] * Math.PI / 180.0;
                double cx = Math.Cos(rx), sx = Math.Sin(rx), cy = Math.Cos(ry), sy = Math.Sin(ry), cz = Math.Cos(rz), sz = Math.Sin(rz);
                // About z, then x, then y, as Locomotion.cs sets a bone
                double[] r = { cy * cz + sy * sx * sz, -cy * sz + sy * sx * cz, sy * cx, cx * sz, cx * cz, -sx, -sy * cz + cy * sx * sz, sy * sz + cy * sx * cz, cy * cx };
                double jx = joints[k * 3], jy = joints[k * 3 + 1], jz = joints[k * 3 + 2];
                double[] m = new double[9], j = { jx, jy, jz };
                if (Parent[k] < 0) m = r;
                else
                {
                    int q = Parent[k] * 12;
                    for (int a = 0; a < 3; a++)
                    {
                        for (int b = 0; b < 3; b++) m[a * 3 + b] = all[q + a * 4] * r[b] + all[q + a * 4 + 1] * r[3 + b] + all[q + a * 4 + 2] * r[6 + b];
                        j[a] = all[q + a * 4] * jx + all[q + a * 4 + 1] * jy + all[q + a * 4 + 2] * jz + all[q + a * 4 + 3];
                    }
                }
                for (int a = 0; a < 3; a++)
                {
                    for (int b = 0; b < 3; b++) all[k * 12 + a * 4 + b] = (float)m[a * 3 + b];
                    all[k * 12 + a * 4 + 3] = (float)(j[a] - m[a * 3] * jx - m[a * 3 + 1] * jy - m[a * 3 + 2] * jz);
                }
            }
            return all;
        }

        static void Pose(float[] x, float[] v, int bones, int[] under, float[] turn, float[] y, int n)
        {
            for (int k = 0; k < n; k++)
            {
                float px = x[k * 3], py = x[k * 3 + 1], pz = x[k * 3 + 2], a = 0f, b = 0f, c = 0f;
                for (int i = 0; i < bones; i++)
                {
                    float w = v[k * bones + i];
                    if (w == 0f) continue;
                    int q = under[i] * 12;
                    a += w * (turn[q] * px + turn[q + 1] * py + turn[q + 2] * pz + turn[q + 3]);
                    b += w * (turn[q + 4] * px + turn[q + 5] * py + turn[q + 6] * pz + turn[q + 7]);
                    c += w * (turn[q + 8] * px + turn[q + 9] * py + turn[q + 10] * pz + turn[q + 11]);
                }
                y[k * 3] = a; y[k * 3 + 1] = b; y[k * 3 + 2] = c;
            }
        }
    }
}
