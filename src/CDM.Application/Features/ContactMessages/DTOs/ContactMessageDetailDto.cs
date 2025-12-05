using CDM.Domain.Enums;

namespace CDM.Application.Features.ContactMessages.DTOs;

public class ContactMessageDetailDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty; // Mensaje completo
    public ContactCategory Category { get; set; }
    public ContactStatus Status { get; set; }
    public ContactPriority Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadDate { get; set; }
    public DateTime? ResolvedDate { get; set; }
    public string? AdminNotes { get; set; }
    public string? AssignedToUserId { get; set; }
    public string? Response { get; set; }
}