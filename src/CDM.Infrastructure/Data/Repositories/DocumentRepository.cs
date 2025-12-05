using CDM.Domain.Entities;
using CDM.Domain.Repositories;

namespace CDM.Infrastructure.Data.Repositories;

internal class DocumentRepository : Repository<Document, Guid>, IDocumentRepository
{
    public DocumentRepository(ApplicationDbContext context) : base(context)
    {
    }
}
