using CDM.Application.Common.Interfaces;
using CDM.Application.Features.People.DTOs;
using CDM.Domain.Specifications;

namespace CDM.Application.Features.People.Queries;

internal class GetPublicCouncilorsQueryHandler
    : IQueryHandler<GetPublicCouncilorsQuery, PagedResult<List<PublicCouncilorDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDynamicSorter _sorter;
    private readonly IPaginator _paginator;
    private readonly IImageService _imageService;
    private readonly ILogger<GetPublicCouncilorsQueryHandler> _logger;

    public GetPublicCouncilorsQueryHandler(
        IUnitOfWork unitOfWork,
        IDynamicSorter sorter,
        IPaginator paginator,
        IImageService imageService,
        ILogger<GetPublicCouncilorsQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _sorter = sorter;
        _paginator = paginator;
        _imageService = imageService;
        _logger = logger;
    }

    public async Task<PagedResult<List<PublicCouncilorDto>>> HandleAsync(
        GetPublicCouncilorsQuery query,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Especificación que solo incluye concejales ACTIVOS
            var spec = new PublicCouncilorSpec(query.SearchText, query.PoliticalBlocId);
            var councilorsQuery = _unitOfWork.People.ApplySpecification(spec);

            // Ordenar por Order (menor número primero) y luego por apellido
            councilorsQuery = _sorter.ApplySort(councilorsQuery, nameof(PublicCouncilorDto.Order), false);

            var result = await _paginator.PaginateAsync<Domain.Entities.Person, PublicCouncilorDto>(
                councilorsQuery,
                query.Page,
                query.PageSize,
                cancellationToken
            );

            // Convertir imágenes a Base64
            await ConvertImagesToBase64(result.Value);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener concejales públicos");
            throw;
        }
    }

    private async Task ConvertImagesToBase64(List<PublicCouncilorDto> councilors)
    {
        foreach (var councilor in councilors)
        {
            if (!string.IsNullOrEmpty(councilor.ProfilePicture))
            {
                try
                {
                    var base64Image = await _imageService.ConvertImageToBase64Async(councilor.ProfilePicture);
                    councilor.ProfilePictureBase64 = base64Image;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "No se pudo convertir la imagen a Base64 para el concejal {Id}", councilor.Id);
                    councilor.ProfilePictureBase64 = null;
                }
            }
        }
    }
}