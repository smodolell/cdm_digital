
using CDM.Application.Features.PoliticalBlocs.DTOs;

namespace CDM.Application.Features.PoliticalBlocs.Queries;

public class GetPoliticalBlocsQuery : IQuery<PagedResult<List<PoliticalBlocListItemDto>>>
{
    private static readonly HashSet<string> _validSortColumns = new()
    {
        nameof(PoliticalBlocListItemDto.Name),
        nameof(PoliticalBlocListItemDto.MembersCount),
        nameof(PoliticalBlocListItemDto.Active),
        nameof(PoliticalBlocListItemDto.Id)
    };

    private int _page = 1;
    private int _pageSize = 20;
    private string _sortColumn = nameof(PoliticalBlocListItemDto.Name);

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
            < 1 => 20,
            > 50 => 50,
            _ => value
        };
    }

    public string SortColumn
    {
        get => _sortColumn;
        set => _sortColumn = _validSortColumns.Contains(value) ? value : nameof(PoliticalBlocListItemDto.Name);
    }

    public bool SortDescending { get; set; }

    public string? SearchText { get; set; }
    public bool? Active { get; set; }
}
