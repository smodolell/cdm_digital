using CDM.Domain.Enums;

namespace CDM.Application.Features.Documents.DTOs;

public class DocumentListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string PathUpload { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ActivatedDate { get; set; }
    public DateTime? DeactivatedDate { get; set; }
    public int Order { get; set; }
    public DocumentType DocumentType { get; set; }
    public bool Active { get; set; }
    
}
