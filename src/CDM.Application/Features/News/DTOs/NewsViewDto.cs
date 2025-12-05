using CDM.Domain.Enums;

namespace CDM.Application.Features.News.DTOs;

public class NewsViewDto
{
    public Guid NewsId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public NewsState State { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
