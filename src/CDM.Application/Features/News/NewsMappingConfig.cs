using CDM.Application.Features.News.DTOs;
namespace CDM.Application.Features.News;

public class NewsMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Domain.Entities.News, NewsListItemDto>();
        config.NewConfig<Domain.Entities.News, NewsViewDto>()
            .Map(o => o.NewsId, d => d.Id);

    }
}
