using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    public enum SlotMode { Save, Load, Delete, Keep }

    /// <summary>One of the three saves in the list.</summary>
    public class SlotItem : MenuItem
    {
        readonly Label who = new Label { pickingMode = PickingMode.Ignore }, about = new Label { pickingMode = PickingMode.Ignore };

        public SlotItem()
        {
            AddToClassList("slot");
            who.AddToClassList("slot__who");
            about.AddToClassList("slot__about");
            Add(who);
            Add(about);
        }

        public void Show(int number, ExpeditionSave save, SlotMode mode, bool armed)
        {
            label = $"SLOT {number}";
            EnableInClassList("slot--empty", save == null);
            EnableInClassList("slot--armed", armed);
            if (save == null)
            {
                who.text = "Empty";
                about.text = mode == SlotMode.Save ? "Save here" : "No save";
                return;
            }
            string name = string.IsNullOrWhiteSpace(save.look.callsign) ? "WANDERER" : save.look.callsign.Trim().Replace("<", "").Replace(">", "");
            who.text = $"{name}  \u00b7  {save.look.species}  \u00b7  {(save.chapter > 0 ? $"Chapter {save.chapter}" : "Prologue")}";
            about.text = $"{save.SavedAt:d MMMM yyyy, HH:mm}  \u00b7  {save.Wanderers} {(save.Wanderers == 1 ? "wanderer" : "wanderers")}  \u00b7  {save.location}  \u00b7  {save.difficulty}";
        }
    }

    /// <summary>
    /// Three saves to write, load and delete, as in the browser game. The main menu and the pause menu both show it.
    /// Anything that would lose a game has to be chosen twice.
    /// </summary>
    public class SlotsView
    {
        public readonly List<VisualElement> Lines = new List<VisualElement>();

        readonly Func<ExpeditionSave> current;
        readonly Action<int> loaded;
        readonly Label title = new Label { pickingMode = PickingMode.Ignore }, note = new Label { pickingMode = PickingMode.Ignore };
        readonly SlotItem[] items = new SlotItem[SaveSystem.Slots];
        /// <summary>Only when a new game is about to begin and every slot is full.</summary>
        readonly MenuItem without = new MenuItem { label = "START WITHOUT KEEPING IT" };
        /// <summary>The old game is in a slot now, or is to be given up. The new one can begin.</summary>
        public Action Kept;
        public bool Keeping => mode == SlotMode.Keep;
        /// <summary>While the menu is moving nothing may be chosen.</summary>
        public Func<bool> Busy;
        SlotMode mode;
        int armed = -1;

        /// <param name="current">The game as it is this moment, already written to disk. Null when there is nothing to save.</param>
        /// <param name="loaded">A slot has become the current game.</param>
        public SlotsView(VisualElement root, Func<ExpeditionSave> current, Action<int> loaded, Action back)
        {
            this.current = current;
            this.loaded = loaded;
            title.AddToClassList("view__title");
            root.Add(title);
            for (int i = 0; i < items.Length; i++)
            {
                int slot = i;
                items[i] = new SlotItem();
                items[i].Chosen += () => Choose(slot);
                root.Add(items[i]);
                Lines.Add(items[i]);
            }
            note.AddToClassList("slots__note");
            root.Add(note);
            without.AddToClassList("menu-item");
            without.AddToClassList("menu-item--small");
            without.Chosen += () => { if (!(Busy != null && Busy()) && Sure(items.Length, "Choose this again to give the old game up for good.")) Kept(); };
            root.Add(without);
            Lines.Add(without);
            var backItem = new MenuItem { label = "BACK" };
            backItem.AddToClassList("menu-item");
            backItem.AddToClassList("menu-item--small");
            backItem.Chosen += back;
            root.Add(backItem);
            Lines.Add(backItem);
        }

        public void Begin(SlotMode how)
        {
            mode = how;
            armed = -1;
            without.style.display = Keeping ? DisplayStyle.Flex : DisplayStyle.None;
            Lines.Remove(without);
            if (Keeping) Lines.Insert(Lines.Count - 1, without);
            title.text = Keeping ? "KEEP THE OLD GAME" : mode == SlotMode.Save ? "SAVE GAME" : mode == SlotMode.Load ? "LOAD GAME" : "DELETE A SAVE";
            Say(Keeping ? $"Choose the slot for {current().look.callsign}'s game. It replaces the save in it." : mode == SlotMode.Save ? "Choose a slot to save in." : mode == SlotMode.Load ? "Choose a save to load." : "Choose a save to delete.");
            Refresh();
        }

        void Refresh()
        {
            for (int i = 0; i < items.Length; i++) items[i].Show(i + 1, SaveSystem.ReadSlot(i), mode, armed == i);
        }

        void Say(string text, bool warning = false)
        {
            note.text = text;
            note.EnableInClassList("slots__note--warning", warning);
        }

        /// <summary>True once the same slot is chosen a second time.</summary>
        bool Sure(int slot, string warning)
        {
            if (armed == slot) { armed = -1; return true; }
            armed = slot;
            AudioDirector.Instance?.Play(Cue.Adjust);
            Say(warning, true);
            Refresh();
            return false;
        }

        void Choose(int slot)
        {
            if (Busy != null && Busy()) return;
            var there = SaveSystem.ReadSlot(slot);
            if (mode == SlotMode.Save || Keeping)
            {
                var save = current();
                bool same = there != null && save != null && (there.id == save.id || there.others.Exists(w => w.id == save.id));
                if (there != null && !Sure(slot, same ? $"Slot {slot + 1} has an earlier save of the same game. Choose it again to replace it." : $"Slot {slot + 1} already has a save. Choose it again to replace it.")) return;
                if (save == null) { armed = -1; Say("There is nothing to save yet.", true); Refresh(); return; }
                bool kept = SaveSystem.SaveToSlot(slot, save);
                if (kept && Keeping) { Kept(); return; }
                AudioDirector.Instance?.Play(kept ? Cue.Confirm : Cue.Back);
                Say(kept ? $"Saved to slot {slot + 1}." : "The save could not be written. Your game itself is still safe.", !kept);
                armed = -1;
                Refresh();
                return;
            }
            if (there == null) { armed = -1; AudioDirector.Instance?.Play(Cue.Back); Say("There is no save in this slot."); Refresh(); return; }
            if (mode == SlotMode.Delete)
            {
                if (!Sure(slot, $"Choose slot {slot + 1} again to delete it for good.")) return;
                SaveSystem.DeleteSlot(slot);
                AudioDirector.Instance?.Play(Cue.Back);
                Say($"Slot {slot + 1} is empty now.");
                Refresh();
                return;
            }
            // In a preview nothing is handed over, and it is their own game on the disk that would be lost
            var own = current() ?? SaveSystem.Load();
            if (SaveSystem.HasUnslotted(own) && !Sure(slot, "Your game now is not in any slot. Choose this again to load and lose it." + (SaveSystem.Along(own, there) > 0 ? " Residents made since then come along." : ""))) return;
            if (!SaveSystem.LoadSlot(slot)) { Say("This save could not be loaded.", true); return; }
            AudioDirector.Instance?.Play(Cue.Confirm);
            loaded(slot);
        }
    }
}
