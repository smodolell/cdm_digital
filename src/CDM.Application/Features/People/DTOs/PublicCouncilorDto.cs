namespace CDM.Application.Features.People.DTOs;

public class PublicCouncilorDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Commission { get; set; }
    public string ProfilePicture { get; set; } = string.Empty;
    public string ProfilePictureBase64 { get; set; } = string.Empty;
    public string PoliticalBloc { get; set; } = string.Empty;
    public string? BlocColor { get; set; } 
    public string Facebook { get; set; } = string.Empty;
    public string Instagram { get; set; } = string.Empty;
    public string TwitterX { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;
    public int Order { get; set; }
}