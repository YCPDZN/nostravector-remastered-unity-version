using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Somebody who comes after the player with a blade, on foot, for as long as it takes: Thomas Hawthorne, whom nothing stops, and Malia de Toro,
    /// who can be beaten. Who is hurt, and how badly, is decided in Flight.cs.
    /// </summary>
    public class Pursuer
    {
        public readonly Explorer who;
        public PrologueActor Body => who.actor;
        /// <summary>How hard, and from where.</summary>
        public Action<float, Vector3> Hit;
        public Action<AudioClip, float> Sound;
        /// <summary>Metres a second on foot, how far the blade reaches, what it does, how long a blow is drawn back, and the pause after it.</summary>
        public float pace = 5.4f, reach = 2.9f, harm = 20f, windup = 0.40f, rest = 1.8f;
        public bool Here => Body.gameObject.activeSelf;

        readonly AudioClip swing = Sounds.Swing();
        bool swinging, done;
        float time, cutAt;

        public Pursuer(PrologueActor body, Planet planet, PlanetLife life, Settlement town) => who = new Explorer(body, planet, life) { town = town };

        public void Shift(Func<Vector3, Vector3> move) => who.Shift(move);
        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Heading(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

        public void Begin(Vector3 at, Vector3 player)
        {
            Body.gameObject.SetActive(true);
            who.Put(at, Heading(Flat(player) - Flat(at)));
            Body.Calm();
            swinging = done = false;
            time = 0f;
            cutAt = 0.8f;
        }

        /// <summary>A blow of the player, or of a friend, makes them lose their own.</summary>
        public void Reels()
        {
            if (swinging && !done) { done = true; cutAt = Mathf.Max(cutAt, 0.7f); }
        }

        public void Stands(float dt, Vector3? at = null) => who.Tick(new Wish { face = at.HasValue ? Heading(Flat(at.Value) - Flat(who.at)) : (float?)null }, dt);

        /// <param name="next">Where to run to reach the player: around the houses.</param>
        /// <param name="friend">Whom they do not want to run into.</param>
        public void Tick(float dt, Explorer player, Vector3 friend, Func<Vector3, Vector3> next)
        {
            time += dt; cutAt -= dt;
            var gap = Flat(player.at) - Flat(who.at);
            float far = gap.magnitude, face = Heading(gap);
            if (swinging)
            {
                who.Tick(new Wish { face = face, way = far > 1.8f ? gap.normalized * 0.4f : Vector2.zero }, dt);
                if (!done && (Body.Struck || time > 1.8f))
                {
                    done = true;
                    Sound?.Invoke(swing, 0.9f);
                    if (far < reach && Mathf.Abs(player.at.y - who.at.y) < 1.7f) Hit?.Invoke(harm, who.at);
                }
                if (done && !Body.Attacking) { swinging = false; cutAt = UnityEngine.Random.Range(0.8f, 1.2f) * rest; }
                return;
            }
            if (far < reach - 0.2f && cutAt <= 0f && Body.Attack(windup)) { swinging = true; done = false; time = 0f; return; }
            var to = Flat(next(player.at)) - Flat(who.at);
            var way = to.magnitude > 0.2f ? to.normalized : Vector2.zero;
            var apart = Flat(who.at) - Flat(friend);
            if (apart.magnitude < 2f) way += apart.normalized * (0.9f * (1f - apart.magnitude * 0.5f));
            float speed = (far > 30f ? pace * 1.3f : pace) * (far < 2f ? 0.2f : 1f);
            who.Tick(new Wish { sprint = true, way = Vector2.ClampMagnitude(way, 1f) * (speed / Explorer.Sprint), face = far < 6f ? face : (float?)null }, dt);
        }
    }
}
