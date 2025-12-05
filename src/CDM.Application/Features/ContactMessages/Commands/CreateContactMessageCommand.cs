using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Application.Features.ContactMessages.Commands;

public class CreateContactMessageCommand : ICommand<Result<Guid>>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ContactCategory Category { get; set; } = ContactCategory.General;
}

public class CreateContactMessageCommandValidator : AbstractValidator<CreateContactMessageCommand>
{
    public CreateContactMessageCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("El nombre es obligatorio")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido es obligatorio")
            .MaximumLength(100).WithMessage("El apellido no puede exceder 100 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio")
            .EmailAddress().WithMessage("El formato del email no es válido")
            .MaximumLength(255).WithMessage("El email no puede exceder 255 caracteres");

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres");

        RuleFor(x => x.Subject)
            .NotEmpty().WithMessage("El asunto es obligatorio")
            .MaximumLength(200).WithMessage("El asunto no puede exceder 200 caracteres");

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("El mensaje es obligatorio")
            .MinimumLength(10).WithMessage("El mensaje debe tener al menos 10 caracteres")
            .MaximumLength(2000).WithMessage("El mensaje no puede exceder 2000 caracteres");
    }
}

internal class CreateContactMessageCommandHandler : ICommandHandler<CreateContactMessageCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateContactMessageCommand> _validator;
    private readonly ILogger<CreateContactMessageCommandHandler> _logger;

    public CreateContactMessageCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<CreateContactMessageCommand> validator,
        ILogger<CreateContactMessageCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _logger = logger;
    }

    public async Task<Result<Guid>> HandleAsync(CreateContactMessageCommand message, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(message, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        try
        {
            var contactMessage = new ContactMessage
            {
                Id = Guid.NewGuid(),
                FirstName = message.FirstName,
                LastName = message.LastName,
                Email = message.Email,
                Phone = message.Phone,
                Subject = message.Subject,
                Message = message.Message,
                Category = message.Category,
                Status = ContactStatus.New,
                Priority = ContactPriority.Medium,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ContactMessages.AddAsync(contactMessage);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Mensaje de contacto creado exitosamente. ID: {ContactMessageId}, Email: {Email}",
                contactMessage.Id, contactMessage.Email);

            return Result.Success(contactMessage.Id, "Mensaje enviado exitosamente. Nos pondremos en contacto pronto.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear el mensaje de contacto. Email: {Email}", message.Email);
            return Result.Error($"Error al enviar el mensaje: {ex.Message}");
        }
    }
}
