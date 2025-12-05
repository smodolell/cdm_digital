using CDM.Application.Features.People.DTOs;

namespace CDM.Application.Features.People.Queries;

public class GetAuthoritiesQuery : IQuery<PagedResult<List<AuthorityListItemDto>>>
{
    private static readonly HashSet<string> _validSortColumns = new()
    {
        nameof(AuthorityListItemDto.FirstName),
        nameof(AuthorityListItemDto.LastName),
        nameof(AuthorityListItemDto.Position),
        nameof(AuthorityListItemDto.Order),
        nameof(AuthorityListItemDto.CreatedAt)
    };

    private int _page = 1;
    private int _pageSize = 10;
    private string _sortColumn = nameof(AuthorityListItemDto.Order);

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value switch
        {
            < 1 => 10,
            > 100 => 100,
            _ => value
        };
    }

    public string SortColumn
    {
        get => _sortColumn;
        set => _sortColumn = _validSortColumns.Contains(value) ? value : nameof(AuthorityListItemDto.Order);
    }

    public bool SortDescending { get; set; }

    public string? SearchText { get; set; }

    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }

    public bool? Active { get; set; }
}
