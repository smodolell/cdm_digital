using CDM.Domain.Entities;

namespace CDM.Domain.Repositories;

public interface IPersonRepository : IRepository<Person, Guid>
{
}
