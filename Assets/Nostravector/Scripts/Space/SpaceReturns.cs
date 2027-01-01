using System;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Where somebody was when the game was saved, so that it goes on right there: out among the stars, in the hall of a station, on a deck of their ship,
    /// on a world, or on a floor of the mountain or the Cygnus. What it counts from depends on where that is.
    /// </summary>
    [Serializable]
    public class Stood
    {
        /// <summary>Which place this belongs to. If they turn out to be in another one, it is worth nothing. Empty for nowhere yet.</summary>
        public string at = "";
        /// <summary>In flight, the world or the station that is nearest: the Earth goes round the sun between one evening and the next.</summary>
        public string by = "";
        public double x, y, z;
        /// <summary>How she is turned, in flight.</summary>
        public float qx, qy, qz, qw = 1f;
        /// <summary>Which way they look, where the camera is, and how high the floor under them lies above the ground.</summary>
        public float yaw, orbit, tilt, up;
        public int floor;
        public Vector3 Spot => new Vector3((float)x, (float)y, (float)z);
    }

    public partial class SpaceDirector
    {
        /// <summary>What the save said when it was loaded. Null once they are back, and for whoever comes from somewhere else.</summary>
        Stood back, backAt;
        float noted;

        string Course_ => "flies/" + space.system;
        string Station_ => $"hall/{space.system}/{space.port}";
        string Deck_(int number) => $"deck/{Ship.number}/{number}";
        /// <summary>A world, with the place on it where the ship stands.</summary>
        string Shore_ => FormattableString.Invariant($"ashore/{space.system}/{space.ground.world}/{space.ground.x:0.0000}/{space.ground.y:0.0000}/{space.ground.z:0.0000}");
        const string Below_ = "below/", Hallowed_ = "bastion";

        /// <summary>Before anything is put up: a game that is loaded goes on where it was. Out of a film, off the Earth and through a teleporter it does not, but for a dream.</summary>
        void Recalls()
        {
            bool loaded = real && !ToWake && !FromEarth && Rose == null && Through == null && (save.place?.scene == Here || save.station.zarkDream && !save.growth.told.Contains("zark.dream") || save.station.taroCall && !save.growth.told.Contains("taro.call"));
            back = loaded ? space.stood : null;
            backAt = loaded ? space.course : null;
        }

        /// <summary>The spot that belongs to this place, once.</summary>
        Stood Back(string place)
        {
            if (back == null || back.at != place) return null;
            var was = back;
            back = null;
            return was;
        }

        /// <summary>They go to another scene: whatever comes after it says itself where it begins.</summary>
        void Forgets_() { space.stood = new Stood(); space.course = new Stood(); }

        // ------------------------------------------------------------ while they play

        void Notes_(float now)
        {
            if (now - noted < 0.2f && now >= noted) return;
            noted = now;
            Notes_();
        }

        /// <summary>Where they are now. In the middle of a scene, a landing or a race the last place before it counts.</summary>
        void Notes_()
        {
            if (films_ != null || attends || dozes || race != null || Tower && !(Open_ && save.station.ending.Length > 0 && pont == null) || cave != null && cave.nest && !save.station.javekMet) return;
            if (doing == Doing.Flies) { space.course = Flown(); return; }
            if (!(doing is Doing.Walks or Doing.Ashore) || walker == null) return;
            var s = new Stood { x = feet.x, y = feet.y, z = feet.z, yaw = facing, orbit = orbit, tilt = tilt };
            if (cave != null)
            {
                // A fight with somebody who has a name begins again at the door, and a base at its gate
                if (scripted || cave.camp || cave.deep || cave.house || cave.hold) return;
                s.at = Below_ + (Tower ? Hallowed_ : cave.throne && !cave.dock ? "door" : "floor");
                s.floor = cave.floor;
            }
            else if (decks != null) s.at = Deck_(deck);
            else if (doing == Doing.Walks) s.at = Station_;
            else
            {
                // Beside the rover, and not in it
                var p = Driving ? feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(2.4f, 0f, 0f) : feet;
                var (ground, way, _) = Onto(p);
                s.at = Shore_;
                s.x = way.x; s.y = way.y; s.z = way.z;
                s.up = Driving ? 0f : Mathf.Max(0f, p.y - ground.y);
                s.yaw = Yaw(way, Quaternion.LookRotation(Quaternion.Inverse(transform.rotation) * (Quaternion.Euler(0f, facing, 0f) * Vector3.forward), way));
                s.orbit = Mathf.DeltaAngle(facing, orbit);
            }
            space.stood = s;
        }

        Stood Flown()
        {
            var from = new double3(0.0, 0.0, 0.0);
            double least = math.length(here);
            string by = "";
            foreach (var b in heavens.bodies) { double far = math.length(b.at - here) - b.radius; if (far < least) { least = far; from = b.at; by = b.world.id; } }
            foreach (var p in heavens.ports) { double far = math.length(p.at - here); if (far < least) { least = far; from = p.at; by = "port:" + p.station.id; } }
            var d = here - from;
            return new Stood { at = Course_, by = by, x = d.x, y = d.y, z = d.z, qx = heading.x, qy = heading.y, qz = heading.z, qw = heading.w };
        }

        // ------------------------------------------------------------ and when they come back

        /// <summary>Out there again, at rest. False if the save knows nothing of it.</summary>
        bool Flies_on()
        {
            var was = backAt;
            backAt = null;
            if (was == null || was.at != Course_) return false;
            var from = new double3(0.0, 0.0, 0.0);
            if (was.by.StartsWith("port:"))
            {
                var port = heavens.ports.Find(p => "port:" + p.station.id == was.by);
                if (port == null) return false;
                from = port.at;
            }
            else if (was.by.Length > 0)
            {
                var body_ = heavens.bodies.Find(b => b.world.id == was.by);
                if (body_ == null) return false;
                from = body_.at;
            }
            var turn = new Quaternion(was.qx, was.qy, was.qz, was.qw);
            var at = from + new double3(was.x, was.y, was.z);
            if (!double.IsFinite(math.lengthsq(at)) || Mathf.Abs(Quaternion.Dot(turn, turn) - 1f) > 0.1f) return false;
            here = at;
            heading = turn.normalized;
            speed = push = 0f;
            // Not into the ground, whatever has become of it
            var (near, room, _) = Closest();
            if (near != null && room < 30f) here += math.normalize(here - near.at) * (30.0 - room);
            return true;
        }

        /// <summary>On foot at this spot, in a hall or on a deck.</summary>
        void Faces(Stood was)
        {
            facing = was.yaw;
            orbit = was.orbit;
            tilt = was.tilt;
        }

        /// <summary>On a world: which way they looked, now that it is the right way up.</summary>
        void Faces(Stood was, Vector3 way)
        {
            var to = transform.rotation * (Facing(way, was.yaw) * Vector3.forward);
            facing = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            orbit = facing + was.orbit;
            tilt = was.tilt;
        }

        /// <summary>They were looking round the Bastion of Carax, now that it is theirs to walk about in.</summary>
        System.Collections.IEnumerator Wakes_keep(Stood was)
        {
            back = null;
            while (!(doing is Doing.Flies or Doing.Ashore)) yield return null;
            black = 1f; ui.Black = 1f;
            ui.Flying(false);
            yield return Visits_keep(Mathf.Clamp(was.floor, CaraxTower.Avenue + 1, CaraxTower.Avenue + CaraxTower.Floors));
            if (cave == null) yield break;
            feet = cave.Inside(was.Spot, 0.4f);
            Faces(was);
            placed = false;
            foreach (var c in allies) if (c.who.Shown) c.who.who.Put(cave.Inside(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(c.who.side, 0f, -0.8f), 0.4f), facing);
            Snapshot();
        }

        /// <summary>They were on a floor of the mountain, or on a deck of Terra Imperia's flagship.</summary>
        System.Collections.IEnumerator Wakes_below(Stood was)
        {
            back = null;
            while (!(doing is Doing.Flies or Doing.Ashore)) yield return null;
            black = 1f;
            yield return was.floor > Crypt.Floor ? Storms(was.floor) : Mounts(was.floor, false);
            if (cave == null || cave.throne || was.at != Below_ + "floor") yield break;
            feet = cave.Inside(was.Spot, 0.4f);
            Faces(was);
            placed = false;
            foreach (var c in allies) if (c.who.Shown) c.who.who.Put(cave.Inside(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(c.who.side, 0f, -0.8f), 0.4f), facing);
            Mirror();
        }
    }
}
