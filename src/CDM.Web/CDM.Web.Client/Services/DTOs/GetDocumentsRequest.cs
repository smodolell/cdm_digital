namespace CDM.Web.Client.Services.DTOs;

public class GetDocumentsRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchText { get; set; }
    public string? SortBy { get; set; }
    public bool? SortDescending { get; set; }
}