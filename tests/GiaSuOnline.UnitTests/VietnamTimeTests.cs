using GiaSuOnline.Web.Models;
using GiaSuOnline.Web.Services;
using Xunit;

namespace GiaSuOnline.UnitTests;

public class VietnamTimeTests
{
    [Fact]
    public void UtcToLocal_AddsSevenHoursCorrectly()
    {
        var utc = new DateTime(2026, 11, 15, 2, 0, 0, DateTimeKind.Utc);
        var local = VietnamTime.Local(utc);

        Assert.Equal(9, local.Hour);
        Assert.Equal(15, local.Day);
        Assert.Equal(11, local.Month);
        Assert.Equal(2026, local.Year);
    }

    [Fact]
    public void LocalToUtc_SubtractsSevenHoursCorrectly()
    {
        var local = new DateTime(2026, 11, 15, 9, 30, 0, DateTimeKind.Unspecified);
        var utc = VietnamTime.Utc(local);

        Assert.Equal(2, utc.Hour);
        Assert.Equal(30, utc.Minute);
        Assert.Equal(DateTimeKind.Utc, utc.Kind);
    }

    [Fact]
    public void Today_ReturnsLocalVietnamDate()
    {
        // 2026-11-14 20:00:00 UTC is 2026-11-15 03:00:00 in Vietnam (+7)
        var utc = new DateTime(2026, 11, 14, 20, 0, 0, DateTimeKind.Utc);
        var today = VietnamTime.Today(utc);

        Assert.Equal(new DateOnly(2026, 11, 15), today);
    }

    [Fact]
    public void Format_FormatsWithUtc7Suffix()
    {
        var utc = new DateTime(2026, 11, 15, 7, 30, 0, DateTimeKind.Utc);
        var formatted = VietnamTime.Format(utc);

        Assert.Equal("15/11/2026 14:30 (UTC+7)", formatted);
    }

    [Theory]
    [InlineData(BookingStatus.Pending, "Chờ xác nhận")]
    [InlineData(BookingStatus.Confirmed, "Đã xác nhận")]
    [InlineData(BookingStatus.Rejected, "Đã từ chối")]
    [InlineData(BookingStatus.Expired, "Đã hết hạn")]
    public void Status_MapsAllBookingStatusEnumsToVietnamese(BookingStatus status, string expected)
    {
        var result = VietnamTime.Status(status);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("en", "Tiếng Anh")]
    [InlineData("fr", "Tiếng Pháp")]
    [InlineData("ja", "Tiếng Nhật")]
    [InlineData("ko", "Tiếng Hàn")]
    [InlineData("zh", "Tiếng Trung")]
    [InlineData("vi", "Tiếng Việt")]
    [InlineData("unknown", "Tiếng Việt")]
    [InlineData("", "Tiếng Việt")]
    public void Language_MapsLanguageCodesAccurately(string code, string expected)
    {
        var result = VietnamTime.Language(code);
        Assert.Equal(expected, result);
    }
}
