using CDM.Application.Features.PoliticalBlocs.DTOs;

namespace CDM.Application.Features.PoliticalBlocs.Queries;

internal class GetPoliticalBlocByIdQueryHandler : IQueryHandler<GetPoliticalBlocByIdQuery, Result<PoliticalBlocDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetPoliticalBlocByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PoliticalBlocDto>> HandleAsync(
        GetPoliticalBlocByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var politicalBloc = await _unitOfWork.PoliticalBlocs.GetByIdAsync(query.PoliticalBlocId);

        if (politicalBloc == null)
        {
            return Result.NotFound("Bloque político no encontrado");
        }

        var result = politicalBloc.Adapt<PoliticalBlocDto>();
        return Result.Success(result);
    }
}