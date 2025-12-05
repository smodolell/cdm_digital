using CDM.Application.Features.People.DTOs;

namespace CDM.Application.Features.People.Queries;

public class GetAuthorityByIdQuery : IQuery<Result<AuthorityDto>>
{
    public Guid AuthorityId { get; set; }
}


internal class GetAuthorityByIdQueryHandler : IQueryHandler<GetAuthorityByIdQuery, Result<AuthorityDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAuthorityByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<AuthorityDto>> HandleAsync(GetAuthorityByIdQuery message, CancellationToken cancellationToken = default)
    {
        var person = await _unitOfWork.People.GetByIdAsync(message.AuthorityId);

        if (person == null)
        {
            return Result.NotFound("NO existe");
        }
        var result = person.Adapt<AuthorityDto>();

        return Result.Success(result);
        
    }
}
