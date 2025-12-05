using CDM.Application.Features.ContactMessages.DTOs;

namespace CDM.Application.Features.ContactMessages.Queries;

public class GetContactMessageByIdQuery : IQuery<Result<ContactMessageDetailDto>>
{
    public Guid Id { get; set; }
}
