using CDM.Application.Common.Interfaces;
using CDM.Application.Features.People.DTOs;
using CDM.Domain.Specifications;

namespace CDM.Application.Features.People.Queries;

public class GetPublicAuthoritiesQuery : IQuery<PagedResult<List<PublicAuthorityDto>>>
{

    private int _page = 1;
    private int _pageSize = 10;

    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value switch
        {
            < 1 => 10,
            > 100 => 100,
            _ => value
        };
    }

 
    public string? SearchText { get; set; }

}



internal class GetPublicAuthoritiesQueryHandler
    : IQueryHandler<GetPublicAuthoritiesQuery, PagedResult<List<PublicAuthorityDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDynamicSorter _sorter;
    private readonly IPaginator _paginator;
    private readonly IImageService _imageService;
    private readonly ILogger<GetPublicAuthoritiesQueryHandler> _logger;

    public GetPublicAuthoritiesQueryHandler(
        IUnitOfWork unitOfWork,
        IDynamicSorter sorter,
        IPaginator paginator,
        IImageService imageService,
        ILogger<GetPublicAuthoritiesQueryHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _sorter = sorter;
        _paginator = paginator;
        _imageService = imageService;
        _logger = logger;
    }

    public async Task<PagedResult<List<PublicAuthorityDto>>> HandleAsync(
        GetPublicAuthoritiesQuery query,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Especificación que solo incluye autoridades ACTIVAS
            var spec = new PublicAuthoritySpec(query.SearchText);
            var authoritiesQuery = _unitOfWork.People.ApplySpecification(spec);

            authoritiesQuery = _sorter.ApplySort(authoritiesQuery, nameof(PublicAuthorityDto.Order), false);

            var result = await _paginator.PaginateAsync<Domain.Entities.Person, PublicAuthorityDto>(
                authoritiesQuery,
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
            _logger.LogError(ex, "Error al obtener autoridades públicas");
            throw;
        }
    }

    private async Task ConvertImagesToBase64(List<PublicAuthorityDto> authorities)
    {
        foreach (var authority in authorities)
        {
            if (!string.IsNullOrEmpty(authority.ProfilePicture))
            {
                try
                {
                    var base64Image = await _imageService.ConvertImageToBase64Async(authority.ProfilePicture);
                    authority.ProfilePictureBase64 = base64Image;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "No se pudo convertir la imagen a Base64 para la autoridad {Id}", authority.Id);
                    authority.ProfilePictureBase64 = null;
                }
            }
        }
    }
}