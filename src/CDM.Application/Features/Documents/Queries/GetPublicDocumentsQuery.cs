using CDM.Application.Features.Documents.DTOs;
using CDM.Domain.Entities;
using CDM.Domain.Enums;
using CDM.Domain.Specifications;

namespace CDM.Application.Features.Documents.Queries;

public class GetPublicDocumentsQuery : IQuery<PagedResult<List<PublicDocumentDto>>>
{
    private static readonly HashSet<string> _validSortColumns = new()
    {
        nameof(PublicDocumentDto.Name),
        nameof(PublicDocumentDto.ActivatedDate),
        nameof(PublicDocumentDto.Order),
    };

    private int _page = 1;
    private int _pageSize = 10;
    private string _sortColumn = nameof(PublicDocumentDto.Order);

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
        set => _sortColumn = _validSortColumns.Contains(value) ? value : nameof(PublicDocumentDto.Order);
    }

    public bool SortDescending { get; set; }

    public string? SearchText { get; set; }

    public DocumentType? Type { get; set; }
}

internal class GetPublicDocumentsQueryHandler : IQueryHandler<GetPublicDocumentsQuery, PagedResult<List<PublicDocumentDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDynamicSorter _sorter;
    private readonly IPaginator _paginator;
    public GetPublicDocumentsQueryHandler(IUnitOfWork unitOfWork, IDynamicSorter sorter, IPaginator paginator)
    {
        _unitOfWork = unitOfWork;
        _sorter = sorter;
        _paginator = paginator;
    }
    public async Task<PagedResult<List<PublicDocumentDto>>> HandleAsync(GetPublicDocumentsQuery message, CancellationToken cancellationToken = default)
    {
        var spec = new PublicDocumentSpec(
           message.SearchText,
           message.Type
       );
        var query = _unitOfWork.Documents.ApplySpecification(spec);

        query = _sorter.ApplySort(query, message.SortColumn, message.SortDescending);

        return await _paginator.PaginateAsync<Document, PublicDocumentDto>(
            query,
            message.Page,
            message.PageSize,
            cancellationToken
        );
    }
}