using System.ComponentModel;

namespace CDM.Domain.Enums;

public enum DocumentType
{
    [Description("Normativa")]
    Regulations,
    [Description("Resulución")]
    Resolution
}


public enum ContactStatus
{
    New,        // 📥 No leído
    Read,       // 👁️ Visto por admin  
    InProgress, // 🔄 En proceso
    Resolved,   // ✅ Resuelto
    Archived    // 📁 Archivado
}

public enum ContactCategory
{
    General,    // Consulta general
    Support,    // Soporte técnico
    Complaint,  // Queja/reclamo
    Suggestion, // Sugerencia
    Partnership,// Colaboración
    Other       // Otro
}

public enum ContactPriority
{
    Low,        // Baja
    Medium,     // Media
    High,       // Alta
    Urgent      // Urgente
}