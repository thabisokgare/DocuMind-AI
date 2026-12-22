using DocuMind.Api.Models;
using Microsoft.AspNetCore.Http;

namespace DocuMind.Api.Services.Interfaces;

public interface IDocumentService
{
    Task<Document> UploadAsync(IFormFile file);

    IEnumerable<Document> GetAll();

    Document? GetById(Guid id);

    Task<bool> DeleteAsync(Guid id);
}
