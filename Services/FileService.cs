using KrishIndustriesApi.Interfaces;

namespace KrishIndustriesApi.Services;

public class FileService(IWebHostEnvironment env) : IFileService
{
    static readonly HashSet<string> Allowed = [".jpg", ".jpeg", ".png", ".webp", ".gif", ".pdf"];

    public async Task<string> SaveAsync(
        IFormFile file,
        string folder,
        CancellationToken ct = default
    )
    {
        if (file.Length == 0 || file.Length > 10 * 1024 * 1024)
            throw new ArgumentException("File must be between 1 byte and 10 MB.");
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Allowed.Contains(ext))
            throw new ArgumentException("Unsupported file type.");
        var safe = folder.Replace("..", "").Trim('/', '\\');
        var dir = Path.Combine(
            env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"),
            "uploads",
            safe
        );
        Directory.CreateDirectory(dir);
        var name = $"{Guid.NewGuid():N}{ext}";
        await using var stream = File.Create(Path.Combine(dir, name));
        await file.CopyToAsync(stream, ct);
        return $"/uploads/{safe}/{name}";
    }

    public void Delete(string? p)
    {
        if (string.IsNullOrWhiteSpace(p))
            return;
        var root = Path.GetFullPath(
            env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot")
        );
        var full = Path.GetFullPath(
            Path.Combine(root, p.TrimStart('/').Replace('/', Path.DirectorySeparatorChar))
        );
        if (full.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(full))
            File.Delete(full);
    }
}
