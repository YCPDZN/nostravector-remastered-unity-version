using System;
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
        public DateTime SavedAt => new DateTime(savedAtUtcTicks, DateTimeKind.Utc).ToLocalTime();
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
