using Microsoft.EntityFrameworkCore;
using Nodus.Domain.Entities.Rag;

namespace Nodus.Infrastructure.Persistence;

public class NodusEfContext:DbContext
{
    public DbSet<RagDocument> RagDocuments { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RagDocument>(entity =>
        {
            entity.ToTable("rag_chunks");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .HasDefaultValueSql("gen_random_uuid()")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.SourceId).HasColumnName("source_id");
            entity.Property(x => x.TextChunk).HasColumnName("text_chunk");
            entity.Property(x => x.EmbeddingChunk)
                .HasColumnName("embedding_chunk")
                .HasColumnType("vector(1024)");
            entity.Property(x => x.PositionIntoDocument)
                .HasColumnName("position_into_document");
        });
    }
   public NodusEfContext(DbContextOptions<NodusEfContext> options) : base(options){}
}