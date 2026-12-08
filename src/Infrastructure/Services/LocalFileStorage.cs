using Application.Common.Interfaces.Services;

namespace Infrastructure.Services;

public class LocalFileStorage : IFileStorage
{
    private readonly string _basePath = Path.Combine(AppContext.BaseDirectory, "uploads");

    public async Task<string> UploadAsync(
        Stream fileStream,
        string filePath,
        CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var output = File.Create(fullPath);
        await fileStream.CopyToAsync(output, cancellationToken);

        return filePath;
    }
}