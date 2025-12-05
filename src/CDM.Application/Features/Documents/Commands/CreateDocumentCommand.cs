using CDM.Domain.Enums;
using Microsoft.AspNetCore.Components.Forms;

namespace CDM.Application.Features.Documents.Commands;

public class CreateDocumentCommand : ICommand<Result<Guid>>
{
    public string Name { get; set; } = string.Empty;
    public DocumentType DocumentType { get; set; }
    public IBrowserFile? Document { get; set; }
    public int Order { get; set; }
    public bool Active { get; set; }
}
