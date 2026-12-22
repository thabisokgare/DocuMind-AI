using System;

namespace DocuMind.Api.Services.Interfaces;

public interface IDocumentService
{
 
    Task<Document>UploadAsync(IFromFile file);

    IEnumerable <Document> GetAll();

    Document ? GetById(Guid id);

    Task<bool> DeleteAsync(Guid id );
}
