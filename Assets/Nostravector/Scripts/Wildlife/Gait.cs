using UnityEngine;

namespace Nostravector
{
    /// <summary>Which bone is which in an animal, looked up once for a kind.</summary>
    public class Limbs
    {
        public readonly int body, neck, head, tail, tip, trunk, trunkTip, foreL, foreR, foreL2, foreR2, hindL, hindR, hindL2, hindR2, wingL, wingR, wingL2, wingR2;
        public readonly int count;
        /// <summary>Degrees the neck and the head turn down to eat from the ground.</summary>
        public readonly float bowNeck, bowHead;

        public Limbs(Flesh f)
        {
            count = f.bones.Count;
            body = f.Find("Body"); neck = f.Find("Neck"); head = f.Find("Head"); tail = f.Find("Tail"); tip = f.Find("Tail2"); trunk = f.Find("Trunk"); trunkTip = f.Find("Trunk2");
            foreL = f.Find("ForeL"); foreR = f.Find("ForeR"); foreL2 = f.Find("ForeL2"); foreR2 = f.Find("ForeR2"); hindL = f.Find("HindL"); hindR = f.Find("HindR"); hindL2 = f.Find("HindL2"); hindR2 = f.Find("HindR2");
            wingL = f.Find("WingL"); wingR = f.Find("WingR"); wingL2 = f.Find("WingL2"); wingR2 = f.Find("WingR2");
            if (neck < 0 || head < 0) return;
            var way = f.bones[head].at - f.bones[neck].at;
            float long_ = way.magnitude, up = Mathf.Atan2(way.y, way.z) * Mathf.Rad2Deg;
            // The head reaches a bit further than the neck. A giraffe does not even try.
            float down = Mathf.Asin(Mathf.Clamp(f.bones[neck].at.y / (long_ * 1.7f), 0f, 0.94f)) * Mathf.Rad2Deg;
            bowNeck = long_ > 1.6f ? 0f : Mathf.Min(up + down * 0.85f, 118f);
            bowHead = long_ > 1.6f ? 0f : Mathf.Clamp(50f - bowNeck, -65f, 40f);
        }
    }

    /// <summary>What an animal is doing with its body right now.</summary>
    public struct Stance
    {
        /// <summary>Steps taken so far; one is a full round of all legs.</summary>
        public float phase;
        /// <summary>Metres a second, and seconds for everything that moves by itself.</summary>
        public float speed, clock;
        /// <summary>0 to 1: how far the head is down to eat, how happily the tail wags, how much it is in the air or beats its wings.</summary>
        public float bow, wag, air, flap;
        /// <summary>Degrees the head is turned to the side and up.</summary>
        public float look, raise;
        /// <summary>0 to 1: sitting down.</summary>
        public float sit;
    }

    /// <summary>Turns the bones of animals: walking, galloping, hopping, waddling, crawling, flying and swimming.</summary>
    public static class Gait
    {
        const float Round = Mathf.PI * 2f;

        /// <summary>Metres one round of the legs covers.</summary>
        public static float Stride(Kind k, float speed)
        {
            float hurry = Hurry(k, speed);
            return k.moves switch
            {
                Moves.Hops => Mathf.Lerp(k.leg * 1.3f, k.leg * 5.5f, Mathf.InverseLerp(k.walk, k.run, speed)),
                Moves.Waddles => 0.42f,
                Moves.Crawls => k.leg < 0.3f ? 0.9f : 0.8f,
                Moves.Swims => 9f,
                Moves.Leaps => 5f,
                _ => Mathf.Lerp(k.leg * 2.1f, k.leg * 5.2f, hurry)
            };
        }

        /// <summary>0 at a walk, 1 at a gallop.</summary>
        static float Hurry(Kind k, float speed) => Mathf.InverseLerp(k.walk * 1.4f, Mathf.Max(k.run * 0.65f, k.walk * 2f), speed);

        static Quaternion X(float a) => Quaternion.Euler(a, 0f, 0f);
        static Quaternion Y(float a) => Quaternion.Euler(0f, a, 0f);
        static Quaternion Z(float a) => Quaternion.Euler(0f, 0f, a);

