using CDM.Domain.Entities;
using CDM.Domain.Repositories;

namespace CDM.Infrastructure.Data.Repositories;

internal class ContactMessageRepository : Repository<ContactMessage, Guid>, IContactMessageRepository
{
    public ContactMessageRepository(ApplicationDbContext context) : base(context)
    {
    }
}