using CDM.Application.Features.PoliticalBlocs.DTOs;
using CDM.Domain.Entities;

namespace CDM.Application.Features.PoliticalBlocs;

public class PoliticalBlocsMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<PoliticalBloc, PoliticalBlocDto>();
        config.NewConfig<PoliticalBloc, PoliticalBlocListItemDto>();
    }
}
