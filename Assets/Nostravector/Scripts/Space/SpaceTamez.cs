using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, once five peoples of theirs stand on their own feet: Tyrotaronus calls (NightmareTamez.cs), and asks them to come to Tamez Prime, out on the
    /// rim. His house stands there (Tamez.cs). He has a good deal to say about Lord Zark and a name that he does not say, and a bed for the night. They do not
    /// wake up in it. As in the browser game. Where they are taken is the next part of the chapter.
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly Color Oilkoumene_ = new Color(0.56f, 0.82f, 0.95f);

        /// <summary>He has not called yet.</summary>
        bool ToAnswer => Awake4 && save.station.TamezCalls;
        bool ToTamez => Awake4 && save.station.taroCall && !save.station.taroMet;
        bool ToBed => Awake4 && save.station.taroMet && !save.station.taken;

        /// <summary>His house, while they are anywhere near it.</summary>
        Transform manor;
        Light[] manorLights;
        Streak manorLight;
        bool rang_, invited_;

        Heavens.Body Tamez_ => heavens.system.id == Tamez.System_ ? heavens.bodies.Find(b => b.world.id == Tamez.World) : null;
        double3 ManorAt(Heavens.Body b) => b.at + (double3)(float3)Tamez.Way * (double)(b.radius + Tamez.Level);
        bool OverManor(Heavens.Body near) => near != null && near == Tamez_ && math.length(ManorAt(near) - here) < 850.0;
        /// <summary>They are under his roof.</summary>
        bool Sheltered => manor != null && doing == Doing.Ashore && walker != null && Tamez.Holds(manor.InverseTransformPoint(feet));

        /// <summary>What there is to do from the fifth people on.</summary>
        string Rim_
        {
            get
            {
                if (ToAnswer) return "Somebody is calling from the rim of the galaxy";
                if (ToTamez || ToBed)
                {
                    if (heavens.system.id != Tamez.System_) return ToBed ? "Go back to Tyrotaronus\u2019s house on Tamez Prime, and sleep" : "Jump to Tamez, out on the rim: meet Tyrotaronus on Tamez Prime";
                    if (on == null || on.world.id != Tamez.World) return "Land at Tyrotaronus\u2019s house, on Tamez Prime";
                    return ToBed ? "Sleep in the bed that Tyrotaronus has made up for you" : "Meet Tyrotaronus in his house";
                }
                return save.station.TamezLeft;
            }
        }

        // ------------------------------------------------------------ he calls

        /// <summary>The first quiet minute after the fifth people, wherever that is in space.</summary>
        IEnumerator Hails_(float after)
        {
            if (rang_ || !ToAnswer) yield break;
            rang_ = true;
            yield return Quiet_(after);
            bool Busy() => dozes || scripted || airborne || Driving || dreaming_ || learning_ || attends || cave != null || pause.Open || !(doing is Doing.Flies or Doing.Walks or Doing.Ashore);
            while (ToAnswer && !leaving && Busy()) yield return null;
            rang_ = false;
            if (!ToAnswer || leaving) yield break;
            rang_ = true;
            Sound(ping, 0.7f, 0.55f);
            ui.Notice("INCOMING TRANSMISSION", "FROM THE RIM OF THE GALAXY", 2.6f, "");
            for (float t = 0f; t < 2.4f; t += Time.deltaTime) { if (Mathf.Repeat(t, 0.8f) < Time.deltaTime) Sound(beep, 0.4f, 0.9f); yield return null; }
            rang_ = false;
            if (leaving) yield break;
            // A ship under fire, or whoever has jumped off something meanwhile, is asked again
            if (Busy() || foes.Count > 0) { StartCoroutine(Hails_(4f)); yield break; }
            yield return Shows_(NightmareDirector.TaroCall, () => { save.station.taroCall = true; StartCoroutine(Invites_(2f)); });
        }

        /// <summary>Leaves for a film and comes back to the same spot. Without one it has simply happened.</summary>
        IEnumerator Shows_(string film, Action without)
        {
            if (!Filmed(film)) { without(); yield break; }
#if UNITY_EDITOR
            if (!real)
            {
                // Somebody who only looks sees the film, and is back in the menu then
                UnityEditor.SessionState.SetInt(NightmareDirector.Preview, (int)save.look.species);
                UnityEditor.SessionState.SetString(NightmareDirector.PreviewFrom, "");
                UnityEditor.SessionState.SetString(NightmareDirector.PreviewFilm, film);
                yield return To(NightmareDirector.Here);
                yield break;
            }
#endif
            Snapshot();
            leaving = true;
            party?.Hush(true);
            ui.Prompt(null);
            AudioDirector.Instance?.FadeMusic(0f, 1.2f);
            NightmareDirector.Showing = film;
            // After the call they are where they were. After the night they are not in that bed any more
            yield return To(NightmareDirector.Here, film == NightmareDirector.TaroCall);
        }

        /// <summary>Each time that the scene begins, until they have been there.</summary>
        IEnumerator Invites_(float after)
        {
            // They are back from the film
            if (save.station.taroCall && !save.growth.told.Contains("taro.call")) Told_("taro.call", 300f);
            if (invited_ || !ToTamez) yield break;
            invited_ = true;
            yield return Quiet_(after);
            if (!ToTamez || leaving || Sheltered) yield break;
            ui.Notice("MAIN QUEST", "MEET TYROTARONUS ON TAMEZ PRIME", 6f, "In Tamez, out on the rim. There are things about Zark that he will not say across the stars");
            Sound(ping, 0.4f, 0.8f);
        }

        // ------------------------------------------------------------ his house

        /// <summary>Every frame, once it is known where the middle of the scene is.</summary>
        void Manors()
        {
            var b = inside == null ? Tamez_ : null;
            float far = b == null ? 1e9f : (float)math.length(ManorAt(b) - here);
            if (manor != null && far > 4200f) { Destroy(manor.gameObject); manor = null; manorLight = null; manorLights = null; }
            if (far > 3600f) return;
            if (manor == null) Raises_manor();
            manor.localPosition = (Vector3)(float3)(ManorAt(b) - here);
            foreach (var l in manorLights) l.enabled = far < 240f;
            if (ToTamez && !Sheltered) manorLight.Between(manor.TransformPoint(new Vector3(0f, 9f, 0f)), manor.TransformPoint(new Vector3(0f, 430f, 0f)), Mathf.Max(1.4f, far * 0.012f), 0.45f + 0.10f * Mathf.Sin(Time.time * 1.6f));
            else manorLight.Hide();
        }

        void Raises_manor()
        {
            manor = new GameObject("Tyrotaronus's house").transform;
            manor.SetParent(transform, false);
            manor.localRotation = Facing(Tamez.Way, 0f);
            var pen = new Pen().Seed(41);
            Tamez.House(pen, false);
            Tamez.Garden(pen);
            Shown.Under(manor, pen, "House");
            var leaf = new GameObject("Door").transform;
            leaf.SetParent(manor, false);
            leaf.localPosition = Tamez.Hinge;
            leaf.localRotation = Quaternion.Euler(0f, Tamez.Open, 0f);
            pen = new Pen().Seed(3);
            Tamez.Leaf(pen);
            Shown.Under(leaf, pen, "Door");
            // Nothing that glares: the walls are close, and pale
            Glows(manor, Tamez.LampAt + new Vector3(0f, 0.45f, 0.75f), new Color(1f, 0.78f, 0.52f), 7f, 2.6f);
            Glows(manor, new Vector3(0f, 2.9f, 0.9f), new Color(0.84f, 0.88f, 1f), 8f, 4.6f);
            Glows(manor, new Vector3(-3.7f, 1.2f, 2.7f), new Color(0.40f, 0.62f, 1f), 4f, 1.0f);
            Glows(manor, new Vector3(0f, 2.6f, 6.0f), new Color(0.46f, 1f, 0.72f), 6f, 1.6f);
            manorLights = manor.GetComponentsInChildren<Light>();
            manorLight = Streak.Begin(manor, Oilkoumene_, Streak.Kind.Stripe, "Beacon");
        }

        /// <summary>Less of the sky gets in there. After whatever the sky has to say about it.</summary>
        void Lamplit_()
        {
            if (!Sheltered) return;
            const float left = 0.55f;
            RenderSettings.ambientSkyColor *= left; RenderSettings.ambientEquatorColor *= left; RenderSettings.ambientGroundColor *= left;
            torch.enabled = false;
            Shader.SetGlobalVector(TorchColour, Vector4.zero);
        }

        /// <summary>Round the walls of it, or through the door.</summary>
        Vector3 AroundManor(Vector3 p, float wide)
        {
            if (manor == null || (manor.position - p).sqrMagnitude > 60f * 60f) return p;
            var q = manor.InverseTransformPoint(p);
            if (!Tamez.Around(ref q, wide)) return p;
            foreach (var f in figures) if (f.root == manor)
            {
                float dx = q.x - f.spot.x, dz = q.z - f.spot.z, d = Mathf.Sqrt(Mathf.Max(dx * dx + dz * dz, 1e-6f)), close = 0.4f + wide * 0.5f;
                if (d < close) { q.x = f.spot.x + dx / d * close; q.z = f.spot.z + dz / d * close; }
            }
            var to = manor.TransformPoint(q);
            p.x = to.x; p.z = to.z;
            return p;
        }

        /// <summary>For the camera, near the house: no further than the next wall.</summary>
        Vector3 Before_wall(Vector3 focus, Vector3 wanted)
        {
            if (manor == null || (manor.position - focus).sqrMagnitude > 30f * 30f) return wanted;
            return manor.TransformPoint(Tamez.Seen(manor.InverseTransformPoint(focus), manor.InverseTransformPoint(wanted)));
        }

        /// <summary>He is at home from his call until the morning on which their bed is empty.</summary>
        bool At_home() => Awake4 && save.station.taroCall && !save.station.taken && Puts(Tamez.Him, manor, Tamez.HisPlace, 0f, true, CompanionFile.Get(Tamez.Him).Look(catalog));

        // ------------------------------------------------------------ what can be done there

        void Manor_(ref string offer, ref Action does)
        {
            if (!Sheltered || on != Tamez_ || airborne || Mathf.Abs(height) > 1f) return;
            offer = null; does = null;
            var local = manor.InverseTransformPoint(feet);
            if (ToBed && Flat(local - Tamez.Bedside).magnitude < 1.7f) { offer = "Sleep"; does = () => StartCoroutine(Beds_down()); }
            else if (Who_(Tamez.Him) is Figure t && Flat(t.actor.ground - feet).magnitude < 3.4f) { offer = "Talk to Tyrotaronus"; does = () => StartCoroutine(Tyrotaronus_()); }
        }

        IEnumerator Tyrotaronus_()
        {
            bool quest = ToTamez;
            Attends(true);
            speaks = Who_(Tamez.Him);
            Faces(speaks);
            if (quest) for (int i = 0; i < Tamez.Meeting.Length; i++) yield return Utters(Tamez.Meeting[i], new[] { 0, 1, 1, 0, 1, 0, 1, 1, 0, 1 }[i]);
            else yield return Utters(Tamez.Rest, 0);
            if (!attends) yield break;
            Attends(false);
            if (!quest) yield break;
            save.station.taroMet = true;
            Told_("taroMet", 300f);
            Sound(ping, 0.5f, 0.7f);
            ui.Notice("MAIN QUEST", "SLEEP", 6f, "Tyrotaronus has made up a bed for you on the far side of the room");
            Snapshot();
        }

        /// <summary>The lamp goes low. What happens then is a film, and nobody who is in it wakes up.</summary>
        IEnumerator Beds_down()
        {
            Attends(true);
            speaks = null;
            AudioDirector.Instance?.FadeMusic(0f, 1.8f);
            yield return Shades(1f, 1.6f);
            for (float t = 0f; t < 0.6f; t += Time.deltaTime) yield return null;
            Attends(false);
            yield return Shows_(NightmareDirector.Taken_, () => { save.station.taken = true; StartCoroutine(Continues_()); });
        }

        /// <summary>After it. What comes next has not been told yet, so they are free to go wherever they like.</summary>
        IEnumerator Continues_()
        {
            if (!save.station.taken || save.growth.told.Contains("taken")) yield break;
            shade_ = null;
            Told_("taken", 300f);
            Snapshot();
            yield return Quiet_(2.5f);
            if (leaving) yield break;
            Sound(thud, 0.7f, 0.5f);
            ui.Notice("SOMEBODY CAME IN THE NIGHT", "TO BE CONTINUED", 8f, "Where you were taken is the next part of the chapter. Until then the galaxy is yours");
        }

        // ------------------------------------------------------------ on the glass

        /// <summary>On foot.</summary>
        void ManorMark(Vector3 from)
        {
            if (on == null || on != Tamez_ || !(ToTamez || ToBed)) return;
            if (Sheltered)
            {
                if (ToBed) { var bed = manor.TransformPoint(Tamez.GuestBed + new Vector3(0f, 0.9f, 1.2f)); ui.Mark(view, bed, "YOUR BED", Metres(Flat(bed - from).magnitude), Oilkoumene_); }
                return;
            }
            var at = transform.rotation * (Vector3)(float3)(ManorAt(on) - here);
            float far = (at - from).magnitude;
            ui.Mark(view, manor != null && far < 90f ? manor.TransformPoint(new Vector3(0f, 3.7f, 4.4f)) : at + transform.rotation * Tamez.Way * 9f, "TYROTARONUS", $"His house  \u00b7  {Metres(far)}", Oilkoumene_);
        }

        /// <summary>In flight.</summary>
        void ManorMark(Action<double3, float, string, Color> mark)
        {
            if ((ToTamez || ToBed) && Tamez_ is Heavens.Body b) Leads(mark, b, Tamez.Way, ManorAt(b), "Tamez Prime  \u00b7  Tyrotaronus", Oilkoumene_);
        }
    }
}
