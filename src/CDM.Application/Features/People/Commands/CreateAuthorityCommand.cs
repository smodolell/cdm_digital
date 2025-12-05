using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;

namespace CDM.Application.Features.People.Commands;

public class CreateAuthorityCommand : ICommand<Result<Guid>>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;  // Cargo específico
    public IBrowserFile? ProfilePicture { get; set; }
    public int? PoliticalBlocId { get; set; }
    public string Facebook { get; set; } = string.Empty;
    public string Instagram { get; set; } = string.Empty;
    public string TwitterX { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public int Order { get; set; }
}
