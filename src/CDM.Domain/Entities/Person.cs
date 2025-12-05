using CDM.Domain.Enums;

namespace CDM.Domain.Entities;

public class Person : BaseEntityAudit<Guid>
{
    public PersonType Type { get; set; }  // Clave para distinguir Autoridad vs Concejal
    public int? PoliticalBlocId { get; set; }

    // Datos personales
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;

    // Información específica por tipo
    public string? Position { get; set; }  // Solo para autoridades (Cargo)
    public string? Commission { get; set; } // Solo para concejales (Comisión)

    // Redes sociales
    public string Facebook { get; set; } = string.Empty;
    public string Instagram { get; set; } = string.Empty;
    public string TwitterX { get; set; } = string.Empty;

    // Contacto
    public string Phone { get; set; } = string.Empty;
    public string WhatsApp { get; set; } = string.Empty;

    // Control de visualización
    public bool Active { get; set; }
    public int Order { get; set; }

    // Relaciones
    public PoliticalBloc? PoliticalBloc { get; set; }
}

