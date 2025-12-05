using CDM.Domain.Entities;
using CDM.Domain.Enums;
namespace CDM.Domain.Specifications;

public class PublicCouncilorSpec : Specification<Person>
{
    public PublicCouncilorSpec(string? searchText, int? politicalBlocId)
    {
        // SOLO concejales activos
        Query.Where(r => r.Type == PersonType.Councilor && r.Active);

        // Incluir el PoliticalBloc (siempre requerido para concejales)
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

        // Filtro por bloque político
        if (politicalBlocId.HasValue)
        {
            Query.Where(r => r.PoliticalBlocId == politicalBlocId.Value);
        }
    }
}