using CDM.Application.Features.Users.DTOs;
using CDM.Domain.Entities;

namespace CDM.Application.Features.Users;

public class UsersMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<User, UserViewDto>()
            .Map(o => o.UserId, d => d.Id);
        config.NewConfig<User, UserListItemDto>();
    }
}
