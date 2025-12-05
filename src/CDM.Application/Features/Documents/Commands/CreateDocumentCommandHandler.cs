using CDM.Application.Common.Interfaces;
using CDM.Application.Common.Models;
using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Application.Features.Documents.Commands;

internal class CreateDocumentCommandHandler : ICommandHandler<CreateDocumentCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateDocumentCommand> _validator;
    private readonly IUploadService _uploadService;
    private readonly ILogger<CreateDocumentCommandHandler> _logger;

    public CreateDocumentCommandHandler(IUnitOfWork unitOfWork,
        IValidator<CreateDocumentCommand> validator,
        IUploadService uploadService,
        ILogger<CreateDocumentCommandHandler> logger
    )
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _uploadService = uploadService;
        _logger = logger;
    }

    public async Task<Result<Guid>> HandleAsync(CreateDocumentCommand message, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(message, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }

        if (message.Document == null)
        {
            return Result.Error("El archivo del documento es obligatorio.");
        }
        var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };
        var fileExtension = Path.GetExtension(message.Document.Name).ToLowerInvariant();

        if (!allowedExtensions.Contains(fileExtension))
        {
            return Result.Error($"Tipo de archivo no permitido. Extensiones permitidas: {string.Join(", ", allowedExtensions)}");
        }
        await _unitOfWork.BeginTransactionAsync();



        try
        {
            var document = new Document
            {
                Id = Guid.NewGuid(),
                Name = message.Name,
                FileName = message.Document.Name,
                DocumentType = message.DocumentType,
                Order = message.Order,
                Active = message.Active
            };
            if (message.Active)
            {
                document.ActivatedDate = DateTime.UtcNow;
            }
            await using var stream = message.Document.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream, cancellationToken);
            byte[] fileBytes = memoryStream.ToArray();
            var fileInfo = new UploadRequest(
                fileName: message.Document.Name,
                uploadType: UploadType.Document,
                data: fileBytes, // Aquí pasas el array de bytes
                overwrite: false,
                folder: "documents"
            );

            var pathUpload = await _uploadService.UploadAsync(fileInfo);

            document.PathUpload = pathUpload;
            await _unitOfWork.Documents.AddAsync(document);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Documento creado exitosamente con ID: {DocumentId}", document.Id);

            return Result.Success(document.Id, "Documento creado exitosamente");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al crear el Documento: {Name}", message.Name);
            return Result.Error($"Error al crear el Documento: {ex.Message}");
        }
    }
}