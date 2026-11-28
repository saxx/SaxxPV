#pragma warning disable CS0659 // Type overrides Object.Equals(object o) but does not override Object.GetHashCode()

using System.Globalization;

namespace SaxxPv.Web.Models.Database;

public class Reading
{
    // Tolerances for "has it really changed?" - just enough to absorb floating point noise,
    // so that any change at the resolution the inverter reports counts as a change.
    private const double PowerTolerance = 0.5; // W
    private const double SocTolerance = 0.5; // %
    private const double EnergyTolerance = 0.005; // kWh

    public DateTime DateTime { get; set; }

    public double CurrentLoad { get; set; }
    public double CurrentPv { get; set; }
    public double CurrentGrid { get; set; }
    public double CurrentBattery { get; set; }
    public double CurrentBatterySoc { get; set; }

    public double DayTotal { get; set; }
    public double DayConsumption { get; set; }

    public double DayBought { get; set; }
    public double DaySelfUse { get; set; }
    public double DaySold { get; set; }

    public double? DayBatteryCharge { get; set; }
    public double? DayBatteryDischarge { get; set; }
    public double? TotalImport { get; set; }
    public double? TotalExport { get; set; }

    private IEnumerable<(string Name, double? Value, string Unit, double Tolerance)> Values() =>
    [
        ("Current Load", CurrentLoad, "W", PowerTolerance),
        ("Current PV", CurrentPv, "W", PowerTolerance),
        ("Current Grid", CurrentGrid, "W", PowerTolerance),
        ("Current Battery", CurrentBattery, "W", PowerTolerance),
        ("Current Battery SOC", CurrentBatterySoc, "%", SocTolerance),
        ("Day Total", DayTotal, "kWh", EnergyTolerance),
        ("Day Bought", DayBought, "kWh", EnergyTolerance),
        ("Day Sold", DaySold, "kWh", EnergyTolerance),
        ("Day Consumption", DayConsumption, "kWh", EnergyTolerance),
        ("Day Self-Use", DaySelfUse, "kWh", EnergyTolerance),
        ("Day Battery Charge", DayBatteryCharge, "kWh", EnergyTolerance),
        ("Day Battery Discharge", DayBatteryDischarge, "kWh", EnergyTolerance),
        ("Total Import", TotalImport, "kWh", EnergyTolerance),
        ("Total Export", TotalExport, "kWh", EnergyTolerance)
    ];

    private static bool AreEqual(double? a, double? b, double tolerance)
    {
        if (a == null || b == null) return a == null && b == null;
        return Math.Abs(a.Value - b.Value) <= tolerance;
    }

    private static string Format(double? value) => value?.ToString("0.00", CultureInfo.InvariantCulture) ?? "-";

    public override bool Equals(object? obj)
    {
        return obj is Reading r && Values().Zip(r.Values()).All(x => AreEqual(x.First.Value, x.Second.Value, x.First.Tolerance));
    }

    /// <summary>
    /// Lists every value as "before -> after" and marks the ones that count as changed.
    /// </summary>
    public string DescribeChangesFrom(Reading before)
    {
        var lines = before.Values().Zip(Values()).Select(x =>
        {
            var (b, a) = x;
            var marker = AreEqual(b.Value, a.Value, a.Tolerance) ? "" : "   <-- changed";
            return $"{a.Name}: {Format(b.Value)} -> {Format(a.Value)} {a.Unit}{marker}";
        });
        return string.Join("\n", lines.Prepend($"Date: {before.DateTime:yyyy-MM-dd HH:mm:ss} -> {DateTime:yyyy-MM-dd HH:mm:ss}"));
    }

    public override string ToString()
    {
        var lines = Values().Select(v => $"{v.Name}: {Format(v.Value)} {v.Unit}");
        return string.Join("\n", lines.Prepend($"Date: {DateTime:yyyy-MM-dd HH:mm:ss}"));
    }
}
