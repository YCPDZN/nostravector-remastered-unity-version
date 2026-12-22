using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Nostravector
{
    [Serializable]
    public class ExpeditionSave
    {
        public int expedition = 1;
        /// <summary>The latest chapter reached. 0 until Chapter I exists; it opens the Nostrapedia's files.</summary>
        public int chapter;
        public Difficulty difficulty = Difficulty.Normal;
        public string location = "Landing ridge";
        public long savedAtUtcTicks;
        public WandererLook look = new WandererLook();
        /// <summary>The fields above belong to the wanderer being played. The rest of the roster waits here.</summary>
        public string id = Person.NewId();
        public List<Wanderer> others = new List<Wanderer>();
        /// <summary>Wanderers who were sent into the world for good.</summary>
        public List<Resident> residents = new List<Resident>();
        public DateTime SavedAt => new DateTime(savedAtUtcTicks, DateTimeKind.Utc).ToLocalTime();

        public Wanderer Playing => new Wanderer { id = id, look = look, chapter = chapter, location = location };
        public int Wanderers => 1 + others.Count;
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
                alignment = alignment, personality = personality, sentAtUtcTicks = DateTime.UtcNow.Ticks
            };
            residents.Add(resident);
            return resident;
        }

        void Become(Wanderer w)
        {
            id = w.id; look = w.look; chapter = w.chapter; location = w.location;
        }
    }

    /// <summary>One expedition, one JSON file. Grow ExpeditionSave as the game gains state.</summary>
    public static class SaveSystem
    {
        static string FilePath => Path.Combine(Application.persistentDataPath, "expedition.json");

        public static ExpeditionSave Load()
        {
            var save = Read();
            Difficulties.Current = save?.difficulty ?? Difficulty.Normal;
            return save;
        }

        static ExpeditionSave Read()
        {
            try
            {
                return File.Exists(FilePath) ? JsonUtility.FromJson<ExpeditionSave>(File.ReadAllText(FilePath)) : null;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Expedition save could not be read: {e.Message}");
                return null;
            }
        }

        public static void Write(ExpeditionSave save)
        {
            save.savedAtUtcTicks = DateTime.UtcNow.Ticks;
            Difficulties.Current = save.difficulty;
            try
            {
                string temp = FilePath + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(save, true));
                if (File.Exists(FilePath)) File.Delete(FilePath);
                File.Move(temp, FilePath);
            }
            catch (Exception e)
            {
                Debug.LogError($"Expedition save could not be written: {e.Message}");
            }
        }
    }
}
