using System.ComponentModel.DataAnnotations;

namespace CDM.WebApp.Models.Documents;

public class GetDocumentsRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public string? SearchText { get; set; }
}
