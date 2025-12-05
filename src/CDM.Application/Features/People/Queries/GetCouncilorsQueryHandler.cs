using CDM.Application.Features.People.DTOs;
using CDM.Domain.Entities;
using CDM.Domain.Specifications;

namespace CDM.Application.Features.People.Queries;

internal class GetCouncilorsQueryHandler : IQueryHandler<GetCouncilorsQuery, PagedResult<List<CouncilorListItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDynamicSorter _sorter;
    private readonly IPaginator _paginator;

    public GetCouncilorsQueryHandler(IUnitOfWork unitOfWork, IDynamicSorter sorter, IPaginator paginator)
    {
        _unitOfWork = unitOfWork;
        _sorter = sorter;
        _paginator = paginator;
    }

    public async Task<PagedResult<List<CouncilorListItemDto>>> HandleAsync(GetCouncilorsQuery message, CancellationToken cancellationToken = default)
    {
        var spec = new CouncilorSpec(
            message.SearchText,
            message.CreatedFrom,
            message.CreatedTo,
            message.PoliticalBlocId
        );

        var query = _unitOfWork.People.ApplySpecification(spec);
        query = _sorter.ApplySort(query, message.SortColumn, message.SortDescending);

        return await _paginator.PaginateAsync<Person, CouncilorListItemDto>(
            query,
            message.Page,
            message.PageSize,
            cancellationToken
        );
    }
}