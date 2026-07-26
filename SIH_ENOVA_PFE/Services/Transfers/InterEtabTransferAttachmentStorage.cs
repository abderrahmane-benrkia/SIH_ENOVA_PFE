namespace SIH_ENOVA_PFE.Services.Transfers;

public sealed class InterEtabTransferAttachmentStorage
{
    public const long MaxFileBytes = 10 * 1024 * 1024;

    private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png", ".webp"];

    private readonly IWebHostEnvironment _env;

    public InterEtabTransferAttachmentStorage(IWebHostEnvironment env)
    {
        _env = env;
    }

    public static string AcceptAttribute =>
        "application/pdf,.pdf,image/jpeg,image/png,image/webp,.jpg,.jpeg,.png,.webp";

    public static bool IsAllowedFileName(string fileName)
    {
        var ext = Path.GetExtension(fileName);
        return AllowedExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase);
    }

    public static bool TryGetAllowedExtension(string fileName, out string extension)
    {
        extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (extension is ".jpg" or ".jpeg" or ".png" or ".webp" or ".pdf")
        {
            return true;
        }

        extension = string.Empty;
        return false;
    }

    public static string DefaultCategoryForFileName(string fileName) =>
        IsPdfFileName(fileName)
            ? Models.InterEtabTransferAttachmentCategories.Pdf
            : Models.InterEtabTransferAttachmentCategories.Scanner;

    public static bool IsPdfFileName(string fileName) =>
        string.Equals(Path.GetExtension(fileName), ".pdf", StringComparison.OrdinalIgnoreCase);

    public async Task<string?> SaveFileAsync(
        int transferId,
        int attachmentId,
        string originalFileName,
        Stream content,
        CancellationToken ct = default)
    {
        if (!TryGetAllowedExtension(originalFileName, out var extension))
        {
            return null;
        }

        var dir = Path.Combine(_env.WebRootPath, "uploads", "transferts", transferId.ToString());
        Directory.CreateDirectory(dir);
        var storedName = $"{attachmentId}_{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(dir, storedName);
        await using (var fs = File.Create(fullPath))
        {
            await content.CopyToAsync(fs, ct);
        }

        return $"/uploads/transferts/{transferId}/{storedName}";
    }

    public void DeleteIfExists(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        var normalized = relativePath.Trim().TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(_env.WebRootPath, normalized));
        var root = Path.GetFullPath(_env.WebRootPath);
        if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}
