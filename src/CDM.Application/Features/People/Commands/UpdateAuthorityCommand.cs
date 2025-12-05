using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;

namespace CDM.Application.Features.People.Commands;

public class UpdateAuthorityCommand : ICommand<Result>
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Position { get; set; } = "";
    public IBrowserFile? ProfilePicture { get; set; }
    public int? PoliticalBlocId { get; set; }
    public string Facebook { get; set; } = "";
    public string Instagram { get; set; } = "";
    public string TwitterX { get; set; } = "";
    public string Phone { get; set; } = "";
    public string WhatsApp { get; set; } = "";
    public int Order { get; set; }
    public bool Active { get; set; }
}
