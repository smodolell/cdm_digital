using CDM.Domain.Entities;
using CDM.Domain.Repositories;

namespace CDM.Infrastructure.Data.Repositories;

internal class PersonRepository : Repository<Person, Guid>, IPersonRepository
{
    public PersonRepository(ApplicationDbContext context) : base(context)
    {
    }
}