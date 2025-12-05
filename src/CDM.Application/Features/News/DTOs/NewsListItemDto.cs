using CDM.Domain.Enums;

namespace CDM.Application.Features.News.DTOs;

public class NewsListItemDto
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public NewsState State { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Summary { get; set; } = "";
    public DateTime PublishedDate { get; set; }
    public DateTime FiledDate { get; set; }
}
