using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>What the wanderer learns from what they do out here, and what they are told when a level is reached. The numbers are in Core/Levels.cs.</summary>
    public partial class FrontierDirector
    {
        float walked, askedAt;
        /// <summary>This bout has been counted.</summary>
        bool learnt;

        /// <summary>
        /// Before anybody is met: whatever has happened so far, at the station or in a save from before there were levels. Companions who
        /// have been around for longer than that begin at their own level here.
        /// </summary>
        void CatchUp()
        {
            ui.Grown(save.growth.experience, 0);
            Grow(Levels.Lived(save.growth, save.station));
        }

        /// <param name="raw">Before the difficulty has its say.</param>
        void Grow(float raw)
        {
            var growth = save.growth;
            int before = growth.Level;
            if (raw <= 0f || before >= Levels.Top) return;
            int gained = Difficulties.Experience(raw), now;
            growth.experience += gained;
            ui.Grown(growth.experience, gained);
            Residents.PlayerLevel = now = growth.Level;
            if (now > before) tidings.Enqueue((Levels.Brings(before, now), $"Level {now}"));
        }

        /// <summary>One more piece in the world than there has ever been.</summary>
        void Raised(string kind)
        {
            int standing = save.works.sites.Sum(s => s.pieces.Count);
            if (standing <= save.growth.built) return;
            save.growth.built = standing;
            Grow(Levels.Piece);
        }

        void Learn(float dt)
        {
            if (bout.Over && !learnt) { learnt = true; Grow(Levels.Bout(save.growth.Level, bout.Level, bout.Won)); Snapshot(); }
            else if (!bout.On) learnt = false;

            if (!player.airborne && !player.swimming && !camp.Driving && !jumping && (walked += player.Pace * dt) >= Levels.Walk) { walked = 0f; Grow(1f); }

            if ((askedAt -= dt) > 0f) return;
            askedAt = 0.5f;
            if (story.Now == JamesMeeting.Stage.Together) Levels.Meet(save.growth, "james");
            Grow(Levels.Lived(save.growth, save.station));
        }
    }
}
