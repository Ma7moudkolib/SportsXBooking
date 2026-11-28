using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Domain.ServicesInerface;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Text.RegularExpressions;


namespace Infrastructure.Services
{
    public class CloudinaryStorageService : IFileStorage
    {
        private static readonly string[] AllowedContentTypes =
        ["image/jpeg", "image/png", "image/webp", "image/gif"];
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        private readonly Cloudinary _cloudinary;

        public CloudinaryStorageService(IConfiguration configuration)
        {
            var url = configuration.GetSection("Cloudinary")["Url"]
                ?? throw new InvalidOperationException("Cloudinary:Url is missing in configuration.");

            _cloudinary = new Cloudinary(url) { Api = { Secure = true } };
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folderName, CancellationToken ct = default)
        {
            if (file is null || file.Length == 0)
                throw new ArgumentException("File is empty.", nameof(file));
            if (file.Length > MaxFileSize)
                throw new ArgumentException("File size exceeds 5 MB.", nameof(file));
            if (!AllowedContentTypes.Contains(file.ContentType))
                throw new ArgumentException("Only JPEG, PNG, WEBP and GIF images are allowed.", nameof(file));

            await using var stream = file.OpenReadStream();

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folderName,
                UseFilename = false,
                UniqueFilename = true,
                Overwrite = false
            };

            var result = await _cloudinary.UploadAsync(uploadParams, ct);

            if (result.Error is not null)
                throw new InvalidOperationException($"Cloudinary upload failed: {result.Error.Message}");

            return result.SecureUrl.ToString();
        }

        public async Task DeleteFileAsync(string fileUrl, CancellationToken ct = default)
        {
            var publicId = ExtractPublicId(fileUrl);
            if (publicId is null) return; // empty url or an old local/non-Cloudinary image

            var result = await _cloudinary.DestroyAsync(new DeletionParams(publicId)
            {
                ResourceType = ResourceType.Image
            });

            if (result.Error is not null)
                throw new InvalidOperationException($"Cloudinary delete failed: {result.Error.Message}");
        }

        // https://res.cloudinary.com/{cloud}/image/upload/v1712345678/playgrounds/abc123.jpg
        // -> playgrounds/abc123
        private static string? ExtractPublicId(string? fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl) ||
                !Uri.TryCreate(fileUrl, UriKind.Absolute, out var uri) ||
                !uri.Host.EndsWith("cloudinary.com", StringComparison.OrdinalIgnoreCase))
                return null;

            const string marker = "/upload/";
            var path = uri.AbsolutePath;
            var index = path.IndexOf(marker, StringComparison.Ordinal);
            if (index < 0) return null;

            var afterUpload = path[(index + marker.Length)..];
            afterUpload = Regex.Replace(afterUpload, @"^v\d+/", "");   // remove version segment
            var dot = afterUpload.LastIndexOf('.');
            if (dot > 0) afterUpload = afterUpload[..dot];              // remove extension

            return Uri.UnescapeDataString(afterUpload);
        }
    }
}
