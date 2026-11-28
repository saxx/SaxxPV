using Adliance.Buddy.DateTime;
using Xunit;

namespace SaxxPv.Web.Tests.Models;

public class CetConversionTest
{
    [Theory]
    [InlineData("2026-11-28T11:00:00", "2026-11-28T12:00:00")] // winter: CET = UTC+1
    [InlineData("2026-07-01T10:00:00", "2026-07-01T12:00:00")] // summer: CEST = UTC+2
    [InlineData("2026-10-25T00:30:00", "2026-10-25T02:30:00")] // before switch back to winter time
    [InlineData("2026-10-25T01:30:00", "2026-10-25T02:30:00")] // after switch back to winter time
    public void UtcToCet_Respects_Daylight_Saving_Time(string utc, string expectedCet)
    {
        var cet = DateTime.SpecifyKind(DateTime.Parse(utc, System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc).UtcToCet();
        Assert.Equal(DateTime.Parse(expectedCet, System.Globalization.CultureInfo.InvariantCulture), cet);

        // must not carry a UTC/local kind, otherwise the charts would serialize it with an offset and the browser would shift it again
        Assert.Equal(DateTimeKind.Unspecified, cet.Kind);
    }
}
