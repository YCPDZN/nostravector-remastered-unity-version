using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Six wheels and a warm cabin. It goes wherever the ground is not too steep and stays out of the sea. Whoever sits inside is out
    /// of the cold, and James takes the other seat.
    /// </summary>
    public class Rover : MonoBehaviour
    {
        public const float Cruise = 14f, Top = 24f, Back = 5f;
        const float Radius = 0.42f;
        public static readonly Vector3[] Wheels =
        {
            new Vector3(-1.12f, Radius, 1.45f), new Vector3(1.12f, Radius, 1.45f), new Vector3(-1.16f, Radius, 0f), new Vector3(1.16f, Radius, 0f), new Vector3(-1.12f, Radius, -1.45f), new Vector3(1.12f, Radius, -1.45f)
        };

        public ParkedRover Record { get; private set; }
        public Vector3 at;
        public float heading, speed;
        public bool Driven { get; private set; }

        Planet planet;
        PlanetLife life;
        Settlement town;
        readonly Transform[] wheels = new Transform[6];
        readonly float[] sunk = new float[6];
        Transform body;
        Light lamp;
        AudioSource motor;
        float roll, steer, height;
        Vector3 up = Vector3.up;

        public static Rover Make(ParkedRover record, Planet planet, PlanetLife life, Settlement town, Transform parent)
        {
            var r = new GameObject("Rover").AddComponent<Rover>();
            r.transform.SetParent(parent, false);
            r.Record = record; r.planet = planet; r.life = life; r.town = town;
            r.body = new GameObject("Body").transform;
            r.body.SetParent(r.transform, false);
            var pen = new Pen();
            Body(pen);
            Shown.Under(r.body, pen, "Rover");
            for (int i = 0; i < 6; i++)
            {
                r.wheels[i] = new GameObject("Wheel").transform;
                r.wheels[i].SetParent(r.transform, false);
                r.wheels[i].localPosition = Wheels[i];
                pen = new Pen();
                Wheel(pen);
                Shown.Under(r.wheels[i], pen, "Wheel");
            }
            r.lamp = new GameObject("Headlights").AddComponent<Light>();
            r.lamp.transform.SetParent(r.body, false);
            r.lamp.transform.localPosition = new Vector3(0f, 1.05f, 2.2f);
            r.lamp.transform.localRotation = Quaternion.Euler(9f, 0f, 0f);
            r.lamp.type = LightType.Spot;
            r.lamp.spotAngle = 74f;
            r.lamp.range = 38f;
            r.lamp.color = new Color(1f, 0.93f, 0.80f);
            r.lamp.enabled = false;
            r.motor = r.gameObject.AddComponent<AudioSource>();
            r.motor.clip = Sounds.Motor();
            r.motor.loop = true;
            r.motor.playOnAwake = false;
            r.Park();
            return r;
        }

        /// <summary>Puts it where the save says it stands.</summary>
        public void Park()
        {
            at = planet.Stand(Record.latitude, Record.longitude);
            heading = Record.heading + planet.NorthIn(at);
            speed = 0f;
            height = at.y;
            Settle(1f);
        }

        /// <summary>The scene was laid against another place.</summary>
        public void Shift(System.Func<Vector3, Vector3> move)
        {
            if (!Driven) { Park(); return; }
            float before = at.y;
            at = move(at);
            height += at.y - before;
            Settle(1f);
        }

        public void Enter() { Driven = true; motor.Play(); }

        public void Exit()
        {
            Driven = false;
            speed = 0f;
            motor.Stop();
            lamp.enabled = false;
            Note();
        }

        public void Note()
        {
            (Record.latitude, Record.longitude) = planet.PlaceOf(at);
            Record.heading = heading - planet.NorthIn(at);
        }

        /// <summary>A free spot beside the door.</summary>
        public Vector3 Beside(float side) => at + Quaternion.Euler(0f, heading, 0f) * new Vector3(side * 2.1f, 0f, 0.3f);

        /// <summary>The middle of the roof, for whoever has no business up there.</summary>
        public Vector3 Roof => transform.TransformPoint(new Vector3(0f, 2.005f, 0.38f));

        /// <summary>Keeps somebody on foot out of it.</summary>
        public Vector3 Around(Vector3 p, float room)
        {
            var d = p - at;
            if (d.x * d.x + d.z * d.z > 12f || d.y > 1.9f || d.y < -2f) return p;
            float a = heading * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a), x = d.x * c - d.z * s, z = d.x * s + d.z * c, wide = 1.3f + room, far = 2.25f + room;
            if (Mathf.Abs(x) >= wide || Mathf.Abs(z) >= far) return p;
            if (wide - Mathf.Abs(x) < far - Mathf.Abs(z)) x = x < 0f ? -wide : wide; else z = z < 0f ? -far : far;
            return new Vector3(at.x + x * c + z * s, p.y, at.z - x * s + z * c);
        }

        /// <param name="drive">x steers, y is the pedal.</param>
        public void Tick(Vector2 drive, bool fast, float dt)
        {
            if (Driven)
            {
                float wanted = drive.y > 0.05f ? drive.y * (fast ? Top : Cruise) : drive.y < -0.05f ? drive.y * (speed > 1f ? 0f : Back) : 0f;
                var ahead = Quaternion.Euler(0f, heading, 0f) * Vector3.forward;
                float here = planet.Height(at.x, at.z), slope = (planet.Height(at.x + ahead.x * 2.5f, at.z + ahead.z * 2.5f) - here) / 2.5f * (speed < -0.1f ? -1f : 1f);
                wanted *= Mathf.Lerp(1f, 0.25f, Mathf.InverseLerp(0.2f, 0.9f, slope)) * (slope > 1.1f ? 0f : 1f);
                speed = Mathf.MoveTowards(speed, wanted, dt * (Mathf.Abs(wanted) < Mathf.Abs(speed) ? 15f : 7f));
                steer = Mathf.MoveTowards(steer, drive.x, dt * 4f);
                // It turns on the move, more tightly when slow, and the other way round in reverse.
                heading += steer * Mathf.Clamp(speed / 4f, -1f, 1f) * Mathf.Lerp(78f, 34f, Mathf.InverseLerp(4f, Top, speed)) * dt;
                var step = at + Quaternion.Euler(0f, heading, 0f) * new Vector3(0f, 0f, speed * dt);
                var clear = life.Around(step, 1.45f);
                clear = town.Around(clear, 1.5f);
                if ((clear - step).sqrMagnitude > 1e-4f) speed *= 1f - Mathf.Min(1f, dt * 6f);
                var nose = clear + Quaternion.Euler(0f, heading, 0f) * new Vector3(0f, 0f, speed < 0f ? -2.2f : 2.2f);
                if (planet.Height(nose.x, nose.z) < planet.Sea(nose.x, nose.z) - 0.35f) speed = 0f;     // it does not swim
                else at = new Vector3(clear.x, at.y, clear.z);
            }
            Settle(1f - Mathf.Exp(-dt * 9f));
            roll += speed / Radius * dt * Mathf.Rad2Deg;
            for (int i = 0; i < 6; i++)
            {
                float turn = i < 2 ? steer * 24f : i > 3 ? -steer * 24f : 0f;
                wheels[i].localRotation = Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(roll, 0f, 0f);
            }
            motor.volume = Driven ? (0.10f + 0.16f * Mathf.Abs(speed) / Top) * GameSettings.Master * GameSettings.Effects : 0f;
            motor.pitch = 0.75f + 0.75f * Mathf.Abs(speed) / Top;
        }

        public void Light(bool on) => lamp.enabled = on && Driven;

        /// <summary>Lies on the ground under its wheels, and every wheel finds its own footing.</summary>
        void Settle(float ease)
        {
            float a = heading * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
            float Ground(float x, float z)
            {
                float px = at.x + x * c + z * s, pz = at.z - x * s + z * c, h = planet.Height(px, pz);
                return Mathf.Max(h, town.Top(px, pz, h + 0.7f));
            }
            float fl = Ground(-1.1f, 1.45f), fr = Ground(1.1f, 1.45f), bl = Ground(-1.1f, -1.45f), br = Ground(1.1f, -1.45f);
            float middle = (fl + fr + bl + br) * 0.25f;
            height = Mathf.Lerp(height, middle, ease);
            at.y = height;
            Vector3 forward = new Vector3(s, 0f, c), right = new Vector3(c, 0f, -s);
            var along = forward * 2.9f + Vector3.up * ((fl + fr - bl - br) * 0.5f);
            var across = right * 2.2f + Vector3.up * ((fr + br - fl - bl) * 0.5f);
            up = Vector3.Lerp(up, Vector3.Cross(along, across).normalized, ease).normalized;
            transform.SetPositionAndRotation(at, Quaternion.LookRotation(Vector3.ProjectOnPlane(forward, up), up));
            for (int i = 0; i < 6; i++)
            {
                float own = transform.InverseTransformPoint(new Vector3(at.x + Wheels[i].x * c + Wheels[i].z * s, Ground(Wheels[i].x, Wheels[i].z), at.z - Wheels[i].x * s + Wheels[i].z * c)).y;
                sunk[i] = Mathf.Lerp(sunk[i], Mathf.Clamp(own, -0.22f, 0.22f), ease);
                wheels[i].localPosition = Wheels[i] + new Vector3(0f, sunk[i], 0f);
            }
        }

        // ------------------------------------------------------------ how it looks

        static readonly Color Paint = Items.Hex(0xD0922E), Hull = Items.Hex(0x3B424E), Dark = Items.Hex(0x1B1F26), Steel = Items.Hex(0x98A3B2), Glass = Items.Hex(0x18283A), Rubber = Items.Hex(0x17181B);

        /// <summary>It drives towards +z. The wheels are drawn on their own.</summary>
        public static void Body(Pen pen)
        {
            pen.Paint(Hull).Box(0f, 0.72f, 0f, 1.56f, 0.30f, 3.9f);
            pen.Paint(Dark).Box(0f, 0.54f, 0f, 1.1f, 0.12f, 3.4f);
            foreach (var w in Wheels) pen.Paint(Steel).Tube(new Vector3(Mathf.Sign(w.x) * 0.6f, 0.68f, w.z), new Vector3(w.x * 0.86f, w.y, w.z), 0.07f, 0.055f, 8);
            // The cabin: leaning windscreen, glass all round, a roof with a rack.
            pen.Paint(Paint).Block(new Vector3(-0.80f, 0.87f, -0.35f), new Vector3(-0.80f, 0.87f, 1.95f), new Vector3(0.80f, 0.87f, 1.95f), new Vector3(0.80f, 0.87f, -0.35f),
                new Vector3(-0.80f, 1.22f, -0.35f), new Vector3(-0.74f, 1.22f, 1.72f), new Vector3(0.74f, 1.22f, 1.72f), new Vector3(0.80f, 1.22f, -0.35f));
            pen.Paint(Glass).Block(new Vector3(-0.74f, 1.22f, -0.30f), new Vector3(-0.70f, 1.22f, 1.64f), new Vector3(0.70f, 1.22f, 1.64f), new Vector3(0.74f, 1.22f, -0.30f),
                new Vector3(-0.66f, 1.92f, -0.24f), new Vector3(-0.64f, 1.92f, 1.02f), new Vector3(0.64f, 1.92f, 1.02f), new Vector3(0.66f, 1.92f, -0.24f));
            pen.Paint(Paint).Box(0f, 1.96f, 0.38f, 1.42f, 0.09f, 1.42f, 0.94f);
            foreach (float s in new[] { -1f, 1f })
            {
                pen.Paint(Hull).Block(new Vector3(s * 0.73f - 0.04f, 1.2f, 1.60f), new Vector3(s * 0.73f - 0.04f, 1.2f, 1.69f), new Vector3(s * 0.73f + 0.04f, 1.2f, 1.69f), new Vector3(s * 0.73f + 0.04f, 1.2f, 1.60f),
                    new Vector3(s * 0.66f - 0.04f, 1.93f, 0.97f), new Vector3(s * 0.66f - 0.04f, 1.93f, 1.06f), new Vector3(s * 0.66f + 0.04f, 1.93f, 1.06f), new Vector3(s * 0.66f + 0.04f, 1.93f, 0.97f));
                pen.Box(s * 0.71f, 1.57f, 0.45f, 0.06f, 0.72f, 0.07f).Box(s * 0.71f, 1.57f, -0.27f, 0.08f, 0.74f, 0.09f);
                pen.Paint(Steel).Box(s * 0.815f, 1.10f, 0.28f, 0.03f, 0.04f, 0.18f);
                pen.Paint(Dark).Box(s * 0.98f, 1.0f, 1.45f, 0.52f, 0.05f, 1.02f).Box(s * 1.0f, 1.0f, -1.45f, 0.52f, 0.05f, 1.02f).Box(s * 1.0f, 0.92f, 0f, 0.46f, 0.05f, 0.9f);
                pen.Shine(Items.Hex(0xFFE7B8)).Tube(new Vector3(s * 0.56f, 0.98f, 1.90f), new Vector3(s * 0.56f, 0.98f, 1.965f), 0.105f, 0.095f, 12);
                pen.Shine(Items.Hex(0xE0301E)).Box(s * 0.62f, 0.90f, -1.965f, 0.22f, 0.07f, 0.02f);
                pen.Paint(Steel).Tube(new Vector3(s * 0.52f, 2.04f, -0.24f), new Vector3(s * 0.52f, 2.04f, 0.98f), 0.02f, 0.02f, 6);
            }
            pen.Shine(Items.Hex(0xFFE7B8)).Box(0f, 2.02f, 1.02f, 0.86f, 0.06f, 0.04f);
            // The bed behind it: crates, a tank and the aerial.
            pen.Paint(Paint).Box(0f, 0.98f, -1.16f, 1.6f, 0.10f, 1.56f).Box(0f, 1.12f, -1.93f, 1.6f, 0.30f, 0.05f).Box(-0.78f, 1.12f, -1.16f, 0.05f, 0.30f, 1.5f).Box(0.78f, 1.12f, -1.16f, 0.05f, 0.30f, 1.5f);
            pen.Paint(Items.Hex(0x7A5636)).Box(-0.36f, 1.27f, -0.86f, 0.66f, 0.46f, 0.6f).Paint(Items.Hex(0x55606E)).Box(-0.32f, 1.22f, -1.52f, 0.74f, 0.36f, 0.5f);
            pen.Paint(Steel).Tube(new Vector3(0.42f, 1.24f, -1.78f), new Vector3(0.42f, 1.24f, -0.52f), 0.22f, 0.22f, 14);
            pen.Paint(Dark).Tube(new Vector3(0.42f, 1.24f, -1.40f), new Vector3(0.42f, 1.24f, -1.34f), 0.23f, 0.23f, 14).Tube(new Vector3(0.42f, 1.24f, -0.92f), new Vector3(0.42f, 1.24f, -0.86f), 0.23f, 0.23f, 14);
            pen.Paint(Steel).Tube(new Vector3(-0.62f, 1.96f, -0.18f), new Vector3(-0.70f, 3.0f, -0.36f), 0.014f, 0.006f, 5);
            pen.Shine(Items.Hex(0xE0301E)).Box(-0.70f, 3.01f, -0.36f, 0.035f, 0.035f, 0.035f);
            pen.Paint(Hull).Box(0f, 0.80f, 2.0f, 1.5f, 0.18f, 0.12f).Box(0f, 0.80f, -1.99f, 1.5f, 0.14f, 0.1f);
        }

        /// <summary>One wheel around the origin, with its axle along x.</summary>
        public static void Wheel(Pen pen)
        {
            pen.Paint(Rubber).Tube(new Vector3(-0.16f, 0f, 0f), new Vector3(0.16f, 0f, 0f), Radius - 0.03f, Radius - 0.03f, 20);
            for (int i = 0; i < 18; i++)
            {
                float a = i * Mathf.PI / 9f, s = Mathf.Sin(a), c = Mathf.Cos(a), r = Radius - 0.02f;
                var frame = pen.Frame;
                pen.Within(new Vector3(0f, c * r, s * r), Vector3.right, new Vector3(0f, c, s), new Vector3(0f, -s, c));
                pen.Paint(Pen.Shade(Rubber, 1.5f)).Box(0f, 0f, 0f, 0.36f, 0.05f, 0.06f);
                pen.Frame = frame;
            }
            foreach (float s in new[] { -1f, 1f })
            {
                pen.Paint(Steel).Tube(new Vector3(s * 0.15f, 0f, 0f), new Vector3(s * 0.175f, 0f, 0f), 0.23f, 0.21f, 14);
                pen.Paint(Hull).Tube(new Vector3(s * 0.17f, 0f, 0f), new Vector3(s * 0.21f, 0f, 0f), 0.09f, 0.07f, 8);
            }
        }
    }
}
