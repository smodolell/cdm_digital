using CDM.Domain.Entities;
using CDM.Domain.Enums;

namespace CDM.Domain.Specifications;


public class ContactMessageSpec : Specification<ContactMessage>
{
    public ContactMessageSpec(
        string? searchText,
        ContactStatus? status,
        ContactCategory? category,
        ContactPriority? priority,
        DateTime? createdFrom,
        DateTime? createdTo)
    {
        // Filtro por estado
        if (status.HasValue)
        {
            Query.Where(r => r.Status == status.Value);
        }

        // Filtro por categoría
        if (category.HasValue)
        {
            Query.Where(r => r.Category == category.Value);
        }

        // Filtro por prioridad
        if (priority.HasValue)
        {
            Query.Where(r => r.Priority == priority.Value);
        }

        // Búsqueda por texto
        if (!string.IsNullOrEmpty(searchText))
        {
            var search = searchText.Trim().ToLower();
            Query.Where(u =>
                u.FirstName.ToLower().Contains(search) ||
                u.LastName.ToLower().Contains(search) ||
                u.Email.ToLower().Contains(search) ||
                u.Subject.ToLower().Contains(search) ||
                u.Message.ToLower().Contains(search) ||
                (u.AdminNotes != null && u.AdminNotes.ToLower().Contains(search))
            );
        }

        // Filtro por fecha de creación
        if (createdFrom.HasValue)
        {
            Query.Where(r => r.CreatedAt >= createdFrom.Value);
        }

        if (createdTo.HasValue)
        {
            Query.Where(r => r.CreatedAt <= createdTo.Value);
        }
    }
}