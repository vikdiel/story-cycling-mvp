using System;
using StoryCycling;
using static StoryCycling.TrainerMode;

static class TrainerChecks
{
    static int checks;
    static void Check(bool ok, string description)
    {
        if (!ok) throw new Exception(description);
        checks++;
    }

    static TrainerTarget Ride(TrainerMode mode, float slope, int watts = 180, float difficulty = 1f)
        => TrainerTarget.ForRide(true, mode, watts, slope, difficulty, 1.6f);

    static void Main()
    {
        var erg = Ride(Erg, .08f);
        var flat = TrainerTarget.ForRide(false, Erg, 180, .08f, 1f, 1.6f);
        var sim = Ride(Simulation, .08f, difficulty: .5f);
        Check(erg.Watts == 180 && erg.GradePercent == 0, "ERG ignores slope");
        Check(flat.Watts == null && flat.GradePercent == 0, "Pause releases ERG to flat SIM");
        Check(sim.Watts == null && sim.GradePercent == 4, "SIM scales grade without gear offset");
        Check(Ride(VirtualGears, .08f, difficulty: .5f).GradePercent == 5.6f, "Gears after scaling");
        Check(Ride(Simulation, -.20f).GradePercent == -10, "Downhill limit");
        Check(Ride(VirtualGears, .25f).GradePercent == 20, "Uphill limit");

        var output = new TrainerOutput();
        Check(!output.ShouldSend(erg, Erg, true, false, 10), "No commands without real trainer");
        Check(output.ShouldSend(erg, Erg, true, true, 0), "Initial ERG");
        Check(!output.ShouldSend(Ride(Erg, -.05f), Erg, true, true, 4), "Slope irrelevant in ERG");
        Check(output.ShouldSend(erg, Erg, true, true, 1), "Refresh after five seconds");
        Check(output.ShouldSend(Ride(Erg, 0, 190), Erg, true, true, 0), "Watt change immediately");
        Check(output.ShouldSend(flat, Erg, false, true, 0), "Pause immediately");
        Check(output.ShouldSend(erg, Erg, true, true, 0), "Resume immediately");
        Check(output.ShouldSend(sim, Simulation, true, true, 0), "ERG to SIM immediately");
        var next = Ride(Simulation, .041f);
        Check(!output.ShouldSend(next, Simulation, true, true, .25f), "Throttle grade change");
        Check(output.ShouldSend(next, Simulation, true, true, .25f), "One tenth change after 500 ms");
        Check(!output.ShouldSend(Ride(Simulation, .0411f), Simulation, true, true, 1), "Ignore jitter");
        Check(!output.ShouldSend(next, Simulation, true, false, 0), "Disconnect");
        Check(output.ShouldSend(next, Simulation, true, true, 0), "Resend on reconnect");
        output.AllowGradeChange();
        Check(output.ShouldSend(sim, Simulation, true, true, 0), "Manual change immediately");
        Check(output.ShouldSend(erg, Erg, true, true, 0), "SIM to ERG immediately");
        Console.WriteLine("Trainer checks passed: " + checks);
    }
}
