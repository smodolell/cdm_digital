using CDM.Domain.Entities;

namespace CDM.Domain.Repositories;

public interface IPoliticalBlocRepository : IRepository<PoliticalBloc, int>
{
    Task<int> GetMembersCountAsync(int politicalBlocId);
}
