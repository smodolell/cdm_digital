using CDM.Application.Features.Documents.DTOs;
using CDM.Domain.Entities;
using CDM.Domain.Enums;
using CDM.Domain.Specifications;

namespace CDM.Application.Features.Documents.Queries;

public class GetDocumentsQuery : IQuery<PagedResult<List<DocumentListItemDto>>>
{
    private static readonly HashSet<string> _validSortColumns = new()
    {
        nameof(DocumentListItemDto.Name),
        nameof(DocumentListItemDto.CreatedAt),
        nameof(DocumentListItemDto.UpdatedAt),
        nameof(DocumentListItemDto.Order),
    };

    private int _page = 1;
    private int _pageSize = 10;
    private string _sortColumn = nameof(DocumentListItemDto.Order);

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
        set => _sortColumn = _validSortColumns.Contains(value) ? value : nameof(DocumentListItemDto.Order);
    }

    public bool SortDescending { get; set; }

    public string? SearchText { get; set; }

    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    public DocumentType? Type { get; set; }

    public bool? Active { get; set; }
}


internal class GetDocumentsQueryHandler : IQueryHandler<GetDocumentsQuery, PagedResult<List<DocumentListItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDynamicSorter _sorter;
    private readonly IPaginator _paginator;
    public GetDocumentsQueryHandler(IUnitOfWork unitOfWork, IDynamicSorter sorter, IPaginator paginator)
    {
        _unitOfWork = unitOfWork;
        _sorter = sorter;
        _paginator = paginator;
    }
    public async Task<PagedResult<List<DocumentListItemDto>>> HandleAsync(GetDocumentsQuery message, CancellationToken cancellationToken = default)
    {
        var spec = new DocumentSpec(
           message.SearchText,
           message.Type,
           message.Active,
           message.CreatedFrom,
           message.CreatedTo
       );
        var query = _unitOfWork.Documents.ApplySpecification(spec);

        query = _sorter.ApplySort(query, message.SortColumn, message.SortDescending);

        return await _paginator.PaginateAsync<Document, DocumentListItemDto>(
            query,
            message.Page,
            message.PageSize,
            cancellationToken
        );
    }
}