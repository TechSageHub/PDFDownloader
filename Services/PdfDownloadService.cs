using AutomatedPdfDownloader.Helpers;
using AutomatedPdfDownloader.Models;

namespace AutomatedPdfDownloader.Services;

/// <summary>
/// Service responsible for downloading PDF files from URLs.
/// </summary>
public class PdfDownloadService : IDisposable
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the PdfDownloadService.
    /// </summary>
    public PdfDownloadService()
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromMinutes(5);
    }

    /// <summary>
    /// Downloads a PDF file from the specified URL.
    /// </summary>
    /// <param name="pdfUrl">The direct URL to the PDF file</param>
    /// <param name="source">The source name for the file (e.g., "netto")</param>
    /// <returns>A DownloadResult containing the operation outcome</returns>
    public async Task<DownloadResult> DownloadPdfAsync(string pdfUrl, string source)
    {
        var result = new DownloadResult();

        try
        {
            // Validate URL
            if (!Uri.TryCreate(pdfUrl, UriKind.Absolute, out var uriResult) ||
                (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
            {
                result.Success = false;
                result.ErrorMessage = "Invalid URL format. URL must be a valid HTTP or HTTPS address.";
                return result;
            }

            Console.WriteLine($"Starting download from: {pdfUrl}");

            // Download the file
            using var response = await _httpClient.GetAsync(pdfUrl, HttpCompletionOption.ResponseHeadersRead);

            result.StatusCode = (int)response.StatusCode;
            result.ContentType = response.Content.Headers.ContentType?.MediaType;

            // Check for success status code
            if (!response.IsSuccessStatusCode)
            {
                result.Success = false;
                result.ErrorMessage = $"Server returned status code: {response.StatusCode} ({(int)response.StatusCode})";
                return result;
            }

            // Validate content type is PDF
            var contentType = response.Content.Headers.ContentType?.MediaType;
            if (contentType == null || !contentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase))
            {
                result.Success = false;
                result.ErrorMessage = $"Invalid content type: {contentType}. Expected: application/pdf";
                return result;
            }

            // Read the content
            var contentBytes = await response.Content.ReadAsByteArrayAsync();
            result.BytesDownloaded = contentBytes.Length;

            if (contentBytes.Length == 0)
            {
                result.Success = false;
                result.ErrorMessage = "Downloaded file is empty.";
                return result;
            }

            // Generate filename and save
            var sanitizedSource = FileHelper.SanitizeSourceName(source);
            var fileName = FileHelper.GenerateFileName(sanitizedSource);
            var filePath = FileHelper.GetDownloadsFilePath(fileName);

            // Save the file
            await File.WriteAllBytesAsync(filePath, contentBytes);

            result.Success = true;
            result.FilePath = filePath;

            Console.WriteLine($"Successfully downloaded PDF to: {filePath}");
            Console.WriteLine($"File size: {contentBytes.Length:N0} bytes");
        }
        catch (HttpRequestException ex)
        {
            result.Success = false;
            result.ErrorMessage = $"Network error occurred: {ex.Message}";
            Console.WriteLine($"Network error: {ex.Message}");
        }
        catch (TaskCanceledException ex)
        {
            result.Success = false;
            result.ErrorMessage = "Request timed out.";
            Console.WriteLine($"Timeout error: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            result.Success = false;
            result.ErrorMessage = $"Permission denied when saving file: {ex.Message}";
            Console.WriteLine($"Permission error: {ex.Message}");
        }
        catch (IOException ex)
        {
            result.Success = false;
            result.ErrorMessage = $"File system error: {ex.Message}";
            Console.WriteLine($"IO error: {ex.Message}");
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = $"Unexpected error: {ex.Message}";
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }

        return result;
    }

    /// <summary>
    /// Disposes the HttpClient instance.
    /// </summary>
    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
