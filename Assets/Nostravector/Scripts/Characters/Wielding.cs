using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What somebody has in their right hand: how it hangs there while they stand, run and fly, and how they strike with it. Directions
    /// are given about the character's own axes and not the hand's, so the same numbers serve the hands of every species.
    /// </summary>
    public partial class PrologueActor
    {
        Transform arm;
        Grip grip;
        string wielded;
        float armSize = 1f;
        /// <summary>The part of an energy sword that is light, what it throws on everything around, and when it was lit.</summary>
        Transform beam;
        Light shine;
        float lit;
        /// <summary>Which way it points, as the character sees it: while it is carried, and in the middle of a blow.</summary>
        Quaternion carried = Quaternion.identity, struck = Quaternion.identity, held = Quaternion.identity;
        float striking;
        /// <summary>Where the left hand takes hold in a blow with both, along the shaft from the right one, and how firmly.</summary>
        float second, both;
        /// <summary>1 with what they hold high over their head.</summary>
        [System.NonSerialized] public float aloft;

        public Grip Grip => grip;

        /// <summary>Puts an item into the right hand, or nothing. Asking for what is there already costs nothing.</summary>
        public void Wield(string id)
        {
            if (id == wielded) return;
            wielded = id;
            if (arm != null) Destroy(arm.gameObject);
            arm = beam = null;
            shine = null;
            grip = Grip.None;
            var (kind, matter) = Arms.Of(id);
            if (matter == null || !Rigged) return;
            grip = kind;
            // Light keeps its colour. Steel and stone only cut the air.
            wake = matter.glow.maxColorComponent > 0f ? matter.glow : Color.Lerp(matter.body, new Color(0.42f, 0.52f, 0.66f), 0.7f);
            trace?.Drop();
            trace = null;
            armSize = Mathf.Clamp(body.Height / 1.85f, 0.85f, Arms.Vast(matter) ? 1.6f : 1.25f);
            arm = new GameObject("Arm") { layer = gameObject.layer }.transform;
            arm.localScale = Vector3.one * armSize;
            var pen = new Pen();
            Arms.Draw(pen, kind, matter);
            Shown.Under(arm, pen, "Arm");
            if (kind == Grip.Sword && Arms.Burns(matter)) Kindle(matter);
            // On the bone, so it is hidden together with the body.
            arm.SetParent(rig[HandR].bone, true);
            carried = Pointing(Rest());
            Hold();
        }

        void Kindle(Matter of)
        {
            beam = new GameObject("Beam") { layer = gameObject.layer }.transform;
            beam.SetParent(arm, false);
            beam.localPosition = new Vector3(0f, 0f, Arms.Mouth);
            beam.localScale = new Vector3(1f, 1f, 0.01f);
            var pen = new Pen();
            Arms.Light(pen, of);
            Shown.Under(beam, pen, "Beam", false);
            shine = new GameObject("Shine").AddComponent<Light>();
            shine.transform.SetParent(arm, false);
            shine.transform.localPosition = new Vector3(0f, 0f, Arms.Mouth + Arms.Beam * 0.5f);
            shine.type = LightType.Point;
            shine.range = 5f;
            shine.color = of.glow;
            shine.intensity = 0f;
            lit = Time.time;
        }

        /// <summary>What they hold is an energy sword.</summary>
        public bool Burning => beam != null;
        /// <summary>The colour of the streak behind a blow.</summary>
        public Color Wake => wake;
        Color wake = Color.white;

        /// <summary>The end of what they hold, for the streak behind it.</summary>
        Vector3 End => arm.position + arm.forward * (Arms.Length(grip) * 0.82f * armSize);
        bool Armed => arm != null && arm.gameObject.activeSelf;

        /// <summary>Along the way it points, with the edge ahead of a stroke from above.</summary>
        static Quaternion Pointing(Vector3 way) => Quaternion.LookRotation(way, Quaternion.AngleAxis(-90f, Vector3.right) * way);

        /// <summary>Where it points while nobody strikes: swords low and ahead, spears upright, axes and pickaxes over the shoulder.</summary>
        Vector3 Rest()
        {
            float run = Mathf.InverseLerp(2.1f, 3.6f, pace), air = Mathf.Max(floating, flying);
            Vector3 way;
            if (grip == Grip.Sword) way = Vector3.Slerp(Vector3.Slerp(new Vector3(0.10f, -0.40f, 0.91f), new Vector3(0.24f, 0.62f, 0.74f), run), new Vector3(0.42f, -0.50f, -0.75f), air);
            else if (Upright) way = Vector3.Slerp(Vector3.Slerp(new Vector3(0.05f, 0.99f, 0.10f), new Vector3(0.10f, 0.50f, 0.86f), run), new Vector3(0.12f, 0.30f, 0.94f), air);
            // Across the chest, with the muzzle low
            else if (grip == Grip.Rifle) way = Vector3.Slerp(Vector3.Slerp(new Vector3(-0.62f, -0.18f, 0.76f), new Vector3(-0.74f, 0.44f, 0.50f), run), new Vector3(-0.30f, -0.50f, 0.81f), air);
            else way = new Vector3(0.12f, 0.74f, -0.66f);
            // Rolling, it lies across the body, where it stays clear of the ground.
            if (stunt == Stunt.Roll) way = new Vector3(0.96f, 0.16f, 0.22f);
            float up = Mathf.Max(aloft, Mathf.Max(cheer, greet));
            return up > 0f ? Vector3.Slerp(way, new Vector3(0.10f, 0.97f, 0.22f), up) : way;
        }

        /// <summary>Carried like a staff rather than over the shoulder.</summary>
        bool Upright => grip == Grip.Spear || grip == Grip.Naginata;

        /// <summary>The arm that carries it. Comes after the stride and before the blow.</summary>
        void Bear(float dt)
        {
            striking = both = 0f;
            if (arm == null) return;
            float free = (1f - afloat) * (1f - greet) * (1f - cheer) * (1f - dance) * (1f - kneel) * (1f - Mathf.Clamp01(collapse * 3f)), moving = Mathf.Max(going, Mathf.Max(flying, floating));
            Vector3 upper, fore;
            float w;
            if (grip == Grip.Sword) { upper = new Vector3(5f, 0f, 10f); fore = new Vector3(-24f, 0f, 0f); w = Mathf.Lerp(0.9f, 0.35f, moving); }
            else if (Upright) { upper = new Vector3(-8f, 0f, 14f); fore = new Vector3(-62f, 0f, 0f); w = Mathf.Lerp(0.95f, 0.72f, moving); }
            else if (grip == Grip.Rifle) { upper = new Vector3(6f, 0f, 16f); fore = new Vector3(-74f, -24f, 0f); w = Mathf.Lerp(0.95f, 0.80f, moving); }
            else { upper = new Vector3(-16f, 0f, 12f); fore = new Vector3(-124f, 0f, 0f); w = Mathf.Lerp(0.95f, 0.86f, moving); }
            w *= free;
            if (aloft > 0f) { upper = Vector3.Lerp(upper, new Vector3(-166f, 0f, 10f), aloft); fore = Vector3.Lerp(fore, new Vector3(-10f, 0f, 0f), aloft); w = Mathf.Lerp(w, 1f, aloft); }
            pose[ArmR] = Vector3.Lerp(pose[ArmR], upper, w);
            pose[ForearmR] = Vector3.Lerp(pose[ForearmR], fore, w);
            float set = Mathf.SmoothStep(0f, 1f, poise) * free * (1f - Mathf.InverseLerp(4.2f, 6.5f, pace)) * (stunt == Stunt.Roll ? 0f : 1f) * (1f - aloft);
            carried = Quaternion.Slerp(carried, Pointing(set > 0f ? Vector3.Slerp(Rest(), Aim, set) : Rest()), 1f - Mathf.Exp(-dt * (stunt != Stunt.None || guard > 0f ? 24f : 11f)));
        }

        /// <summary>Seconds that a blow takes.</summary>
        static float Lasts(Grip grip, int blow) => grip switch
        {
            Grip.Sword => blow == 2 ? 0.60f : 0.44f,
            Grip.Axe => blow == 2 ? 0.78f : 0.62f,
            Grip.Spear => blow == 2 ? 0.70f : 0.48f,
            Grip.Naginata => blow == 2 ? 0.72f : 0.52f,
            Grip.Scythe => blow == 2 ? 0.86f : 0.66f,
            Grip.Pick => 0.62f,
            Grip.Rifle => 0.50f,
            _ => Lengths[blow]
        };

        /// <summary>
        /// One blow with whatever is held, laid over the pose. Swords and axes cut down from the right, back from the left and then from
        /// above with both hands; naginatas and scythes sweep from side to side in both hands; spears are thrust; a pickaxe always comes down from above.
        /// </summary>
        /// <param name="swing">0 with the arm drawn back, 1 when it has landed. It goes a little beyond both.</param>
        /// <param name="hips">The same for the hips and legs, which are ahead of it, and for the shoulders in between.</param>
        /// <returns>How far the feet leave the ground.</returns>
        float Blow(float swing, float hips, float chest, float u, float hit, float done)
        {
            float W(float a, float b) => Mathf.LerpUnclamped(a, b, swing);
            float H(float a, float b) => Mathf.LerpUnclamped(a, b, hips);
            float C(float a, float b) => Mathf.LerpUnclamped(a, b, chest);
            Vector3 from, over, to;
            float lift = 0f;
            if (grip == Grip.Rifle)
            {
                // To the shoulder, and it kicks. There is nothing to swing
                float up = Mathf.Clamp01(swing + 1f) , kick = u > hit ? Mathf.Exp(-(u - hit) * 9f) * (1f + 0.8f * Charged) : 0f;
                both = 1f; second = 0.36f;
                Lay(Hips, 4f - 3f * kick, 20f); Lay(Chest, 7f - 7f * kick, 14f); Lay(Head_, -6f + 3f * kick, -32f);
                Lay(ArmR, -62f - 8f * kick, 0f, 8f); Lay(ForearmR, -58f - 16f * kick, -10f);
                Lay(ArmL, -82f - 4f * kick, 0f, -20f); Lay(ForearmL, -22f);
                Lay(ThighL, -22f, 0f, -3f); Lay(ShinL, 26f); Lay(FootL, -4f);
                Lay(ThighR, 12f, 0f, 4f); Lay(ShinR, 20f); Lay(FootR, -20f);
                struck = Pointing(new Vector3(-0.02f * up, 0.02f + 0.14f * kick, 1f).normalized);
                striking = 1f - done;
                return 0f;
            }
            both = attack == 2 || grip == Grip.Pick || Arms.Long(grip) ? 1f : 0f;
            second = grip == Grip.Sword ? -0.10f : !Arms.Long(grip) ? -0.22f : attack == 2 || attack == 1 && grip != Grip.Spear ? -0.34f : 0.34f;
            if (attack == 2 || grip == Grip.Pick)
            {
                float deep = grip == Grip.Pick ? 0.62f : 1f;
                Lay(Hips, H(-9f, 17f * deep), H(8f * deep, -6f * deep)); Lay(Chest, C(-19f, 35f * deep), C(10f * deep, -8f * deep)); Lay(Head_, C(8f, -19f * deep), C(-14f * deep, 10f * deep));
                Lay(ArmL, W(-146f, -56f), 0f, W(16f, 20f)); Lay(ArmR, W(-148f, -54f), 0f, W(-4f, -12f));
                Lay(ForearmL, W(-62f, -18f)); Lay(ForearmR, W(-66f, -10f));
                Lay(ThighL, H(-10f, -50f * deep)); Lay(ShinL, H(16f, 58f * deep)); Lay(FootL, H(-2f, -10f * deep));
                Lay(ThighR, H(9f, -2f * deep)); Lay(ShinR, H(16f, 58f * deep)); Lay(FootR, H(4f, -20f * deep));
                lift = (grip == Grip.Pick ? 0.03f : 0.19f + 0.08f * Charged) * Mathf.Sin(Mathf.InverseLerp(Drawn - 0.03f, hit + 0.03f, u) * Mathf.PI) * (1f - done);
                from = new Vector3(0.10f, 0.30f, -0.95f); over = new Vector3(0.03f, 0.90f, 0.43f); to = new Vector3(-0.06f, -0.46f, 0.89f);
            }
            else
            {
                if (grip == Grip.Spear)
                {
                    bool low = attack == 1;
                    Lay(Hips, H(3f, 10f), H(24f, -22f)); Lay(Chest, C(0f, 17f), C(34f, -34f)); Lay(Head_, -8f, C(-42f, 42f));
                    Lay(ArmR, W(40f, low ? -66f : -84f), 0f, W(10f, -4f)); Lay(ForearmR, W(-110f, -4f));
                    Lay(ArmL, W(-62f, -22f), 0f, W(20f, -14f)); Lay(ForearmL, W(-34f, -72f));
                    from = over = new Vector3(0.02f, low ? 0.04f : 0.12f, 1f); to = new Vector3(-0.05f, low ? -0.18f : 0.03f, 1f);
                }
                else if (Arms.Long(grip))
                {
                    // Out to one side and all the way round to the other. A scythe goes low, with more of the body behind it.
                    bool reaps = grip == Grip.Scythe;
                    float m = attack == 0 ? 1f : -1f, far = reaps ? 1.2f : 1f;
                    Lay(Hips, H(4f, reaps ? 14f : 9f), m * H(24f, -28f) * far, m * H(3f, -5f)); Lay(Chest, C(2f, reaps ? 23f : 14f), m * C(35f, -36f) * far, m * C(6f, -9f)); Lay(Head_, -8f, m * C(-44f, 50f));
                    if (attack == 0) { Lay(ArmR, W(-26f, -58f), 0f, W(40f, -26f)); Lay(ForearmR, W(-78f, -22f)); }
                    else { Lay(ArmR, W(-70f, -64f), 0f, W(-42f, 42f)); Lay(ForearmR, W(-82f, -14f)); }
                    Lay(ArmL, W(-54f, -50f), 0f, W(18f, -18f)); Lay(ForearmL, -52f);
                    if (attack == 0) { from = new Vector3(0.84f, reaps ? 0.24f : 0.36f, -0.50f); over = new Vector3(0.42f, reaps ? -0.26f : 0.02f, 0.88f); to = new Vector3(-0.90f, reaps ? -0.18f : -0.14f, 0.36f); }
                    else { from = new Vector3(-0.90f, reaps ? 0.34f : -0.26f, -0.06f); over = new Vector3(-0.22f, reaps ? 0.06f : 0.06f, 0.97f); to = new Vector3(0.92f, reaps ? -0.06f : 0.38f, 0.20f); }
                }
                else if (attack == 0)
                {
                    Lay(Hips, H(2f, 9f), H(22f, -24f), H(3f, -5f)); Lay(Chest, C(-6f, 18f), C(36f, -38f), C(7f, -10f)); Lay(Head_, -8f, C(-38f, 46f));
                    Lay(ArmR, W(-142f, -56f), 0f, W(34f, -30f)); Lay(ForearmR, W(-86f, -8f));
                    Lay(ArmL, W(-56f, -14f), 0f, W(-8f, -26f)); Lay(ForearmL, W(-90f, -74f));
                    from = new Vector3(0.36f, 0.56f, -0.75f); over = new Vector3(0.42f, 0.46f, 0.78f); to = new Vector3(-0.76f, -0.46f, 0.46f);
                }
                else
                {
                    Lay(Hips, H(4f, 7f), H(-22f, 20f), H(-3f, 4f)); Lay(Chest, C(8f, 6f), C(-40f, 34f), C(-7f, 8f)); Lay(Head_, -6f, C(44f, -36f));
                    Lay(ArmR, W(-74f, -26f), 0f, W(-44f, 52f)); Lay(ForearmR, W(-98f, -14f));
                    Lay(ArmL, W(-26f, 22f), 0f, W(-12f, -30f)); Lay(ForearmL, W(-66f, -42f));
                    from = new Vector3(-0.80f, 0.28f, -0.54f); over = new Vector3(-0.10f, 0.12f, 0.99f); to = new Vector3(0.93f, 0.06f, 0.34f);
                }
                Lay(ThighL, H(-20f, -40f), 0f, -3f); Lay(ShinL, H(30f, 42f)); Lay(FootL, H(-6f, 0f));
                Lay(ThighR, H(4f, 24f), 0f, 4f); Lay(ShinR, H(28f, 15f)); Lay(FootR, H(-20f, -24f));
            }

            from.Normalize(); over.Normalize(); to.Normalize();
            Vector3 Way(float t) => t < 0.5f ? Vector3.SlerpUnclamped(from, over, t * 2f) : Vector3.SlerpUnclamped(over, to, t * 2f - 1f);
            var way = Way(swing);
            // The edge goes first.
            var course = Way(swing + 0.04f) - Way(swing - 0.04f);
            struck = grip == Grip.Spear && attack < 2 || course.sqrMagnitude < 1e-6f ? Pointing(way) : Quaternion.LookRotation(way, -course);
            return lift;
        }

        /// <summary>Once the bones are where they belong.</summary>
        void Hold()
        {
            if (arm == null) return;
            // Nobody swims with a spear in their hand.
            bool out_ = afloat < 0.4f && collapse < 0.3f && !Folded;
            if (arm.gameObject.activeSelf != out_) arm.gameObject.SetActive(out_);
            if (!out_) return;
            Transform hand = rig[HandR].bone, fore = rig[ForearmR].bone;
            if (beam != null)
            {
                // It grows out of the hilt, and never burns quite evenly.
                float grown = Mathf.SmoothStep(0.01f, 1f, (Time.time - lit) / 0.24f);
                beam.localScale = new Vector3(1f, 1f, grown);
                shine.intensity = grown * (1.5f + 0.15f * Mathf.Sin(Time.time * 37f));
            }
            float ward = guard * (1f - striking);
            // A blow on the guard knocks the weapon back towards whoever holds it.
            held = Quaternion.Slerp(ward > 0f ? Quaternion.Slerp(carried, Pointing(Vector3.Slerp(Ward, new Vector3(-0.30f, 0.90f, -0.30f), 0.5f * jar * jar)), ward) : carried, struck, striking);
            if (cut > 0f) held = Quaternion.Slerp(held, gone, Mathf.SmoothStep(0f, 1f, cut));
            arm.SetPositionAndRotation(hand.position + (hand.position - fore.position).normalized * (0.085f * armSize), transform.rotation * held);
            float set = TwoHanded && stunt == Stunt.None ? steady * (1f - striking) * (1f - ward) : 0f, blow = both * striking, grasp = Mathf.Max(Mathf.Max(blow, ward), set);
            if (grasp > 0.01f) Grasp(arm.position + arm.forward * ((blow * second + ward * Warding + set * Aiming) / (blow + ward + set) * armSize), grasp);
            Trace();
        }

        Sweep trace;
        /// <summary>What a blade leaves in the air behind it.</summary>
        void Trace()
        {
            if (traceless || grip is Grip.None or Grip.Rifle || beam == null && grip == Grip.Pick) { trace?.End(); return; }
            bool cuts = attack >= 0 && attackTime > Drawn && attackTime < 0.60f;
            if (trace == null)
            {
                if (!cuts || transform.parent == null) return;
                trace = new Sweep(transform.parent, Wake);
            }
            if (cuts || trace.Shown) trace.Follow(arm.position, End + arm.forward * (0.16f * armSize), cuts, step_, beam != null ? 1.4f : 0.6f + 0.5f * Charged);
        }

        /// <summary>Lets go of it when the world moves under them.</summary>
        public void Untraced() => trace?.End();
        void OnDestroy() => trace?.Drop();

        /// <summary>Brings the left hand to a spot by bending its elbow, as far as the arm is long.</summary>
        void Grasp(Vector3 spot, float w)
        {
            Transform a = rig[ArmL].bone, b = rig[ForearmL].bone, c = rig[HandL].bone;
            Quaternion a0 = a.rotation, b0 = b.rotation;
            Vector3 pa = a.position, pb = b.position, pc = c.position, to = spot - (pc - pb).normalized * (0.085f * armSize);
            float ab = (pb - pa).magnitude, bc = (pc - pb).magnitude, ac = (pc - pa).magnitude, at = Mathf.Clamp((to - pa).magnitude, Mathf.Abs(ab - bc) + 0.03f, ab + bc - 0.004f);
            var axis = Vector3.Cross(pc - pa, pb - pa);
            if (axis.sqrMagnitude < 1e-6f || ac < 0.01f) return;
            axis.Normalize();
            float Corner(float p, float q, float opposite) => Mathf.Acos(Mathf.Clamp((p * p + q * q - opposite * opposite) / (2f * p * q), -1f, 1f)) * Mathf.Rad2Deg;
            a.rotation = Quaternion.AngleAxis(Corner(ab, at, bc) - Corner(ab, ac, bc), axis) * a.rotation;
            b.rotation = Quaternion.AngleAxis(Corner(ab, bc, at) - Corner(ab, bc, ac), axis) * b.rotation;
            a.rotation = Quaternion.FromToRotation(c.position - pa, to - pa) * a.rotation;
            Quaternion a1 = a.rotation, b1 = b.rotation;
            a.rotation = Quaternion.Slerp(a0, a1, w);
            b.rotation = Quaternion.Slerp(b0, b1, w);
        }
    }
}
