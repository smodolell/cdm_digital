using CDM.Domain.Entities;
using CDM.Domain.Enums;
namespace CDM.Domain.Specifications;

public class AuthoritySpec : Specification<Person>
{
    public AuthoritySpec(string? searchText, DateTime? createdFrom, DateTime? createdTo)
    {
        Query.Where(r => r.Type == PersonType.Authority);

        // Incluir el PoliticalBloc para mapear después
        Query.Include(r => r.PoliticalBloc);

        if (!string.IsNullOrEmpty(searchText))
        {
            var search = searchText.Trim().ToLower();
            Query.Where(u =>
                u.FirstName.ToLower().Contains(search) ||
                u.LastName.ToLower().Contains(search) ||
                (u.Position != null && u.Position.ToLower().Contains(search))
            );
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
