namespace CDM.Application.Features.People.DTOs;

public class AuthorityListItemDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;
    public string? PoliticalBloc { get; set; }
    public string Facebook { get; set; } = string.Empty;
    public string Instagram { get; set; } = string.Empty;
    public string TwitterX { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
}

