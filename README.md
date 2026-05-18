# AutomatedPdfDownloader

A simple C# .NET 8 console application for downloading PDF files from direct URLs with robust error handling and validation.

## Project Overview

AutomatedPdfDownloader is a beginner-to-intermediate friendly console application that demonstrates:
- Async/await patterns in C#
- HTTP client usage for file downloads
- Proper error handling and validation
- Clean code architecture with separation of concerns
- File system operations

The application downloads PDF files from provided URLs and saves them locally with a standardized naming convention.

## Approach Used

This project follows a simple, realistic architecture that avoids overengineering while maintaining clean code principles:

- **Separation of Concerns**: Each class has a single, well-defined responsibility
- **Async/Await**: All I/O operations use async patterns for better performance
- **Error Handling**: Comprehensive try-catch blocks handle various failure scenarios
- **Validation**: Multiple layers of validation ensure data integrity
- **No External Dependencies**: Uses only built-in .NET libraries

## Technologies/Libraries Used

- **.NET 8**: Latest LTS version of .NET
- **C# 12**: Latest C# language features
- **HttpClient**: Built-in class for HTTP requests
- **System.IO**: Built-in namespace for file operations
- **No NuGet packages**: Pure .NET implementation

## Project Structure

```
PDFDownloader/
├── AutomatedPdfDownloader.csproj    # Project file
├── Program.cs                        # Main entry point
├── Models/
│   └── DownloadResult.cs            # Result model for download operations
├── Services/
│   └── PdfDownloadService.cs        # Core download service
├── Helpers/
│   └── FileHelper.cs                # File operation helpers
├── Downloads/                       # Directory for downloaded PDFs (created at runtime)
└── README.md                        # This file
```

## How to Run the Application

