using System.ComponentModel.DataAnnotations;

namespace CDM.WebApp.Models.Members;

public class GetCouncilorsRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public string? SearchText { get; set; }
    public int? PoliticalBlocId { get; set; }
}