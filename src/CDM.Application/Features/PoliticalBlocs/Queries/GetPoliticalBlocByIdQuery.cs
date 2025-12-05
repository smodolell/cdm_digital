using Ardalis.Result;
using CDM.Application.Features.PoliticalBlocs.DTOs;

namespace CDM.Application.Features.PoliticalBlocs.Queries;

public class GetPoliticalBlocByIdQuery : IQuery<Result<PoliticalBlocDto>>
{
    public int PoliticalBlocId { get; set; }
}
