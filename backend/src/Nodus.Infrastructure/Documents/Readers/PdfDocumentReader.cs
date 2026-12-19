using Nodus.Application.Interfaces.Services;
using Nodus.Rag.Interfaces;

namespace Nodus.Infrastructure.Documents.Readers;

public class PdfDocumentReader : IDocumentReader
{
    IDocumentIngestionService _documentIngestionService;

    public PdfDocumentReader(IDocumentIngestionService documentIngestionService)
    {
        _documentIngestionService = documentIngestionService;
    }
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
        
        _documentIngestionService.CreateChunk(doc.IdDocument, doc.Content);
        
        return doc;
    }
}


