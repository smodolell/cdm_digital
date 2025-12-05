namespace CDM.Application.Features.PoliticalBlocs.DTOs;

public class PoliticalBlocListItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Logo { get; set; }
    public string? Color { get; set; }
    public bool Active { get; set; }
    public int MembersCount { get; set; }
    public DateTime CreatedAt { get; set; }
}