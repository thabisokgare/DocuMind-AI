using System.Collections.Concurrent;
using DocuMind.Api.Models;
using DocuMind.Api.Services.Interfaces;

namespace DocuMind.Api.Services;

public class DocumentServices : IDocumentService
{
    private readonly string _uploadDirectory;

    private readonly ConcurrentDictionary<Guid, Document> _documents = new();

    private const long MaxFileSize = 10 * 1024 * 1024;

    public DocumentServices(IWebHostEnvironment environment)
    {
        _uploadDirectory = Path.Combine(
            environment.ContentRootPath,
            "App_Data",
            "Uploads"
        );

        Directory.CreateDirectory(_uploadDirectory);
    }

    public async Task<Document> UploadAsync(Microsoft.AspNetCore.Http.IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Please select a file.");

        if (file.Length > MaxFileSize)
            throw new ArgumentException("File exceeds the 10MB limit.");

        if (!Path.GetExtension(file.FileName)
            .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only PDF files are supported.");

        // Check the PDF file signature.
        var signature = new byte[5];

        using (var stream = file.OpenReadStream())
        {
            var bytesRead = await stream.ReadAsync(signature.AsMemory());

            if (bytesRead != 5 ||
                !signature.SequenceEqual("%PDF-"u8.ToArray()))
                throw new ArgumentException("Invalid PDF file.");
        }

        var document = new Document
        {
            FileName = Path.GetFileName(file.FileName),
            ContentType = "application/pdf",
            FileSize = file.Length
        };

        var storedFileName = $"{document.Id}.pdf";

        var filePath = Path.Combine(
            _uploadDirectory,
            storedFileName
        );

        await using (var fileStream = new FileStream(filePath, FileMode.CreateNew))
        {
            await file.CopyToAsync(fileStream);
        }

        _documents[document.Id] = document;

        return document;
    }

    public IEnumerable<Document> GetAll()
    {
        return _documents.Values.ToArray();
    }

    public Document? GetById(Guid id)
    {
        return _documents.TryGetValue(id, out var document) ? document : null;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (!_documents.TryGetValue(id, out var document))
            return false;

        var filePath = Path.Combine(
            _uploadDirectory,
            $"{document.Id}.pdf"
        );

        if (File.Exists(filePath))
        {
            await Task.Run(() => File.Delete(filePath));
        }

        return _documents.TryRemove(id, out _);
    }
}