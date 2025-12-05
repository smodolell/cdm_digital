using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;

namespace CDM.Application.Features.PoliticalBlocs.Commands;

public class UpdatePoliticalBlocCommandValidator : AbstractValidator<UpdatePoliticalBlocCommand>
{
    public UpdatePoliticalBlocCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID del bloque político es requerido");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del bloque político es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres")
            .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("El nombre no puede ser solo espacios en blanco");

        RuleFor(x => x.Color)
            .MaximumLength(7).WithMessage("El color debe ser un código HEX válido (ej: #FF0000)")
            .Matches("^#[0-9A-Fa-f]{6}$").WithMessage("El color debe tener formato HEX (ej: #FF0000)")
            .When(x => !string.IsNullOrEmpty(x.Color));

        RuleFor(x => x.Logo)
            .Must(BeAValidImage).WithMessage("El logo debe ser una imagen válida (JPEG, PNG, GIF)")
            .When(x => x.Logo != null);
    }

    private static bool BeAValidImage(IBrowserFile? file)
    {
        if (file == null) return true;

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
        var extension = Path.GetExtension(file.Name).ToLowerInvariant();
        return allowedExtensions.Contains(extension);
    }
}
