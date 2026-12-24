using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Silas Brennan at the Ross Sea. Croxian calls him while the player runs, and he cuts them off from the east with a sword. He is
    /// slower than Croxian and has nothing to throw, he does not say a word, and like him he cannot be harmed. Who is hurt, and how
    /// badly, is decided in Pier.cs.
    /// </summary>
    public class Brennan
    {
        const float Reach = 2.9f;

        public readonly Explorer who;
        public PrologueActor Body => who.actor;
        /// <summary>How hard, and from where.</summary>
        public Action<float, Vector3> Hit;
        public Action<AudioClip, float> Sound;
        /// <summary>Metres a second on foot.</summary>
        public float pace = 5.8f;
        /// <summary>He is there, and not only waiting for his turn.</summary>
        public bool Here => Body.gameObject.activeSelf;

        readonly AudioClip swing = Sounds.Swing();
        bool swinging, done;
        float time, cutAt;

        public Brennan(SpeciesCatalog catalog, Planet planet, PlanetLife life, Settlement town, Transform parent)
        {
            who = new Explorer(JamesMeeting.SilasBrennan(catalog, parent), planet, life) { town = town };
            Body.Wield(Arms.Id(Grip.Sword, Array.Find(Items.Blades, b => b.id == "lunar")));
        }

        public void Show(bool on) { if (Here != on) Body.gameObject.SetActive(on); }

        /// <summary>The scene was laid against another place.</summary>
        public void Shift(Func<Vector3, Vector3> move) => who.Shift(move);

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Heading(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

        /// <summary>Comes into it here, on the run.</summary>
        public void Begin(Vector3 at, Vector3 player)
        {
            Show(true);
            who.Put(at, Heading(Flat(player) - Flat(at)));
            Body.Calm();
            swinging = done = false;
            time = 0f;
            cutAt = 0.6f;
        }

        /// <summary>Only stands and looks at somebody.</summary>
        public void Watch(Vector3 at, float dt) => who.Tick(new Wish { face = Heading(Flat(at) - Flat(who.at)) }, dt);

        /// <param name="next">Where to run to reach the player: around the water.</param>
        /// <param name="friend">Whom he does not want to run into.</param>
        public void Tick(float dt, Explorer player, Vector3 friend, Func<Vector3, Vector3> next)
        {
            time += dt; cutAt -= dt;
            var gap = Flat(player.at) - Flat(who.at);
            float far = gap.magnitude, face = Heading(gap);
            if (swinging)
            {
                who.Tick(new Wish { face = face, way = far > 1.8f ? gap.normalized * 0.4f : Vector2.zero }, dt);
                if (!done && (Body.Struck || time > 1.6f))
                {
                    done = true;
                    Sound?.Invoke(swing, 0.9f);
                    if (far < Reach && Mathf.Abs(player.at.y - who.at.y) < 1.7f) Hit?.Invoke(26f, who.at);
                }
                if (done && !Body.Attacking) { swinging = false; cutAt = UnityEngine.Random.Range(1.4f, 2.1f); }
                return;
            }
            if (far < 2.7f && cutAt <= 0f && Body.Attack(0.34f)) { swinging = true; done = false; time = 0f; return; }
            var to = Flat(next(player.at)) - Flat(who.at);
            var way = to.magnitude > 0.2f ? to.normalized : Vector2.zero;
            var apart = Flat(who.at) - Flat(friend);
            if (apart.magnitude < 2f) way += apart.normalized * (0.9f * (1f - apart.magnitude * 0.5f));
            float speed = (far > 26f ? pace * 1.25f : pace) * (far < 2f ? 0.2f : 1f);
            who.Tick(new Wish { sprint = true, way = Vector2.ClampMagnitude(way, 1f) * (speed / Explorer.Sprint), face = far < 6f ? face : (float?)null }, dt);
        }
    }
}
