namespace AutomatedPdfDownloader.Helpers;

/// <summary>
/// Provides helper methods for file operations.
/// </summary>
public static class FileHelper
{
    /// <summary>
    /// Generates a filename in the format: {source}_{yyyy-MM-dd}.pdf
    /// </summary>
    /// <param name="source">The source name for the file (e.g., "netto")</param>
    /// <returns>The generated filename</returns>
    public static string GenerateFileName(string source)
    {
        var date = DateTime.Now.ToString("yyyy-MM-dd");
        return $"{source}_{date}.pdf";
    }

    /// <summary>
    /// Ensures the Downloads directory exists in the project root.
    /// </summary>
    /// <returns>The absolute path to the Downloads directory</returns>
    public static string EnsureDownloadsDirectory()
    {
        var projectRoot = Directory.GetCurrentDirectory();
        var downloadsPath = Path.Combine(projectRoot, "Downloads");

        if (!Directory.Exists(downloadsPath))
        {
            Directory.CreateDirectory(downloadsPath);
            Console.WriteLine($"Created Downloads directory: {downloadsPath}");
        }

        return downloadsPath;
    }

    /// <summary>
    /// Combines the downloads directory path with a filename.
    /// </summary>
    /// <param name="fileName">The filename to combine</param>
    /// <returns>The full file path</returns>
    public static string GetDownloadsFilePath(string fileName)
    {
        var downloadsPath = EnsureDownloadsDirectory();
        return Path.Combine(downloadsPath, fileName);
    }

    /// <summary>
    /// Sanitizes the source name to be safe for use in filenames.
    /// </summary>
    /// <param name="source">The source name to sanitize</param>
    /// <returns>A sanitized source name</returns>
    public static string SanitizeSourceName(string source)
    {
        // Remove invalid filename characters
        var invalidChars = Path.GetInvalidFileNameChars();
        return string.Join("_", source.Split(invalidChars)).Trim('_');
    }
}
