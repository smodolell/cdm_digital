namespace CDM.Domain.Entities;

public class PoliticalBloc : BaseEntity<int>
{
    public string Name { get; set; } = string.Empty;
    public string? Logo { get; set; }
    public string? Color { get; set; }  // Para representación visual
    public bool Active { get; set; } = true;

    // Relaciones
    public virtual ICollection<Person> Persons { get; set; } = new List<Person>();
}

