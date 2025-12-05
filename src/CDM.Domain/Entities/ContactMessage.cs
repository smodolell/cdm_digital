using CDM.Domain.Enums;

namespace CDM.Domain.Entities;

public class ContactMessage : BaseEntityAudit<Guid>
{
    // Información del remitente
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    // Contenido del mensaje
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ContactCategory Category { get; set; }

    // Estado y seguimiento
    public ContactStatus Status { get; set; } = ContactStatus.New;
    public ContactPriority Priority { get; set; } = ContactPriority.Medium;

    // Metadatos
    public string? AdminNotes { get; set; } // Notas internas del administrador
    public DateTime? ReadDate { get; set; } // Cuándo fue leído por primera vez
    public DateTime? ResolvedDate { get; set; } // Cuándo fue marcado como resuelto

    // Para futuras expansiones
    public string? AssignedToUserId { get; set; } // Si hay múltiples administradores
    public string? Response { get; set; } // Respuesta enviada al usuario
}