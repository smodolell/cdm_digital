namespace CDM.Application.Features.News.Commands;

public class UpdateNewsCommand : ICommand<Result>
{
    public Guid NewsId { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Summary { get; set; } = "";
}


public class UpdateNewsCommandValidator : AbstractValidator<UpdateNewsCommand>
{
    public UpdateNewsCommandValidator()
    {

    }
}




internal class UpdateNewsCommandHandler : ICommandHandler<UpdateNewsCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateNewsCommand> _validator;
    private readonly ILogger<UpdateNewsCommandHandler> _logger;

    public UpdateNewsCommandHandler(IUnitOfWork unitOfWork, IValidator<UpdateNewsCommand> validator, ILogger<UpdateNewsCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _logger = logger;
    }



    public async Task<Result> HandleAsync(UpdateNewsCommand message, CancellationToken cancellationToken = default)
    {
        var news = await _unitOfWork.News.GetByIdAsync(message.NewsId);
        if (news == null)
        {
            return Result.NotFound("no existe");
        }

        message.Adapt(news);
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            await _unitOfWork.News.UpdateAsync(news);
            await _unitOfWork.CommitAsync();

            return Result.SuccessWithMessage("Okas");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al actualizar la categoría con código: {Title}", message.Title);
            return Result.Error($"Error al actualizada la categoría: {ex.Message}");
        }



    }
}