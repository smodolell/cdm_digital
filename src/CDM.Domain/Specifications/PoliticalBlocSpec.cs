using CDM.Domain.Entities;
namespace CDM.Domain.Specifications;

public class PoliticalBlocSpec : Specification<PoliticalBloc>
{
    public PoliticalBlocSpec(string? searchText, bool? active)
    {
        if (!string.IsNullOrEmpty(searchText))
        {
            var search = searchText.Trim().ToLower();
            Query.Where(b => b.Name.ToLower().Contains(search));
        }

        if (active.HasValue)
        {
            Query.Where(b => b.Active == active.Value);
        }
    }
}