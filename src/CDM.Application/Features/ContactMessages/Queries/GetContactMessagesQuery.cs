using CDM.Application.Features.ContactMessages.DTOs;
using CDM.Domain.Entities;
using CDM.Domain.Enums;
using CDM.Domain.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDM.Application.Features.ContactMessages.Queries;

public class GetContactMessagesQuery : IQuery<PagedResult<List<ContactMessageListItemDto>>>
{
    private static readonly HashSet<string> _validSortColumns = new()
    {
        nameof(ContactMessageListItemDto.CreatedAt),
        nameof(ContactMessageListItemDto.LastName),
        nameof(ContactMessageListItemDto.FirstName),
        nameof(ContactMessageListItemDto.Email),
        nameof(ContactMessageListItemDto.Subject),
        nameof(ContactMessageListItemDto.Status),
        nameof(ContactMessageListItemDto.Priority),
        nameof(ContactMessageListItemDto.Category)
    };

    private int _page = 1;
    private int _pageSize = 10;
    private string _sortColumn = nameof(ContactMessageListItemDto.CreatedAt);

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
        set => _sortColumn = _validSortColumns.Contains(value) ? value : nameof(ContactMessageListItemDto.CreatedAt);
    }

    public bool SortDescending { get; set; } = true; // Por defecto más recientes primero

    public string? SearchText { get; set; }

    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }

    public ContactStatus? Status { get; set; } // Filtro por estado
    public ContactCategory? Category { get; set; } // Filtro por categoría
    public ContactPriority? Priority { get; set; } // Filtro por prioridad
}


internal class GetContactMessagesQueryHandler : IQueryHandler<GetContactMessagesQuery, PagedResult<List<ContactMessageListItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDynamicSorter _sorter;
    private readonly IPaginator _paginator;

    public GetContactMessagesQueryHandler(IUnitOfWork unitOfWork, IDynamicSorter sorter, IPaginator paginator)
    {
        _unitOfWork = unitOfWork;
        _sorter = sorter;
        _paginator = paginator;
    }

    public async Task<PagedResult<List<ContactMessageListItemDto>>> HandleAsync(GetContactMessagesQuery message, CancellationToken cancellationToken = default)
    {
        var spec = new ContactMessageSpec(
            message.SearchText,
            message.Status,
            message.Category,
            message.Priority,
            message.CreatedFrom,
            message.CreatedTo
        );

        var query = _unitOfWork.ContactMessages.ApplySpecification(spec);
        query = _sorter.ApplySort(query, message.SortColumn, message.SortDescending);

        return await _paginator.PaginateAsync<ContactMessage, ContactMessageListItemDto>(
            query,
            message.Page,
            message.PageSize,
            cancellationToken
        );
    }
}
