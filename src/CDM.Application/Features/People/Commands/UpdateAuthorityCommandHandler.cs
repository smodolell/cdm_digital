using CDM.Application.Common.Interfaces;
using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Application.Features.People.Commands;

internal class UpdateAuthorityCommandHandler : ICommandHandler<UpdateAuthorityCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateAuthorityCommand> _validator;
    private readonly ILogger<UpdateAuthorityCommandHandler> _logger;
    private readonly IImageProcessingService _imageService;

    public UpdateAuthorityCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<UpdateAuthorityCommand> validator,
        ILogger<UpdateAuthorityCommandHandler> logger,
        IImageProcessingService imageService)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _logger = logger;
        _imageService = imageService;
    }

    public async Task<Result> HandleAsync(UpdateAuthorityCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // Buscar la autoridad existente
            var existingAuthority = await _unitOfWork.People.GetByIdAsync(command.Id);
            if (existingAuthority == null)
            {
                return Result.Error("Autoridad no encontrada");
            }

            if (existingAuthority.Type != PersonType.Authority)
            {
                return Result.Error("El registro encontrado no es una autoridad");
            }

            // Procesar nueva imagen si se proporciona
            string profilePicture = existingAuthority.ProfilePicture;
            if (command.ProfilePicture != null)
            {
                profilePicture = await _imageService.ProcessPersonImageAsync(command.ProfilePicture, PersonType.Authority);

                // Aquí podrías agregar lógica para eliminar la imagen anterior si es necesario
            }

            // Actualizar propiedades
            existingAuthority.FirstName = command.FirstName;
            existingAuthority.LastName = command.LastName;
            existingAuthority.Position = command.Position;
            existingAuthority.ProfilePicture = profilePicture;
            existingAuthority.PoliticalBlocId = command.PoliticalBlocId;
            existingAuthority.Facebook = command.Facebook;
            existingAuthority.Instagram = command.Instagram;
            existingAuthority.TwitterX = command.TwitterX;
            existingAuthority.Phone = command.Phone;
            existingAuthority.WhatsApp = command.WhatsApp;
            existingAuthority.Order = command.Order;
            existingAuthority.Active = command.Active;

            // Actualizar en repositorio
            await _unitOfWork.People.UpdateAsync(existingAuthority);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Autoridad actualizada exitosamente con ID: {AuthorityId}", command.Id);

            return Result.SuccessWithMessage("Autoridad actualizada exitosamente");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al actualizar la autoridad con ID: {AuthorityId}", command.Id);
            return Result.Error($"Error al actualizar la autoridad: {ex.Message}");
        }
    }
}