namespace Nodus.Rag;

public static class DependencyInjection
{
    public static IServiceCollection AddRagServices(this IServiceCollection services)
    {
        services.AddScoped<IDocumentIngestionService, DocumentIngestionService>();
        services.AddScoped<EmbeddingGenerator>();
        services.AddScoped<TextChunker>();
        return services;
    }
    
}