        /// <summary>Every bone\u2019s turn against its parent, and how far the whole body is lifted, in the animal\u2019s own measure.</summary>
        public static float Pose(Kind k, Limbs l, in Stance s, Quaternion[] turns)
        {
            for (int i = 0; i < turns.Length; i++) turns[i] = Quaternion.identity;
            void Set(int bone, Quaternion q) { if (bone >= 0) turns[bone] = q; }
            float t = s.clock, phase = s.phase, moving = Mathf.Clamp01(s.speed / Mathf.Max(k.walk * 0.5f, 0.1f)), hurry = Hurry(k, s.speed), lift = 0f, breath = Mathf.Sin(t * 1.7f);

            switch (k.moves)
            {
                case Moves.Walks:
                {
                    if (l.foreL < 0) return Strut(k, l, s, turns, moving, hurry);
                    float wide = Mathf.Lerp(24f, 44f, hurry) * moving;
                    void Leg(int upper, int lower, float at, bool front)
                    {
                        float a = (phase + at) * Round, swing = Mathf.Sin(a), up = Mathf.Max(0f, Mathf.Cos(a));
                        Set(upper, X(-swing * wide + (front ? 0f : -hurry * 6f)));
                        Set(lower, X(up * (front ? Mathf.Lerp(44f, 78f, hurry) : Mathf.Lerp(36f, 60f, hurry)) * moving));
                    }
                    // At a walk one foot after the other, at a gallop the hind pair and then the fore pair.
                    Leg(l.hindL, l.hindL2, 0f, false);
                    Leg(l.foreL, l.foreL2, Mathf.Lerp(0.25f, 0.52f, hurry), true);
                    Leg(l.hindR, l.hindR2, Mathf.Lerp(0.50f, 0.12f, hurry), false);
                    Leg(l.foreR, l.foreR2, Mathf.Lerp(0.75f, 0.64f, hurry), true);
                    float beat = s.phase * Round;
                    Set(l.body, X(Mathf.Sin(beat + 0.8f) * 5f * hurry));
                    lift = k.leg * (0.10f * hurry * Mathf.Abs(Mathf.Sin(beat * 0.5f + 0.6f)) + 0.015f * moving * Mathf.Sin(beat * 2f)) + breath * k.leg * 0.004f;
                    Neck(l, s, turns, Mathf.Sin(beat + 0.4f) * Mathf.Lerp(3f, 9f, hurry) * moving - hurry * 4f + breath * 1.2f * (1f - moving));
                    if (s.sit > 0f)
                    {
                        // Down on the haunches, with the forelegs straight.
                        float d = s.sit;
                        Set(l.body, X(-34f * d));
                        Set(l.foreL, X(34f * d)); Set(l.foreR, X(34f * d));
                        Set(l.hindL, X(-58f * d)); Set(l.hindR, X(-58f * d));
                        Set(l.hindL2, X(92f * d)); Set(l.hindR2, X(92f * d));
                        if (l.neck >= 0) turns[l.neck] = X(16f * d) * turns[l.neck];
                        lift -= k.leg * 0.26f * d;
                    }
                    Tail(l, s, turns, 9f + 8f * moving, -hurry * 38f);
                    float sway = Mathf.Sin(t * 0.9f);
                    Set(l.trunk, X(sway * 9f - s.bow * 14f) * Z(Mathf.Sin(t * 0.63f) * 7f));
                    Set(l.trunkTip, X(12f + Mathf.Sin(t * 0.9f - 0.8f) * 18f + s.bow * 46f));
                    break;
                }
                case Moves.Hops:
                {
                    float a = Mathf.Repeat(s.phase, 1f), up = Mathf.Sin(a * Mathf.PI) * moving, stretch = Mathf.Cos(a * Mathf.PI) * moving, far = Mathf.InverseLerp(k.walk, k.run, s.speed);
                    lift = k.leg * Mathf.Lerp(0.18f, 0.72f, far) * up;
                    bool small = k.leg < 0.4f;
                    float lean = small ? -10f * stretch : Mathf.Lerp(6f, 24f, far) * moving - 8f * stretch;
                    Set(l.body, X(lean));
                    // Off with a push, legs forward for the landing.
                    foreach (var (upper, lower) in new[] { (l.hindL, l.hindL2), (l.hindR, l.hindR2) }) { Set(upper, X((stretch * 42f + 4f) * (0.5f + 0.5f * far) - lean * 0.6f)); Set(lower, X(up * 30f - stretch * 14f)); }
                    foreach (var (upper, lower) in new[] { (l.foreL, l.foreL2), (l.foreR, l.foreR2) }) { Set(upper, X(small ? -stretch * 36f - lean : 14f * up - 8f * s.bow)); Set(lower, X(small ? up * 40f : 0f)); }
                    Neck(l, s, turns, -lean * 0.7f + breath);
                    Set(l.tail, X(small ? 0f : stretch * 16f + lean * 0.5f - s.bow * 10f) * Y(Mathf.Sin(t * 0.8f) * 4f));
                    Set(l.tip, X(small ? 0f : -up * 18f));
                    break;
                }
                case Moves.Waddles:
                {
                    float beat = s.phase * Round, roll = Mathf.Sin(beat) * 9f * moving;
                    Set(l.body, Z(roll) * X(3f * moving + s.bow * 24f) * Y(roll * 0.5f));
                    Set(l.head, X(s.bow * 30f + s.raise + breath * 2f) * Y(s.look) * Z(-roll * 0.8f));
                    Set(l.hindL, X(-Mathf.Sin(beat) * 24f * moving - s.bow * 24f)); Set(l.hindR, X(Mathf.Sin(beat) * 24f * moving - s.bow * 24f));
                    // Hands out for balance, and now and then a flap.
                    float out_ = 6f + 16f * hurry * moving + s.wag * (24f + Mathf.Sin(t * 13f) * 20f);
                    Set(l.wingL, Z(-out_)); Set(l.wingR, Z(out_));
                    lift = 0.008f * Mathf.Abs(Mathf.Sin(beat)) * moving;
                    break;
                }
                case Moves.Crawls:
                {
                    float beat = s.phase * Round;
                    if (l.hindL >= 0)
                    {
                        // A crocodile bends from side to side.
                        float bend = Mathf.Sin(beat) * 9f * moving;
                        Set(l.body, Y(bend * 0.6f));
                        Set(l.neck, Y(-bend + s.look * 0.5f)); Set(l.head, Y(s.look * 0.3f) * X(-s.raise * 0.5f));
                        Set(l.tail, Y(-bend * 1.6f + Mathf.Sin(t * 0.5f) * 5f)); Set(l.tip, Y(Mathf.Cos(beat) * 20f * moving + Mathf.Sin(t * 0.5f - 0.7f) * 8f));
                        foreach (var (leg, at) in new[] { (l.hindL, 0f), (l.foreR, 0.05f), (l.hindR, 0.5f), (l.foreL, 0.55f) }) Set(leg, X(-Mathf.Sin((s.phase + at) * Round) * 30f * moving));
                        break;
                    }
                    // A seal humps along on its belly.
                    float hump = Mathf.Max(0f, Mathf.Sin(beat)) * moving;
                    Set(l.body, X(-7f * hump)); Set(l.neck, X(9f * hump - 6f * (1f - s.bow) + breath * 1.5f) * Y(s.look * 0.5f)); Set(l.head, X(-6f * hump + s.bow * 26f - s.raise) * Y(s.look * 0.5f));
                    Set(l.tail, X(12f * hump)); Set(l.tip, X(-14f * hump - Mathf.Max(0f, Mathf.Sin(t * 0.6f)) * 12f));
                    Set(l.foreL, Y(Mathf.Sin(beat) * 24f * moving) * Z(-hump * 12f)); Set(l.foreR, Y(-Mathf.Sin(beat) * 24f * moving) * Z(hump * 12f));
                    lift = k.room * 0.07f * hump;
                    break;
                }
                case Moves.Swims:
                case Moves.Leaps:
                {
                    bool sideways = k.id == "shark";
                    float beat = s.phase * Round, wave = Mathf.Sin(beat) * (sideways ? 9f : 7f), late = Mathf.Sin(beat - 1.1f) * (sideways ? 18f : 14f);
                    if (sideways) { Set(l.head, Y(-wave * 0.5f)); Set(l.tail, Y(wave)); Set(l.tip, Y(late)); }
                    else { Set(l.head, X(-wave * 0.35f)); Set(l.tail, X(wave)); Set(l.tip, X(late)); }
                    float row = Mathf.Sin(t * 0.9f) * 8f;
                    Set(l.foreL, Z(-row)); Set(l.foreR, Z(row));
                    break;
                }
                case Moves.Flies:
                case Moves.Flutters:
                {
                    if (s.air < 0.5f) return Strut(k, l, s, turns, moving, 0f);
                    // Wings: a slow beat with the tips following after, or held out in a glide.
                    float beat = t * (k.high > 25f ? 13f : k.moves == Moves.Flutters ? 34f : 22f), up = Mathf.Lerp(7f, Mathf.Sin(beat) * 40f + 8f, s.flap), late = Mathf.Lerp(-5f, Mathf.Sin(beat - 1.0f) * 32f, s.flap);
                    Set(l.wingR, Z(up)); Set(l.wingL, Z(-up)); Set(l.wingR2, Z(late)); Set(l.wingL2, Z(-late));
                    Set(l.hindL, X(72f)); Set(l.hindR, X(72f)); Set(l.hindL2, X(30f)); Set(l.hindR2, X(30f));
                    Set(l.head, Y(s.look * 0.6f) * X(-s.raise * 0.5f));
                    lift = -Mathf.Sin(beat) * 0.03f * s.flap;
                    break;
                }
            }
            return lift;
        }

