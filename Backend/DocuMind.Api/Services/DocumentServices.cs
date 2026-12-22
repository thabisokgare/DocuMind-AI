using System;
using DocuMind.Api.Models;
using DocuMind.Api.Services.Interfaces;

namespace DocuMind.Api.Services;

public class DocumentServices : IDocumentService
{

     private readonly string _uploadDirectory;

     private readonly List<Document> _documents = {};

     private const long  MaxFileSize = 10 * 1024 * 1024; // 10 MB

     public DocumentServices(IWebHostEnvironment environment)
    {
        _uploadDirectory =  Path.Combine(environment.ContentRootPath, "Uploads");
        Directory.CreateDirectory(_uploadDirectory);
    }

    public async Task<Document> UploadAsync(IFromFile file)
    {
       if(file == null || file.lenght == 0)
       {
        throw new ArgumentException("File is empty or null.");
       }

       if(file.lenght > MaxFileSize)
       {
        throw new ArgumentException("File size exceeds the maximum limit of 10 MB.");
       }

       if(!Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
       {
        throw new ArgumentException("Only PDF files are allowed.");
       }

        var signature =  new byte[5];

        using (var stream = file.OpenReadStream())
        {
            var bytesRead = await stream.ReadAsync(signature.AsMemory());

            if(bytesRead != 5 ||   !signature.SequenceEqual("%PDF-"u8.ToArray()))
            {
                throw new ArgumentException("File is not a valid PDF.");
            }

            var Document = new Document
            {
                FileName = Path.GetFileName(file.FileName),
                ContentType  = "application/pdf",
                FileSize = file.lenght,
            }; 

            var storedFileName = $"{Document.Id}.pdf";
        }
    }
}
