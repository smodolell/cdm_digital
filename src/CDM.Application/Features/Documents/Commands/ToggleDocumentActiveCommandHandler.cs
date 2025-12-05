namespace CDM.Application.Features.Documents.Commands;

internal class ToggleDocumentActiveCommandHandler : ICommandHandler<ToggleDocumentActiveCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<ToggleDocumentActiveCommand> _validator;
    private readonly ILogger<ToggleDocumentActiveCommandHandler> _logger;

    public ToggleDocumentActiveCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<ToggleDocumentActiveCommand> validator,
        ILogger<ToggleDocumentActiveCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _logger = logger;
    }

    public async Task<Result<Guid>> HandleAsync(ToggleDocumentActiveCommand message, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(message, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var document = await _unitOfWork.Documents.GetByIdAsync(message.Id);
            if (document == null)
            {
                return Result.Error("Documento no encontrado");
            }

            document.Active = message.Active;

            if (message.Active)
            {
                document.ActivatedDate = DateTime.UtcNow;
            }
            else
            {
                document.ActivatedDate = null;
            }

            document.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Documents.UpdateAsync(document);
            await _unitOfWork.CommitAsync();

            var action = message.Active ? "activado" : "desactivado";
            _logger.LogInformation("Documento {Action} exitosamente con ID: {DocumentId}", action, document.Id);

            return Result.Success(document.Id, $"Documento {action} exitosamente");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al cambiar estado del Documento con ID: {DocumentId}", message.Id);
            return Result.Error($"Error al cambiar estado del Documento: {ex.Message}");
        }
    }
}