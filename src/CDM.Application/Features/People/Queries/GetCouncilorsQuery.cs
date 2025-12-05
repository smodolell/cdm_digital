using CDM.Application.Features.People.DTOs;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace CDM.Application.Features.People.Queries;

public class GetCouncilorsQuery : IQuery<PagedResult<List<CouncilorListItemDto>>>
{
    private static readonly HashSet<string> _validSortColumns = new()
    {
        nameof(CouncilorListItemDto.LastName),
        nameof(CouncilorListItemDto.FirstName),
        nameof(CouncilorListItemDto.PoliticalBloc),
        nameof(CouncilorListItemDto.Order),
        nameof(CouncilorListItemDto.CreatedAt)
    };

    private int _page = 1;
    private int _pageSize = 10;
    private string _sortColumn = nameof(CouncilorListItemDto.Order);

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
        set => _sortColumn = _validSortColumns.Contains(value) ? value : nameof(CouncilorListItemDto.Order);
    }

    public bool SortDescending { get; set; }

    public string? SearchText { get; set; }

    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }

    public int? PoliticalBlocId { get; set; } // Filtro específico para concejales

    public bool? Active { get; set; }
}
