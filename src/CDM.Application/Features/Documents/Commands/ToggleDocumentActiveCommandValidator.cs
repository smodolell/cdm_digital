namespace CDM.Application.Features.Documents.Commands;

public class ToggleDocumentActiveCommandValidator : AbstractValidator<ToggleDocumentActiveCommand>
{
    public ToggleDocumentActiveCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del documento es obligatorio");
    }
}
