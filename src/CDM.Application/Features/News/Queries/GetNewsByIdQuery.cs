using CDM.Application.Features.News.DTOs;

namespace CDM.Application.Features.News.Queries;

public class GetNewsByIdQuery : IQuery<Result<NewsViewDto>>
{
    public Guid NewsId { get; set; }
}


internal class GetNewsByIdQueryHandler : IQueryHandler<GetNewsByIdQuery, Result<NewsViewDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetNewsByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<NewsViewDto>> HandleAsync(GetNewsByIdQuery message, CancellationToken cancellationToken = default)
    {
        var news = await _unitOfWork.News.GetByIdAsync(message.NewsId);

        if (news == null)
        {
            return Result.NotFound("NO existe");
        }
        var result = news.Adapt<NewsViewDto>();

        return Result.Success(result);
    }
}

