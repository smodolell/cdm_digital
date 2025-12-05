using CDM.Domain.Entities;
using CDM.Domain.Enums;
namespace CDM.Domain.Specifications;

public class CouncilorSpec : Specification<Person>
{
    public CouncilorSpec(string? searchText, DateTime? createdFrom, DateTime? createdTo, int? politicalBlocId)
    {
        Query.Where(r => r.Type == PersonType.Councilor);

        // Incluir el PoliticalBloc para mapear después
        Query.Include(r => r.PoliticalBloc);

        if (!string.IsNullOrEmpty(searchText))
        {
            var search = searchText.Trim().ToLower();
            Query.Where(u =>
                u.FirstName.ToLower().Contains(search) ||
                u.LastName.ToLower().Contains(search) ||
                (u.Commission != null && u.Commission.ToLower().Contains(search))
            );
        }

        if (politicalBlocId.HasValue)
        {
            Query.Where(r => r.PoliticalBlocId == politicalBlocId.Value);
        }

        if (createdFrom.HasValue)
        {
            Query.Where(r => r.CreatedAt >= createdFrom.Value);
        }

        if (createdTo.HasValue)
        {
            Query.Where(r => r.CreatedAt <= createdTo.Value);
        }
    }
}
