namespace Nodus.Rag.Chunking;

public class TextChunker
{
    public async Task<List<IngestionChunk<string>>> ChunkDocumentAsync(string Id, string Content)
    {
        ArgumentNullException.ThrowIfNull(Content);

        if (string.IsNullOrWhiteSpace(Content))
        {
            return new List<IngestionChunk<string>>();
        }

        IngestionDocument document = new IngestionDocument(Id);
        document.Sections.Add(new IngestionDocumentSection($"Seccion del documento {Id}")
        {
            Elements = { new IngestionDocumentParagraph(Content) }
        });
        Tokenizer tokenizer = TiktokenTokenizer.CreateForModel("gpt-5");
        IngestionChunkerOptions options = new(tokenizer)
        {
            MaxTokensPerChunk = 500,
            OverlapTokens = 50
        };
        DocumentTokenChunker tokenChunker = new DocumentTokenChunker(options);
        List<IngestionChunk<string>> chunks = await tokenChunker.ProcessAsync(document).ToListAsync();

        return chunks;
    }
}