using CDM.Application.Features.Documents.DTOs;

namespace CDM.Application.Features.Documents.Queries;

public class GetDocumentByIdQuery : IQuery<Result<DocumentDto>>
{
    public Guid DocumentId { get; set; }
}

internal class GetDocumentByIdQueryHandler : IQueryHandler<GetDocumentByIdQuery, Result<DocumentDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDocumentByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        this._unitOfWork = unitOfWork;
    }

    public async Task<Result<DocumentDto>> HandleAsync(GetDocumentByIdQuery message, CancellationToken cancellationToken = default)
    {
        var document = await _unitOfWork.Documents.GetByIdAsync(message.DocumentId);
        if (document == null)
        {
            return Result.NotFound("El documento no existe");
        }


        var result = new DocumentDto
        {
            Id = document.Id,
            Name = document.Name,
            FileName = GetFileNameFromPath(document.PathUpload),
            PathUpload = document.PathUpload,
            ActivatedDate = document.ActivatedDate,
            Order = document.Order
        };
        return Result.Success(result);
    }

    private string GetFileNameFromPath(string path)
    {
        if (string.IsNullOrEmpty(path))
            return string.Empty;

        return Path.GetFileName(path);
    }
}