using Nodus.Infrastructure.TextProcessing;

namespace Nodus.Infrastructure.Documents.Readers;

public class PdfDocumentReader : IDocumentReader
{
    public Document GetDocumentContent(Stream stream)
    {
        
        using PdfDocument document = PdfDocument.Open(stream);
        
        StringBuilder sb = new StringBuilder();

        foreach (var page in document.GetPages())
        {
            sb.AppendLine(ContentOrderTextExtractor.GetText(page));
        }
        Int32 unixTimestamp = (Int32)(DateTime.Now.Subtract(new DateTime(1970, 1, 1))).TotalMilliseconds;
        
        Document doc = new Document(){IdDocument = $"{document.Information.Title}_{unixTimestamp}", NumberPages = document.NumberOfPages ,Content = sb.ToString()};

        TextChunker.ChunkDocumentAsync(doc);
        
        return doc;
    }
}


