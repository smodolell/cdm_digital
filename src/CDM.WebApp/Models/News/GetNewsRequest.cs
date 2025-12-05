using CDM.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CDM.WebApp.Models.News;

public class GetNewsRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public string SortColumn { get; set; } = "Title";

    public bool SortDescending { get; set; } = false;

    public NewsState? State { get; set; }

    public string? SearchText { get; set; }

    public DateTime? CreatedFrom { get; set; }

    public DateTime? CreatedTo { get; set; }
}