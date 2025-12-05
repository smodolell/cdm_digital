namespace CDM.Application.Features.News.Commands;

public class DeleteNewsCommand : ICommand<Result>
{
    public Guid NewsId { get; set; }
}

