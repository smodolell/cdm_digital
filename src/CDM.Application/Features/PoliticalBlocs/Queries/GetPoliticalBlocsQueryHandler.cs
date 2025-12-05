
using CDM.Application.Features.PoliticalBlocs.DTOs;
using CDM.Domain.Specifications;

namespace CDM.Application.Features.PoliticalBlocs.Queries;

internal class GetPoliticalBlocsQueryHandler : IQueryHandler<GetPoliticalBlocsQuery, PagedResult<List<PoliticalBlocListItemDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDynamicSorter _sorter;
    private readonly IPaginator _paginator;

    public GetPoliticalBlocsQueryHandler(
        IUnitOfWork unitOfWork,
        IDynamicSorter sorter,
        IPaginator paginator)
    {
        _unitOfWork = unitOfWork;
        _sorter = sorter;
        _paginator = paginator;
    }

    public async Task<PagedResult<List<PoliticalBlocListItemDto>>> HandleAsync(
        GetPoliticalBlocsQuery query,
        CancellationToken cancellationToken = default)
    {
        var spec = new PoliticalBlocSpec(query.SearchText, query.Active);
        var politicalBlocsQuery = _unitOfWork.PoliticalBlocs.ApplySpecification(spec);

        politicalBlocsQuery = _sorter.ApplySort(politicalBlocsQuery, query.SortColumn, query.SortDescending);

        var result = await _paginator.PaginateAsync<Domain.Entities.PoliticalBloc, PoliticalBlocListItemDto>(
            politicalBlocsQuery,
            query.Page,
            query.PageSize,
            cancellationToken
        );

        // Obtener y asignar el conteo de miembros para cada bloque político
        await AssignMembersCount(result.Value);

        return result;
    }

    private async Task AssignMembersCount(List<PoliticalBlocListItemDto> blocs)
    {
        foreach (var bloc in blocs)
        {
            bloc.MembersCount = await _unitOfWork.PoliticalBlocs.GetMembersCountAsync(bloc.Id);
        }
    }
}