using CDM.Application.Common.Interfaces;
using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Application.Features.People.Commands;

internal class UpdateCouncilorCommandHandler : ICommandHandler<UpdateCouncilorCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateCouncilorCommand> _validator;
    private readonly ILogger<UpdateCouncilorCommandHandler> _logger;
    private readonly IImageProcessingService _imageService;

    public UpdateCouncilorCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<UpdateCouncilorCommand> validator,
        ILogger<UpdateCouncilorCommandHandler> logger,
        IImageProcessingService imageService)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _logger = logger;
        _imageService = imageService;
    }

    public async Task<Result> HandleAsync(UpdateCouncilorCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // Buscar el concejal existente
            var existingCouncilor = await _unitOfWork.People.GetByIdAsync(command.Id);
            if (existingCouncilor == null)
            {
                return Result.Error("Concejal no encontrado");
            }

            if (existingCouncilor.Type != PersonType.Councilor)
            {
                return Result.Error("El registro encontrado no es un concejal");
            }

            // Verificar bloque político
            if (command.PoliticalBlocId.HasValue)
            {
                var politicalBloc = await _unitOfWork.PoliticalBlocs.GetByIdAsync(command.PoliticalBlocId.Value);
                if (politicalBloc == null)
                {
                    return Result.Error("El bloque político especificado no existe");
                }
            }

            // Procesar nueva imagen si se proporciona
            string profilePicture = existingCouncilor.ProfilePicture;
            if (command.ProfilePicture != null)
            {
                profilePicture = await _imageService.ProcessPersonImageAsync(command.ProfilePicture, PersonType.Councilor);
                // Opcional: eliminar imagen anterior del filesystem
            }

            // Actualizar propiedades
            existingCouncilor.FirstName = command.FirstName;
            existingCouncilor.LastName = command.LastName;
            existingCouncilor.Commission = command.Commission;
            existingCouncilor.ProfilePicture = profilePicture;
            existingCouncilor.PoliticalBlocId = command.PoliticalBlocId;
            existingCouncilor.Facebook = command.Facebook;
            existingCouncilor.Instagram = command.Instagram;
            existingCouncilor.TwitterX = command.TwitterX;
            existingCouncilor.Phone = command.Phone;
            existingCouncilor.WhatsApp = command.WhatsApp;
            existingCouncilor.Order = command.Order;
            existingCouncilor.Active = command.Active;

            await _unitOfWork.People.UpdateAsync(existingCouncilor);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Concejal actualizado exitosamente con ID: {CouncilorId}", command.Id);

            return Result.SuccessWithMessage("Concejal actualizado exitosamente");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al actualizar el concejal con ID: {CouncilorId}", command.Id);
            return Result.Error($"Error al actualizar el concejal: {ex.Message}");
        }
    }
}