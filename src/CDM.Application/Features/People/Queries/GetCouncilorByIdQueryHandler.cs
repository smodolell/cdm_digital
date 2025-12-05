using CDM.Application.Features.People.DTOs;

namespace CDM.Application.Features.People.Queries;

internal class GetCouncilorByIdQueryHandler : IQueryHandler<GetCouncilorByIdQuery, Result<CouncilorDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    public GetCouncilorByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<CouncilorDto>> HandleAsync(GetCouncilorByIdQuery message, CancellationToken cancellationToken = default)
    {
        var person = await _unitOfWork.People.GetByIdAsync(message.CouncilorId);
        if (person == null)
        {
            return Result.NotFound("NO existe");
        }
        var result = person.Adapt<CouncilorDto>();
        return Result.Success(result);
        
    }
}