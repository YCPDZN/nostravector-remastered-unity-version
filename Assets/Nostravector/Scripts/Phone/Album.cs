using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The pictures of the journal, as files beside the saves. A save only knows their names, so a picture is never thrown away at once:
    /// a slot may still show it. What no save knows any more goes when the world is entered.
    /// </summary>
    public static class Album
    {
        const string Folder = "journal";
        /// <summary>The newest pictures stay in any case.</summary>
        static readonly TimeSpan Fresh = TimeSpan.FromDays(1);

        static readonly Dictionary<string, Texture2D> open = new Dictionary<string, Texture2D>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => open.Clear();

        static string Home => Path.Combine(Application.persistentDataPath, Folder);
        /// <summary>A name from a save leads nowhere but into the folder.</summary>
        static string PathOf(string file) => Path.Combine(Home, Path.GetFileName(file));
        /// <summary>Every picture is there a second time in small, for the album.</summary>
        const string Little = ".small.jpg";
        static string SmallOf(string file) => Path.ChangeExtension(file, null) + Little;

        /// <returns>The name of the file, or null when there is no room for it.</returns>
        public static string Keep(Texture2D picture, Texture2D small)
        {
            try
            {
                Directory.CreateDirectory(Home);
                string file = Guid.NewGuid().ToString("N") + ".jpg";
                File.WriteAllBytes(PathOf(SmallOf(file)), small.EncodeToJPG(80));
                File.WriteAllBytes(PathOf(file), picture.EncodeToJPG(86));
                return file;
            }
            catch (Exception e)
            {
                Debug.LogError($"A picture could not be kept: {e.Message}");
                return null;
            }
        }

        /// <summary>Null for a picture that is gone.</summary>
        public static Texture2D Get(string file, bool small = false)
        {
            if (string.IsNullOrEmpty(file)) return null;
            if (small) return Get(SmallOf(file)) ?? Get(file);
            if (open.TryGetValue(file, out var known) && known != null) return known;
            try
            {
                if (!File.Exists(PathOf(file))) return null;
                var picture = new Texture2D(2, 2, TextureFormat.RGB24, false) { name = file, wrapMode = TextureWrapMode.Clamp };
                if (picture.LoadImage(File.ReadAllBytes(PathOf(file)), true)) return open[file] = picture;
                UnityEngine.Object.Destroy(picture);
            }
            catch (Exception e) { Debug.LogWarning($"A picture could not be read: {e.Message}"); }
            return null;
        }

        /// <summary>The journal is closed, and the pictures leave the memory.</summary>
        public static void Close()
        {
            foreach (var p in open.Values) if (p != null) UnityEngine.Object.Destroy(p);
            open.Clear();
        }

        /// <summary>Clears away the pictures that are in no save. If a single save cannot be read, everything stays.</summary>
        public static void Sweep()
        {
            try
            {
                if (!Directory.Exists(Home)) return;
                var old = Directory.GetFiles(Home, "*.jpg").Where(p => DateTime.UtcNow - File.GetLastWriteTimeUtc(p) > Fresh).ToList();
                if (old.Count == 0) return;
                var saves = Directory.GetFiles(Application.persistentDataPath).Where(p => p.EndsWith(".json") || p.EndsWith(".tmp")).Select(File.ReadAllText).ToList();
                if (saves.Count == 0) return;
                foreach (string p in old) { string name = Path.GetFileName(p).Replace(Little, ".jpg"); if (!saves.Exists(s => s.Contains(name))) File.Delete(p); }
            }
            catch (Exception e) { Debug.LogWarning($"The pictures were left as they are: {e.Message}"); }
        }
    }
}
