namespace CDM.Web.Client.Services.DTOs;

public class GetCouncilorsRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public string? SearchText { get; set; }
    public int? PoliticalBlocId { get; set; }
}