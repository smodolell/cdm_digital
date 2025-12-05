namespace CDM.Application.Features.People.DTOs;

public class CouncilorListItemDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Commission { get; set; }
    public string ProfilePicture { get; set; } = string.Empty;
    public string PoliticalBloc { get; set; } = string.Empty;
    public string? BlocColor { get; set; } // Color del bloque político
    public string Facebook { get; set; } = string.Empty;
    public string Instagram { get; set; } = string.Empty;
    public string TwitterX { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
}
