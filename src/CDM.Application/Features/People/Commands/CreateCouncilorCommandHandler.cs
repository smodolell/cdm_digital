using CDM.Application.Common.Interfaces;
using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Application.Features.People.Commands;

internal class CreateCouncilorCommandHandler : ICommandHandler<CreateCouncilorCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateCouncilorCommand> _validator;
    private readonly ILogger<CreateCouncilorCommandHandler> _logger;
    private readonly IImageProcessingService _imageService;

    public CreateCouncilorCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<CreateCouncilorCommand> validator,
        ILogger<CreateCouncilorCommandHandler> logger,
        IImageProcessingService imageService)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _logger = logger;
        _imageService = imageService;
    }

    public async Task<Result<Guid>> HandleAsync(CreateCouncilorCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // Procesar imagen si existe
            string profilePicture = string.Empty;
            if (command.ProfilePicture != null)
            {
                profilePicture = await _imageService.ProcessPersonImageAsync(command.ProfilePicture, PersonType.Councilor);
            }

            // Verificar que el bloque político existe
            if (command.PoliticalBlocId.HasValue)
            {
                var politicalBloc = await _unitOfWork.PoliticalBlocs.GetByIdAsync(command.PoliticalBlocId.Value);
                if (politicalBloc == null)
                {
                    return Result.Error("El bloque político especificado no existe");
                }
            }

            var councilor = new Person()
            {
                Id = Guid.NewGuid(),
                Type = PersonType.Councilor,
                FirstName = command.FirstName,
                LastName = command.LastName,
                Commission = command.Commission,
                ProfilePicture = profilePicture,
                PoliticalBlocId = command.PoliticalBlocId,
                Facebook = command.Facebook,
                Instagram = command.Instagram,
                TwitterX = command.TwitterX,
                Phone = command.Phone,
                WhatsApp = command.WhatsApp,
                Order = command.Order,
                Active = true
            };

            await _unitOfWork.People.AddAsync(councilor);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Concejal creado exitosamente con ID: {CouncilorId}", councilor.Id);

            return Result.Success(councilor.Id,"Concejal creado exitosamente");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al crear el concejal: {FirstName} {LastName}", command.FirstName, command.LastName);
            return Result.Error($"Error al crear el concejal: {ex.Message}");
        }
    }
}