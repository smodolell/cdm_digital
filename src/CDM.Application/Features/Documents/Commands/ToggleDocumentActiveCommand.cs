namespace CDM.Application.Features.Documents.Commands;

public class ToggleDocumentActiveCommand : ICommand<Result<Guid>>
{
    public Guid Id { get; set; }
    public bool Active { get; set; }
}
