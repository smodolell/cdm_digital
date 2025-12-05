
namespace CDM.Application.Features.News.Commands;

public class PublishNewsCommand : ICommand<Result>
{
    public Guid NewsId { get; set; }
}
internal class PublishNewsCommandHandler : ICommandHandler<PublishNewsCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PublishNewsCommandHandler> _logger;

    public PublishNewsCommandHandler(IUnitOfWork unitOfWork,ILogger<PublishNewsCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }
    public async Task<Result> HandleAsync(PublishNewsCommand message, CancellationToken cancellationToken = default)
    {
        var news = await _unitOfWork.News.GetByIdAsync(message.NewsId);
        if (news == null)
        {
            return Result.NotFound("NO existe");
        }

        news.Publish();

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            await _unitOfWork.News.UpdateAsync(news);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("No creada exitosamente con ID: {NewsId}", news.Id);

            return Result.SuccessWithMessage("Noticia Publicada");
        }
        catch (Exception ex)
        {

            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al actualizar la categoría con código: {Title}", news.Title);
            return Result.Error($"Error al actualizada la categoría: {ex.Message}");

        }
        
    }
}