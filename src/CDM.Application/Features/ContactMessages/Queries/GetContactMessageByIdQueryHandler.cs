using CDM.Application.Features.ContactMessages.DTOs;

namespace CDM.Application.Features.ContactMessages.Queries;

internal class GetContactMessageByIdQueryHandler : IQueryHandler<GetContactMessageByIdQuery, Result<ContactMessageDetailDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetContactMessageByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ContactMessageDetailDto>> HandleAsync(GetContactMessageByIdQuery message, CancellationToken cancellationToken = default)
    {
        var contactMessage = await _unitOfWork.ContactMessages.GetByIdAsync(message.Id);

        if (contactMessage == null)
        {
            return Result.NotFound($"Mensaje de contacto con ID {message.Id} no encontrado");
        }

        var dto = new ContactMessageDetailDto
        {
            Id = contactMessage.Id,
            FirstName = contactMessage.FirstName,
            LastName = contactMessage.LastName,
            Email = contactMessage.Email,
            Phone = contactMessage.Phone,
            Subject = contactMessage.Subject,
            Message = contactMessage.Message,
            Category = contactMessage.Category,
            Status = contactMessage.Status,
            Priority = contactMessage.Priority,
            CreatedAt = contactMessage.CreatedAt,
            ReadDate = contactMessage.ReadDate,
            ResolvedDate = contactMessage.ResolvedDate,
            AdminNotes = contactMessage.AdminNotes,
            AssignedToUserId = contactMessage.AssignedToUserId,
            Response = contactMessage.Response
        };

        return Result.Success(dto);
    }
}