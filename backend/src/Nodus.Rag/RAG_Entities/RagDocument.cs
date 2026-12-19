namespace Nodus.Rag.RAG_Entities;

public class RagDocument
{
     public Guid IdRag { get; set; }
     public int ChunkInt { get; set; }
     public string Chunk{ get; set; } 
     public float[] Embedding { get; set; }
}