using CDM.Domain.Enums;

namespace CDM.Application.Features.ContactMessages.Commands;

public class UpdateContactMessageStatusCommand : ICommand<Result<Guid>>
{
    public Guid Id { get; set; }
    public ContactStatus Status { get; set; }
    public string? AdminNotes { get; set; }
}

public class UpdateContactMessageStatusCommandValidator : AbstractValidator<UpdateContactMessageStatusCommand>
{
    public UpdateContactMessageStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del mensaje es obligatorio");

        RuleFor(x => x.AdminNotes)
            .MaximumLength(1000).WithMessage("Las notas no pueden exceder 1000 caracteres");
    }
}