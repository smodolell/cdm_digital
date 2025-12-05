using CDM.Domain.Entities;
using CDM.Domain.Repositories;

namespace CDM.Infrastructure.Data.Repositories;

internal class NewsRepository : Repository<News, Guid>, INewsRepository
{
    public NewsRepository(ApplicationDbContext context) : base(context)
    {
    }
}
