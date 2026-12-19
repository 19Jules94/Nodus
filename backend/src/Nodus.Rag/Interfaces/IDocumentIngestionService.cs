namespace Nodus.Rag.Interfaces;

public interface IDocumentIngestionService
{
    public Task CreateChunk(string id, string content);
}