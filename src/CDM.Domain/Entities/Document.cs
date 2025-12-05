using CDM.Domain.Enums;

namespace CDM.Domain.Entities;

public class Document : BaseEntityAudit<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string PathUpload { get; set; } = string.Empty;
    public DateTime? ActivatedDate { get; set; }
    public DateTime? DeactivatedDate { get; set; }
    public int Order { get; set; }
    public DocumentType DocumentType { get; set; }
    public bool Active { get; set; }
}
