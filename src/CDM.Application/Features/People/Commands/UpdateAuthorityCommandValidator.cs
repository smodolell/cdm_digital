namespace CDM.Application.Features.People.Commands;

public class UpdateAuthorityCommandValidator : AbstractValidator<UpdateAuthorityCommand>
{
    public UpdateAuthorityCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID es requerido");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido es requerido")
            .MaximumLength(100).WithMessage("El apellido no puede exceder 100 caracteres");

        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("El cargo es requerido")
            .MaximumLength(200).WithMessage("El cargo no puede exceder 200 caracteres");

        RuleFor(x => x.Order)
            .GreaterThanOrEqualTo(0).WithMessage("El orden debe ser mayor o igual a 0");

        RuleFor(x => x.Facebook)
            .MaximumLength(255).WithMessage("Facebook no puede exceder 255 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Facebook));

        RuleFor(x => x.Instagram)
            .MaximumLength(255).WithMessage("Instagram no puede exceder 255 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Instagram));

        RuleFor(x => x.TwitterX)
            .MaximumLength(255).WithMessage("Twitter/X no puede exceder 255 caracteres")
            .When(x => !string.IsNullOrEmpty(x.TwitterX));

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("El teléfono no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.WhatsApp)
            .MaximumLength(20).WithMessage("WhatsApp no puede exceder 20 caracteres")
            .When(x => !string.IsNullOrEmpty(x.WhatsApp));
    }
}