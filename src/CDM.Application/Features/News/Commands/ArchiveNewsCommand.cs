namespace CDM.Application.Features.News.Commands;

public class ArchiveNewsCommand : ICommand<Result>
{
    public Guid NewsId { get; set; }
}
