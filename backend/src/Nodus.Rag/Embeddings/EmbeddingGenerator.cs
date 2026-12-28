using Microsoft.Extensions.Configuration;
using Nodus.Domain.Entities.Rag;
using Pgvector;

namespace Nodus.Rag.Embeddings;

public class EmbeddingGenerator
{
    private OllamaApiClient ollamaClient;
    private readonly IConfiguration  _configuration;
    public EmbeddingGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
        ollamaClient = new OllamaApiClient(_configuration["EmbeddingSettings:ServerUri"],_configuration["EmbeddingSettings:Model"] );
    }

    public async Task <List<RagDocument>> CreateEmbedding(List<IngestionChunk<string>> chunks)
    {
        int idChunk = 0;
        Guid sourceId = Guid.CreateVersion7();
        List<RagDocument> ragDocuments = new List<RagDocument>();
        
        foreach (var v in chunks)
        {
            EmbedResponse response = await ollamaClient.EmbedAsync(v.Content);
            ragDocuments.Add(new RagDocument
            {
                SourceId = sourceId,
                TextChunk = v.Content,
                EmbeddingChunk = new Vector(response.Embeddings[0]),
                PositionIntoDocument = idChunk
            });
            idChunk++;
        }

        return ragDocuments;
     }
} 