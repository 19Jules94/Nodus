using Nodus.Infrastructure.Documents.Readers;

namespace Nodus.Infrastructure;

public static class DependencyInjection
{

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IDocumentReader, PdfDocumentReader>();
        
        return services;
    }
    
}