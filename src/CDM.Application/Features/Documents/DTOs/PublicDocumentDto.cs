namespace CDM.Application.Features.Documents.DTOs;

public class PublicDocumentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string PathUpload { get; set; } = string.Empty;
    public DateTime? ActivatedDate { get; set; }
    public int Order { get; set; }

}
