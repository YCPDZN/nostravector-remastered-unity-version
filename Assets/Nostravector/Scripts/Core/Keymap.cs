using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// Which key does what, as the player wants it. The game goes on asking for the key that it had from the start, W for ahead and E for use, and is given the one that has taken its place. Two
    /// actions never share a key: whoever takes one that is in use gives their own for it. Menus, arrows, numbers, Enter and Esc stay what they are.
    /// </summary>
    public static class Keymap
    {
        /// <summary>The keys that can be changed, and what they are for.</summary>
        public static readonly (Key key, string name, string about)[] All =
        {
            (Key.W, "Forward", "Walk ahead. In flight, more thrust."), (Key.S, "Back", "Walk back. In flight, less thrust."), (Key.A, "Left", "Step left. In flight, roll left."), (Key.D, "Right", "Step right. In flight, roll right."),
            (Key.Space, "Jump", "Jump, and hold it to fly with the jetpack."), (Key.LeftShift, "Sprint", "Run. In flight, the pulse drive."), (Key.V, "Dodge", "Roll out of the way."), (Key.E, "Use", "Talk, open, land, dock and get in."),
            (Key.F, "Attack", "Strike or fire, like the left mouse button."), (Key.Z, "Ready your weapon", "Draw it, or put it away. With bare hands, a kick."), (Key.K, "Kick", "With bare hands."), (Key.Y, "Fighting style", "The next way to fight with bare hands."), (Key.Q, "Next weapon", "The next thing in your hand. In a ship or a rover, the next radio station."),
            (Key.R, "Rocket", "Fire a rocket in flight. Turn a piece while building."), (Key.T, "Target", "Lock on in flight. Another material while building."), (Key.X, "Brake", "Slow down in flight. Take a piece away while building."),
            (Key.N, "Next programme", "On the radio."), (Key.C, "Bag", "What you carry, and what you can make."), (Key.B, "Build", "Begin to build, or stop."), (Key.G, "Orders", "Tell your companions what to do."), (Key.M, "Map", "The map, or the galaxy."),
            (Key.P, "Phone", "The Nostraphone."), (Key.J, "New resident", "Make somebody who lives in this world."), (Key.U, "Guild", "Your guild."), (Key.H, "Home", "Tenants and rent."), (Key.L, "Alignment", "How good or evil everybody is."), (Key.O, "Diplomacy", "Realms, wars and colonies.")
        };

        const string Stored = "nv.keys";
        static Dictionary<Key, Key> now;
        static Dictionary<Key, Key> Now_
        {
            get
            {
                if (now != null) return now;
                now = new Dictionary<Key, Key>();
                foreach (string pair in PlayerPrefs.GetString(Stored, "").Split(';'))
                {
                    var two = pair.Split('=');
                    if (two.Length == 2 && Enum.TryParse(two[0], out Key from) && Enum.TryParse(two[1], out Key to) && All.Any(a => a.key == from)) now[from] = to;
                }
                // A key that somebody had given away before it was asked for by anything: what it does now gets one of those that are left over
                foreach (var (key, _, _) in All)
                    if (!now.ContainsKey(key) && now.Values.Contains(key))
                        foreach (var (left, _, _) in All)
                            if (All.All(a => (now.TryGetValue(a.key, out var has) ? has : a.key) != left)) { now[key] = left; break; }
                // A list that somebody has edited by hand
                if (All.Select(a => Of(a.key)).Distinct().Count() != All.Length) now.Clear();
                return now;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { now = null; board = null; }

        /// <summary>The key on the keyboard for what this one did from the start.</summary>
        public static Key Of(Key key) => now != null && now.TryGetValue(key, out var to) || now == null && Now_.TryGetValue(key, out to) ? to : key;
        public static bool Changed => Now_.Any(p => p.Key != p.Value);

        /// <summary>Keys that stay what they are.</summary>
        public static bool Free(Key key) => key != Key.None && !(key is Key.Escape or Key.Enter or Key.NumpadEnter or Key.UpArrow or Key.DownArrow or Key.LeftArrow or Key.RightArrow or Key.LeftWindows or Key.RightWindows or Key.ContextMenu or Key.PrintScreen)
            && !(key >= Key.Digit1 && key <= Key.Digit0);

        /// <summary>It gets this key, and whoever had it gets the one that it had.</summary>
        public static void Set(Key action, Key to)
        {
            if (!Free(to)) return;
            var was = Of(action);
            foreach (var (key, _, _) in All) if (key != action && Of(key) == to) Now_[key] = was;
            Now_[action] = to;
            Keep();
        }

        public static void Reset() { Now_.Clear(); Keep(); }

        static void Keep()
        {
            PlayerPrefs.SetString(Stored, string.Join(";", Now_.Where(p => p.Key != p.Value).Select(p => $"{p.Key}={p.Value}")));
            GameSettings.Announce();
        }

        // ------------------------------------------------------------ reading them

        static Board board;
        /// <summary>The keyboard, or null where there is none.</summary>
        public static Board Current => Keyboard.current == null ? null : board ??= new Board();

        /// <summary>Called like the keys of a keyboard, so whoever reads it needs to know nothing of all this.</summary>
        public class Board
        {
            static KeyControl K(Key key) => Keyboard.current[Of(key)];
            static Keyboard Real => Keyboard.current;
            public KeyControl aKey => K(Key.A); public KeyControl bKey => K(Key.B); public KeyControl cKey => K(Key.C); public KeyControl dKey => K(Key.D); public KeyControl eKey => K(Key.E); public KeyControl fKey => K(Key.F);
            public KeyControl gKey => K(Key.G); public KeyControl hKey => K(Key.H); public KeyControl jKey => K(Key.J); public KeyControl kKey => K(Key.K); public KeyControl lKey => K(Key.L); public KeyControl mKey => K(Key.M); public KeyControl nKey => K(Key.N);
            public KeyControl oKey => K(Key.O); public KeyControl pKey => K(Key.P); public KeyControl qKey => K(Key.Q); public KeyControl rKey => K(Key.R); public KeyControl sKey => K(Key.S); public KeyControl tKey => K(Key.T);
            public KeyControl uKey => K(Key.U); public KeyControl vKey => K(Key.V); public KeyControl wKey => K(Key.W); public KeyControl xKey => K(Key.X); public KeyControl yKey => K(Key.Y); public KeyControl zKey => K(Key.Z);
            public KeyControl spaceKey => K(Key.Space); public KeyControl leftShiftKey => K(Key.LeftShift);
            // These are somebody's second choice. Once another action has been given them they are its alone
            public KeyControl iKey => Spare(Key.I); public KeyControl tabKey => Spare(Key.Tab); public KeyControl rightShiftKey => Spare(Key.RightShift);
            public KeyControl leftCtrlKey => Spare(Key.LeftCtrl); public KeyControl rightCtrlKey => Spare(Key.RightCtrl);
            static KeyControl Spare(Key key) => All.Any(a => Of(a.key) == key) ? Real[Key.OEM5] : Real[key];
            public KeyControl escapeKey => Real.escapeKey; public KeyControl enterKey => Real.enterKey; public KeyControl numpadEnterKey => Real.numpadEnterKey;
            public KeyControl upArrowKey => Real.upArrowKey; public KeyControl downArrowKey => Real.downArrowKey; public KeyControl leftArrowKey => Real.leftArrowKey; public KeyControl rightArrowKey => Real.rightArrowKey;
            public KeyControl digit1Key => Real.digit1Key; public KeyControl digit2Key => Real.digit2Key; public KeyControl digit3Key => Real.digit3Key; public KeyControl digit4Key => Real.digit4Key; public KeyControl digit5Key => Real.digit5Key;
            public KeyControl digit6Key => Real.digit6Key; public KeyControl digit7Key => Real.digit7Key;
            public AnyKeyControl anyKey => Real.anyKey;
        }

        // ------------------------------------------------------------ what they are called

        /// <summary>What is written on it, as short as it goes.</summary>
        public static string Name(Key key) => key switch
        {
            Key.Space => "SPACE", Key.LeftShift or Key.RightShift => "SHIFT", Key.LeftCtrl or Key.RightCtrl => "CTRL", Key.LeftAlt or Key.RightAlt => "ALT", Key.Tab => "TAB", Key.CapsLock => "CAPS", Key.Backspace => "BACK", Key.Delete => "DEL",
            _ => Keyboard.current != null && Keyboard.current[key].displayName is { Length: > 0 } said ? said.ToUpperInvariant() : key.ToString().ToUpperInvariant()
        };
        /// <summary>A key in a hint, as the game was written: E, SHIFT, WASD.</summary>
        public static string Cap(string cap)
        {
            if (string.IsNullOrEmpty(cap) || !Changed) return cap;
            if (cap == "WASD") { var four = new[] { Key.W, Key.A, Key.S, Key.D }.Select(k => Name(Of(k))).ToArray(); return string.Join(four.All(f => f.Length == 1) ? "" : " ", four); }
            return string.Join(" ", cap.Split(' ').Select(One));
        }
        static string One(string cap)
        {
            var key = cap switch { "SPACE" => Key.Space, "SHIFT" => Key.LeftShift, _ => cap.Length == 1 && Enum.TryParse(cap, out Key k) ? k : Key.None };
            return key != Key.None && All.Any(a => a.key == key) ? Name(Of(key)) : cap;
        }

        static readonly Regex Spoken = new Regex(@"(?<=\bPress )[A-HJ-Z]\b|\b[A-HJ-Z](?= (?:to (?!the)|for (?:another|the next)|opens |closes |again for |and [A-Z] (?:push|roll|to )|push|roll))", RegexOptions.Compiled);
        /// <summary>The same inside a sentence: "M opens the map".</summary>
        public static string Words(string text) => string.IsNullOrEmpty(text) || !Changed ? text : Spoken.Replace(text, m => One(m.Value));

        /// <summary>Everything flat in a scene: the keys in its hints are called what they are called now, and the subtitles are as large as the player wants them.</summary>
        public static void Fit(VisualElement root)
        {
            if (root == null) return;
            void Dress()
            {
                root.Query<Label>(className: "hints__key").ForEach(l =>
                {
                    if (!(l.userData is string was)) l.userData = was = l.text;
                    l.text = Cap(was);
                });
                for (int i = 0; i < GameSettings.SubtitleSizes.Length; i++) root.EnableInClassList("subs--" + i, i == GameSettings.Subtitles);
            }
            root.RegisterCallback<AttachToPanelEvent>(_ => { GameSettings.Changed -= Dress; GameSettings.Changed += Dress; });
            root.RegisterCallback<DetachFromPanelEvent>(_ => GameSettings.Changed -= Dress);
            GameSettings.Changed += Dress;
            // Once the views have put their own hints up
            root.schedule.Execute(Dress).StartingIn(60);
        }
    }
}
