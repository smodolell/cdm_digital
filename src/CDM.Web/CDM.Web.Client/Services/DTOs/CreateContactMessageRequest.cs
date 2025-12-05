namespace CDM.Web.Client.Services.DTOs;

public class CreateContactMessageRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ContactCategory Category { get; set; } = ContactCategory.General;
}
public enum ContactCategory
{
    General,    // Consulta general
    Complaint,  // Queja/reclamo
    Suggestion, // Sugerencia
    Partnership,// Colaboración
    Other       // Otro
}