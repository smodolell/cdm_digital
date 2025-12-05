using CDM.Application.Features.People.DTOs;
using CDM.Domain.Entities;

namespace CDM.Application.Features.People;

public class PeopleMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Person, AuthorityListItemDto>()
            .Map(s => s.PoliticalBloc, d => (d.PoliticalBloc == null ? "No definido" : d.PoliticalBloc.Name));

        config.NewConfig<Person, CouncilorListItemDto>()
           .Map(s => s.PoliticalBloc, d => (d.PoliticalBloc == null ? "No definido" : d.PoliticalBloc.Name));

        config.NewConfig<Person, PublicCouncilorDto>()
            .Map(dest => dest.FullName, src => $"{src.FirstName} {src.LastName}")
            .Map(dest => dest.ProfilePictureBase64, src => src.ProfilePicture)
            .Map(dest => dest.PoliticalBloc, src => src.PoliticalBloc != null ? src.PoliticalBloc.Name : "Sin bloque político")
            .Map(dest => dest.BlocColor, src => src.PoliticalBloc != null ? src.PoliticalBloc.Color : "#FFFFFF")
            .Map(dest => dest.Commission, src => src.Commission)
            .Map(dest => dest.Facebook, src => src.Facebook)
            .Map(dest => dest.Instagram, src => src.Instagram)
            .Map(dest => dest.TwitterX, src => src.TwitterX)
            .Map(dest => dest.Phone, src => src.Phone)
            .Map(dest => dest.WhatsApp, src => src.WhatsApp)
            .Map(dest => dest.Order, src => src.Order);
    }
}
