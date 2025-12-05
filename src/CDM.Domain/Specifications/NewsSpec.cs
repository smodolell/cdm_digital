using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Domain.Specifications;

public class NewsSpec : Specification<News>
{
    public NewsSpec(string? searchText, NewsState? state, DateTime? createdFrom, DateTime? createdTo)
    {
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            Query.Where(u => u.Title != null && u.Title.Contains(searchText) || u.Content.Contains(searchText));
        }
        if (state != null)
        {
            Query.Where(r => r.State == state);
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
