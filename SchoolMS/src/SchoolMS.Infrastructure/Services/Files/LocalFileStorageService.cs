using Microsoft.Extensions.Configuration;
using SchoolMS.Application.Common.Interfaces;

namespace SchoolMS.Infrastructure.Services.Files;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _basePath;

    public LocalFileStorageService(IConfiguration config)
    {
        _basePath = config["FileStorage:BasePath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string folder, CancellationToken ct = default)
    {
        var sanitized = Path.GetFileNameWithoutExtension(fileName) + "_" + Guid.NewGuid() + Path.GetExtension(fileName);
        var dir = Path.Combine(_basePath, "uploads", folder);
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, sanitized);
        using var fs = new FileStream(path, FileMode.Create);
        await fileStream.CopyToAsync(fs, ct);
        return Path.Combine("uploads", folder, sanitized).Replace('\\', '/');
    }

    public Task DeleteAsync(string filePath, CancellationToken ct = default)
    {
        var full = Path.Combine(_basePath, filePath);
        if (File.Exists(full)) File.Delete(full);
        return Task.CompletedTask;
    }

    public string GetPublicUrl(string filePath) => $"/{filePath}";
}
