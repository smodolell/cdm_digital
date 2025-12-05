using CDM.Application.Common.Interfaces;
using CDM.Application.Common.Models;
using CDM.Domain.Enums;

namespace CDM.Application.Features.Documents.Commands;

internal class UpdateDocumentCommandHandler : ICommandHandler<UpdateDocumentCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateDocumentCommand> _validator;
    private readonly IUploadService _uploadService;
    private readonly ILogger<UpdateDocumentCommandHandler> _logger;

    public UpdateDocumentCommandHandler(
        IUnitOfWork unitOfWork,
        IValidator<UpdateDocumentCommand> validator,
        IUploadService uploadService,
        ILogger<UpdateDocumentCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _uploadService = uploadService;
        _logger = logger;
    }

    public async Task<Result<Guid>> HandleAsync(UpdateDocumentCommand message, CancellationToken cancellationToken = default)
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

            // Validar extensión del archivo si se proporciona uno nuevo
            if (message.Document != null)
            {
                var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
                var fileExtension = Path.GetExtension(message.Document.Name).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return Result.Error($"Tipo de archivo no permitido. Extensiones permitidas: {string.Join(", ", allowedExtensions)}");
                }

                // Subir nuevo archivo
                await using var stream = message.Document.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream, cancellationToken);
                byte[] fileBytes = memoryStream.ToArray();

                var fileInfo = new UploadRequest(
                    fileName: message.Document.Name,
                    uploadType: UploadType.Document,
                    data: fileBytes,
                    overwrite: false,
                    folder: "documents"
                );

                var pathUpload = await _uploadService.UploadAsync(fileInfo);
                document.FileName = message.Document.Name;
                document.PathUpload = pathUpload;
            }

            // Actualizar propiedades
            document.Name = message.Name;
            document.DocumentType = message.DocumentType;
            document.Order = message.Order;

            // Manejar cambio de estado activo
            if (message.Active && !document.Active)
            {
                document.Active = true;
                document.ActivatedDate = DateTime.UtcNow;
            }
            else if (!message.Active && document.Active)
            {
                document.Active = false;
                document.ActivatedDate = null;
            }
            else
            {
                document.Active = message.Active;
            }

            document.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Documents.UpdateAsync(document);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Documento actualizado exitosamente con ID: {DocumentId}", document.Id);

            return Result.Success(document.Id, "Documento actualizado exitosamente");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al actualizar el Documento: {Name}", message.Name);
            return Result.Error($"Error al actualizar el Documento: {ex.Message}");
        }
    }
}