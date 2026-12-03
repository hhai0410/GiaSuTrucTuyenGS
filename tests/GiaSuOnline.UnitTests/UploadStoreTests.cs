using System.Text;
using GiaSuOnline.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace GiaSuOnline.UnitTests;

public class UploadStoreTests
{
    private static FormFile CreateFormFile(string fileName, byte[] content)
    {
        var stream = new MemoryStream(content);
        return new FormFile(stream, 0, content.Length, "file", fileName);
    }

    [Fact]
    public async Task ValidateAsync_RejectsEmptyFile()
    {
        var file = CreateFormFile("photo.jpg", []);
        var error = await UploadStore.ValidateAsync(file, photo: true);

        Assert.NotNull(error);
        Assert.Contains("không vượt quá 5 MB", error);
    }

    [Fact]
    public async Task ValidateAsync_RejectsOversizedFile()
    {
        // 5 MB + 1 byte
        var largeContent = new byte[5 * 1024 * 1024 + 1];
        var file = CreateFormFile("photo.jpg", largeContent);
        var error = await UploadStore.ValidateAsync(file, photo: true);

        Assert.NotNull(error);
        Assert.Contains("không vượt quá 5 MB", error);
    }

    [Fact]
    public async Task ValidateAsync_ValidatesValidJpgHeader()
    {
        // JPEG magic bytes: FF D8 FF
        byte[] validJpg = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46];
        var file = CreateFormFile("avatar.jpg", validJpg);
        var error = await UploadStore.ValidateAsync(file, photo: true);

        Assert.Null(error);
    }

    [Fact]
    public async Task ValidateAsync_ValidatesValidPngHeader()
    {
        // PNG magic bytes: 137, 80, 78, 71, 13, 10, 26, 10
        byte[] validPng = [137, 80, 78, 71, 13, 10, 26, 10, 0x00];
        var file = CreateFormFile("avatar.png", validPng);
        var error = await UploadStore.ValidateAsync(file, photo: true);

        Assert.Null(error);
    }

    [Fact]
    public async Task ValidateAsync_PdfAllowedForCertificate_RejectedForPhoto()
    {
        byte[] validPdf = Encoding.ASCII.GetBytes("%PDF-1.7 sample data");

        var certFile = CreateFormFile("degree.pdf", validPdf);
        var certError = await UploadStore.ValidateAsync(certFile, photo: false);
        Assert.Null(certError);

        var photoFile = CreateFormFile("photo.pdf", validPdf);
        var photoError = await UploadStore.ValidateAsync(photoFile, photo: true);
        Assert.NotNull(photoError);
        Assert.Contains("JPG/PNG", photoError);
    }

    [Fact]
    public async Task ValidateAsync_RejectsInvalidExtensionOrSpoofedMagicBytes()
    {
        // Fake jpg with text content
        byte[] fakeJpg = Encoding.UTF8.GetBytes("not a real jpeg");
        var file = CreateFormFile("malicious.jpg", fakeJpg);
        var error = await UploadStore.ValidateAsync(file, photo: true);

        Assert.NotNull(error);
        Assert.Contains("hợp lệ", error);

        // Exe file
        byte[] exeBytes = Encoding.UTF8.GetBytes("MZ executable file");
        var exeFile = CreateFormFile("program.exe", exeBytes);
        var exeError = await UploadStore.ValidateAsync(exeFile, photo: true);
        Assert.NotNull(exeError);
    }

    [Theory]
    [InlineData("../secret.txt")]
    [InlineData("..\\secret.txt")]
    [InlineData("sub/dir/key.jpg")]
    [InlineData("/etc/passwd")]
    public void PathFor_RejectsPathTraversalKeys(string maliciousKey)
    {
        var env = new TestWebHostEnvironment();
        var store = new UploadStore(env);

        Assert.Throws<ArgumentException>(() => store.PathFor(maliciousKey));
    }

    [Fact]
    public void PathFor_AcceptsValidKey()
    {
        var env = new TestWebHostEnvironment();
        var store = new UploadStore(env);

        var validKey = "abc123def456.jpg";
        var path = store.PathFor(validKey);

        Assert.EndsWith(Path.Combine("App_Data", "uploads", validKey), path);
    }

    private class TestWebHostEnvironment : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = AppContext.BaseDirectory;
        public Microsoft.Extensions.FileProviders.IFileProvider WebRootFileProvider { get; set; } = null!;
        public string EnvironmentName { get; set; } = "Development";
        public string ApplicationName { get; set; } = "GiaSuOnline.Web";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;
    }
}
