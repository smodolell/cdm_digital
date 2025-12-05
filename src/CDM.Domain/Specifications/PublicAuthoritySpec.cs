using CDM.Domain.Entities;
using CDM.Domain.Enums;
namespace CDM.Domain.Specifications;

public class PublicAuthoritySpec : Specification<Person>
{
    public PublicAuthoritySpec(string? searchText)
    {
        // SOLO autoridades activas
        Query.Where(r => r.Type == PersonType.Authority && r.Active);

        // Incluir el PoliticalBloc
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
    }
}