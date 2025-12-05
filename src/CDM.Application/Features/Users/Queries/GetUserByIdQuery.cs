
using CDM.Application.Features.Users.DTOs;

namespace CDM.Application.Features.Users.Queries;

public class GetUserByIdQuery : IQuery<Result<UserViewDto>>
{
    public Guid UserId { get; set; }
}
