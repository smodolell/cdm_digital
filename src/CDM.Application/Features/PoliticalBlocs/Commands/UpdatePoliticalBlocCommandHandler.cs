using CDM.Application.Common.Interfaces;

namespace CDM.Application.Features.PoliticalBlocs.Commands;

internal class UpdatePoliticalBlocCommandHandler : ICommandHandler<UpdatePoliticalBlocCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdatePoliticalBlocCommand> _validator;
    private readonly ILogger<UpdatePoliticalBlocCommandHandler> _logger;
    private readonly IImageProcessingService _imageService;

    public UpdatePoliticalBlocCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<UpdatePoliticalBlocCommand> validator,
        ILogger<UpdatePoliticalBlocCommandHandler> logger,
        IImageProcessingService imageService)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _logger = logger;
        _imageService = imageService;
    }

    public async Task<Result> HandleAsync(UpdatePoliticalBlocCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // Buscar el bloque político existente
            var existingBloc = await _unitOfWork.PoliticalBlocs.GetByIdAsync(command.Id);
            if (existingBloc == null)
            {
                return Result.Error("Bloque político no encontrado");
            }

            // Verificar que no exista otro bloque con el mismo nombre (excluyendo el actual)
            var nameExists = await _unitOfWork.PoliticalBlocs.AnyAsync(a => a.Name.Equals(command.Name) && a.Id != command.Id);
            if (nameExists)
            {
                return Result.Error("Ya existe otro bloque político con ese nombre");
            }

            // Procesar nuevo logo si se proporciona
            string logoPath = existingBloc.Logo ?? "";
            if (command.Logo != null)
            {
                logoPath = await _imageService.ProcessPoliticalBlocLogoAsync(command.Logo);
            }

            // Actualizar propiedades
            existingBloc.Name = command.Name.Trim();
            existingBloc.Logo = logoPath;
            existingBloc.Color = command.Color;
            existingBloc.Active = command.Active;

            await _unitOfWork.PoliticalBlocs.UpdateAsync(existingBloc);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Bloque político actualizado exitosamente con ID: {PoliticalBlocId}", command.Id);

            return Result.SuccessWithMessage("Bloque político actualizado exitosamente");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al actualizar el bloque político con ID: {PoliticalBlocId}", command.Id);
            return Result.Error($"Error al actualizar el bloque político: {ex.Message}");
        }
    }
}