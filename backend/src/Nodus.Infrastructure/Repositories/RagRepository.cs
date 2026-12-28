using Nodus.Application.Interfaces.Repositories;
using Nodus.Domain.Entities.Rag;
using Nodus.Infrastructure.Persistence;

namespace Nodus.Infrastructure.Repositories;

public class RagRepository:IRagRepository
{
    private NodusEfContext _context;
    public RagRepository(NodusEfContext context)
    {
        _context = context;
    }

    public Task AddAsync(List<RagDocument> ragDocument)
    {
        foreach (var document in ragDocument)
        {
            _context.RagDocuments.Add(document);
        }
        
        return _context.SaveChangesAsync();
    }
}