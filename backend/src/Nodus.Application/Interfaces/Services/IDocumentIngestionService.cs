using Nodus.Domain.Entities.Rag;

namespace Nodus.Rag.Interfaces;

public interface IDocumentIngestionService
{
    public Task <List<RagDocument>>  CreateChunk(string id, string content);
}