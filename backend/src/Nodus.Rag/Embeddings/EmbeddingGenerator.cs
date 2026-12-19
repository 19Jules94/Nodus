using Microsoft.Extensions.Configuration;
using Nodus.Rag.RAG_Entities;

namespace Nodus.Rag.Embeddings;

public class EmbeddingGenerator
{
    private OllamaApiClient ollamaClient;
    private readonly IConfiguration  _configuration;
    public EmbeddingGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
        ollamaClient = new OllamaApiClient(_configuration["EmbeddingSettings:uriEmbeddingServer"],_configuration["EmbeddingSettings:model"] );
    }

    public async Task <List<RagDocument>> CreateEmbedding(List<IngestionChunk<string>> chunks)
    {
        int idChunk = 0;
        List<RagDocument> ragDocuments = new List<RagDocument>();
        foreach (var v in chunks)
        {
            EmbedResponse response = await ollamaClient.EmbedAsync(v.Content);
            ragDocuments.Add(new RagDocument(){IdRag = Guid.CreateVersion7() , ChunkInt = idChunk, Chunk = v.Content, Embedding = response.Embeddings[0]});
            idChunk++;
        }

        return ragDocuments;
     }
} 