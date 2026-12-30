using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Where somebody was standing, so a save puts them back there. Without a scene they start at that scene's own beginning.</summary>
    [Serializable]
    public class Place
    {
        public string scene = "";
        public float x, z, heading, orbit;
        /// <summary>Set once they are far from the station; x and z only mean something near it.</summary>
        public bool roaming;
        public double latitude, longitude;
        /// <summary>Metres above the ground, for somebody on a floor.</summary>
        public float high;
    }

    [Serializable]
    public class ExpeditionSave
    {
        public int expedition = 1;
        /// <summary>The latest chapter reached. 0 until Chapter I exists; it opens the Nostrapedia's files.</summary>
        public int chapter;
        public Difficulty difficulty = Difficulty.Normal;
        public string location = "Landing ridge";
        public StationProgress station = new StationProgress();
        public Place place = new Place();
        public long savedAtUtcTicks;
        public WandererLook look = new WandererLook();
        /// <summary>The fields above belong to the wanderer being played. The rest of the roster waits here.</summary>
        public string id = Person.NewId();
        public Belongings belongings = new Belongings();
        /// <summary>Good or evil, and what their companions became beside them.</summary>
        public Standing standing = new Standing();
        /// <summary>Their experience, and how far their companions have come with them.</summary>
        public Growth growth = new Growth();
        /// <summary>Their messages, their friends and their NostraTube channel.</summary>
        public Handset phone = new Handset();
        /// <summary>Their ships, their credits, and where among the stars they are.</summary>
        public SpaceSave space = new SpaceSave();
        public List<Wanderer> others = new List<Wanderer>();
        /// <summary>Wanderers who were sent into the world for good.</summary>
        public List<Resident> residents = new List<Resident>();
        /// <summary>Which of them are known to have joined Terra Imperia, or, marked so, the Catharsis.</summary>
        public List<string> sworn = new List<string>();
        /// <summary>Characters from other games who were imported, and travel with whoever is played.</summary>
        public List<Comrade> party = new List<Comrade>();
        /// <summary>Those who go where the player goes, and where they live.</summary>
        public Guild guild = new Guild();
        /// <summary>What was built in this world, by any of them.</summary>
        public Works works = new Works();
        /// <summary>And on others, each with its own.</summary>
        public List<Outland> outlands = new List<Outland>();
        /// <summary>The species that were made in it (Kin/).</summary>
        public List<Kin> species = new List<Kin>();
        public DateTime SavedAt => new DateTime(savedAtUtcTicks, DateTimeKind.Utc).ToLocalTime();

        public Wanderer Playing => new Wanderer { id = id, look = look, chapter = chapter, location = location, station = station, place = place, belongings = belongings, standing = standing, growth = growth, phone = phone, space = space };
        public int Wanderers => 1 + others.Count;
        public IEnumerable<Person> Playable { get { yield return Playing; foreach (var w in others) yield return w; } }
        /// <summary>Somebody always has to stay playable.</summary>
        public bool CanSend => others.Count > 0 && residents.Count < Residents.Most;

        /// <summary>Switches to another wanderer, who picks up where their own story was.</summary>
        public void Play(Wanderer next)
        {
            if (next.id == id) return;
            others.RemoveAll(w => w.id == next.id);
            others.Insert(0, Playing);
            Become(next);
        }

        public void Keep(string person, WandererLook changed)
        {
            if (person == id) look = changed;
            foreach (var w in others) if (w.id == person) w.look = changed;
            foreach (var r in residents) if (r.id == person) r.look = changed;
        }

        /// <summary>Takes a wanderer off the playable list for good. They live in this world from now on.</summary>
        public Resident Send(Wanderer who, Alignment alignment, string personality)
        {
            if (!CanSend) return null;
            if (who.id == id)
            {
                var next = others[0];
                others.RemoveAt(0);
                Become(next);
            }
            else others.RemoveAll(w => w.id == who.id);
            var resident = new Resident
            {
                id = who.id, look = who.look, chapter = who.chapter,
                level = (who.growth ?? new Growth()).Level, alignment = alignment, personality = personality, sentAtUtcTicks = DateTime.UtcNow.Ticks
            };
            // They keep what they wear; the rest of the bag stays with whoever is played next.
            var theirs = who.belongings ?? new Belongings();
            resident.worn = new List<string>(theirs.worn);
            string held = theirs.InHand;
            if (held != null && theirs.Take(held, 1)) resident.held = held;
            foreach (var s in theirs.bag) belongings.Add(s.id, s.count);
            foreach (var l in theirs.lent) belongings.Add(l.weapon, 1);
            residents.Add(resident);
            return resident;
        }

        void Become(Wanderer w)
        {
            id = w.id; look = w.look; chapter = w.chapter; location = w.location; station = w.station ?? new StationProgress(); place = w.place ?? new Place(); belongings = w.belongings ?? new Belongings(); standing = w.standing ?? new Standing(); growth = w.growth ?? new Growth(); phone = w.phone ?? new Handset(); space = w.space ?? new SpaceSave();
        }
    }

    /// <summary>
    /// The game being played is one JSON file that keeps itself up to date. Beside it are three slots the player fills and loads by hand.
    /// Grow ExpeditionSave as the game gains state. While a scene is watched again (Cutscenes.cs) everybody gets a copy, and nothing is written.
    /// </summary>
    public static class SaveSystem
    {
        public const int Slots = 3;

        static string FilePath => Path.Combine(Application.persistentDataPath, "expedition.json");
        static string SlotPath(int slot) => Path.Combine(Application.persistentDataPath, $"slot{slot + 1}.json");

        public static ExpeditionSave Load()
        {
            var save = Cutscenes.Staged(Read(FilePath));
            Difficulties.Current = save?.difficulty ?? Difficulty.Normal;
            Residents.PlayerLevel = save?.growth?.Level ?? 1;
            return save;
        }

        static ExpeditionSave Read(string path)
        {
            try
            {
                return File.Exists(path) ? JsonUtility.FromJson<ExpeditionSave>(File.ReadAllText(path)) : null;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Expedition save could not be read: {e.Message}");
                return null;
            }
        }

        public static void Write(ExpeditionSave save)
        {
            if (Cutscenes.On) return;
            save.savedAtUtcTicks = DateTime.UtcNow.Ticks;
            Difficulties.Current = save.difficulty;
            Residents.PlayerLevel = save.growth?.Level ?? 1;
            Write(save, FilePath);
        }

        static bool Write(ExpeditionSave save, string path)
        {
            try
            {
                string temp = path + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(save, true));
                Swap(temp, path);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Expedition save could not be written: {e.Message}");
                return false;
            }
        }

        /// <summary>In one step, so there is a whole file at every moment, also when the game is killed in the middle of it.</summary>
        static void Swap(string temp, string path)
        {
            if (File.Exists(path))
            {
                try { File.Replace(temp, path, null); return; }
                catch (Exception) when (File.Exists(temp)) { File.Delete(path); }      // not every disk can do that
            }
            File.Move(temp, path);
        }

        // ------------------------------------------------------------ the three slots

        public static ExpeditionSave ReadSlot(int slot) => Read(SlotPath(slot));

        public static bool AnySlot
        {
            get
            {
                for (int i = 0; i < Slots; i++) if (File.Exists(SlotPath(i))) return true;
                return false;
            }
        }

        /// <summary>The first slot with nothing in it, or -1. A file that cannot be read still counts as something.</summary>
        public static int EmptySlot
        {
            get
            {
                for (int i = 0; i < Slots; i++) if (!File.Exists(SlotPath(i))) return i;
                return -1;
            }
        }

        /// <summary>Copies the game into a slot.</summary>
        public static bool SaveToSlot(int slot, ExpeditionSave save)
        {
            if (Cutscenes.On) return false;
            Write(save);
            return Write(save, SlotPath(slot));
        }

        /// <summary>Makes a slot the game being played. The slot itself stays as it is. Residents made since then come along.</summary>
        public static bool LoadSlot(int slot)
        {
            if (Cutscenes.On) return false;
            var save = ReadSlot(slot);
            if (save == null) return false;
            if (Read(FilePath) is ExpeditionSave now) Residents.Follow(now.Playable, now.residents, save.Playable, save.residents);
            return Write(save, FilePath);
        }

        /// <summary>How many residents would come along into that save.</summary>
        public static int Along(ExpeditionSave now, ExpeditionSave there) =>
            now == null || there == null ? 0 : Residents.Follow(now.Playable, now.residents, there.Playable, new List<Resident>(there.residents));

        public static void DeleteSlot(int slot)
        {
            if (Cutscenes.On) return;
            try { File.Delete(SlotPath(slot)); }
            catch (Exception e) { Debug.LogError($"Slot {slot + 1} could not be deleted: {e.Message}"); }
        }

        /// <summary>True when the game has gone on since it was last saved to, or loaded from, a slot.</summary>
        public static bool HasUnslotted(ExpeditionSave save)
        {
            if (save == null) return false;
            for (int i = 0; i < Slots; i++)
                if (ReadSlot(i) is ExpeditionSave kept && Text(kept) == Text(JsonUtility.FromJson<ExpeditionSave>(JsonUtility.ToJson(save)))) return false;
            return true;
        }

        /// <summary>Everything in a save except when it was written.</summary>
        static string Text(ExpeditionSave save)
        {
            save.savedAtUtcTicks = 0;
            return JsonUtility.ToJson(save);
        }

        /// <summary>The scene a game goes on in.</summary>
        public static string SceneFor(ExpeditionSave save) =>
            save == null || save.chapter < 1 ? "Prologue" : !save.station.left || save.station.dreaming ? "Station" : InSpace(save) ? SpaceDirector.Here : "Antarctica";

        /// <summary>They have got away from New London, and have not set down on Earth since.</summary>
        public static bool InSpace(ExpeditionSave save) => save != null && save.station != null && save.station.fled && save.place != null && save.place.scene == SpaceDirector.Here;
    }
}
