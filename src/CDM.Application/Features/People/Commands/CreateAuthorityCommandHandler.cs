using CDM.Application.Common.Interfaces;
using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Application.Features.People.Commands;

internal class CreateAuthorityCommandHandler : ICommandHandler<CreateAuthorityCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateAuthorityCommand> _validator;
    private readonly IImageProcessingService _imageService;
    private readonly ILogger<CreateAuthorityCommandHandler> _logger;

    public CreateAuthorityCommandHandler(IUnitOfWork unitOfWork, IValidator<CreateAuthorityCommand> validator, IImageProcessingService imageService, ILogger<CreateAuthorityCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _imageService = imageService;
        _logger = logger;
    }
    public async Task<Result<Guid>> HandleAsync(CreateAuthorityCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }
        string profilePicture = string.Empty;
        if (command.ProfilePicture != null)
        {
            profilePicture = await _imageService.ProcessPersonImageAsync(command.ProfilePicture, PersonType.Authority);
        }

        try
        {


            var authority = new Person()
            {
                Id = Guid.NewGuid(),
                Type = PersonType.Authority,
                FirstName = command.FirstName,
                LastName = command.LastName,
                Position = command.Position,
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

            command.Adapt(authority);

            await _unitOfWork.People.AddAsync(authority);

            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Autoridad creada exitosamente con ID: {AuthorityId}", authority.Id);
            return Result.Success(authority.Id, "Autoridad creada exitosamente");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al crear la autoridad: {FirstName} {LastName}", command.FirstName, command.LastName);
            return Result.Error($"Error al crear la autoridad: {ex.Message}");

        }
    }
}
