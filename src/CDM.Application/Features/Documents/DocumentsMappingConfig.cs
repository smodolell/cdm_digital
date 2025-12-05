using CDM.Application.Features.Documents.DTOs;

namespace CDM.Application.Features.Documents;

public class DocumentsMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Domain.Entities.Document, DocumentDto>();
    }
}
