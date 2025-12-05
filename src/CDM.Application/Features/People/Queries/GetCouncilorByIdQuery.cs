using CDM.Application.Features.People.DTOs;

namespace CDM.Application.Features.People.Queries;

public class GetCouncilorByIdQuery : IQuery<Result<CouncilorDto>>
{
    public Guid CouncilorId { get; set; }
}
