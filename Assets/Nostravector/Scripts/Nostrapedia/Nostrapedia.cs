using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Every file on every character, and the chapter that opens it. Written in Data/Nostrapedia.json.</summary>
    public class Nostrapedia : ScriptableObject
    {
        [Serializable]
        public struct Fact
        {
            public string label, value;
        }

        [Serializable]
        public class Entry
        {
            public string id, name, title;
            [Tooltip("The file stays redacted until the save reaches this chapter.")] public int chapter = 1;
            public WandererBody body;
            public string stance;
            public Fact[] facts = Array.Empty<Fact>();
            public string[] text = Array.Empty<string>();
        }

        [Serializable]
        public class Section
        {
            public string title;
            [Tooltip("Hides the section's own name too, until one of its files opens.")] public bool secret;
            public Entry[] entries = Array.Empty<Entry>();
        }

        [Tooltip("Opens every file whatever the chapter, in the Editor and in builds. Untick it to redact them again.")] public bool declassifyAll;
        public Section[] sections = Array.Empty<Section>();

        public bool IsOpen(Entry entry, int chapter) => declassifyAll || chapter >= entry.chapter;

        public bool IsNamed(Section section, int chapter) => !section.secret || Array.Exists(section.entries, e => IsOpen(e, chapter));
    }
}
