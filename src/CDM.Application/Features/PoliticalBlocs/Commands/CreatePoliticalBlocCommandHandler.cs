using CDM.Application.Common.Interfaces;
using CDM.Domain.Entities;

namespace CDM.Application.Features.PoliticalBlocs.Commands;

internal class CreatePoliticalBlocCommandHandler : ICommandHandler<CreatePoliticalBlocCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreatePoliticalBlocCommand> _validator;
    private readonly ILogger<CreatePoliticalBlocCommandHandler> _logger;
    private readonly IImageProcessingService _imageService;

    public CreatePoliticalBlocCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<CreatePoliticalBlocCommand> validator,
        ILogger<CreatePoliticalBlocCommandHandler> logger,
        IImageProcessingService imageService)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _logger = logger;
        _imageService = imageService;
    }

    public async Task<Result<int>> HandleAsync(CreatePoliticalBlocCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // Verificar que no exista un bloque con el mismo nombre
            var existingBloc = await _unitOfWork.PoliticalBlocs.AnyAsync(a => a.Name.Contains(command.Name));
            if (existingBloc)
            {
                return Result.Error("Ya existe un bloque político con ese nombre");
            }

            // Procesar logo si se proporciona
            string logoPath = string.Empty;
            if (command.Logo != null)
            {
                logoPath = await _imageService.ProcessPoliticalBlocLogoAsync(command.Logo);
            }

            var politicalBloc = new PoliticalBloc
            {
                Id = 0,
                Name = command.Name.Trim(),
                Logo = logoPath,
                Color = command.Color,
                Active = command.Active
            };

            await _unitOfWork.PoliticalBlocs.AddAsync(politicalBloc);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Bloque político creado exitosamente con ID: {PoliticalBlocId}", politicalBloc.Id);

            return Result.Success(politicalBloc.Id, "Bloque político creado exitosamente");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al crear el bloque político: {Name}", command.Name);
            return Result.Error($"Error al crear el bloque político: {ex.Message}");
        }
    }
}