namespace AutomatedPdfDownloader.Models;

/// <summary>
/// Represents the result of a PDF download operation.
/// </summary>
public class DownloadResult
{
    /// <summary>
    /// Gets or sets whether the download was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the local file path where the PDF was saved.
    /// </summary>
    public string? FilePath { get; set; }

    /// <summary>
    /// Gets or sets the error message if the download failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the HTTP status code returned by the server.
    /// </summary>
    public int? StatusCode { get; set; }

    /// <summary>
    /// Gets or sets the content type returned by the server.
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>
    /// Gets or sets the number of bytes downloaded.
    /// </summary>
    public long BytesDownloaded { get; set; }
}
