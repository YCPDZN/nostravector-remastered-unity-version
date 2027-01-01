using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Through the event horizon of Sagittarius A*, as in the browser game: to Andromeda, the Magellanic Clouds, Triangulum, Chimaera and Cyrannus (Galaxy/Galaxies.cs). In the user's words the only way there,
    /// and only for somebody who came into Chapter V by the good or the neutral ending. Close to it they choose where it leads, and then they fly in. The black hole at the heart of each
    /// of the others leads back to Sagittarius A*.
    /// </summary>
    public partial class SpaceDirector
    {
        const string Heart = "sgra";
        /// <summary>From so many radii on it can be chosen where it leads, it pulls, and there is no way back.</summary>
        const float Choosing_ = 8f, Pulls = 5f, Swallows = 1.75f;

        bool Beyond_ => save.chapter >= 5 && save.station.ending is "good" or "neutral";
        bool Away_far => heavens.system.galaxy.Length > 0;
        bool Horizon_ => heavens != null && heavens.system.hole && (Away_far || heavens.system.id == Heart && Beyond_);
        Galaxies.Far Bound_ => Galaxies.Get(space.horizon) ?? Galaxies.All[0];

        /// <summary>Near the hole there is one thing to do: choose.</summary>
        bool Leads(ref string offer, ref System.Action does)
        {
            if (!Horizon_ || Away_far || pulsing || math.length(here) > heavens.starRadius * (double)Choosing_) return false;
            offer = $"It leads to {Galaxies.Full(Bound_.id)}  \u00b7  Choose another";
            does = () =>
            {
                int at = System.Array.IndexOf(Galaxies.All, Bound_);
                var next = Galaxies.All[(at + 1) % Galaxies.All.Length];
                space.horizon = next.id;
                Sound(beep, 0.35f, 1.2f);
                ui.Notice("THE EVENT HORIZON LEADS TO", next.name.ToUpperInvariant(), 3.4f, $"{next.away}  \u00b7  fly into the black hole");
            };
            return true;
        }

        float horizoned_;
        /// <summary>Every frame in flight. True when this hole takes them, and the ship does not keep away from it.</summary>
        bool Falls_in(float dt)
        {
            if (!Horizon_) return false;
            double far = math.length(here), r = heavens.starRadius;
            if (far > r * Choosing_) { horizoned_ = 0f; return true; }
            if (horizoned_ <= 0f)
            {
                horizoned_ = 1f;
                ui.Notice(Away_far ? $"THE EVENT HORIZON OF {heavens.system.name.ToUpperInvariant()}" : "THE EVENT HORIZON OF SAGITTARIUS A*", Away_far ? "FLY IN, AND IT TAKES YOU HOME" : $"FLY IN, AND IT TAKES YOU TO {Galaxies.Name(Bound_.id).ToUpperInvariant()}", 5f,
                    Away_far ? Galaxies.Rim ? "The Plazith Rim" : "The Milky Way" : Bound_.away);
            }
            if (far < r * Pulls)
            {
                float k = Mathf.InverseLerp(Pulls, Swallows, (float)(far / r));
                var inwards = (Vector3)(float3)(-here / far);
                here += (double3)(float3)(inwards * ((260f + 2600f * k) * dt));
                shake = Mathf.Max(shake, 0.25f * k);
            }
            if (far < r * Swallows && !leaving && doing == Doing.Flies) StartCoroutine(Crosses_());
            return true;
        }

        IEnumerator Crosses_()
        {
            bool home = Away_far;
            var far = home ? Galaxies.Get(heavens.system.galaxy) : Bound_;
            var to = Galaxy.Get(home ? Heart : far.id);
            bool first = !space.visited.Contains(to.id);
            Color there_ = home ? new Color(1f, 0.74f, 0.42f) : far.colour, other = home ? new Color(0.45f, 0.62f, 1f) : far.other;
            doing = Doing.Jumps;
            pulsing = false;
            ui.Prompt(null);
            ui.Letterbox(true);
            ui.Notice("THE EVENT HORIZON", "THERE IS NO WAY BACK NOW", 3f);
            Sound(warp, 0.9f, 0.45f);
            AudioDirector.Instance?.FadeMusic(0.25f, 1.2f);
            foreach (var b in burning) b.Hide();
            NoDust();
            bool calm_ = GameSettings.ReducedMotion;

            // It turns her towards itself, and she falls
            double from = math.length(here), end = heavens.starRadius * 1.04;
            var way = math.normalizesafe(here, new double3(0, 0, 1));
            const float Falls = 3.2f;
            for (float t = 0f; t < Falls; t += Time.deltaTime)
            {
                float k = t / Falls;
                here = way * math.lerp(from, end, (double)(k * k));
                heading = Quaternion.Slerp(heading, Quaternion.LookRotation(-(Vector3)(float3)way, heading * Vector3.up), Time.deltaTime * 2.6f) * Quaternion.Euler(0f, 0f, calm_ ? 0f : 26f * k * Time.deltaTime);
                ship.transform.SetPositionAndRotation(Vector3.zero, heading);
                ship.thrust = 1f + k;
                Look(Time.deltaTime);
                view.fieldOfView = Mathf.Lerp(62f, calm_ ? 68f : 96f, k * k);
                shake = calm_ ? 0f : 0.5f * k;
                black = Mathf.Clamp01((k - 0.78f) / 0.2f); ui.Black = black;
                yield return null;
            }

            // And through: the colours bend from where she was to where she is going
            way = new double3(0, 0, 0);
            var ahead = heading * Vector3.forward;
            var lines = new List<Streak>();
            for (int i = 0; i < 84; i++) lines.Add(Streak.Begin(transform, i % 3 == 0 ? Color.white : i % 3 == 1 ? there_ : other, Streak.Kind.Stripe, "Line"));
            var near_ = SpaceSkins.Fire(3, Color.Lerp(there_, Color.white, 0.55f), there_, 0.3f);
            var outer = SpaceSkins.Fire(3, other, Color.Lerp(other, Color.black, 0.4f), 0.7f);
            var inside_ = SpaceSkins.Put(transform, SpaceSkins.Pipe, near_, "Horizon");
            var outside = SpaceSkins.Put(transform, SpaceSkins.Pipe, outer, "Horizon, outside");
            const float Long = 6.4f;
            bool there = false;
            ui.Notice("THROUGH THE EVENT HORIZON", home ? "THE WAY HOME" : far.away.ToUpperInvariant(), 5f);
            Sound(warp, 0.9f, 0.7f);
            for (float t = 0f; t < Long; t += Time.deltaTime)
            {
                float k = Mathf.Clamp01(t / 1.6f), end_ = Mathf.Clamp01((Long - t) / 0.9f);
                if (!there && t > 0.15f)
                {
                    // While there is nothing to see: the other galaxy takes a moment to be read
                    there = true;
                    hangar.Open = to.id;
                    hangar.Jump(to);
                    hangar.Open = "";
                    if (first) space.visited.Add(to.id);
                    Destroy(heavens.gameObject);
                    heavens = Heavens.Begin(transform, to);
                    heavens.Taken = Dug;
                    heavens.Cleared = Gaps;
                    key.color = heavens.light;
                    truce = "";
                    space.ground = new Grounded();
                    NewSky();
                    // Out of it on the side where its first world is, and away from it
                    var world = heavens.bodies.Find(b => b.world.id == to.home) ?? heavens.bodies[0];
                    var out_ = math.normalizesafe(world.at, new double3(0, 0, 1));
                    here = out_ * (heavens.starRadius * 6.4) + new double3(0, heavens.starRadius * 0.6, 0);
                    var keep = heading;
                    heading = Quaternion.LookRotation((Vector3)(float3)out_);
                    eyeAt = heading * Quaternion.Inverse(keep) * eyeAt;
                    ahead = heading * Vector3.forward;
                    view.transform.position = eyeAt;
                    horizoned_ = 1f;
                    Snapshot();
                    yield return null;
                }
                NoDust();
                ship.thrust = 2f;
                float spin = calm_ ? 0f : t * 34f;
                ship.transform.SetPositionAndRotation(ahead * (k * 12f), heading * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 2.3f) * 5f));
                view.fieldOfView = Mathf.Lerp(66f, calm_ ? 74f : 112f, k * end_);
                float jolt = calm_ ? 0f : 0.4f * k * end_;
                view.transform.rotation = Quaternion.LookRotation(ahead * 90f + heading * new Vector3(0f, 7f, 0f) - eyeAt, heading * Vector3.up) * Quaternion.Euler(Mathf.Sin(t * 57f) * jolt, Mathf.Sin(t * 43f) * jolt, calm_ ? 0f : 9f * Mathf.Sin(t * 0.9f) * k * end_);
                inside_.transform.localRotation = heading * Quaternion.Euler(0f, 0f, spin); outside.transform.localRotation = heading * Quaternion.Euler(0f, 0f, -spin * 0.6f);
                inside_.transform.localPosition = outside.transform.localPosition = ahead * -140f;
                inside_.transform.localScale = new Vector3(80f, 80f, 1700f); outside.transform.localScale = new Vector3(150f, 150f, 1700f);
                near_.SetFloat("_Power", 1.5f * k * end_ * (0.8f + 0.2f * Mathf.Sin(t * 5f)));
                outer.SetFloat("_Power", 1.3f * k * end_);
                Lens(0.5f + 0.5f * k * end_, 0f);
                for (int i = 0; i < lines.Count; i++)
                {
                    float a = i * 2.39996f + t * (calm_ ? 0f : 0.7f), r = 22f + 130f * Mathf.Repeat(i * 0.618f, 1f), z = 460f - Mathf.Repeat(t * (700f + 1200f * k) + i * 97f, 620f);
                    var at = heading * new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z);
                    lines[i].Between(at, at + ahead * (24f + 260f * k), 0.8f + 1.6f * k, 1.15f * k * end_);
                }
                black = Mathf.Max(1f - Mathf.Clamp01((t - 0.3f) / 0.9f), 1f - Mathf.Clamp01(Mathf.Abs(t - (Long - 0.9f)) / 0.35f)); ui.Black = black;
                yield return null;
            }
            foreach (var l in lines) Destroy(l.gameObject);
            Destroy(inside_.gameObject); Destroy(outside.gameObject); Destroy(near_); Destroy(outer);
            black = 0f; ui.Black = 0f;
            speed = Ship.speed * 0.8f;
            push = 0.6f;
            ui.Letterbox(false);
            AudioDirector.Instance?.FadeMusic(0.72f, 2f);
            doing = Doing.Flies;
            ui.Flying(true);
            if (home) ui.Notice("HOME", $"THE {Galaxies.Name("").ToUpperInvariant()}", 6f, "Sagittarius A*");
            else ui.Notice(first ? "FOR THE FIRST TIME" : "YOU HAVE COME TO", Galaxies.Name(far.id).ToUpperInvariant(), 6.5f, $"{far.from}  \u00b7  {Galaxy.In(far.id).Length:N0} star systems");
            Snapshot();
        }

        // ------------------------------------------------------------ how they hear of it

        /// <summary>At the beginning of Chapter V, outside the Bastion. Not from somebody whom the player has killed, or who would like to kill the player.</summary>
        IEnumerator Opens_up()
        {
            if (!Beyond_ || save.station.usurper || Morals.Of(save.standing?.at ?? 0f) == Alignment.Villain) yield break;
            for (float t = 0f; t < 11f; t += Time.deltaTime) yield return null;
            while (!(doing is Doing.Ashore or Doing.Flies or Doing.Walks) || Pocketed || talkingTo != null || ui.MapOpen || bout.On) yield return null;
            var clip = Resources.Load<AudioClip>("Carax/Horizon_1");
            if (clip != null) Sound(clip, 1f);
            ui.Speak("ARCHAMUS", "Andromeda has now opened up for us to explore. To get there, just go through the event horizon of Sagittarius A*.", clip != null ? clip.length : 0f);
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>Tools > Nostravector > Other galaxies: "horizon" before Sagittarius A*, or "horizon" and the id of a galaxy or of a system in one.</summary>
        void Rehearses_horizon(string part)
        {
            save.chapter = 5;
            save.station.timeSkip = true;
            save.station.ending = "neutral"; save.station.zarkDown = true;
            space.system = Galaxy.Get(part) != null ? part : Heart;
            space.docked = false; space.ground = new Grounded();
            space.cells = Mathf.Max(space.cells, 40);
            Diplomacy.Fly(save);
            Arrive(false);
            if (heavens.system.hole)
            {
                var world = heavens.bodies.Find(b => b.world.id == heavens.system.home) ?? heavens.bodies[0];
                var out_ = math.normalizesafe(world.at, new double3(0, 0, 1));
                here = out_ * (heavens.starRadius * (part.Length > 0 ? 6.4 : 7.6)) + new double3(0, heavens.starRadius * 0.6, 0);
                heading = Quaternion.LookRotation((Vector3)(float3)(part.Length > 0 ? out_ : math.normalize(-here)));
            }
            Settle();
        }
#endif
    }
}
