namespace Nodus.Application.Interfaces.Services;

public interface IDocumentService
{
    public Task<DocumentDTO> GetDocument(Stream streamDocument,string pathDocument);
}