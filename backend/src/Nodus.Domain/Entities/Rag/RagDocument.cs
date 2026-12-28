using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace Nodus.Domain.Entities.Rag;

public class RagDocument
{
    public Guid Id { get; set; }
    public Guid SourceId { get; set; }
    public string TextChunk { get; set; } = string.Empty;
    [Column(TypeName = "vector(1024)")]
    public Vector EmbeddingChunk { get; set; } 
    public int PositionIntoDocument { get; set; }
}