namespace CDM.Application.Features.People.Commands;

public class CreateAuthorityCommandValidator : AbstractValidator<CreateAuthorityCommand>
{
    public CreateAuthorityCommandValidator()
    {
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
            .MaximumLength(255).WithMessage("Facebook no puede exceder 255 caracteres");

        RuleFor(x => x.Instagram)
            .MaximumLength(255).WithMessage("Instagram no puede exceder 255 caracteres");

        RuleFor(x => x.TwitterX)
            .MaximumLength(255).WithMessage("Twitter/X no puede exceder 255 caracteres");
    }
}
