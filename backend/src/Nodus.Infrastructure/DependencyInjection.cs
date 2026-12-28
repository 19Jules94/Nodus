using Microsoft.EntityFrameworkCore;
using Nodus.Application.Interfaces.Repositories;
using Nodus.Infrastructure.Documents.Readers;
using Nodus.Infrastructure.Persistence;
using Nodus.Infrastructure.Repositories;

namespace Nodus.Infrastructure;

public static class DependencyInjection
{

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IDocumentReader, PdfDocumentReader>();
        services.AddScoped<IRagRepository, RagRepository>();
        services.AddDbContext<NodusEfContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),npgsqlOptions => npgsqlOptions.UseVector()));
        
        return services;
    }
    
}