using AutomatedPdfDownloader.Services;

namespace AutomatedPdfDownloader;

/// <summary>
/// Main entry point for the AutomatedPdfDownloader application.
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("   Automated PDF Downloader");
        Console.WriteLine("==============================================");
        Console.WriteLine();

        // Get PDF URL from user
        Console.Write("Enter the PDF URL: ");
        var pdfUrl = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(pdfUrl))
        {
            Console.WriteLine("Error: URL cannot be empty.");
            return;
        }

        // Get source name from user
        Console.Write("Enter the source name (e.g., netto): ");
        var source = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(source))
        {
            Console.WriteLine("Error: Source name cannot be empty.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Starting download...");
        Console.WriteLine();

        // Create service and download
        using var downloadService = new PdfDownloadService();
        var result = await downloadService.DownloadPdfAsync(pdfUrl, source);

        Console.WriteLine();
        Console.WriteLine("==============================================");
        Console.WriteLine("   Download Result");
        Console.WriteLine("==============================================");

        if (result.Success)
        {
            Console.WriteLine($"Status: SUCCESS");
            Console.WriteLine($"File saved to: {result.FilePath}");
            Console.WriteLine($"Bytes downloaded: {result.BytesDownloaded:N0}");
            Console.WriteLine($"Content type: {result.ContentType}");
        }
        else
        {
            Console.WriteLine($"Status: FAILED");
            Console.WriteLine($"Error: {result.ErrorMessage}");
            if (result.StatusCode.HasValue)
            {
                Console.WriteLine($"HTTP Status Code: {result.StatusCode.Value}");
            }
            if (result.ContentType != null)
            {
                Console.WriteLine($"Content type received: {result.ContentType}");
            }
        }

        Console.WriteLine("==============================================");
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
