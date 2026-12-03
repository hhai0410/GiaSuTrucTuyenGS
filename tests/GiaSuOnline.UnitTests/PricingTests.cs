using GiaSuOnline.Web.Models;
using GiaSuOnline.Web.Services;
using Xunit;

namespace GiaSuOnline.UnitTests;

public class PricingTests
{
    [Fact]
    public void Price_CalculatesExactAmount_ForOneHour()
    {
        var slot = new AvailabilitySlot
        {
            StartsAtUtc = new DateTime(2026, 11, 15, 8, 0, 0, DateTimeKind.Utc),
            EndsAtUtc = new DateTime(2026, 11, 15, 9, 0, 0, DateTimeKind.Utc),
            TutorProfile = new TutorProfile { HourlyRate = 200_000m }
        };

        var price = SchedulingService.Price(slot);

        Assert.Equal(200_000m, price);
    }

    [Fact]
    public void Price_CalculatesProportionalAmount_For90Minutes()
    {
        var slot = new AvailabilitySlot
        {
            StartsAtUtc = new DateTime(2026, 11, 15, 8, 0, 0, DateTimeKind.Utc),
            EndsAtUtc = new DateTime(2026, 11, 15, 9, 30, 0, DateTimeKind.Utc),
            TutorProfile = new TutorProfile { HourlyRate = 150_000m }
        };

        var price = SchedulingService.Price(slot);

        // 150,000 * 90 / 60 = 225,000
        Assert.Equal(225_000m, price);
    }

    [Fact]
    public void Price_CalculatesProportionalAmount_For45Minutes()
    {
        var slot = new AvailabilitySlot
        {
            StartsAtUtc = new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc),
            EndsAtUtc = new DateTime(2026, 11, 15, 10, 45, 0, DateTimeKind.Utc),
            TutorProfile = new TutorProfile { HourlyRate = 120_000m }
        };

        var price = SchedulingService.Price(slot);

        // 120,000 * 45 / 60 = 90,000
        Assert.Equal(90_000m, price);
    }

    [Fact]
    public void Price_RoundsHalfAwayFromZero()
    {
        var slot = new AvailabilitySlot
        {
            StartsAtUtc = new DateTime(2026, 11, 15, 8, 0, 0, DateTimeKind.Utc),
            EndsAtUtc = new DateTime(2026, 11, 15, 8, 20, 0, DateTimeKind.Utc), // 20 minutes = 1/3 hour
            TutorProfile = new TutorProfile { HourlyRate = 100_000m }
        };

        var price = SchedulingService.Price(slot);

        // 100,000 * 20 / 60 = 33333.3333... rounded to 2 decimal places = 33333.33
        Assert.Equal(33333.33m, price);
    }
}
