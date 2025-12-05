namespace CDM.Application.Features.Documents.Commands;

public class CreateDocumentCommandValidator : AbstractValidator<CreateDocumentCommand>
{
    public CreateDocumentCommandValidator()
    {

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del documento es obligatorio")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres");

        RuleFor(x => x.Document)
            .NotNull().WithMessage("El archivo del documento es obligatorio");

        RuleFor(x => x.Order)
            .GreaterThanOrEqualTo(0).WithMessage("El orden debe ser un número positivo");
    }
}
