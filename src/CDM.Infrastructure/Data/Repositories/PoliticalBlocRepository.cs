using CDM.Domain.Entities;
using CDM.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CDM.Infrastructure.Data.Repositories;

internal class PoliticalBlocRepository : Repository<PoliticalBloc, int>, IPoliticalBlocRepository
{
    public PoliticalBlocRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<int> GetMembersCountAsync(int politicalBlocId)
    {
        return await _context.Persons.CountAsync(r => r.PoliticalBlocId == politicalBlocId);
    }
}