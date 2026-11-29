using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DataIngestion.Chunkers;
using Microsoft.ML.Tokenizers;
using OllamaSharp;
using OllamaSharp.Models;

namespace Nodus.Infrastructure.TextProcessing;

public static class TextChunker
{
    public static async Task  ChunkDocumentAsync(Document doc)
    {
        IngestionDocument document = new IngestionDocument(doc.IdDocument);
        document.Sections.Add(new IngestionDocumentSection($"Seccion del documento {doc.IdDocument}")
        {
            Elements =
            {
                new IngestionDocumentParagraph(doc.Content)
            }
        });
        Tokenizer tokenizer = TiktokenTokenizer.CreateForModel("gpt-5");
        IngestionChunkerOptions options = new(tokenizer)
        {
            MaxTokensPerChunk = 500,
            OverlapTokens = 50
        };
        DocumentTokenChunker tokenChunker = new DocumentTokenChunker(options);

        IReadOnlyList<IngestionChunk<string>>chunks = await tokenChunker.ProcessAsync(document).ToListAsync();

        //TODO: Separar esto a otro proyecto, ahora mismo se hizo esto para generar embeddings usando qwen3
        
        OllamaApiClient ollamaClient = new OllamaApiClient("http://localhost:11434","qwen3-embedding:0.6b");

        List<float[]> vector = new();
        foreach (var v in chunks )
        {
            EmbedResponse response = await ollamaClient.EmbedAsync(v.Content);
            vector.Add(response.Embeddings[0]);
        }

    }
}