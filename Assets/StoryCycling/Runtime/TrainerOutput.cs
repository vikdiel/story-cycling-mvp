using System;

namespace StoryCycling
{
    // Numeric values are persisted in PlayerPrefs and used by the HUD buttons.
    public enum TrainerMode { Simulation = 0, VirtualGears = 1, Erg = 2 }

    // One target per frame. An idle trainer gets flat simulation, never an ERG target of zero.
    internal readonly struct TrainerTarget
    {
        public readonly int? Watts;
        public readonly float GradePercent;

        private TrainerTarget(int? watts, float gradePercent)
        {
            Watts = watts;
            GradePercent = gradePercent;
        }

        public static TrainerTarget ForRide(bool active, TrainerMode mode, int ergWatts,
            float routeGrade, float difficulty, float gearOffsetPercent)
        {
            if (!active) return default;
            if (mode == TrainerMode.Erg) return new TrainerTarget(ergWatts, 0f);

            float grade = routeGrade * 100f * difficulty;
            if (mode == TrainerMode.VirtualGears) grade += gearOffsetPercent;
            grade = Math.Max(-10f, Math.Min(20f, grade));
            return new TrainerTarget(null, (float)Math.Round(grade * 10f) / 10f);
        }
    }

    // Independent of Unity and BLE so the same control decisions can be tested offline.
    internal sealed class TrainerOutput
    {
        private const float GradeInterval = .5f, RefreshInterval = 5f;
        private TrainerTarget last;
        private bool hasSent, lastActive, manualChange;
        private TrainerMode lastMode;
        private float elapsed;

        public void AllowGradeChange() => manualChange = true;

        public bool ShouldSend(TrainerTarget target, TrainerMode mode, bool active, bool connected, float dt)
        {
            if (!connected)
            {
                hasSent = false;
                return false;
            }

            elapsed += dt;
            bool transition = !hasSent || mode != lastMode || active != lastActive;
            bool newGrade = target.GradePercent != last.GradePercent && (manualChange || elapsed >= GradeInterval);
            if (!transition && !newGrade && target.Watts == last.Watts && elapsed < RefreshInterval)
                return false;

            last = target;
            lastMode = mode;
            lastActive = active;
            manualChange = false;
            hasSent = true;
            elapsed = 0f;
            return true;
        }
    }
}
