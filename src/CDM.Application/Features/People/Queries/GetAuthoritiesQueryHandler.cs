using CDM.Application.Features.People.DTOs;
using CDM.Domain.Entities;
using CDM.Domain.Specifications;

namespace CDM.Application.Features.People.Queries;

internal class GetAuthoritiesQueryHandler : IQueryHandler<GetAuthoritiesQuery, PagedResult<List<AuthorityListItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDynamicSorter _sorter;
    private readonly IPaginator _paginator;

    public GetAuthoritiesQueryHandler(IUnitOfWork unitOfWork, IDynamicSorter sorter, IPaginator paginator)
    {
        _unitOfWork = unitOfWork;
        _sorter = sorter;
        _paginator = paginator;
    }
    public async Task<PagedResult<List<AuthorityListItemDto>>> HandleAsync(GetAuthoritiesQuery message, CancellationToken cancellationToken = default)
    {
        var spec = new AuthoritySpec(
            message.SearchText,
            message.CreatedFrom,
            message.CreatedTo
        );
        var query = _unitOfWork.People.ApplySpecification(spec);

        query = _sorter.ApplySort(query, message.SortColumn, message.SortDescending);

        return await _paginator.PaginateAsync<Person, AuthorityListItemDto>(
            query,
            message.Page,
            message.PageSize,
            cancellationToken
        );
    }
}