### Prerequisites
- .NET 8 SDK installed ([Download here](https://dotnet.microsoft.com/download/dotnet/8.0))
- Any code editor (Visual Studio, VS Code, or JetBrains Rider)

### Steps

1. **Navigate to the project directory:**
   ```bash
   cd PDFDownloader
   ```

2. **Restore dependencies (if needed):**
   ```bash
   dotnet restore
   ```

3. **Build the project:**
   ```bash
   dotnet build
   ```

4. **Run the application:**
   ```bash
   dotnet run
   ```

5. **Follow the prompts:**
   - Enter the PDF URL (must be a direct link to a PDF file)
   - Enter a source name (e.g., "netto", "invoice", "report")
   - The application will download and save the PDF

## Error Handling Explanation

The application handles the following error scenarios:

### 1. Invalid URLs
- Validates URL format using `Uri.TryCreate`
- Ensures the URL uses HTTP or HTTPS protocol
- Returns clear error message if URL is malformed

### 2. Network Failures
- Catches `HttpRequestException` for network-related errors
- Handles connection timeouts with `TaskCanceledException`
- Provides descriptive error messages for network issues

### 3. Non-Success Status Codes
- Checks `response.IsSuccessStatusCode`
- Returns the actual HTTP status code in the error message
- Handles 404, 500, and other HTTP error codes

### 4. Invalid Content Types
- Validates that the response content type is `application/pdf`
- Prevents downloading non-PDF files
- Returns the actual content type received for debugging

### 5. File Save Failures
- Handles `UnauthorizedAccessException` for permission issues
- Catches `IOException` for disk space or file system errors
- Ensures the Downloads directory exists before saving

### 6. Empty Files
- Validates that downloaded content is not empty
- Prevents saving zero-byte files

## Example Output Logs

### Successful Download
```
==============================================
   Automated PDF Downloader
==============================================

Enter the PDF URL: https://example.com/document.pdf
Enter the source name (e.g., netto): netto

Starting download...

Created Downloads directory: C:\Users\...\PDFDownloader\Downloads
Successfully downloaded PDF to: C:\Users\...\PDFDownloader\Downloads\netto_2026-05-18.pdf
File size: 1,234,567 bytes

==============================================
   Download Result
==============================================
Status: SUCCESS
File saved to: C:\Users\...\PDFDownloader\Downloads\netto_2026-05-18.pdf
Bytes downloaded: 1,234,567
Content type: application/pdf
==============================================

Press any key to exit...
```

### Invalid URL
```
==============================================
   Automated PDF Downloader
==============================================

Enter the PDF URL: not-a-valid-url
Enter the source name (e.g., netto): test

Starting download...

Network error: Invalid URL format. URL must be a valid HTTP or HTTPS address.

==============================================
   Download Result
==============================================
Status: FAILED
Error: Invalid URL format. URL must be a valid HTTP or HTTPS address.
==============================================

Press any key to exit...
```

### Wrong Content Type
```
==============================================
   Automated PDF Downloader
==============================================

Enter the PDF URL: https://example.com/index.html
Enter the source name (e.g., netto): test

Starting download...

==============================================
   Download Result
==============================================
Status: FAILED
Error: Invalid content type: text/html. Expected: application/pdf
Content type received: text/html
==============================================

Press any key to exit...
```

### 404 Not Found
```
==============================================
   Automated PDF Downloader
==============================================

Enter the PDF URL: https://example.com/missing.pdf
Enter the source name (e.g., netto): test

Starting download...

==============================================
   Download Result
==============================================
Status: FAILED
Error: Server returned status code: NotFound (404)
HTTP Status Code: 404
==============================================

Press any key to exit...
```

## Key Design Decisions

### 1. Simple Console Interface
- Interactive prompts make it easy to use
- No complex configuration files needed
- Suitable for demonstration and learning

### 2. Standardized Naming Convention
- Files are named as `{source}_{yyyy-MM-dd}.pdf`
- Example: `netto_2026-05-18.pdf`
- Makes it easy to organize and track downloads by date

### 3. Downloads Directory
- Automatically created in the project root
- Keeps downloaded files organized
- Prevents cluttering the project directory

### 4. Async/Await Throughout
- All I/O operations are asynchronous
- Prevents blocking the main thread
- Better resource utilization

### 5. Comprehensive Result Model
- `DownloadResult` class captures all relevant information
- Includes success status, file path, error messages, and metadata
- Makes it easy to display detailed results to users

### 6. Static Helper Methods
- `FileHelper` class contains reusable file operations
- Keeps the service class focused on download logic
- Easy to test and maintain

### 7. No External Dependencies
- Uses only built-in .NET libraries
- Reduces complexity and potential issues
- Easy to understand and modify

## Known Limitations

1. **Interactive Only**: Currently requires user input via console prompts. No command-line argument support.
2. **Single File at a Time**: Downloads one PDF per execution. No batch processing.
3. **No Retry Logic**: Failed downloads are not automatically retried.
4. **No Progress Reporting**: Does not show download progress for large files.
5. **No Authentication**: Does not support authenticated or protected PDF URLs.
6. **Date-Based Naming**: Uses current date, which may cause conflicts if downloading multiple files from the same source in one day.
7. **No File Overwrite Protection**: Will overwrite existing files with the same name.

## Possible Improvements

1. **Command-Line Arguments**: Add support for URL and source as CLI arguments for automation
2. **Batch Processing**: Allow downloading multiple PDFs from a list
3. **Retry Logic**: Implement automatic retry with exponential backoff for transient failures
4. **Progress Reporting**: Show download progress for large files using `IProgress<T>`
5. **Configuration File**: Add appsettings.json for default values and settings
6. **File Versioning**: Add timestamp or counter to prevent overwrites
7. **Logging Framework**: Integrate Serilog or Microsoft.Extensions.Logging for better logging
8. **Unit Tests**: Add xUnit or NUnit tests for all components
9. **Dependency Injection**: Use Microsoft.Extensions.DependencyInjection for better testability
10. **Cancellation Support**: Add CancellationToken support for canceling long-running downloads
11. **Content Validation**: Verify PDF file structure after download
12. **URL Validation**: Add more sophisticated URL validation and normalization

## Interview Talking Points

This project demonstrates several important concepts:

1. **Async/Await Patterns**: Shows understanding of asynchronous programming in C#
2. **Error Handling**: Comprehensive exception handling with specific error types
3. **Separation of Concerns**: Clean architecture with distinct layers (Models, Services, Helpers)
4. **Validation**: Multiple validation points (URL, HTTP status, content type, file content)
5. **Resource Management**: Proper disposal of HttpClient using `using` statement
6. **File Operations**: Safe file system operations with directory creation
7. **User Experience**: Clear console output and error messages
8. **Code Organization**: Logical folder structure following .NET conventions
9. **XML Documentation**: Code is documented with XML comments for IntelliSense
10. **Naming Conventions**: Follows C# naming conventions (PascalCase for public members)

## License

This is a demonstration project for educational purposes.
