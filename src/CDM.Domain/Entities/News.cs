using CDM.Domain.Enums;

namespace CDM.Domain.Entities;

public class News : BaseEntityAudit<Guid>
{
    public NewsState State { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Summary { get; set; } = "";
    public DateTime? PublishedDate { get; set; }
    public DateTime? FiledDate { get; set; }

    public News()
    {
        State = NewsState.Draft;
        CreatedAt = DateTime.UtcNow;
    }

    public void Publish()
    {
        if (State == NewsState.Published)
            throw new InvalidOperationException("La noticia ya está publicada");

        State = NewsState.Published;
        PublishedDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        FiledDate = null;
    }

    public void File()
    {
        if (State == NewsState.Filed)
            throw new InvalidOperationException("La noticia ya está archivada");

        State = NewsState.Filed;
        FiledDate = DateTime.UtcNow;
        PublishedDate = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Draft()
    {
        State = NewsState.Draft;
        PublishedDate = null;
        FiledDate = null;
    }
}
