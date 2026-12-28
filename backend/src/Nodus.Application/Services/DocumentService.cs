using Nodus.Application.Interfaces.Repositories;
using Nodus.Rag.Interfaces;

namespace Nodus.Application.Services;

public class DocumentService : IDocumentService
{
    private IDocumentReader _documentReader;
    private IDocumentIngestionService _ingestionService;
    private IRagRepository _ragRepository;

    public DocumentService(IDocumentReader documentReader, IDocumentIngestionService ingestionService,
        IRagRepository ragRepository)
    {
        _documentReader = documentReader;
        _ingestionService = ingestionService;
        _ragRepository = ragRepository;
    }

    public async Task<DocumentDTO> GetDocument(Stream streamDocument, string pathDocument)
    {
             if (streamDocument == null)
             {
                 throw new ArgumentNullException(nameof(streamDocument));
             }
     
             string extensionFile = checkHeaderFiler(streamDocument);
     
             if (!extensionFile.Equals(FileTypes.Pdf.ToString(), StringComparison.OrdinalIgnoreCase))
             {
                 throw new Exception("The file doesn't a pdf file");
             }
     
             Document doc = _documentReader.GetDocumentContent(streamDocument);
             var chunks = await _ingestionService.CreateChunk(doc.IdDocument, doc.Content);
             await _ragRepository.AddAsync(chunks);
             return new DocumentDTO()
             {
                 PathDocument = pathDocument,
                 NumberPages = doc.NumberPages,
                 ContentDocument = doc.Content,
             };
         }

    private string checkHeaderFiler(Stream stream)
    {
        Dictionary<string, FileTypes> extensionsFile = new()
        {
            { "25-50-44-46", FileTypes.Pdf },
        };
        byte[] header = new byte[4]; //Por el momento 4 bytes para pdf, cambiar en un futuro si soportamos mas
        stream.ReadExactly(header, 0, header.Length);

        if (stream.CanSeek)
        {
            stream.Position = 0;
        }

        string hex = BitConverter.ToString(header);

        foreach (KeyValuePair<string, FileTypes> item in extensionsFile)
        {
            if (hex.StartsWith(item.Key))
            {
                return item.Value.ToString();
            }
        }

        return string.Empty;
    }
}