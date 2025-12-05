using System.ComponentModel.DataAnnotations;

namespace CDM.Web.Client.Services.DTOs;

public class GetAuthoritiesRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public string? SearchText { get; set; }
}
