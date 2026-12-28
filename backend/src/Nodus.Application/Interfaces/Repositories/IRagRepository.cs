using Nodus.Domain.Entities.Rag;

namespace Nodus.Application.Interfaces.Repositories;

public interface IRagRepository
{
    Task AddAsync(List<RagDocument> ragDocument);
}