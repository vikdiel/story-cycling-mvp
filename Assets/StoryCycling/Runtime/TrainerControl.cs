using UnityEngine;
using UnityEngine.InputSystem;

namespace StoryCycling
{
    // Trainer-Widerstand über FTMS (CapeCrownDevices.SendSimulation / SendTargetPower) und Fahrphysik für das Tempo im Spiel.
    //  Simulation:      Steigung der Strecke (× Steigungsgefühl) geht an den Trainer, geschaltet wird an der echten Kassette.
    //  Virtuelle Gänge: zusätzlich ein Gang-Versatz auf die Steigung (24 Gänge, Gang 12 = neutral) — schalten per Bildschirm/Tastatur.
    //  ERG:             feste Zielleistung, der Trainer regelt den Widerstand selbst.
    // In allen Modi kommt das Tempo aus der gemessenen Leistung (Fahrphysik), nicht aus der Rollen-Geschwindigkeit — wie bei Zwift.
    public sealed class TrainerControl : MonoBehaviour
    {
        public const int Gears = 24, NeutralGear = 12;
        [Header("Fahrer & Rad (Fahrphysik)")]
        public float riderKg = 75f, bikeKg = 9f;
        [Tooltip("Luftwiderstandsfläche m² (Oberlenker ~0,32, Unterlenker ~0,28)")] public float cda = .32f;
        [Tooltip("Rollwiderstand (Straße ~0,004)")] public float crr = .004f;
        [Header("Virtuelle Gänge")]
        [Tooltip("Steigungs-Versatz je Gang in %")] public float gearStep = .8f;

        public TrainerMode Mode { get; private set; }
        public int Gear { get; private set; } = NeutralGear;
        public int ErgWatts { get; private set; } = 180;
        public float Difficulty { get; private set; } = 1f;       // Steigungsgefühl: 0,5 / 0,75 / 1
        public float TrainerGrade { get; private set; }             // Sollsteigung in %, auch im Demo-Modus
        public bool Active { get; private set; }

        private CapeCrownDevices devices;
        private IRideSession session;
        private readonly TrainerOutput output = new TrainerOutput();
        private const float AirDensity = 1.225f, G = 9.81f;

        public float Mass => riderKg + bikeKg;
        public float Cw => .5f * AirDensity * cda;

        private void Awake()
        {
            Mode = (TrainerMode)Mathf.Clamp(PlayerPrefs.GetInt("trainer.mode", 0), 0, 2);
            ErgWatts = Mathf.Clamp(PlayerPrefs.GetInt("trainer.erg", 180), 50, 1000);
            Difficulty = Mathf.Clamp(PlayerPrefs.GetFloat("trainer.difficulty", 1f), .25f, 1f);
            riderKg = PlayerPrefs.GetFloat("rider.kg", riderKg);
        }
        private void Start()
        {
            devices = FindAnyObjectByType<CapeCrownDevices>();
            session = GetComponent<IRideSession>();
            if (devices != null) devices.Shift += OnClick;
        }
        private void OnDestroy() { if (devices != null) devices.Shift -= OnClick; }

        // Zwift Click: ERG ±10 W, sonst schalten (im SIM-Modus wechselt der erste Klick auf virtuelle Gänge)
        private void OnClick(bool up)
        {
            if (Mode == TrainerMode.Erg) { AddErg(up ? 10 : -10); return; }
            if (Mode == TrainerMode.Simulation) SetMode(TrainerMode.VirtualGears);
            if (up) ShiftUp(); else ShiftDown();
        }

        public void SetMode(TrainerMode mode)
        {
            Mode = mode;
            PlayerPrefs.SetInt("trainer.mode", (int)mode);
        }

        public void ShiftUp() => ShiftBy(1);
        public void ShiftDown() => ShiftBy(-1);

        private void ShiftBy(int delta)
        {
            Gear = Mathf.Clamp(Gear + delta, 1, Gears);
            output.AllowGradeChange();
        }

        public void AddErg(int delta)
        {
            ErgWatts = Mathf.Clamp(ErgWatts + delta, 50, 1000);
            PlayerPrefs.SetInt("trainer.erg", ErgWatts);
        }

        public void CycleDifficulty()
        {
            Difficulty = Difficulty >= .99f ? .5f : Difficulty < .6f ? .75f : 1f;
            PlayerPrefs.SetFloat("trainer.difficulty", Difficulty);
            output.AllowGradeChange();
        }

        private void Update()
        {
            HandleKeys();
            if (devices == null || session == null) return;

            Active = session.Started && !session.IsPaused;
            float grade = Active && Mode != TrainerMode.Erg ? session.CurrentGrade : 0f;
            var target = TrainerTarget.ForRide(Active, Mode, ErgWatts, grade, Difficulty,
                (Gear - NeutralGear) * gearStep);
            TrainerGrade = target.GradePercent;

            bool connected = devices.TrainerConnected && !devices.IsTestFeed;
            if (!output.ShouldSend(target, Mode, Active, connected, Time.unscaledDeltaTime)) return;

            if (target.Watts.HasValue) devices.SendTargetPower(target.Watts.Value);
            else devices.SendSimulation(target.GradePercent, crr, Cw);
        }

        // Tastatur (Editor / iPad mit Tastatur): Pfeil hoch/runter oder +/- = schalten bzw. ERG ±10 W, M = Modus wechseln
        private void HandleKeys()
        {
            var k = Keyboard.current; if (k == null) return;
            bool up = k.upArrowKey.wasPressedThisFrame || k.equalsKey.wasPressedThisFrame || k.numpadPlusKey.wasPressedThisFrame;
            bool down = k.downArrowKey.wasPressedThisFrame || k.minusKey.wasPressedThisFrame || k.numpadMinusKey.wasPressedThisFrame;
            if (Mode == TrainerMode.Erg) { if (up) AddErg(10); if (down) AddErg(-10); }
            else if (Mode == TrainerMode.VirtualGears) { if (up) ShiftUp(); if (down) ShiftDown(); }
            if (k.mKey.wasPressedThisFrame) SetMode((TrainerMode)(((int)Mode + 1) % 3));
        }

        // Fahrphysik: neue Geschwindigkeit (m/s) aus Leistung (W) und Steigung (Anteil) — Antrieb, Hangabtrieb, Rollwiderstand, Luftwiderstand.
        // Bergab ohne Treten rollt das Rad weiter (Schwerkraft), rückwärts nie.
        public float StepSpeed(float v, float watts, float grade, float dt)
        {
            dt = Mathf.Min(dt, .1f);
            float m = Mass + 1.2f;                                               // + Trägheit der Laufräder
            float th = Mathf.Atan(grade), drive = Mathf.Max(0f, watts) / Mathf.Max(v, 1.5f);
            float resist = Mass * G * (Mathf.Sin(th) + crr * Mathf.Cos(th)) + .5f * AirDensity * cda * v * v;
            v += (drive - resist) / m * dt;
            return Mathf.Clamp(v, 0f, 30f);
        }
    }
}
