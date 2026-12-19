namespace Nodus.Rag.Ingestion;
public class DocumentIngestionService : IDocumentIngestionService
{
    private readonly TextChunker _textChunker;
    private readonly EmbeddingGenerator _embeddingGenerator;

    public DocumentIngestionService( TextChunker textChunker,EmbeddingGenerator embeddingGenerator)
    {
        _textChunker = textChunker;
        _embeddingGenerator = embeddingGenerator;
    }
  
    public async Task CreateChunk(string id, string content)
    {
        List<IngestionChunk<string>> chunks = await _textChunker.ChunkDocumentAsync(id, content);
        await _embeddingGenerator.CreateEmbedding(chunks);
    }
}