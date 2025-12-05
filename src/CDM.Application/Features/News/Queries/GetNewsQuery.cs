using CDM.Application.Features.News.DTOs;
using CDM.Domain.Enums;
using CDM.Domain.Specifications;

namespace CDM.Application.Features.News.Queries;

public class GetNewsQuery : IQuery<PagedResult<List<NewsListItemDto>>>
{
    private static readonly HashSet<string> _validSortColumns = new()
    {
        nameof(NewsListItemDto.Title),
        nameof(NewsListItemDto.CreatedAt),
    };

    private int _page = 1;
    private int _pageSize = 10;
    private string _sortColumn = nameof(NewsListItemDto.Title);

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
        set => _sortColumn = _validSortColumns.Contains(value) ? value : nameof(NewsListItemDto.Title);
    }

    public bool SortDescending { get; set; }

    public NewsState? State { get; set; }

    public string? SearchText { get; set; }

    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }

}


internal class GetNewsQueryHandler : IQueryHandler<GetNewsQuery, PagedResult<List<NewsListItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDynamicSorter _sorter;
    private readonly IPaginator _paginator;

    public GetNewsQueryHandler(IUnitOfWork unitOfWork, IDynamicSorter sorter, IPaginator paginator)
    {
        _unitOfWork = unitOfWork;
        _sorter = sorter;
        _paginator = paginator;
    }
    public async Task<PagedResult<List<NewsListItemDto>>> HandleAsync(GetNewsQuery message, CancellationToken cancellationToken = default)
    {
        var spec = new NewsSpec(
            message.SearchText,
            message.State,
            message.CreatedFrom,
            message.CreatedTo
        );

        var query = _unitOfWork.News.ApplySpecification(spec);

        query = _sorter.ApplySort(query, message.SortColumn, message.SortDescending);

        return await _paginator.PaginateAsync<Domain.Entities.News, NewsListItemDto>(
            query,
            message.Page,
            message.PageSize,
            cancellationToken
        );
    }
}