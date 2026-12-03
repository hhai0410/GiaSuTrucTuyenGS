using GiaSuOnline.Web.Models;
using GiaSuOnline.Web.ViewModels;
using Xunit;

namespace GiaSuOnline.UnitTests;

public class BookingValidationTests
{
    [Fact]
    public void Booking_DefaultValues_AreCorrect()
    {
        var booking = new Booking();

        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.False(string.IsNullOrEmpty(booking.Revision));
        Assert.Equal(32, booking.Revision.Length); // GUID "N" format is 32 hex chars
    }

    [Fact]
    public void AvailabilitySlot_DefaultValues_AreCorrect()
    {
        var slot = new AvailabilitySlot();

        Assert.False(slot.IsBooked);
        Assert.False(slot.IsDeleted);
        Assert.False(string.IsNullOrEmpty(slot.Revision));
    }

    [Fact]
    public void OverlapLogic_DetectsTimeCollision()
    {
        // Slot A: 08:00 - 10:00
        var slotAStart = new DateTime(2026, 11, 15, 8, 0, 0, DateTimeKind.Utc);
        var slotAEnd = new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc);

        // Slot B overlaps: 09:00 - 11:00 (StartsAt < slotAEnd && EndsAt > slotAStart)
        var slotBStart = new DateTime(2026, 11, 15, 9, 0, 0, DateTimeKind.Utc);
        var slotBEnd = new DateTime(2026, 11, 15, 11, 0, 0, DateTimeKind.Utc);

        bool overlaps = slotBStart < slotAEnd && slotBEnd > slotAStart;
        Assert.True(overlaps);

        // Slot C does not overlap: 10:00 - 12:00 (Starts exactly when A ends)
        var slotCStart = new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc);
        var slotCEnd = new DateTime(2026, 11, 15, 12, 0, 0, DateTimeKind.Utc);

        bool overlapsC = slotCStart < slotAEnd && slotCEnd > slotAStart;
        Assert.False(overlapsC);
    }

    [Fact]
    public void BookingEmail_DefaultValues_AreCorrect()
    {
        var email = new BookingEmail();

        Assert.Equal(0, email.Attempts);
        Assert.Null(email.SentAtUtc);
        Assert.Null(email.LeaseToken);
        Assert.Null(email.LeaseUntilUtc);
    }
}
