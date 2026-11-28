using SaxxPv.Web.Models.Database;
using Xunit;

namespace SaxxPv.Web.Tests.Models;

public class ReadingTest
{
    private static Reading Create() => new()
    {
        DateTime = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc),
        CurrentLoad = 500,
        CurrentPv = 1200,
        CurrentGrid = 700,
        CurrentBattery = -300,
        CurrentBatterySoc = 55,
        DayTotal = 4.2,
        TotalImport = 1000.1
    };

    [Fact]
    public void Identical_Values_With_Different_DateTime_Are_Equal()
    {
        var after = Create();
        after.DateTime = after.DateTime.AddSeconds(30);
        Assert.True(Create().Equals(after));
    }

    [Fact]
    public void One_Watt_Change_Is_A_Change()
    {
        var after = Create();
        after.CurrentLoad += 1;
        Assert.False(Create().Equals(after));
    }

    [Fact]
    public void Battery_Power_Change_Is_A_Change()
    {
        var after = Create();
        after.CurrentBattery = 300;
        Assert.False(Create().Equals(after));
    }

    [Fact]
    public void Smallest_Energy_Step_Is_A_Change()
    {
        var after = Create();
        after.DayTotal += 0.1;
        Assert.False(Create().Equals(after));
    }

    [Fact]
    public void Null_Vs_Value_Is_A_Change()
    {
        var after = Create();
        after.TotalImport = null;
        Assert.False(Create().Equals(after));
    }

    [Fact]
    public void Describes_Before_And_After_Values()
    {
        var after = Create();
        after.CurrentPv = 1500;
        var description = after.DescribeChangesFrom(Create());
        Assert.Contains("Current PV: 1200.00 -> 1500.00 W   <-- changed", description);
        Assert.Contains("Current Load: 500.00 -> 500.00 W\n", description);
        Assert.Contains("Total Export: - -> - kWh", description);
    }
}
