namespace CDM.Application.Features.News.Commands;

public class CreateNewsCommand : ICommand<Result<Guid>>
{
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Summary { get; set; } = "";

}
public class CreateNewsCommandValidator : AbstractValidator<CreateNewsCommand>
{
    public CreateNewsCommandValidator()
    {

    }
}


internal class CreateNewsCommandHandler : ICommandHandler<CreateNewsCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateNewsCommand> _validator;
    private readonly ILogger<CreateNewsCommandHandler> _logger;

    public CreateNewsCommandHandler(IUnitOfWork unitOfWork, IValidator<CreateNewsCommand> validator, ILogger<CreateNewsCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _validator = validator;
        _logger = logger;
    }

    public async Task<Result<Guid>> HandleAsync(CreateNewsCommand command, CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result.Invalid(validationResult.AsErrors());
        }


        await _unitOfWork.BeginTransactionAsync();

        try
        {


            var news = new Domain.Entities.News()
            {
                Id = Guid.NewGuid()
            };

            command.Adapt(news);

            await _unitOfWork.News.AddAsync(news);

            await _unitOfWork.CommitAsync();

            _logger.LogInformation("producto creada exitosamente con ID: {NewsId}", news.Id);

            return Result.SuccessWithMessage("Producto Creado");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            _logger.LogError(ex, "Error al actualizar la categoría con código: {Title}", command.Title);
            return Result.Error($"Error al actualizada la categoría: {ex.Message}");

        }
    }
}