        static void Neck(Limbs l, in Stance s, Quaternion[] turns, float nod)
        {
            if (l.neck >= 0) turns[l.neck] = Y(s.look * 0.6f) * X(nod + l.bowNeck * s.bow - s.raise * 0.4f);
            if (l.head >= 0) turns[l.head] = Y(s.look * 0.4f) * X(-nod * 0.6f + l.bowHead * s.bow - s.raise * 0.6f + s.bow * Mathf.Sin(s.clock * 5.3f) * 4f);
        }

        static void Tail(Limbs l, in Stance s, Quaternion[] turns, float wide, float up)
        {
            float sway = Mathf.Lerp(Mathf.Sin(s.clock * 1.6f) * wide, Mathf.Sin(s.clock * 17f) * 30f, s.wag);
            if (l.tail >= 0) turns[l.tail] = Y(sway) * X(up + s.wag * 30f);
            if (l.tip >= 0) turns[l.tip] = Y(Mathf.Lerp(Mathf.Sin(s.clock * 1.6f - 0.9f) * wide * 1.2f, sway * 0.6f, s.wag)) * X(up * 0.4f);
        }

        /// <summary>Birds on the ground, big and small.</summary>
        static float Strut(Kind k, Limbs l, in Stance s, Quaternion[] turns, float moving, float hurry)
        {
            float beat = s.phase * Round, wide = Mathf.Lerp(26f, 44f, hurry) * moving;
            turns[l.hindL] = X(-Mathf.Sin(beat) * wide); turns[l.hindR] = X(Mathf.Sin(beat) * wide);
            turns[l.hindL2] = X(Mathf.Max(0f, Mathf.Cos(beat)) * 60f * moving); turns[l.hindR2] = X(Mathf.Max(0f, -Mathf.Cos(beat)) * 60f * moving);
            // Little ones peck with the whole body, tall ones reach down with the neck.
            float peck = s.bow * (0.75f + 0.25f * Mathf.Sin(s.clock * 9f)), nod = Mathf.Sin(beat * 2f) * 8f * moving;
            bool tall = k.leg > 0.4f;
            if (!tall) { turns[l.body] = X(peck * 38f); turns[l.hindL] = X(-peck * 38f) * turns[l.hindL]; turns[l.hindR] = X(-peck * 38f) * turns[l.hindR]; }
            turns[l.neck] = Y(s.look * 0.5f) * X(nod + (tall ? l.bowNeck * s.bow : 30f * peck) - s.raise * 0.3f);
            turns[l.head] = Y(s.look * 0.5f) * X(-nod + (tall ? l.bowHead * s.bow + 10f * peck : 0f) - s.raise * 0.4f);
            // Folded along the body.
            turns[l.wingR] = Z(-16f) * Y(82f); turns[l.wingL] = Z(16f) * Y(-82f);
            turns[l.wingR2] = Y(10f); turns[l.wingL2] = Y(-10f);
            if (tall) { float open = hurry * 24f; turns[l.wingR] = Z(open) * turns[l.wingR]; turns[l.wingL] = Z(-open) * turns[l.wingL]; }
            return k.leg * 0.03f * Mathf.Abs(Mathf.Sin(beat)) * moving;
        }
    }
}
